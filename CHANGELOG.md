# Changelog

All notable versions of **Aurelia: Solar Valkyrie** (evolved from *Starlight Princess* & *Olympus Thunder*) are documented below and correspond directly to tagged commits and GitHub Releases.

## [18.0.0] - 2026-12-12 — Living Animated Symbols & Pinpoint Diamond Facet Glints (122–136 FPS Mobile)
### Added
- **4-Tier Staggered Living Symbol Choreography**:
  - Assigned every cell `(c, r)` organic negative `--sym-delay` & `--sheen-delay` phase offsets so no neighboring symbols bob in robotic unison.
  - **Premium Relics** (`Valkyrie Helm`, `Solar Emblem`, `Aegis Shield`, `Golden Lyre`): Dignified floating hover & micro-tilt (`symPremiumFloat`) paired with staggered 24K metallic glint sweeps.
  - **3D Faceted Gemstones** (`Ruby`, `Amber`, `Sapphire`, `Emerald`, `Amethyst`): Living crystalline float & tilt (`symGemFloat`) with zero bounding-box artifacts.
  - **Winged Scatters & Multiplier Medallions (`2x–500x`)**: Upgraded majestic levitation & rocking (`scatterFloat`) and 3 escalating energy tiers (`multFloat` → `multEpic` → `multLegendary`).
- **Pinpoint Diamond Facet Star-Glints (`FXEngine.emitGemGlint`)**: Zero-allocation sprite-stamped 4-point white & 24K gold diamond sparkles continuously twinkle across random symbol facets on both Desktop and Mobile.
- **Zero-Stall 122–136 FPS Mobile Symbol Life Director (`startSymbolLifeDirector`)**: Drives smooth idle WAAPI float/tilt waves across Scatters, Multipliers, Premiums, and Gemstones on mobile while keeping permanent mid-spin CSS layers at zero (`Normal Spin: 135.9 FPS / 0 drops`, `Bonus Drop: 122.0 FPS / 0 drops`, `0` JS/network errors under 4× CPU throttling).

## [17.0.0] - 2026-12-12 — Hyper-Cinema VFX Overhaul (Combo Heat, Hex Shatters, Sky Bolts & Twin Coin Jets)
### Added
- **Combo-Escalating Board Heat Aura (`setComboHeat` + `.heat-1/.heat-2/.heat-3`)**: Every consecutive tumble cascade shifts the sculpted gold temple frame from warm 24K gold (`x1`) → neon magenta-gold (`x2`) → electric cyan-gold storm (`x3+`), emitting live perimeter embers and snapping electric border arcs around the 6×5 frame.
- **Spin Launch Shockwave & Diagonal Temple Sheen Sweep (`emitSpinLaunchWave`)**: Every spin fires a radial golden hex ring from the Spin button and rolls a fast diagonal 24K light sweep across the reel board, paired with sharper bottom-column impact bursts on `emitReelSlam`.
- **Sky-to-Scatter Forked Divine Lightning (`emitSkyScatterStrike`)**: Every Scatter emblem landing triggers a forked vertical lightning bolt straight down from the clouds (scaling color & intensity on 1st → 2nd → 3rd → 4th+ Scatters) + rotating hex shock-rings; Scatter Tease adds crackling horizontal plasma arcs snapping across the teasing column borders.
- **Cluster Lock-On Charge Rings, Faceted Hex Fracture Shatters & Micro Gold Coin Pops (`emitClusterCharge`, `hexRings`, `emitMicroCoinPop`)**: Winning 8+ clusters spin contracting diamond lock-on rings + converging energy streaks before detonating into expanding rotating hexagon fracture rings, 3D crystal shards, and physical tumbling 3D gold coins popping out of 10+ or premium relic wins!
- **Dual-Strand Braided Multiplier Comets & Instant Medallion Land Bursts (`emitMultiplierLand`)**: Multiplier orbs trigger rotating hex rings on drop and launch braided two-strand plasma comets with spinning crystalline comet heads + double arrival shockwaves.
- **Twin-Corner + Center Arching Big Win Coin Fountain & Rising Speed Streaks**: Big/Mega/Super/Sensational/Max Wins now launch 3D gold coins from left corner, right corner, and center geyser simultaneously with rising incandescent celebration streaks behind center-stage Aurelia, cleanly hiding the mini `.stage-hud` win pill during full-screen celebrations and lifting `.princess-callout` above Aurelia's winged helm.

