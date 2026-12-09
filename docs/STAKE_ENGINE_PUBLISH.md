# Publishing to Stake Engine Studio (`studio.engine.io`)

To generate an official **`https://studio.engine.io/share/<org>/<game>/<version>/<build>`** link under your own Stake Engine Studio creator account:

## 1. Download the Pre-Verified Release Bundles

From the **[v8.0.0 GitHub Release](https://github.com/umtcnsy/aurelia-solar-valkyrie/releases/tag/v8.0.0)**, download:

1. **`aurelia-solar-valkyrie-v8.0.0-stake-engine-frontend.zip`**
   - Contains strictly the production `index.html` and the 17 active Aurelia artwork assets in `assets/` (zero unused files, zero external URLs/fonts).
2. **`aurelia-solar-valkyrie-v8.0.0-stake-engine-math.zip`**
   - Contains `index.json`, `books_BASE.jsonl.zst`, `books_DOUBLE_CHANCE.jsonl.zst`, `books_BONUS.jsonl.zst`, `lookUpTable_BASE.csv`, `lookUpTable_DOUBLE_CHANCE.csv`, and `lookUpTable_BONUS.csv`.

## 2. Upload in Engine Studio (`https://studio.engine.io`)

1. Sign in to **[https://studio.engine.io](https://studio.engine.io)** and select or create your game (e.g. `aurelia-solar-valkyrie`).
2. Under **Frontend Build**, upload `aurelia-solar-valkyrie-v8.0.0-stake-engine-frontend.zip`.
3. Under **Math Build**, upload `aurelia-solar-valkyrie-v8.0.0-stake-engine-math.zip`.
4. Confirm all 3 modes (`BASE` 1.0x, `DOUBLE_CHANCE` 1.25x, `BONUS` 100.0x) pass the automated Engine Studio validation checks (`compliance_report.json` already verifies RTP 96.45%–96.63%, Std Dev, Hit Rate, CVaR, ETL, and file sizes).
5. Click **Share / Preview** in Engine Studio to mint your official `https://studio.engine.io/share/<your-team>/aurelia-solar-valkyrie/1/1` link.

## 3. Supported RGS Query Parameters

`index.html` dynamically accepts all standard Engine RGS query parameters:

- Standard RGS play: `?rgs_url=<rgs-host>&sessionID=<token>&currency=USD&lang=en`
- Social / Stake.US mode: `?rgs_url=<rgs-host>&sessionID=<token>&social=true&currency=XSC`
- Bet Replay mode: `?replay=true&rgs_url=<rgs-host>&game=<id>&version=<ver>&mode=BONUS&event=<id>`
- Standalone Demo sandbox: `?rgs_url=local.demo&demo=true&lang=en`
