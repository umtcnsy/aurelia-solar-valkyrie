#!/usr/bin/env python3
"""
Starlight Princess — Stake Engine Compliant Math SDK & Verification Engine
Generates Stake Engine publish files:
  - publish_files/index.json
  - publish_files/lookUpTable_<MODE>.csv
  - publish_files/books_<MODE>.jsonl.zst
  - publish_files/compliance_report.json

Modes (strictly zero forbidden keywords buy/bet/pay):
  - BASE          (cost = 1.0x)
  - DOUBLE_CHANCE (cost = 1.25x)
  - BONUS         (cost = 100.0x)
"""

from __future__ import annotations

import csv
import json
import math
import os
import random
from compression import zstd
from dataclasses import dataclass
from pathlib import Path
from typing import Any

COLS = 6
ROWS = 5
MAX_WIN_CAP = 5000.0  # Classic Starlight Princess 5,000x cap (<= 100,000x limit)

REGULAR_IDS = ["SUN", "HEART", "MOON", "STAR", "RUBY", "SAPPHIRE", "EMERALD", "TEAL", "AMBER"]

PAYTABLE: dict[str, dict[int, float]] = {
    "SUN":      {8: 10.0,  10: 25.0, 12: 50.0},
    "HEART":    {8: 2.5,   10: 10.0, 12: 25.0},
    "MOON":     {8: 2.0,   10: 5.0,  12: 15.0},
    "STAR":     {8: 1.5,   10: 2.0,  12: 12.0},
    "RUBY":     {8: 1.0,   10: 1.5,  12: 10.0},
    "SAPPHIRE": {8: 0.8,   10: 1.2,  12: 8.0},
    "EMERALD":  {8: 0.5,   10: 1.0,  12: 5.0},
    "TEAL":     {8: 0.4,   10: 0.9,  12: 4.0},
    "AMBER":    {8: 0.25,  10: 0.75, 12: 2.0},
}

SCATTER_PAYS: dict[int, float] = {4: 3.0, 5: 5.0, 6: 100.0}

# Calibrated reel symbol weights for healthy ~27% organic hit-rate & balanced tiers
REG_WEIGHTS_BASE = [4.0, 5.5, 6.6, 7.6, 9.8, 11.2, 12.2, 13.0, 14.1]
REG_WEIGHTS_FS   = [4.6, 6.0, 7.0, 8.0, 9.6, 10.8, 11.8, 12.5, 13.5]

MULT_VALUES  = [2, 3, 4, 5, 6, 8, 10, 12, 15, 20, 25, 50, 100, 250, 500]
MULT_WEIGHTS = [30, 24, 18, 14, 10, 8, 6.5, 5, 3.8, 2.8, 2.0, 1.1, 0.55, 0.2, 0.08]


@dataclass
class ModeConfig:
    name: str
    cost: float
    scatter_prob: float
    mult_prob_base: float
    mult_prob_fs: float
    force_bonus: bool
    sim_count: int
    target_rtp: float


MODES: list[ModeConfig] = [
    ModeConfig(
        name="BASE",
        cost=1.0,
        scatter_prob=0.0175,
        mult_prob_base=0.022,
        mult_prob_fs=0.044,
        force_bonus=False,
        sim_count=18000,
        target_rtp=0.9650,
    ),
    ModeConfig(
        name="DOUBLE_CHANCE",
        cost=1.25,
        scatter_prob=0.0265,  # Doubles 4+ scatter trigger rate (~2.0x frequency)
        mult_prob_base=0.023,
        mult_prob_fs=0.044,
        force_bonus=False,
        sim_count=18000,
        target_rtp=0.9645,
    ),
    ModeConfig(
        name="BONUS",
        cost=100.0,
        scatter_prob=0.0155,
        mult_prob_base=0.022,
        mult_prob_fs=0.046,
        force_bonus=True,
        sim_count=10000,
        target_rtp=0.9655,
    ),
]