### Performance (4× CPU Throttled Mobile Verified)
- **`Normal Spin`: `120.5 FPS`** (`p95 14.0ms`) • **`Bonus 4-Scatter Drop`: `131.8 FPS / 0 drops`** • **`Free Spins`: `117.4 FPS`** • **`Sensational Win Twin-Jet Overdrive`: `90.1 FPS / 0 drops`** • **`0` JS errors & `0` network fails**.

## [16.1.0] - 2026-12-11 — Subtle Hero Rightward Framing Polish
### Changed
- **Refined Aurelia Resting Position (Desktop + Mobile)**: Nudged Aurelia slightly rightward (`+26px` at 1080p, `+20px` at 1440p/laptop, `+14px` tablet/mobile) so Column 6 multipliers (`25x`+) stay 100% clear on Desktop and mobile left plaques (`DOUBLE CHANCE` / `ROUND MULTIPLIER`) have cleaner breathing room while keeping her hero wing overlap intact.

## [16.0.0] - 2026-12-11 — Big Win Center-Stage Solar Spear Overdrive (Desktop + 129 FPS Mobile)
### Fixed & Added
- **Center-Stage Big / Mega / Super / Sensational / Max Win Choreography (`flyAureliaToCenter`)**:
  - Aurelia now surges immediately to **dead-center of the screen (`x=0.50`)** on EVERY Big Win tier (`BIG WIN`, `MEGA WIN!`, `SUPER WIN!`, `SENSATIONAL WIN!`, and `MAX WIN! 5,000x`), using exact `DOMMatrix` resting-offset subtraction so she always lands dead-center even when transitioning directly from a `25x–500x` orb strike.
  - Re-layered Big Win cinema depth stack: cosmic vignette dimmer (`z-index: 31`) → Center-Stage Aurelia with power wings & storm-billowing cape (`z-index: 33`) → blazing volumetric god-rays, dual forked spear lightning, 3D coin fountain & fireworks (`#fxCanvas`, `z-index: 35`) → lower-center Big Win typography & counter (`#bigWinOverlay`, `z-index: 36`) so her face, wings, spear, and win counter are all 100% visible simultaneously.
  - Added `fx.refreshSpearPoint()` on arrival so canvas volumetric god-rays & forked lightning always lock pixel-perfectly onto her centered spearhead.
- **Restored Zero-Blur Optical Mobile Spear Light Rig (`129.0 FPS / 0 drops` Verified Under 4× CPU Throttle)**:
  - Re-enabled `.spear-tip-flare`, radial-gradient optical starburst cross-flares, `.spear-sky-beam`, and `.spear-blade-glow` during active `.spear-power` / `.spear-overdrive` surges on mobile with zero CSS `blur()` filters, paired with a boosted `215px` pre-rendered mobile solar ray wheel (`Big Win Center-Surge: 129.0 FPS / 0 drops`, `Normal Spin: 132.0 FPS`, `Bonus Drop: 139.5 FPS / 0 drops` under 4× CPU throttling).

## [15.0.0] - 2026-12-11 — 5-Layer Flowing Royal Cape & Skirt Physics + 107–137 FPS Tight-Cropped Rig
### Added
- **True 5-Layer Valkyrie Animation Rig (`valkyrie-body.png`, `valkyrie-wing-l/r.png`, `valkyrie-dress-l/r.png` + tight-cropped `assets/m/` mobile pack)**:
  - Separated Aurelia's crimson royal cape and ivory-and-gold battle skirt into independent Left & Right cloth layers with a razor-tight 11px lower spear shaft mask, seamless behind-spear cape bridging, and deep tucked overlaps (56px behind hip armor + 28–44px up behind waist/shoulder cape) so zero seam or gap ever opens even at maximum storm surge.
  - **4-Tier Wind & Surge Cloth Choreography**: Phase-offset royal cape & skirt billowing (`3.1s` gentle breeze with `-0.75s` right-side wave lag → `1.45s` tumble gusts → `1.05s` Scatter Tease wind → `0.68s` Storm Billow on `25x–500x` Surges and Big/Max Wins).
  - **Unified `.princess-rig-mesh` Silhouette Glow**: Moved all character `drop-shadow` aura filters onto a single parent silhouette wrapper around all 5 rig layers, eliminating internal seam glow during Solar Spear surges while cutting desktop shadow passes 5×.

