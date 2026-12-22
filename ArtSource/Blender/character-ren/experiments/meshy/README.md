# Meshy Ren experiment

**Status: paused on 2026-12-23.** Files kept for possible later use.

A test of a Meshy-generated 3D model of Ren against the current Blender one (`../../ren.blend`).

## Files

| Path | What it is |
| --- | --- |
| `input/ren_front.png`, `ren_side.png`, `ren_back.png` | Images uploaded to Meshy |
| `meshy-output/ren.glb`, `ren.fbx` | The model Meshy generated, in two formats |
| `comparison/stage1_enlarged.png` | Current Ren (left) and Meshy Ren (right), enlarged |
| `comparison/stage1_sprite_size.png` | The same pair rendered at sprite size: colour on top, normal map below |
| `comparison/stage1_detail_head.png`, `stage1_detail_torso.png`, `stage1_detail_legs.png` | Close-up comparisons |
| `scene/stage1_look.py` | Adds the Meshy model to a scratch copy of `ren.blend` and renders the comparison |
| `scene/crop_views.py` | Cuts a turnaround sheet into the three input images |

The Blender scene is not in the repo because of its size (138 MB). It is kept only on Guilherme's PC, at
`C:\dev\ren-meshy-experiment\scene\ren_meshy_stage1.blend`.

## Stage 1 finding

- Better than the current Ren: body, hoodie folds, pants.
- Worse than the current Ren: head, hair, face, neck scar, knee tears, boots.

## If this is picked up again

- Suggested next test: a hybrid of Meshy's body with the current head, details and boots, as an unposed still
  before any rigging.
- Not checked yet: whether the Meshy plan's licence allows shipping generated models in the game.