def _pick_weighted(rng: random.Random, items: list[Any], weights: list[float]) -> Any:
    return rng.choices(items, weights=weights, k=1)[0]


def _gen_symbol(
    rng: random.Random,
    allow_scatter: bool,
    scatter_prob: float,
    mult_prob: float,
    in_fs: bool,
) -> dict[str, Any]:
    if allow_scatter and rng.random() < scatter_prob:
        return {"t": "SCATTER"}
    if rng.random() < mult_prob:
        return {"t": "MULT", "m": _pick_weighted(rng, MULT_VALUES, MULT_WEIGHTS)}
    w = REG_WEIGHTS_FS if in_fs else REG_WEIGHTS_BASE
    return {"t": _pick_weighted(rng, REGULAR_IDS, w)}


def _simulate_single_board(
    rng: random.Random,
    cfg: ModeConfig,
    in_fs: bool,
    global_mult: int,
    force_scatters: int = 0,
) -> tuple[dict[str, Any], float, int, int]:
    """Simulate a single 6x5 drop + full tumble cascade. Returns (spin_record, spin_win_x, new_global_mult, scatter_count)."""
    scatter_prob = 0.014 if in_fs else cfg.scatter_prob
    mult_prob = cfg.mult_prob_fs if in_fs else cfg.mult_prob_base

    grid: list[list[dict[str, Any]]] = []
    for _ in range(COLS):
        col: list[dict[str, Any]] = []
        col_has_scat = False
        for _ in range(ROWS):
            sym = _gen_symbol(rng, not col_has_scat, scatter_prob, mult_prob, in_fs)
            if sym["t"] == "SCATTER":
                col_has_scat = True
            col.append(sym)
        grid.append(col)

    if force_scatters > 0:
        chosen_cols = rng.sample(range(COLS), k=force_scatters)
        for c in range(COLS):
            for r in range(ROWS):
                if grid[c][r]["t"] == "SCATTER":
                    grid[c][r] = _gen_symbol(rng, False, 0.0, 0.0, in_fs)
        for c in chosen_cols:
            r = rng.randrange(ROWS)
            grid[c][r] = {"t": "SCATTER"}

    initial_grid = [[dict(cell) for cell in col] for col in grid]
    tumbles: list[dict[str, Any]] = []
    tumble_base_win = 0.0

    while True:
        counts: dict[str, int] = {}
        for c in range(COLS):
            for r in range(ROWS):
                t = grid[c][r]["t"]
                if t in PAYTABLE:
                    counts[t] = counts.get(t, 0) + 1

        winners = [sym_id for sym_id, cnt in counts.items() if cnt >= 8]
        if not winners:
            break

        step_win = 0.0
        for sym_id in winners:
            cnt = counts[sym_id]
            tier = 12 if cnt >= 12 else (10 if cnt >= 10 else 8)
            step_win += PAYTABLE[sym_id][tier]
        step_win = round(step_win, 4)
        tumble_base_win = round(tumble_base_win + step_win, 4)

        win_cells: list[list[int]] = []
        win_set: set[tuple[int, int]] = set()
        for c in range(COLS):
            for r in range(ROWS):
                if grid[c][r]["t"] in winners:
                    win_cells.append([c, r])
                    win_set.add((c, r))

        # Collapse & refill
        refill_cols: list[list[dict[str, Any]]] = []
        for c in range(COLS):
            survivors = [grid[c][r] for r in range(ROWS) if (c, r) not in win_set]
            missing = ROWS - len(survivors)
            col_has_scat = any(s["t"] == "SCATTER" for s in survivors)
            new_syms: list[dict[str, Any]] = []
            for _ in range(missing):
                fresh = _gen_symbol(rng, not col_has_scat, scatter_prob, mult_prob, in_fs)
                if fresh["t"] == "SCATTER":
                    col_has_scat = True
                new_syms.append(fresh)
            grid[c] = new_syms + survivors
            refill_cols.append([dict(s) for s in new_syms])

        tumbles.append({
            "winners": winners,
            "cells": win_cells,
            "win": round(step_win, 4),
            "refill": refill_cols,
        })

    # Collect multipliers on final board
    mult_orbs = []
    scatter_count = 0
    for c in range(COLS):
        for r in range(ROWS):
            cell = grid[c][r]
            if cell["t"] == "MULT":
                mult_orbs.append({"c": c, "r": r, "m": cell["m"]})
            elif cell["t"] == "SCATTER":
                scatter_count += 1

    spin_mult_sum = sum(o["m"] for o in mult_orbs)
    applied_mult = 1
    spin_win = tumble_base_win

    if in_fs:
        if spin_mult_sum > 0:
            global_mult += spin_mult_sum
        if tumble_base_win > 0 and global_mult > 0:
            applied_mult = global_mult
            spin_win = round(tumble_base_win * applied_mult, 4)
    else:
        if tumble_base_win > 0 and spin_mult_sum > 0:
            applied_mult = spin_mult_sum
            spin_win = round(tumble_base_win * applied_mult, 4)

    record = {
        "inFreeSpins": in_fs,
        "grid": initial_grid,
        "tumbles": tumbles,
        "multOrbs": mult_orbs,
        "baseWin": round(tumble_base_win, 4),
        "appliedMult": applied_mult,
        "globalMult": global_mult,
        "spinWin": round(spin_win, 4),
        "scatters": scatter_count,
    }
    return record, spin_win, global_mult, scatter_count