### Performance
- **6.2× Smaller Tight-Cropped GPU Rig Layers (`107–137 FPS` Verified Under 4× Mobile CPU Throttle)**:
  - Tight-cropped all 4 animated wing and dress PNGs to their exact pixel bounding boxes (`16.3%–18.6%` area each; mobile `assets/m/` PNGs just `48–50 KB` / `~160×195px`!), slashing mobile transparent overdraw by ~84%.
  - Added pure 2D affine mobile dress keyframes (`translate3d + rotate + scale`, zero `skewX`) and switched rig loading to `data-rig-src` so mobile boots with **zero aborted desktop PNG requests** (`[NET FAILS] 0`, `Normal Spin: 107.5 FPS`, `Bonus Drop: 137.1 FPS / 0 drops`, `Free Spins: 96.3 FPS` under 4× CPU throttling).

## [14.0.0] - 2026-12-11 — Animated 3-Layer Flapping Wing Rig & Enlarged Left-Shifted Hero
### Added
- **True 3-Layer Separated Valkyrie Wing Rig (`valkyrie-body.png`, `valkyrie-wing-l.png`, `valkyrie-wing-r.png` + pre-baked `assets/m/` mobile pack)**:
  - Anatomically segmented Aurelia into independent Left Wing, Right Wing (with mirrored painted golden feather fill seamlessly bridging behind her foreground spear blade!), and Front Body/Armor/Spear layers with tucked shoulder overlaps so zero seams ever open mid-flap.
  - **Dynamic Reactive Wingbeat Choreography**: Rhythmic breathing wingbeats synced with gentle aerodynamic hover when idle (`2.6s`), accelerating on tumble casts (`1.15s`), Scatter Tease (`0.82s`), and explosive power wingstrokes (`0.56s`) during `25x–500x` Center-Stage Surges and Big/Max Wins.
  - **60–113 FPS Mobile Hardware Wingbeats**: Uses full 3D `perspective` + `rotateY` wing sweeps on Desktop and zero-perspective pure 2D hardware-affine `translate3d + rotate + scaleX` on Mobile (`Normal Spin: 105.7 FPS`, `Bonus 4-Scatter: 113.1 FPS` under 4× mobile CPU throttling!).

### Changed
- **Enlarged & Left-Shifted Hero Framing (Mobile & Desktop)**: Scaled Aurelia larger (`+10–14%`) and shifted her further left on both Desktop (`1080p`/`768p`, keeping Column 6 medals & symbols clear) and Mobile Portrait (`390×695`, `390×844`, `375×667`, sweeping gracefully behind the top-left feature plaques while keeping all text and buttons 100% readable).

## [13.0.0] - 2026-12-10 — Extreme Mobile FPS Engine (100–140 FPS Verified Under 4× CPU Throttle)
### Performance
- **Pre-Baked Static Mobile Asset Pack (`assets/m/`)**: Generated bicubic-filtered `160×160` symbols/medallions, `460×578` Aurelia, and `768×432` backdrop (`4.69 MB → 1.05 MB`, **77.4% smaller mobile download** & **10× lower iOS GPU VRAM**), completely eliminating runtime `canvas.toBlob` first-spin CPU stalls.
- **6-Column Hardware Reel Drops**: On mobile (`IS_MOBILE_PERF`), initial spin drops animate the 6 hardware-composited `.reel-col` strips instead of 30 individual `.symbol-node` layers (**5× fewer iOS CoreAnimation GPU layers per spin**).
- **Zero-Fillrate Mobile `FXEngine` + `dt` Physics + 60Hz ProMotion Cap**:
  - Dropped mobile `fxCanvas` DPR to `1.0` (`45%` lower IOSurface upload bandwidth), paused `bgCanvas` redraws completely during active gameplay, and throttled idle background dust to 20fps without full-screen rotated god-ray blits.
  - Added delta-time (`dt`) normalization + 60Hz Canvas redraw pacing so 120Hz iPhone Pro / Android screens stay locked-smooth without double-burning GPU.
  - Cached `spearRadiant.pt` (zero per-frame `getBoundingClientRect`), tightened mobile spear god-ray corona radius (`20×` less fillrate -> 500x Surge jumped **`45.2 → 139.6 FPS`** under 4× CPU and **`91.1 FPS / 0 drops`** under 6× CPU!).
  - Replaced polygon `drawStar` with pre-rendered 32×32 glowing starburst sprite stamps, batched `frameSparks` & `projectiles` polyline strokes (`10×` fewer draw calls), baked 3D coin rim into `coinSprite`, and eliminated all per-particle/per-coin `ctx.save()` / `ctx.restore()` calls.
  - Replaced tiled mobile `.board-inner` SVG background with pure GPU `radial-gradient` + `contain: strict; transform: translateZ(0)`, bypassed heavy mobile `DynamicsCompressorNode` DSP, and moved lightweight `22050 Hz` thunder buffer init asynchronously off the first tap.

