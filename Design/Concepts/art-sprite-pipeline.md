# Art Pipeline: Blender 3D-to-2D Sprite Sheets & Portraits

- **Type:** art
- **Status:** Accepted
- **Pillars served:** Kinetic Space-Time Combat, Contrasting Rift-Warped Worlds

## One-liner
Standardizes camera framing, resolution, cel-shading, animation clips, and export paths so every Blender-rendered character (**Ren**, **Tokage**, **Rui**, and enemies) drops into Unity URP 2D with identical scale, crispness, and lighting.

## How it plays
Defines the visual consistency contract between `ArtSource/Blender/`, `Tools/`, and `Game/Assets/_Project/Art/`:

### 1. Sprite Resolution & Unity Scale *(locked baseline — verify Phase 1 crispness in Unity before Phase 2)*
- **Visual Style:** Crisp stylized cel-shaded **pixelated 2D sprites** (*Dead Cells* look: anti-aliasing disabled, Unity `Filter Mode: Point (no filter)`, `Compression: None`, sharp 1px dark silhouette outline). *(Swap to `256×256` with anti-aliasing + Bilinear if smoother HD anime lines are preferred after testing Ren's first sheet.)*
- **Frame Cell Size:** **`128×128 px`** uniform square grid cell (generous padding so wide martial-arts kicks, punches, and Tokage's Komodo tail never clip outside the cell).
- **Character Height & Pivot:** Standing characters (`Ren`, ~18–20) occupy **`~88–96 px`** tall inside the `128×128` cell; **Tokage** (17, leaner/shorter) occupies **`~80–86 px`**; **Rui** occupies **`~96–104 px`**. Pivot = **bottom-center**, anchored `6 px` above cell bottom.
- **Unity PPU:** **`64 PPU`** (`128×128` cell = `2.0 × 2.0` Unity units; Ren ≈ `1.4–1.5` units tall).
- **Render Passes:**
  - **Milestone 1 (Required):** Transparent RGBA **Albedo + Cel-Shading + Dark Outline** horizontal sprite sheets (`<char>_<anim>.png`).
  - **Post-M1 Upgrade (Optional):** Matching tangent-space **Normal Map** sheets (`<char>_<anim>_n.png`) for dynamic URP 2D neon lighting.

### 2. Camera, Pose Angle & Asymmetry Rule
- **Camera:** Orthographic side camera locked at fixed distance/ortho-scale inside a shared template file (`ArtSource/Blender/templates/sprite_render_rig.blend`) so every character renders at the exact same pixel scale.
- **Character Orientation:** Characters face **Right (`+X`)** with a subtle `10°–15°` 3/4 torso angle toward camera so chest/hoodie/scar/arms read cleanly in profile.
- **Asymmetry Rule (Milestone 1):** Render **facing-right only** and mirror in Unity via `SpriteRenderer.flipX` (keeps M1 animation count manageable; Ren's neon-green right sleeve flips cleanly in standard 2D action fashion).

### 3. Milestone 1 Ren Animation Spec (`12 fps` snappy martial-arts cadence)
Start with **Phase 1 Core Slice** (verify look & proportions in Unity first), then complete **Phase 2 Full M1 Set**:

| Phase | Clip Name | Frames | Loop | Notes |
|---|---|---:|---|---|
| **Phase 1 (Verify Look)** | `idle` | 6 | Yes | Stoic relaxed brawler breathing; neon-green right sleeve & right-neck burn visible |
| **Phase 1** | `run` | 8 | Yes | Aggressive forward lean, snappy stride |
| **Phase 1** | `jump_rise` | 3 | No | Compact upward launch |
| **Phase 1** | `jump_fall` | 3 | Yes | Loose hoodie & crimson pant legs billowing upward |
| **Phase 1** | `punch_1` | 5 | No | Fast lead jab with strong anticipation + smear frame |
| **Phase 1** | `kick_3` | 6 | No | High sweeping martial-arts kick (tests `128×128` padding!) |
| **Phase 2 (Full M1)** | `land` | 3 | No | Brief crouch recovery |
| **Phase 2** | `punch_2` | 5 | No | Cross/hook follow-up |
| **Phase 2** | `air_attack` | 5 | No | Aerial knee/kick strike |
| **Phase 2** | `reactive_block` | 4 | No | Tight guard snap + parry flash pose |
| **Phase 2** | `hit_stagger` | 4 | No | Recoil frame |
| **Phase 2** | `death` | 8 | No | Collapse / time-rewind dissolve cue |
| **Phase 2** | `teleport_out` | 4 | No | Snap-inward vanish toward thread |
| **Phase 2** | `teleport_in` | 4 | No | Explosive re-entry ready for faster follow-up |
| **Phase 2** | `time_freeze_snap` | 5 | No | Crisp hand-snap / thread-pluck gesture |
| **Phase 2** | `connection_strike` | 7 | No | Heavy wind-up punch releasing thread shockwave |
| **Phase 2** | `heal_channel` | 6 | Yes | Grounded focus pose drawing from secondary reserve bar |

### 4. File Paths & Safe-Mode Export Workflow
- **Shared Render Rig:** `ArtSource/Blender/templates/sprite_render_rig.blend`
- **Character Source:** `ArtSource/Blender/character-ren/ren.blend` (rigged mesh + actions named exactly per table above)
- **Batch Render / Sheet Packer Script:** `Tools/render_sprites.py` — run via Blender CLI (`blender --background ArtSource/Blender/character-ren/ren.blend --python Tools/render_sprites.py -- ...`) so exports do **not** require disabling `BLENDER_MCP_SAFE_MODE=1`.
- **Unity Output Paths:**
  - Sprite sheets: `Game/Assets/_Project/Art/Characters/Ren/ren_<clip>.png` (horizontal strip, `N × 128` wide by `128` tall)
  - 2D Dialogue Portraits: `Game/Assets/_Project/Art/Portraits/Ren/ren_portrait_<mood>.png` (cropped/polished 2D bust matching [ren-turnaround.jpg](../References/character-ren/approved/ren-turnaround.jpg))

## Metroidvania fit
- **Gates / unlocks:** Consistent `128×128` framing and shared `sprite_render_rig.blend` ensure future playable crew (**Tokage**, **Kards**, **Kageto**, **Mokin**) drop straight into mid-combat character switching with matching proportions and silhouettes.
- **First encountered:** Milestone 1 (Ren playable greybox + Rui boss arena).
- **Effect on backtracking:** Shared cel-shader + optional normal-map pass lets characters react naturally across contrasting island lighting (rainy neon Courage, blackened post-Chapter 5 ruins, gothic Desire).

## Art & audio notes
- Canonical Ren reference: [ren-turnaround.jpg](../References/character-ren/approved/ren-turnaround.jpg) and locked palette notes in [character-ren/LOG.md](../References/character-ren/LOG.md).
- Keep materials flat/2-band cel-shaded (Eevee `Shader to RGB` → `ColorRamp` Constant) so rendered sprites retain crisp anime shading rather than muddy 3D gradients.

## Open questions
- None blocking Phase 1 Blender work *(after inspecting Phase 1 `idle` / `run` / `kick_3` renders in Unity, confirm whether to stick with `128×128` pixelated `Point` or bump to `256×256` smooth HD before authoring Phase 2 animations)*.

## Implementation notes (optional)
- Binary assets (`*.blend`, `*.png`) are already covered by Git LFS in `.gitattributes`.
- Do not hand-edit Unity `.meta` files; let Unity generate `.meta` files on import (and configure sprite slicing via Unity Sprite Editor or an Editor import preset under `Game/Assets/_Project/Scripts/Editor/`).