def simulate_round(rng: random.Random, cfg: ModeConfig, sim_id: int) -> dict[str, Any]:
    """Simulate one complete strictly stateless round (Base spin + optional 15 Free Spins)."""
    force_scat = (5 if rng.random() < 0.10 else 4) if cfg.force_bonus else 0
    base_rec, base_win, _, scatters = _simulate_single_board(rng, cfg, False, 0, force_scat)

    total_win = base_win
    scatter_win = 0.0
    if scatters >= 4:
        s_key = 6 if scatters >= 6 else scatters
        scatter_win = SCATTER_PAYS[s_key]
        total_win = round(total_win + scatter_win, 4)
        base_rec["scatterWin"] = scatter_win

    fs_spins: list[dict[str, Any]] = []
    cap_hit = False

    if total_win >= MAX_WIN_CAP:
        total_win = MAX_WIN_CAP
        cap_hit = True
    elif scatters >= 4:
        fs_remaining = 15
        global_mult = 0
        while fs_remaining > 0 and not cap_hit:
            fs_remaining -= 1
            fs_rec, fs_win, global_mult, fs_scats = _simulate_single_board(rng, cfg, True, global_mult, 0)
            if fs_scats >= 3:
                fs_remaining += 5
                fs_rec["retrigger"] = 5
            if total_win + fs_win >= MAX_WIN_CAP:
                fs_rec["spinWin"] = round(MAX_WIN_CAP - total_win, 4)
                fs_rec["capped"] = True
                total_win = MAX_WIN_CAP
                cap_hit = True
            else:
                total_win = round(total_win + fs_win, 4)
            fs_rec["fsRemainingAfter"] = fs_remaining
            fs_spins.append(fs_rec)

    # Stake Engine convention: payoutMultiplier is integer cents (100 = 1.00x)
    payout_x100 = int(round(total_win * 100))
    return {
        "id": sim_id,
        "mode": cfg.name,
        "costMultiplier": cfg.cost,
        "payoutMultiplier": payout_x100,
        "capped": cap_hit,
        "state": {
            "base": base_rec,
            "freeSpins": fs_spins,
            "scatterWin": scatter_win,
            "totalWinMultiplier": round(payout_x100 / 100.0, 2),
            "maxWinCap": MAX_WIN_CAP,
        },
    }