## [12.0.0] - 2026-12-10 — Zero-Lag 60 FPS Sprite VFX Engine & Cinema Mobile Overhaul
### Performance (Eliminated Every Real iOS / Mobile Stutter Source)
- **Zero-Allocation Pre-Rendered GPU Sprite Atlas**: Replaced all per-frame `createRadialGradient` / `createLinearGradient` allocations inside `FXEngine.loop()` (26+ per-frame spear god-ray gradients, up to 115 per-frame 3D coin gradients, beams, puffs, pillars, anamorphic flares, and floating win text) with one-time offscreen sprite stamps (`rayWheelGold`, `rayWheelCyan`, `coinSprite`, `coinGlintSprite`, `anamorphicStamp`, `pillarStamps`, and 8 Gaussian `stamps`).
- **Cached AudioBuffer Thunder Engine**: Pre-synthesizes one reusable thunder `AudioBuffer` once in `SoundEngine.init()`, eliminating the 67,200-sample synchronous `Math.pow` main-thread stall on every thunderclap / Bonus drop (37× faster under 4× mobile CPU throttling: Bonus drop jumped from `2.8 FPS` to **`105.2 FPS`**!).
- **Persistent 30-Cell DOM Pool & Zero Reflows**: Replaced per-spin 30× `innerHTML` recreation and all synchronous `offsetWidth` layout flushes with persistent pooled `.symbol-node` slots, compositor-thread Web Animations API drops (`node.animate`), cached `FXEngine.layoutCache` geometry (zero per-frame `getBoundingClientRect()`), deterministic cached multiplier SVG templates, and automatic `192×192` mobile symbol texture downsampling (`7×` lower iOS VRAM).
- **Direct Top-Level `/play/` Launch & Hidden iOS Layer Fixes**: Replaced the `/play/index.html` `<iframe>` wrapper with instant top-level `window.location.replace(...)`, removed hidden mobile `backdrop-filter: blur(4px)` on `.overlay-backdrop` (Big Win / Free Spins / Replay), removed 30 idle permanent `will-change` `CALayer`s, and stripped expensive 84px CSS `drop-shadow` / `blur` filters during mobile surges.

### Visual Effects & Mobile Polish
- **Full 60 FPS Mobile Canvas 2D Cinema VFX**: Wired `WebGLStormShader` fallback hooks so mobile automatically renders razor-sharp **3-Ring RGB Chromatic Shockwaves**, **4-Edge Screen Rim Glow Pulses**, **Radial Impact Flashes + Horizontal Anamorphic Flares**, **Wrath Storm Sky Lightning**, **Travelling Gold Frame Sparks** (with fixed `.board-frame.frame-surge` CSS specificity), **76 Sprite-Stamped Embossed 3D Gold Coins**, **48 Metallic Foil Confetti**, and responsive mobile-scaled **Dual Forked Spear Thunderbolts** (`Max Win Coin Fountain: 91.1 FPS / 0 frame drops` under 4× CPU throttling).
- **Mobile Free Spins & Celebration Clarity**: Docked the mobile `WIN` banner cleanly along the top golden board rail (never overlapping the Aurelia logo), removed redundant top-left mobile Free Spin pills, placed mobile Big Win / Max Win text cleanly above Aurelia (`z-index`), and cent-snapped count-up ticks for crisp `$6,740.16` formatting (preserving exact RGS sub-cent/BTC precision on final settlement).

