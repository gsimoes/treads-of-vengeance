# Blender sprite stage

[Ren's source](character-ren/ren.blend) contains 17 Actions and 192 frames at **24 fps**.
[Watch the 20-second reel](character-ren/ren_motion.mp4), [see the idle close-up](character-ren/ren_idle_detail.mp4) or inspect the
[character details](character-ren/ren_details.png) and [four lighting studies](character-ren/ren_lighting.png).
The reel, idle close-up, detail sheet and lighting studies show Ren before his
[23 December rework](../../Design/References/character-ren/LOG.md#closer-to-the-turnaround-23-december-2026); the color and normal sheets are current.
The reel repeats short clips and labels the half-speed sections. The sprite strips contain only the authored frames.

## Edit Ren in Blender 5.3.1

- Open scene **00 Sprite stage** for the transparent camera. Use Rendered shading or F12 for the brushwork and ink.
  Solid shading is useful for posing. The file opens on the 32-frame idle.
- Select the `Ren` armature, change the Timeline to the Dope Sheet's Action Editor and choose an Action.
  For playback, set the end frame to the [clip length](../../Design/Concepts/art-sprite-pipeline.md#ren-actions).
  The exporter uses each Action's inclusive range automatically. Keep extra keys beyond a loop's range in sync with the start.
- Enable overlays and reveal **Hands** to pose the palms, thumbs and individual fingers.
  All five digits share the palm mesh. Pose the thumb across the curled fingers
  for a fist. Check that the web between thumb and index folds smoothly as the fist closes.
  In `idle`, compare frames 6 and 24 for the right wrist turn and staggered
  finger curl. Both arms hang relaxed. Check the extended
  index finger in `time_freeze_snap` on frame 6.
- **Secondary** includes the brow, blink, closed lash, jaw, hood, hem, ties, hair and trouser cuffs.
  The nose, lips and chin share the face surface. Keep the mouth line seated on it when posing
  the jaw. At full blink, key `Closed lash` at full scale and collapse `Blink` along its local Y
  axis. Inspect frames 22–26 of `idle` for the transition.
- The sleeve and its stitching share chest and upper arm weights at the shoulder.
  Keep the outline soft under the collar with the `Ink falloff` group.
  Check the stripe at full extension on frame 5 of `punch_1` and in the bent-arm guard on frame 4 of `reactive_block`.
- The hoodie hem follows the hips. The boot shafts follow the shins while the soles roll with the feet.
  Check the standing boot on frame 7 of `kick_3`.
  Keep the lime stripe and neck burn on Ren's right. Keep `rest_position` on the meshes to anchor the brushwork.
- The `Thread cues` bone selects the effect drawing and the dissolve height through Geometry Nodes.
  The `FX` meshes hold the drawings. `Arc` and `Pulse` place the bounce lights.
  Recheck effects against the hand and boot positions after retiming a pose.
- Scenes **01–04** preview burning village firelight, the Abandoned Sector, the Neon District
  and frozen time. They share Ren's armature and mesh data with scene 00. Their lighting,
  material overrides, scenery and ground effects stay out of Unity's transparent strips.
  The Text Editor's `Ren | Start here` lists all Action ranges.

## Render Ren

Run this from the repository root with Blender's bundled Python.

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' --background --factory-startup ArtSource/Blender/character-ren/ren.blend --python-exit-code 1 --python Tools/render_sprites.py -- --samples 20 --preview ArtSource/Blender/character-ren/ren_actions.png
```

The scene's `sprite_actions` property selects the 24 clips. Each produces a painted
`ren_<action>.png` and a linear `ren_<action>_n.png` in `Game/Assets/_Project/Art/Characters/Ren/`.
The exporter selects the sole sprite stage even if a lighting study was open when saved.
The [color sheet](character-ren/ren_actions.png) and [normal sheet](character-ren/ren_actions_normals.png)
show every frame at half size. Green ticks mark the pivot.

- For the six core Actions, change the preview name to `ren_phase1.png` and append
  `--actions idle run jump_rise jump_fall punch_1 kick_3`.
- For tests use `--output-dir <folder>` and a separate preview name. `--no-normals` skips the second pass.
  The native frame rate is the default. `--fps 12` samples alternate frames into `character-ren/12fps/`
  unless an output directory is given. This skips some accent frames.

## Street Enforcer

[street_enforcer.blend](enemy-street-enforcer/street_enforcer.blend) is built on Ren's body, hands and painted
materials, with longer legs, slimmer limbs and its own rig named `Enforcer`. The model follows
[the v02 reference](../../Design/References/enemy-street-enforcer/LOG.md).
See the [clip list](../../Design/Concepts/art-sprite-pipeline.md#street-enforcer-actions),
[color sheet](enemy-street-enforcer/enforcer_actions.png) and
[normal sheet](enemy-street-enforcer/enforcer_actions_normals.png).

```powershell
& 'C:\Program Files\Blender Foundation\Blender 5.3\blender.exe' --background --factory-startup ArtSource/Blender/enemy-street-enforcer/street_enforcer.blend --python-exit-code 1 --python Tools/render_sprites.py -- --samples 20 --preview ArtSource/Blender/enemy-street-enforcer/enforcer_actions.png
```

- Sheets go to `Game/Assets/_Project/Art/Characters/Enforcer/`. Use Ren's [import settings](#sprite-import-settings).
  Set **Max Size** to `16384` for `idle`, `walk` and `death`, and `8192` for the rest. Loop only `idle` and `walk`.
- The `Baton` bone follows the right palm. In `death` it is keyed loose from frame 7.
- The **Effects** bones place the sparks, warning flash, swing arcs and amber light. Unused cues are parked far
  below the camera. Redraw the arcs if you retime `heavy_swing`.

## Start another character

- Save a copy of `templates/sprite_render_rig.blend`.
  Face `+X` with the right side toward the camera at `-Y`. Keep the world origin at
  the ground pivot (`Z = 0`). Allow ~2–3 px (`~0.01` units) under the soles for
  the smooth exterior ink contour. Duplicate `MASTER / Painterly • duplicate and recolor`
  and tune its four hue-shifted color stops (`Deep Shadow`, `Shadow`, `Midtone`,
  `Highlight`) plus brushstroke scale/strength. Set scene properties `sprite_armature`,
  `sprite_prefix` and `sprite_actions` or pass `--armature`, `--prefix` and `--actions`.

## Review in Unity

Open [RenPreview](../../Game/Assets/_Project/Scenes/RenPreview.unity) under
`Assets/_Project/Scenes`. Press Play and focus the Game tab. The standalone stage plays
all [17 actions](../../Design/Concepts/art-sprite-pipeline.md#ren-actions) at 24 fps and
stays out of the build. The guide shows the current move and its progress.

| Control | Preview |
|---|---|
| A / D or left / right | Run and turn. Release to idle. |
| W or up | Jump, fall and land. Attack in midair for the aerial kick. |
| J, Space or left mouse | Jab. Hold or tap through the jab, cross and high kick. |
| K / L | Cross / high kick directly. |
| F | Reactive block. |
| Q / right mouse | Teleport forward / to the cursor's horizontal position on the walkway. |
| E | Freeze the scenery and motes while Ren remains mobile. |
| R | Launch a Connection Strike shockwave in the facing direction. |
| C | Hold to loop the healing animation. |
| X / Z | Stagger / dissolve and respawn at center. |
| V / H / Backspace | Toggle half speed / toggle guide / reset Ren and clear effects. |

Skills are always unlocked for review. There are no enemy, damage, cooldown or
resource checks. Tune movement and timing on Ren's preview components. The
scene effects extend the sprite drawings across the walkway.

### Sprite import settings

Let Unity generate metadata.
- **Albedo sheets (`ren_<action>.png`):** `Sprite (2D and UI)`, `Multiple`, `256 PPU`,
  `Filter Mode: Bilinear`, `Generate Mip Maps: Off`, `Compression: High Quality` (or `None`
  during look-dev). Slice on a `512 × 512` grid with no gutters and set the custom pivot to
  `(0.5, 0.046875)`, equivalent to `(256, 24)` pixels from the lower left. Play Ren at **24 fps**.
  Loop only `idle`, `run`, `jump_fall` and `heal_channel`.
- Set **Max Size** for both files in each pair to at least the width of the strip.
  Use `16384` for idle, `8192` for 10–16 frames and `4096` for 6–8 frames.
  Check platform overrides before slicing. For targets with a lower limit, split long strips at cell boundaries.
- **Normal maps (`ren_<action>_n.png`):** Import with `sRGB (Color Texture): Off` (or
  `Texture Type: Default` with `sRGB` unchecked / `Normal map` per URP 2D workflow),
  `Filter Mode: Bilinear`, `Generate Mip Maps: Off`, and bind as Secondary Texture `_NormalMap`
  in the albedo sheet's Sprite Editor so URP 2D directional and rim lights sculpt the character.