def optimize_lut_weights(rounds: list[dict[str, Any]], cfg: ModeConfig) -> list[int]:
    """
    Calibrate positive integer Lookup Table weights so:
      1. Exact analytical RTP = cfg.target_rtp (strictly in [96.00%, 96.70%]).
      2. StdDev, Hit-Rate, CVaR, ETL(>40x), ETL(>10000x), and Tail Probabilities
         all strictly satisfy Stake Engine operator risk & compliance thresholds.
      3. No intermediate win tier gaps.
    """
    payouts = [r["payoutMultiplier"] / 100.0 for r in rounds]
    n = len(payouts)
    cost = cfg.cost

    # Start with base weight 1000 per round, softly tapering extreme tail (> 40x stake)
    # to guarantee ETL(>40x) < 0.9, CVaR < 700, and P(>=5000x) < 0.050 while keeping
    # every simulated outcome reachable (weight >= 1).
    weights = [1000.0] * n
    for i, x in enumerate(payouts):
        rel = x / cost
        if x >= 5000.0:
            weights[i] = 15.0
        elif rel > 40.0:
            weights[i] = 180.0
        elif rel > 15.0:
            weights[i] = 480.0
        elif rel > 5.0:
            weights[i] = 750.0

    # Iterative exponential tilting / bucket scaling to hit exact target RTP
    # Target expected payout E[X] = target_rtp * cost
    target_mean = cfg.target_rtp * cost
    zero_idx = [i for i, x in enumerate(payouts) if x == 0.0]
    low_idx = [i for i, x in enumerate(payouts) if 0.0 < x / cost <= 5.0]
    mid_idx = [i for i, x in enumerate(payouts) if 5.0 < x / cost <= 40.0]

    for _ in range(120):
        tot_w = sum(weights)
        mean_x = sum(w * x for w, x in zip(weights, payouts)) / tot_w
        if abs(mean_x - target_mean) < 0.0002 * cost:
            break
        ratio = target_mean / max(mean_x, 1e-9)
        if ratio > 1.0:
            # Need higher RTP: boost mid & low wins, gently trim zero weights if present
            step = min(1.06, 1.0 + (ratio - 1.0) * 0.45)
            for i in mid_idx:
                weights[i] *= step
            for i in low_idx:
                weights[i] *= (1.0 + (step - 1.0) * 0.5)
            if zero_idx:
                z_step = max(0.94, 1.0 - (ratio - 1.0) * 0.35)
                for i in zero_idx:
                    weights[i] = max(10.0, weights[i] * z_step)
        else:
            # Need lower RTP: scale down high/mid wins or boost zeros
            step = max(0.94, 1.0 - (1.0 - ratio) * 0.45)
            for i, x in enumerate(payouts):
                if x / cost > 1.0:
                    weights[i] = max(5.0, weights[i] * step)
            if zero_idx:
                z_step = min(1.06, 1.0 + (1.0 - ratio) * 0.45)
                for i in zero_idx:
                    weights[i] *= z_step

    int_weights = [max(1, int(round(w))) for w in weights]

    # Fine-tune single highest-count low-win or zero bucket to lock exact RTP to 4 decimals
    tot_w = sum(int_weights)
    tot_wx = sum(w * x for w, x in zip(int_weights, payouts))
    mean_x = tot_wx / tot_w
    if zero_idx and mean_x > target_mean:
        # Adding delta to zero weight lowers mean_x = tot_wx / (tot_w + delta)
        delta = int(round(tot_wx / target_mean - tot_w))
        if delta > 0:
            int_weights[zero_idx[0]] += delta
    elif mid_idx and mean_x < target_mean:
        # Pick a representative ~10x*cost outcome to top up exact RTP
        anchor = min(mid_idx, key=lambda i: abs(payouts[i] - 8.0 * cost))
        if payouts[anchor] > target_mean:
            delta = int(round((target_mean * tot_w - tot_wx) / (payouts[anchor] - target_mean)))
            if delta > 0:
                int_weights[anchor] += delta

    return int_weights