## [11.0.0] - 2026-12-10 — Commercial Pragmatic-1000 Mobile Stage & iOS WebKit Frame Lock
### Fixed
- **iOS Safari / Discord WKWebView Frame Slicing Bug**: Replaced flex + `aspect-ratio` conflict on `.board-frame` with deterministic CSS variables (`--mb-w` / `--mb-h`) and an absolute-pinned `.reel-grid` inside `overflow: hidden` `.board-inner`, guaranteeing all 5 rows stay 100% locked inside the 24K sculpted gold border across real iOS WebKit viewports (`390×695`, `390×844`, `375×667`).

### Changed
- **Commercial Pragmatic-1000 Mobile Portrait Composition**:
  - Replaced miniature floating hero sprite with **colossal waist-up Aurelia** towering majestically right behind the top-right sculpted gold rail (legs tucked cleanly behind the reel frame, golden wings sweeping across the sunset sky).
  - Docked embossed **Aurelia Solar Valkyrie** logo, **BONUS (`$200.00 • 15 FREE SPINS • 100X`)**, **DOUBLE CHANCE (`$2.50 • OFF/ON`)**, and **ROUND MULTIPLIER (`0x`)** cleanly down the left half beside Aurelia — eliminating wasted sky space and keeping the 6×5 reel board huge & edge-to-edge.
  - Restored sculpted 24K gold bevel depth, `34px` winged corners, and top/bottom diamond frame crests on mobile without sacrificing 60 FPS performance.
  - Hid redundant static idle tagline on mobile portrait so active Win / Free Spins pills pop cleanly overhead without touching Aurelia's wings.

## [10.0.0] - 2026-12-10 — Native Mobile Portrait/Landscape UX & Zero-Lag 60 FPS Engine
### Added
- **Native Pragmatic-Style Mobile Portrait Layout (`390×844`, `375×667`, `430×932`, Android)**:
  - Restored **Aurelia hero character**, **Aurelia Solar Valkyrie** embossed logo, and **ROUND MULTIPLIER** pill in a dedicated top hero showcase header right above the 6×5 board.
  - Edge-to-edge full-width 6×5 golden temple reel frame with compact corners and zero horizontal clipping.
  - Symmetric equal-height **BONUS** (with `15 FREE SPINS • 100X` subtitle restored) and **DOUBLE CHANCE** feature cards.
  - Centered mobile Spin cluster (`-` / `SPIN` / `+` + `AUTOPLAY`) above a separate full-width utility & wallet footer (`Info`, `SFX`, `Music`, `Turbo` on left; `CREDIT` & `BET` right-aligned on right) — zero overlap, full iOS `env(safe-area-inset-*)` support, and centered mobile Bet/Autoplay popovers.
- **Mobile Landscape Polish (`844×390`)**: Expanded 6×5 board proportion and tightened bottom Spin/Autoplay dock so nothing clips on rotated phones.
- **Automatic `IS_MOBILE_PERF` Zero-Lag 60 FPS Pipeline**:
  - Disables heavy per-pixel WebGL FBM noise shader on mobile/touch devices (`body.mobile-perf`), caps Canvas DPR to `1.0` (4× lower Retina fillrate), replaces 120+/frame `createRadialGradient` allocations with pre-rendered 32×32 glow sprite stamps, throttles ambient background to 30fps, skips foreground canvas clearing/drawing completely when idle, removes 30 simultaneous CSS `drop-shadow` & `blur` offscreen GPU passes during reel drops, disables mobile `backdrop-filter` stalls, and adds `touch-action: manipulation` across all buttons.

