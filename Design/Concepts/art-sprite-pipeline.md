# Art Pipeline: Hand-Painted 2D Living-Illustration Sprites, Parallax & Portraits

- **Type:** art
- **Status:** Accepted
- **Pillars served:** Kinetic Space-Time Combat, Contrasting Rift-Warped Worlds

## One-liner
Standardizes camera framing, HD resolution, painterly NPR shading, normal-map lighting passes, animation clips, traditional parallax layers, and export paths so every Blender-rendered character (**Ren**, **Tokage**, **Rui**, and enemies) integrates seamlessly into lush, hand-painted 2D environments with heavy directional URP 2D lighting.

## How it plays
Defines the visual consistency contract between `ArtSource/Blender/`, `ArtSource/Sprites/`, `Tools/`, and `Game/Assets/_Project/Art/` (see [0005-painterly-living-illustration-art-direction.md](../Decisions/0005-painterly-living-illustration-art-direction.md)):

### 1. Visual Direction, Sprite Resolution & Unity Scale
- **Visual Style:** **Lush, hand-painted 2D living illustration**—painterly gouache/brushstroke textures, rich multi-stop hue-shifted shading with soft brushstroke-perturbed shadow terminators, local ambient occlusion in fabric and hair folds, heavy directional key + cool atmospheric fill + rim lighting, and smooth anti-aliased deep chromatic ink linework (deep indigo-plum rather than flat black).
- **Filtering & Compression:** Full multi-sample anti-aliasing in Blender Eevee (`16+` samples, smooth Gaussian/Blackman-Harris pixel filter); Unity `Filter Mode: Bilinear`, `Generate Mip Maps: Off`, `Compression: High Quality` (or `None` during look-dev).
- **Frame Cell Size:** **`512×512 px`** uniform square grid cell (generous padding so wide martial-arts kicks, punches, motion streaks, and Tokage's Komodo tail never clip outside the cell).
- **Character Height & Pivot:** Standing characters (`Ren`, ~18–20) occupy **`~352–384 px`** tall inside the `512×512` cell; **Tokage** (17, leaner/shorter) occupies **`~320–344 px`**; **Rui** occupies **`~384–416 px`**. Pivot = **bottom-center**, anchored **`24 px`** above cell bottom (`(256, 24)` = normalized `(0.5, 0.046875)`).
- **Unity PPU:** **`256 PPU`** (`512×512` cell = `2.0 × 2.0` Unity units; Ren ≈ `1.4–1.5` units tall — preserving identical world-space scale to the original rig).
- **Render Passes (Both Required in Milestone 1):**
  - **Painted Albedo / Living-Illustration Sheet (`<char>_<anim>.png`):** Transparent RGBA horizontal strip carrying the full hand-painted painterly textures, brushstroke-broken shading, ambient occlusion, subtle warm/cool directional key & rim accents, and smooth chromatic ink outlines.
  - **Tangent-Space Normal Map Sheet (`<char>_<anim>_n.png`):** Matching linear RGBA horizontal strip (Unity URP 2D OpenGL convention: `+X` right = `R`, `+Y` up = `G`, `+Z` toward camera = `B`; neutral flat = `(128, 128, 255)`) with subtle painterly brushstroke bump relief baked into the normals so Unity URP 2D **heavy directional lights, rim lights, embers, neon reflections, and Rift glows** dynamically sculpt characters to match the painted parallax world.

### 2. Camera, Pose Angle & Asymmetry Rule
- **Camera:** Orthographic side camera locked at fixed distance/ortho-scale (`2.0` units) inside a shared template file (`ArtSource/Blender/templates/sprite_render_rig.blend`) so every character renders at the exact same scale (`256 PPU`).
- **Character Orientation:** Characters face **Right (`+X`)** with a subtle `10°–15°` 3/4 torso angle toward camera so chest/hoodie/scar/arms read cleanly in profile.
- **Asymmetry Rule (Milestone 1):** Render **facing-right only** and mirror in Unity via `SpriteRenderer.flipX` (URP 2D automatically mirrors tangent-space normal maps on sprite flip; keeps M1 animation count manageable while Ren's neon-green right sleeve flips cleanly in standard 2D action fashion).

### 3. Environments: Traditional Parallax & Heavy Directional Lighting
- **Parallax Depth:** Multi-layer traditional hand-painted 2D planes (far painted sky/mountains, distant atmospheric architecture, detailed painterly midground silhouettes, playable foreground with rich surface brush texture, and soft dark-silhouetted foreground framing elements).
- **Heavy Directional Lighting:** Strong directional key light per zone (e.g., blazing amber firelight in the prologue, cold rain-diffused street shafts in the Abandoned Sector, sharp cyan/magenta rain-streaked neon key + rim light in Courage's Neon District, stormy rim-lit moonlight atop Rui's dojo tower) driving both painted background highlights and real-time Unity URP 2D normal-mapped lighting on characters and foreground props.

### 4. Milestone 1 animation

#### Ren actions

Ren has 24 clips, totaling **260 frames at 24 fps**. Both phases are in
[ren.blend](../../ArtSource/Blender/character-ren/ren.blend).
The [motion reel](../../ArtSource/Blender/character-ren/ren_motion.mp4) shows the timing.
Frame numbers start at 1. See [0006](../Decisions/0006-ren-animation-and-thread-effects.md).

| Phase | Action | Frames | Loop | What to review |
|---|---|---:|---|---|
| 1 | `idle` | 32 | Yes | Breath, finger movement, weight shift and blink |
| 1 | `run` | 16 | Yes | Forward lean, foot roll and trailing fabric |
| 1 | `jump_rise` | 6 | No | Launch with trailing ties |
| 1 | `jump_fall` | 6 | Yes | Airborne pose with loose fabric |
| 1 | `punch_1` | 10 | No | Frame 5 jab, sleeve smear and small knot beyond the knuckles |
| 1 | `kick_3` | 12 | No | Frame 7 extension, planted boot and curved trail |
| 2 | `land` | 6 | No | Crouch, sole contact and recovery |
| 2 | `punch_2` | 10 | No | Cross with a second thread flash |
| 2 | `air_attack` | 10 | No | Flying kick angled down, contact on frame 5 |
| 2 | `air_heel` | 12 | No | Somersault into a dropping heel, contact on frame 6 |
| 2 | `dive_kick` | 6 | No | Tuck, then a heel-first dive from frame 3. Holds on frame 6 |
| 2 | `reactive_block` | 8 | No | Woven guard and parry flash. `RenPreview` only: the fight uses the next three |
| 2 | `block_guard` | 4 | No | Sinks and crosses the forearms overhead. Holds on frame 4 until the hit |
| 2 | `block_parry` | 11 | No | Driven down by the blow, throws it off, coils |
| 2 | `counter` | 13 | No | Spinning back kick, heel lands on frame 5 |
| 2 | `hit_stagger` | 8 | No | Head and chest recoil, for heavy hits to the body |
| 2 | `hit_head` | 10 | No | Head snaps back on frame 3, the body follows a frame behind |
| 2 | `hit_stomach` | 12 | No | Folds over the hit, hands to the belly, slow to straighten |
| 2 | `death` | 16 | No | Collapse and rising filaments |
| 2 | `teleport_out` | 8 | No | Dissolve into a taut line |
| 2 | `teleport_in` | 8 | No | Re-form around the incoming line |
| 2 | `time_freeze_snap` | 10 | No | Finger pluck and fractured violet clock |
| 2 | `connection_strike` | 14 | No | Wind-up, converging threads and expanding shock front |
| 2 | `heal_channel` | 12 | Yes | Slow hand movement and orbiting stitches |

Use the transparent stage for both passes. The [four lighting studies](../../ArtSource/Blender/character-ren/ren_lighting.png)
share the action and demonstrate how the scene can change around Ren. Keep world-space effects such as
a full-length teleport line and frozen room lighting separate in Unity.
For the 32-frame idle, allow a 16,384 px texture width on both sheets. See
[export and import settings](../../ArtSource/Blender/README.md#review-in-unity).

#### Street Enforcer actions

The Street Enforcer has 10 clips, totaling **162 frames at 24 fps**, in
[street_enforcer.blend](../../ArtSource/Blender/enemy-street-enforcer/street_enforcer.blend).
The [motion preview](../../ArtSource/Blender/enemy-street-enforcer/enforcer_motion.mp4) shows him beside Ren.
Contact frames and the walk speed below describe the drawings. Gameplay timing is still open.

| Action | Frames | Loop | What to review |
|---|---:|---|---|
| `idle` | 32 | Yes | Slouch, breath and two restless baton flicks |
| `walk` | 20 | Yes | Planted feet match about 1.1 units per second |
| `jab_1` | 14 | No | Shoulder wind-up, lead fist lands on frame 9 |
| `jab_2` | 14 | No | Starts from the last pose of `jab_1`, baton lands at stomach height on frame 6 |
| `heavy_windup` | 12 | No | Amber warning from frame 9. Hold frame 12 to lengthen the warning |
| `heavy_swing` | 16 | No | Overhead arc, contact on frame 5, long recovery |
| `hit_stagger` | 10 | No | Head and chest thrown back, for kicks and blocked swings |
| `hit_head` | 10 | No | Head snaps back with a spark at the jaw |
| `hit_stomach` | 12 | No | Folds over the hit with a spark at the belly |
| `death` | 22 | No | Falls backward, the baton spins loose and lands beside him |

### 5. File Paths & Safe-Mode Export Workflow
- **Shared Render Rig:** `ArtSource/Blender/templates/sprite_render_rig.blend`
- **Character Source:** `ArtSource/Blender/character-ren/ren.blend` (smooth/subdivided rigged mesh + painterly NPR materials + actions named exactly per table above)
- **Batch Render / Sheet Packer Script:** `Tools/render_sprites.py` — run via Blender CLI (`blender --background --factory-startup ArtSource/Blender/character-ren/ren.blend --python-exit-code 1 --python Tools/render_sprites.py -- ...`) so exports do **not** require disabling `BLENDER_MCP_SAFE_MODE=1`. Renders both painted albedo strips and matching linear tangent-space normal-map strips automatically.
- **Unity Output Paths:**
  - Painted sprite sheets: `Game/Assets/_Project/Art/Characters/Ren/ren_<clip>.png` (horizontal strip, `N × 512` wide by `512` tall)
  - Tangent-space normal maps: `Game/Assets/_Project/Art/Characters/Ren/ren_<clip>_n.png` (matching `N × 512` × `512`, assign as Secondary Texture `_NormalMap` in Unity Sprite Editor)
  - 2D Dialogue Portraits: `Game/Assets/_Project/Art/Portraits/Ren/ren_portrait_<mood>.png` (lush hand-painted 2D bust matching [ren-turnaround.jpg](../References/character-ren/approved/ren-turnaround.jpg))

## Metroidvania fit
- **Gates / unlocks:** Consistent `512×512` framing (`256 PPU`) and shared `sprite_render_rig.blend` ensure future playable crew (**Tokage**, **Kards**, **Kageto**, **Mokin**) drop straight into mid-combat character switching with matching painterly proportions, brushwork, and lighting integration.
- **First encountered:** Milestone 1 (Ren playable slice + Rui boss arena).
- **Effect on backtracking:** Shared painterly shader + tangent-space normal-map pass lets characters catch authentic heavy directional lighting across radically contrasting islands (blazing mountain fire, rainy cyan/magenta neon Courage, blackened post-Chapter 5 ruins, radioactive Hatred desert, gothic moonlight in Desire).

## Art & audio notes
- Canonical Ren reference: [ren-turnaround.jpg](../References/character-ren/approved/ren-turnaround.jpg) and locked palette notes in [character-ren/LOG.md](../References/character-ren/LOG.md).
- Keep materials **painterly NPR** (`Diffuse BSDF -> Shader to RGB` blended with local `Ambient Occlusion`, perturbed by rest-space directional brushstroke noise into multi-stop hue-shifted painted ramps + warm directional key / cool atmospheric rim accents + subtle pigment/canvas grain) so rendered frames feel hand-painted rather than flat cel-shaded or plastic 3D.
- Bind procedural brushstroke textures to rest-pose coordinates (`Generated` / rest-pose UV) so brushwork moves naturally with the character without screen-space swimming.

## Open questions
- After testing Ren's Phase 1 albedo + `_n.png` sheets inside Unity URP 2D with heavy directional lights, tune the balance between baked directional contrast in the albedo sheet and dynamic URP 2D light intensity (adjusting ambient fill if dark sides read too deep under real-time directional lights).

## Implementation notes (optional)
- Binary assets (`*.blend`, `*.png`) are already covered by Git LFS in `.gitattributes`.
- Do not hand-edit Unity `.meta` files; let Unity generate `.meta` files on import. Configure albedo sheets as `Sprite (2D and UI)`, `Multiple`, `256 PPU`, `Bilinear`, `Generate Mip Maps: Off`, sliced `512×512` with pivot `(0.5, 0.046875)`. Import `_n.png` sheets with `sRGB (Color Texture): Off` (or `Texture Type: Normal map` / Secondary Texture `_NormalMap` on the main sprite sheet) so Unity reads exact linear normals.