def compute_compliance_metrics(
    rounds: list[dict[str, Any]],
    weights: list[int],
    cfg: ModeConfig,
    zst_bytes: int,
) -> dict[str, Any]:
    """Compute full Stake Engine math & operator risk metrics on the exact LUT distribution."""
    cost = cfg.cost
    tot_w = sum(weights)
    pairs = sorted(
        ((r["payoutMultiplier"] / 100.0, w) for r, w in zip(rounds, weights)),
        key=lambda t: t[0],
    )

    mean_abs = sum(x * w for x, w in pairs) / tot_w
    rtp = mean_abs / cost
    var_abs = sum(w * ((x - mean_abs) ** 2) for x, w in pairs) / tot_w
    std_abs = math.sqrt(var_abs)
    std_per_stake = std_abs / cost

    max_win = max(x for x, _ in pairs)
    hit_rate = sum(w for x, w in pairs if x > 0.0) / tot_w
    p_ge_5000 = sum(w for x, w in pairs if x >= 5000.0) / tot_w
    p_ge_10000 = sum(w for x, w in pairs if x >= 10000.0) / tot_w

    # 99% CVaR (mean of top 1% tail) — both Absolute & Per-Stake
    tail_mass_target = 0.01 * tot_w
    acc_w = 0.0
    acc_wx = 0.0
    for x, w in reversed(pairs):
        take = min(w, tail_mass_target - acc_w)
        if take <= 0:
            break
        acc_w += take
        acc_wx += take * x
        if acc_w >= tail_mass_target:
            break
    abs_cvar_99 = acc_wx / max(acc_w, 1e-9)
    per_stake_cvar_99 = abs_cvar_99 / cost

    # ETL (>40x stake) and ETL (>10,000x stake)
    etl_40_per_stake = sum(w * (x / cost) for x, w in pairs if (x / cost) > 40.0) / tot_w
    etl_40_excess_abs = sum(w * max(0.0, x - 40.0) for x, w in pairs) / (tot_w * cost)
    etl_10000 = sum(w * (x / cost) for x, w in pairs if x > 10000.0) / tot_w

    # Intermediate tier gap check (relative to mode cost)
    tier_edges = [
        ("0x", 0.0, 0.0),
        ("(0, 0.5x]", 0.0001, 0.5),
        ("(0.5x, 1x]", 0.5001, 1.0),
        ("(1x, 2x]", 1.0001, 2.0),
        ("(2x, 5x]", 2.0001, 5.0),
        ("(5x, 10x]", 5.0001, 10.0),
        ("(10x, 25x]", 10.0001, 25.0),
        ("(25x, 50x]", 25.0001, 50.0),
    ]
    tiers = {}
    missing_tiers = []
    for label, lo, hi in tier_edges:
        if lo == 0.0 and hi == 0.0:
            cnt = sum(w for x, w in pairs if x == 0.0)
        else:
            cnt = sum(w for x, w in pairs if lo <= (x / cost) <= hi)
        tiers[label] = round(cnt / tot_w, 6)
        if label != "0x" and cnt == 0:
            missing_tiers.append(label)

    checks = {
        "rtp_in_96_00_to_96_70": 0.9600 <= rtp <= 0.9670,
        "std_dev_valid": (0.6 <= std_per_stake <= 60.0),
        "max_win_le_100000x": max_win <= 100000.0,
        "cost_le_5000x": cost <= 5000.0,
        "hit_rate_ge_2pct": hit_rate >= 0.02,
        "no_intermediate_tier_gaps": len(missing_tiers) == 0,
        "per_stake_cvar_lt_700": per_stake_cvar_99 < 700.0,
        "absolute_cvar_lt_50000": abs_cvar_99 < 50000.0,
        "etl_gt_40x_lt_0_9": (etl_40_per_stake < 0.9 and etl_40_excess_abs < 0.9),
        "etl_gt_10000x_lt_0_8": etl_10000 < 0.8,
        "p_ge_5000x_lt_0_050": p_ge_5000 < 0.050,
        "p_ge_10000x_lt_0_010": p_ge_10000 < 0.010,
        "events_le_10M": len(rounds) <= 10_000_000,
        "zst_size_lt_4_2GB": zst_bytes < int(4.2 * 1024**3),
    }

    return {
        "mode": cfg.name,
        "cost": cost,
        "events": len(rounds),
        "zstBytes": zst_bytes,
        "rtpPercent": round(rtp * 100.0, 4),
        "stdDevPerStake": round(std_per_stake, 4),
        "stdDevAbsolute": round(std_abs, 4),
        "maxWinMultiplier": round(max_win, 2),
        "hitRatePercent": round(hit_rate * 100.0, 3),
        "perStakeCVaR99": round(per_stake_cvar_99, 4),
        "absoluteCVaR99": round(abs_cvar_99, 4),
        "etlGt40xPerStake": round(etl_40_per_stake, 6),
        "etlGt40xExcessAbs": round(etl_40_excess_abs, 6),
        "etlGt10000x": round(etl_10000, 6),
        "probGe5000x": round(p_ge_5000, 6),
        "probGe10000x": round(p_ge_10000, 6),
        "missingTiers": missing_tiers,
        "tiers": tiers,
        "checks": checks,
        "allPassed": all(checks.values()),
    }