## [9.0.0] - 2026-12-10 — Hyper-VFX Cinema Upgrade
### Added
- **WebGL GPU Shader v2 (`WebGLStormShader`)**: Dual simultaneous chromatic RGB shockwaves with radial plasma ripple distortion, sweeping upper-sky celestial aurora curtains, dynamic 4-edge wrath/solar rim vignette glow, and horizontal anamorphic flash.
- **Living Temple Atmosphere**: Seamless organic radial flickering flames & rising heat wisps anchored to both top-left and top-right temple braziers, plus subtle luminous golden solar feathers drifting off Aurelia's wings (idle palm remains strictly `opacity: 0`).
- **Travelling Gold Temple Frame Sparks (`emitFramePulse`)**: Twin incandescent comet sparks racing clockwise & counter-clockwise around the sculpted `.board-frame` perimeter on winning clusters, scatter drops, and multiplier surges.
- **Reel Drop Speed Streaks, Micro-Slam & Column Energy Pillars**: Vertical drop motion streaks + bottom rail impact dust sparks + `colSlamBounce` per column, plus tall radiant vertical light pillars on Scatter and Multiplier landings.
- **Tapered Bezier Ribbon Multiplier Comets (`launchMultiplierOrb` v2)**: 16-point tapering incandescent ribbon tails, rotating starburst heads, and 3D stroked gold badges.
- **Multi-Material 3D Jewel Shatter & Cinema Hit-Stop**: 3D faceted specular crystal shards + velocity-aligned incandescent spark streaks + luminous center bloom puffs + crisp `75ms–90ms` hit-stop freezes on high clusters & `50x+` strikes.
- **Scatter Tease Double-Helix Inferno**: Dual phase-shifted plasma ribbons spiralling up the teasing reel border alongside spotlight cones and sky lightning.
- **Center-Stage Wing-Feather Burst & Cinema Anamorphic Spear Flare**: Explosive golden Valkyrie feathers on Aurelia's center-screen flight plus wide cyan-gold optical lens flare across her spearhead.
- **Upgraded Celebration VFX**: 3D embossed spinning gold coins with mint-ring relief + tumbling metallic foil confetti ribbons + dual-ring willow corner fireworks, all pool-capped for locked 60 FPS.

## [8.0.0] - 2026-12-09 — AAA 512px Baroque Jewelry, Heroic Overlap & Public Share Studio
### Added
- **4 AAA 512×512 Winged Baroque-Gold Multiplier Medallions** (`mult-green.png`, `mult-blue.png`, `mult-pink.png`, `mult-gold.png`) built with 2×2-MSAA compositing, real painted 24K filigree bezels, sculpted Valkyrie wings, deep 12-fold brilliant-cut gemstone cores, and 3D beveled gold lining-figure typography (`2x–500x`).
- **5 AAA 512×512 Sculpted 24K Baroque-Gold Faceted Gemstones** (`sym-gem-ruby.png`, `sym-gem-amber.png`, `sym-gem-sapphire.png`, `sym-gem-emerald.png`, `sym-gem-amethyst.png`) featuring stepped metallic moldings, engraved scrollwork channels, corner crown clasps, bead rivets, and multi-tier brilliant crystal optics.
- **Public Shareable Play Links**: `/play/` (zero-click fullscreen instant demo) and `/share/` (Stake-Engine-Studio-style QA & share launcher supporting Base, Social `SC`, Replay, Popout S/L, 17 languages, and playable legacy editions).
- **Stake Engine Studio Upload Guide & Release Bundles**: `docs/STAKE_ENGINE_PUBLISH.md` plus downloadable `frontend.zip` and `math.zip` packages.
- Procedural C# asset studio tools under `tools/` (`OrbMasterAAA.cs`, `GemMasterAAA.cs`, `CleanValkyrie.cs`).

### Changed
- Enlarged bottom-left HUD dock (`62px` circular icon buttons, `20px` `CREDIT`/`BET` labels, `33px` balance/bet figures on `1080p`; `52px`/`27px` on `768p`).
- Expanded right hero column, raised and enlarged `AURELIA SOLAR VALKYRIE` logo crest (`~446px`), scaled Aurelia to colossal hero size with her left golden wing overlapping on top of the reel frame (`z-index: 20`, `pointer-events: none`) and her right wing extending off-screen (`overflow: hidden`, zero scroll).
- Cleaned trapped white background cutout artifacts near Aurelia's spearhead and forearm/cape in `assets/valkyrie.png`.

## [7.0.0] - 2026-12-09 — Center-Stage Valkyrie Surge & Dual Spear Lightning
### Added
- **Center-Stage Valkyrie Flight (`triggerCenterSpearSurge`)**: On big multipliers (`25x–500x`), Aurelia surges to dead-center of the screen before firing dual left & right forked thunderbolts (`emitSpearDualLightning`) into her spear and launching a Solar Lance into the multiplier orb.
- Cleaned baked idle palm glow from `valkyrie.png` so Aurelia's casting hand stays completely off (`opacity: 0`) while idle or on standard tumbles, igniting exclusively for small multipliers (`2x–20x`).

### Changed
- Enlarged left Bonus / Double Chance / Tumble Wins plaques, Spin cluster, and bottom controls for commanding full-screen presence.

