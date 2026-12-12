# Aurelia: Solar Valkyrie

[![Play Instant Demo](https://img.shields.io/badge/%E2%96%B6_PLAY_NOW-Instant_Demo-00e701?style=for-the-badge)](https://umtcnsy.github.io/aurelia-solar-valkyrie/play/)
[![Interactive Share Studio](https://img.shields.io/badge/SHARE_%26_QA_STUDIO-Base_%7C_Social_%7C_Replay-ffd54f?style=for-the-badge)](https://umtcnsy.github.io/aurelia-solar-valkyrie/share/)
[![Latest Release](https://img.shields.io/badge/release-v18.0.0-8b5cf6?style=for-the-badge)](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v18.0.0)
[![Stake Engine Compliant](https://img.shields.io/badge/Stake_Engine_RGS-100%25_Compliant-1a9fff?style=for-the-badge)](#-stake-engine-rgs--compliance-checklist)

A **6×5 Pay Anywhere** cascading slot game built for **Stake Engine / RGS** compliance, pairing AAA 512×512 baroque-gold jewelry artwork, WebGL bloom & volumetric lighting, dual forked spear lightning choreography, zero-dependency procedural Web Audio synthesis, and a mathematically verified Python RGS simulation suite.

![Aurelia: Solar Valkyrie v8.0.0 Flagship](docs/screenshots/v8_aurelia_flagship_1080p.png)

---

## Live Playable Share Links

Anyone can try the game immediately in desktop or mobile browsers with zero sign-in:

| Link | Description |
| :--- | :--- |
| **[Instant Fullscreen Play](https://umtcnsy.github.io/aurelia-solar-valkyrie/play/)** | Opens straight into full-screen playable demo mode (`$10,000.00` virtual credit, 15 Free Spins Bonus, Double Chance, Autoplay, Turbo). |
| **[Interactive Share & QA Studio](https://umtcnsy.github.io/aurelia-solar-valkyrie/share/)** | Studio-style share bar with 1-click toggles for **Base Demo ($)**, **Social Sweeps (`SC` / `sweeps_en`)**, **Bet Replay (`replay=true`)**, **Popout L (800×450)**, **Popout S (400×225)**, **17 Languages**, and **Legacy Editions**. |
| **[Social / Stake.US Demo (`SC`)](https://umtcnsy.github.io/aurelia-solar-valkyrie/play/?social=true&currency=XSC)** | Sweepstakes-compliant English (`sweeps_en`) mode with zero prohibited wagering terms and zero `$` prefixes on `SC`/`GC`. |
| **[Bet Replay Demo](https://umtcnsy.github.io/aurelia-solar-valkyrie/play/?replay=true&mode=BONUS&event=1)** | Auth-free replay viewer with step-by-step tumble playback and cost/multiplier breakdown. |
| **[Archive: v3.0 Olympus Thunder](https://umtcnsy.github.io/aurelia-solar-valkyrie/share/?edition=v3)** | Playable archived Zeus / Olympus Storm edition. |
| **[Archive: v1.1 Starlight Princess AAA](https://umtcnsy.github.io/aurelia-solar-valkyrie/share/?edition=v1)** | Playable archived original Stake Dark-Mode Starlight Princess edition. |

> **Want to publish directly to `https://studio.engine.io/share/...`?**
> Download the pre-packaged `aurelia-solar-valkyrie-v8.0.0-stake-engine-frontend.zip` and `aurelia-solar-valkyrie-v8.0.0-stake-engine-math.zip` assets from the **[v8.0.0 GitHub Release](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v8.0.0)** and follow [docs/STAKE_ENGINE_PUBLISH.md](docs/STAKE_ENGINE_PUBLISH.md).

---

## Core Gameplay & Visual Features

- **6×5 Pay Anywhere + Tumble Cascades**: 8+ matching symbols pay anywhere on the 30-cell grid; winning clusters burst into particles while remaining symbols drop and refill continuously until no new clusters form.
- **2x–500x Baroque Winged Multiplier Medallions**: 4 custom 512×512 2×2-MSAA sculpted 24K filigree & faceted gemstone tiers (`2x–8x` Emerald, `10x–20x` Sapphire, `25x–50x` Imperial Ruby, `100x–500x` Solar Fire-Opal) with 3D beveled gold numerals.
- **Solar Valkyrie Choreography**:
  - Idle hand stays completely dark (`opacity: 0`) — ignites only when small multipliers (`2x–20x`) land.
  - On big multipliers (`25x–500x`), **Aurelia surges to dead-center of the screen** as dual left & right forked lightning bolts strike her spear and fire a Solar Lance straight into the orb.
  - **5 Celebration Tiers**: `BIG WIN`, `MEGA WIN`, `SUPER WIN`, `SENSATIONAL WIN`, and **`MAX WIN! 5,000x`** with un-dimmed Solar Overdrive.
- **15 Free Spins & Global Multiplier Pool**: 4+ Valkyrie Crest Scatters award 15 Free Spins (3+ Scatters retrigger +5); every multiplier orb permanently accumulates into the Global Multiplier.
- **Zero-Dependency Procedural Web Audio Engine**: Synthesizes reel chimes, ascending harmonic tumble chords, scatter tension risers, bass impacts, thunderclaps, and adaptive music via the Web Audio API.

![Center-Stage 500x Solar Spear Lightning Surge](docs/screenshots/v9_hyper_vfx_surge.png)

---

## Stake Engine RGS & Compliance Checklist

Verified across both the Frontend (`index.html`) and Python Math SDK (`math/starlight_math.py`):

- **Strictly Stateless RGS**: Dynamic `rgs_url` query validation (never hardcoded), `/wallet/authenticate`, `/wallet/play`, and `/wallet/end-round` (strictly skipped on `0x` rounds). No jackpots, gamble features, continuations, or early cashouts.
- **Micro-Units & Multi-Currency**: Exact `1,000,000 = 1.00` unit math with sub-cent precision across `USD`, `EUR`, `CAD`, `MXN`, `JPY`, `USDT`, `BTC`, `XSC` (`SC`), and `XGC` (`GC`).
- **Bet Replay Mode (`replay=true`)**: Skips authentication, calls `GET https://{rgs_url}/bet/replay/{game}/{version}/{mode}/{event}`, hides wallet/bet/autoplay chrome, and renders full `Play` / `Play Again` cost & payout summaries (Popout S & Popout L verified).
- **Stake.US / Social Mode (`social=true`)**: Forces `en` (`sweeps_en` dictionary), removes all `$` prefixes from `SC`/`GC`, strips every restricted wagering term across UI/modals/rules/replay, and uses compliant mode IDs (`BASE`, `DOUBLE_CHANCE`, `BONUS`).
- **Strict XSS & UX Safeguards**: Zero external fonts, scripts, or CDN calls; zero Stake Engine logos/loaders; confirmation modals before Autoplay and modes > `2x`; `Space` key spin binding; 17 supported locales (`ar, de, en, es, fi, fr, hi, id, ja, ko, pl, pt, ru, tr, zh, vi, da`); verbatim `TM and © 2026 Engine.` legal notice.

### Verified Math Model (`math/publish_files/compliance_report.json`)

| Mode | Cost | Events | RTP | Std Dev (Per-Stake) | Hit Rate | Max Win | Per-Stake CVaR 99 | ETL (>40x) | Status |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| `BASE` | `1.0x` | 18,000 | **96.50%** | `12.05` | `25.48%` | `2,515x` | `37.90` (<700) | `0.175` (<0.9) | PASS |
| `DOUBLE_CHANCE` | `1.25x` | 18,000 | **96.45%** | `9.58` | `29.71%` | `2,000x` | `38.23` (<700) | `0.210` (<0.9) | PASS |
| `BONUS` | `100.0x` | 10,000 | **96.63%** | `1.40` | `100.00%` | `3,084x` | `10.28` (<700) | `0.000` (<0.9) | PASS |

---

## Version Evolution (Full Git Tag & Release History)

Every milestone built during development is preserved as an authentic tagged commit and GitHub Release:

| Release | Theme / Milestone | Key Additions |
| :--- | :--- | :--- |
| **[v1.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v1.0.0)** | Starlight Princess — Stake Dark Edition | 6×5 Pay Anywhere core, tumble physics, 2x–500x multipliers, Buy Bonus, Ante Bet, Web Audio SFX. |
| **[v1.1.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v1.1.0)** | Starlight Princess AAA Upgrade | AI-painted palace backdrop, hero portrait, luxury symbols, WebGL bloom & adaptive music. |
| **[v2.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v2.0.0)** | Stake Engine RGS Compliance & Math SDK | Full RGS protocol, Bet Replay, Social `sweeps_en`, 17 locales, Strict XSS, Python `.jsonl.zst` math auditor. |
| **[v3.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v3.0.0)** | Olympus Thunder — God of Sky | Zeus hero & Olympus storm palette, Crown/Chalice/Ring/Hourglass symbols, forked lightning VFX. |
| **[v4.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v4.0.0)** | Aurelia: Solar Valkyrie | Original Sunset Temple & Golden Valkyrie identity, Helm/Aegis/Lyre/Crest symbols, 3D gems. |
| **[v5.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v5.0.0)** | Full-Temple Integrated HUD & Popovers | Chrome-free temple layout, English default, Bet & Autoplay popovers, sculpted gold frame. |
| **[v6.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v6.0.0)** | Solar Spear Awakening & 5,000x Max Win | Pixel-locked `685×860` spear corona/sky-beam rig, `MAX WIN! 5,000x` tier, 5-layer win clarity. |
| **[v7.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v7.0.0)** | Center-Stage Surge & Dual Spear Lightning | Idle hand deactivated (`opacity: 0`), center-screen flight + dual lightning bolts on `25x–500x`. |
| **[v8.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v8.0.0)** | AAA 512px Baroque Jewelry & Heroic Layout | 4 new 512px baroque winged medallions, 5 new 512px faceted filigree gems, enlarged HUD/logo, wing-over-board overlap, `/play/` & `/share/` launchers. |
| **[v9.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v9.0.0)** | Hyper-VFX Cinema Engine | Dual GPU chromatic shockwaves + sky aurora, travelling gold frame energy sparks, organic temple brazier fire wisps, reel drop motion streaks & slam bounce, column energy pillars, double-helix scatter tease, tapered Bezier ribbon comets, 3D shards + velocity spark streaks, wing-feather bursts, cinema hit-stop & embossed coins + foil confetti. |
| **[v10.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v10.0.0)** | Native Mobile Portrait/Landscape & 60 FPS Engine | Complete Pragmatic-style mobile portrait layout (top Aurelia + Logo + Round Multiplier, edge-to-edge 6×5 board, symmetric Bonus/Double Chance cards, centered Spin/Autoplay deck, clean safe-area Credit/Bet footer), landscape phone polish, and automatic zero-lag `IS_MOBILE_PERF` 60 FPS pipeline (pre-rendered sprite stamps, DPR-1 canvas, WebGL bypass, zero per-symbol GPU shadow thrash, idle foreground skip). |
| **[v11.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v11.0.0)** | Commercial Pragmatic-1000 Mobile Overhaul & iOS WebKit Frame Lock | Fixed iOS Safari/Discord WebKit flex+aspect-ratio frame overflow via deterministic `--mb-w`/`--mb-h` & absolute-pinned `.reel-grid`; rebuilt mobile top stage with colossal waist-up Aurelia towering behind the sculpted 24K gold reel frame alongside stacked Logo, Bonus, Double Chance & Round Multiplier plaques (`390×695`, `390×844`, `375×667` verified). |
| **[v12.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v12.0.0)** | Zero-Lag 60 FPS Sprite VFX Engine & Cinema Mobile Overhaul | Eliminated every real mobile stutter source (zero-gradient sprite atlas for rotating god-ray wheels/coins/flares, cached thunder `AudioBuffer`, persistent 30-cell DOM pool + Web Animations API, zero `offsetWidth` reflows, `192×192` mobile texture downsampling, top-level `/play/` redirect, zero hidden `backdrop-filter`/`84px` blur traps) and unlocked full 60 FPS Canvas 2D Chromatic Shockwaves, 4-Edge Rim Pulses, Dual Forked Lightning & 76-Coin Fountains on mobile (`91.1 FPS / 0 drops` under 4× CPU throttle). |
| **[v13.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v13.0.0)** | Extreme Mobile FPS Engine (`100–140 FPS` Verified) | Pre-baked static `assets/m/` mobile texture pack (`77.4%` smaller, `10×` lower iOS VRAM, zero runtime `toBlob`), 6-column hardware reel drops (`5×` fewer CoreAnimation GPU layers), `bgCanvas` gameplay pause + `dpr=1.0`, `dt`-normalized 60Hz ProMotion pacing, cached `spearRadiant` + tight mobile corona (`20×` less fillrate), sprite starbursts, batched trails, zero `save/restore` coin/shard loops, and async lightweight audio (`Normal Spin: 137.4 FPS`, `500x Surge: 139.6 FPS / 0 drops`, `Max Win: 104.2 FPS / 0 drops` under 4× CPU; `500x Surge: 91.1 FPS / 0 drops` under 6× CPU!). |
| **[v14.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v14.0.0)** | Animated 3-Layer Flapping Wing Rig & Enlarged Hero | Anatomically separated `valkyrie-body` + `valkyrie-wing-l` + `valkyrie-wing-r` (with mirrored feather fill behind her foreground spear) with reactive 4-tier wingbeats (idle hover → tumble → tease → 500x power flaps), enlarged & left-shifted across Desktop & Mobile while preserving `105–113 FPS` under 4× mobile CPU throttling via pure 2D affine hardware wing transforms. |
| **[v15.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v15.0.0)** | 5-Layer Flowing Cape & Skirt Physics (`107–137 FPS` Mobile) | Extended Aurelia to a full 5-layer tight-cropped animation rig (`valkyrie-body`, `wing-l/r`, `dress-l/r` + compact `~48 KB` `assets/m/` mobile layers) with phase-offset crimson cape & ivory battle skirt wind choreography, unified `.princess-rig-mesh` outer silhouette glow (zero internal seam glow on storm surges), zero-abort `data-rig-src` mobile loading, and pure 2D mobile cloth transforms (`Normal Spin: 107.5 FPS`, `Bonus Drop: 137.1 FPS / 0 drops` under 4× CPU throttle). |
| **[v16.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v16.0.0)** | Big Win Center-Stage Solar Spear Overdrive (`129 FPS` Mobile) | Unified `flyAureliaToCenter()` (`DOMMatrix` exact centering) + 4-layer Big Win cinema depth stack (`dimmer z:31 → Aurelia z:33 → VFX z:35 → Win Text z:36`) so Aurelia surges dead-center on EVERY Big/Mega/Super/Sensational/Max Win, re-locks volumetric god-rays & dual forked lightning directly onto her centered spearhead, and restores zero-blur optical starburst flares & sky beams on mobile (`Big Win Center-Surge: 129.0 FPS / 0 drops`, `Bonus Drop: 139.5 FPS / 0 drops` under 4× mobile CPU throttling). |
| **[v17.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v17.0.0)** | Hyper-Cinema VFX Overhaul (`90–132 FPS` Mobile) | Added 7 zero-allocation sprite-stamped VFX systems: combo-escalating board heat auras (gold → magenta → cyan storm with live perimeter embers & arcs), spin-launch shockwave + diagonal temple gold sheen sweep, sky-to-cell forked Scatter lightning strikes + horizontal tease column plasma arcs, contracting diamond cluster charge rings + rotating hexagonal fracture shatters + micro 3D gold coin pops on premium/10+ clusters, dual-strand braided multiplier comets, and twin-corner + center arching Big Win coin fountains with rising golden speed streaks (`Bonus Drop: 131.8 FPS / 0 drops`, `Normal Spin: 120.5 FPS`, `Sensational Win: 90.1 FPS / 0 drops` under 4× mobile CPU throttling). |
| **[v18.0.0](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v18.0.0)** | Living Animated Symbols & Diamond Facet Glints (`122–136 FPS` Mobile) | Brought the entire 6×5 reel board to life with staggered per-cell floating & micro-tilting animations across Premium Relics, 3D Gemstones, Winged Scatters, and 3-tier Multiplier Medallions (`multFloat` → `multEpic` → `multLegendary`), twinkling pinpoint diamond star-glints (`FXEngine.emitGemGlint`), and a zero-stall WAAPI mobile wave director (`Normal Spin: 135.9 FPS / 0 drops`, `Bonus Drop: 122.0 FPS / 0 drops` under 4× mobile CPU throttling). |

<details>
<summary><strong>Evolution Gallery (v1 → v3 → v5 → v6 → v8)</strong></summary>

| v1.1 Starlight Princess | v3.0 Olympus Thunder |
| :---: | :---: |
| ![v1](docs/screenshots/v1_starlight_princess.png) | ![v3](docs/screenshots/v3_olympus_zeus.png) |

| v5.0 Full Temple HUD | v6.0 5,000x Max Win Overdrive |
| :---: | :---: |
| ![v5](docs/screenshots/v5_temple_hud_en.png) | ![v6](docs/screenshots/v6_maxwin_5000x.png) |

</details>

---

## Project Structure

```text
aurelia-solar-valkyrie/
├── index.html                  # Production Stake Engine RGS frontend (zero external assets)
├── play/index.html             # Instant full-screen playable demo link
├── share/index.html            # Studio-style share & QA sandbox (Base, Social, Replay, Popouts, Editions)
├── versions/                   # Archived playable legacy builds (v1-starlight, v3-olympus)
├── assets/                     # 512px baroque medallions, 512px faceted gems, hero art & backdrops
├── math/
│   ├── starlight_math.py       # Stake Engine Math SDK simulator & CVaR/ETL compliance auditor
│   └── publish_files/          # index.json, books_*.jsonl.zst, lookUpTable_*.csv, compliance_report.json
├── tools/                      # C# 2x2-MSAA studio renderers (OrbMasterAAA, GemMasterAAA, CleanValkyrie)
└── docs/
    ├── STAKE_ENGINE_PUBLISH.md # Guide to publish on studio.engine.io
    └── screenshots/            # Milestone visual archive
```

## Running Locally

```bash
# 1. Start a local static server from the repo root
python -m http.server 8080

# 2. Open the instant playable demo or interactive share studio
# http://localhost:8080/play/
# http://localhost:8080/share/

# 3. (Optional) Re-run the Python Stake Engine Math SDK & compliance verification
python math/starlight_math.py
```

## License

MIT — see [LICENSE](LICENSE).