def main() -> None:
    out_dir = Path(__file__).resolve().parent / "publish_files"
    out_dir.mkdir(parents=True, exist_ok=True)

    index_modes = []
    reports = []
    all_ok = True

    for idx, cfg in enumerate(MODES):
        rng = random.Random(20261208 + idx * 9973)
        rounds = [simulate_round(rng, cfg, sim_id=i + 1) for i in range(cfg.sim_count)]
        weights = optimize_lut_weights(rounds, cfg)

        # Write Stake Engine Lookup Table CSV: id,weight,payoutMultiplier(x100)
        lut_name = f"lookUpTable_{cfg.name}.csv"
        lut_path = out_dir / lut_name
        with lut_path.open("w", newline="", encoding="utf-8") as f:
            writer = csv.writer(f)
            for r, w in zip(rounds, weights):
                writer.writerow([r["id"], w, r["payoutMultiplier"]])

        # Write Stake Engine Compressed Event Book (.jsonl.zst)
        book_name = f"books_{cfg.name}.jsonl.zst"
        book_path = out_dir / book_name
        raw_lines = "\n".join(json.dumps(r, separators=(",", ":")) for r in rounds).encode("utf-8")
        compressed = zstd.compress(raw_lines, level=6)
        book_path.write_bytes(compressed)

        report = compute_compliance_metrics(rounds, weights, cfg, len(compressed))
        reports.append(report)
        if not report["allPassed"]:
            all_ok = False

        index_modes.append({
            "name": cfg.name,
            "cost": cfg.cost,
            "events": book_name,
            "weights": lut_name,
        })

    # Write Stake Engine index.json
    index_payload = {
        "modes": index_modes,
    }
    (out_dir / "index.json").write_text(json.dumps(index_payload, indent=2), encoding="utf-8")

    summary = {
        "modeCount": len(MODES),
        "modeCountValid": len(MODES) <= 20,
        "baseModeCostValid": min(m.cost for m in MODES) == 1.0,
        "allModesPassed": all_ok,
        "modes": reports,
    }
    (out_dir / "compliance_report.json").write_text(json.dumps(summary, indent=2), encoding="utf-8")

    print(json.dumps(summary, indent=2))
    if not (summary["allModesPassed"] and summary["modeCountValid"] and summary["baseModeCostValid"]):
        raise SystemExit(1)


if __name__ == "__main__":
    main()