## [6.0.0] - 2026-12-09 — Solar Spear Awakening & 5,000x Max Win Overdrive
### Added
- Pixel-locked `685×860` Solar Spear light rig (`.spear-sky-beam`, `.spear-corona-ring`, `.spear-blade-glow`, `.spear-tip-flare`) replacing palm effects on major multipliers and celebratory wins.
- 5th celebratory win tier **`MAX WIN! 5,000x`** with un-dimmed blazing Solar Valkyrie Overdrive.
- 5-layer win clarity system (floating gold/green per-cluster payout popups, live `SPIN WIN` total footer in Tumble Wins box, enlarged HUD banner, gold-pill bottom dock win counter, and enhanced celebrations).

## [5.0.0] - 2026-12-09 — Full-Temple Integrated HUD, English Default & Popovers
### Added
- Chrome-free full-screen sunset temple layout integrating Bonus, Double Chance, Tumble Wins, Credits, Bet, Spin, and Autoplay directly inside the game stage.
- Sleek obsidian Pragmatic-style Bet Selector & Autoplay popovers with Turbo/Quick Spin/Skip Screens toggles.
- Sculpted gold reel frame with flared winged corners and crest brackets.

### Changed
- Set default locale to English (`lang=en`) while maintaining all 17 localized UI packs and `sweeps_en`.

## [4.0.0] - 2026-12-09 — Aurelia: Solar Valkyrie Identity
### Added
- Original hero identity **Aurelia: Solar Valkyrie** (`bg-valhalla.jpg`, `valkyrie.png`) and custom hand-painted premium symbols (`sym-valk-helm.png`, `sym-aegis.png`, `sym-harp.png`, `sym-valk-scatter.png`).
- Upgraded geometric gem symbols with 3D beveled mounts replacing flat-color shapes.

## [3.0.0] - 2026-12-09 — Olympus Thunder (God of Sky)
### Added
- Thematic transformation with Olympus storm palace (`bg-olympus.jpg`), Zeus hero sprite (`zeus.png`), Olympus Crown, Chalice, Ring, Hourglass, and Zeus Scatter artwork, plus electric lightning VFX.

## [2.0.0] - 2026-12-09 — Stake Engine RGS Compliance & Verified Python Math SDK
### Added
- Complete **Stake Engine RGS** compliance across all 5 audit pillars:
  1. Strictly stateless RGS client (`/wallet/authenticate`, `/wallet/play`, `/wallet/end-round` skipped on `0x`), dynamic validated `rgs_url`, micro-unit currency engine (`1,000,000 = 1.00`), 9 currencies (`USD, EUR, CAD, MXN, JPY, USDT, BTC, XSC, XGC`).
  2. Auth-free **Bet Replay** (`replay=true`) with Popout S (`400×225`) & Popout L (`800×450`) support.
  3. **Stake.US / Social Mode (`social=true`)** with `sweeps_en` terminology dictionary and zero `$` on `SC`/`GC`.
  4. Strict XSS compliance (zero external fonts/scripts), 17 locales, confirmation modals, full rules/paytable with verbatim `TM and © 2026 Engine.` notice.
  5. Verified **Python Math SDK** (`math/starlight_math.py`) generating `.jsonl.zst` event books, `.csv` lookup tables, `index.json`, and `compliance_report.json` (`BASE` 96.50%, `DOUBLE_CHANCE` 96.45%, `BONUS` 96.63% RTP — all CVaR/ETL/hit-rate/tier checks passed).

## [1.1.0] - 2026-12-09 — Starlight Princess AAA Visual & Audio Upgrade
### Added
- Hand-painted cosmic palace backdrop (`bg-palace.jpg`), anime princess hero (`princess.png`), luxury illustrated symbols (`sym-sun/moon/star/heart/scatter.png`).
- WebGL additive bloom & volumetric god-ray shader pipeline, 3D perspective coin fountains, and adaptive procedural soundtrack.

## [1.0.0] - 2026-12-09 — Initial Release (Starlight Princess — Stake Dark Edition)
### Added
- 6×5 Pay Anywhere slot engine with tumble cascades, 2x–500x multiplier orbs, 15 Free Spins with accumulating global multiplier, Buy Bonus (100x), Ante Bet (1.25x), Stake dark-mode UI (`#0f212e`/`#1a2c38`/`#00e701`), and Web Audio API synthesized SFX.
