# Story: Prologue Cutscene Storyboard

- **Type:** story
- **Status:** Accepted
- **Pillars served:** Personal Vengeance, Layered Truth

## One-liner
Scene 1 of the [Milestone 1 script](story-m1-dialogue.md) as a non-playable illustrated cutscene with light motion: 14 shots and a title card, about 80 seconds, text-only dialogue.

## How it plays
The game opens on it. Each shot is a layered illustration with a slow camera move, parallax, embers and flickering fire. Dialogue appears as text. The last shot cuts to black and hands over to Ren waking in the Abandoned Sector.

[Watch the timed storyboard (v01)](https://claude.ai/artifact/Bk1pE6jwWHsMujqfnzwFkz) for the original pictures and pacing.

**Finished scene v1 (2026-12-23)** is a 1080p, 60 fps video in two versions, with and without the dialogue text. Both are in the project's files, under `prologue-scene/`, with the scripts that render them. Bring the video into the repo from a machine that can push Git LFS files.

| # | Shot | Seconds | What we see | Motion | Dialogue | Art to make |
|---:|---|---:|---|---|---|---|
| 1 | The valley burns | 6 | The village at night, ringed by mountains, already on fire. Smoke turns the sky orange. | Slow push in. Smoke and embers drift, flames flicker. | None | New: valley background in 4 parallax layers. |
| 2 | Ren runs in | 4.5 | Ren sprints down the main street between burning houses. His neck is still unmarked. | Street slides past in parallax. Ren holds one run pose with a small bounce. | None | New: street background. Ren: existing run, without the scar. |
| 3 | Under the beam | 5 | Daichi is pinned face down by a fallen, burning beam. Ren drops to his knees beside him. | Slow push in on the two of them. | **REN:** Hold still. I can lift it— | New: Ren kneeling and lifting, Daichi pinned, the beam. |
| 4 | Daichi refuses | 4.5 | Close on Daichi, smoke-streaked and stern. | Slight drift, firelight pulsing on his face. | **DAICHI:** Leave it, Ren! Get out of the valley! | New: Daichi close-up, grimacing. |
| 5 | Not without you | 7 | Close on Ren, jaw set. He isn’t moving. | Slow push in. | **REN:** Not without you. You kept me locked in this place my whole life—<br>**REN:** you’re not dying here now. | New: Ren close-up, gritted teeth, no scar. |
| 6 | What’s in your blood | 7.5 | Tighter on Daichi. Only his eyes matter now. | Push from face to eyes. Hard shake on “run!” | **DAICHI:** I kept you here so they wouldn’t find what’s in your blood!<br>**DAICHI:** Look at me—run! | Same Daichi close-up, second expression: desperate. |
| 7 | The roof goes | 2 | Straight up: the roof beam splits, sparks pour through the crack. | Fast tilt and shake as the crack opens. | None | New: roof beams, whole and cracked. |
| 8 | The shove | 3 | Daichi throws Ren clear with both arms. A burst of flame catches the right side of Ren’s neck. | Near-freeze, then Ren flies back. One white flash. | None | New: the shove, both characters. Flame burst. |
| 9 | Collapse | 5 | The house caves in. Where Daichi was, there is only fire. Ren is on his knees in front of it. | Beams fall and settle, then stillness. Fire keeps moving. | **REN:** Dad—! | New: collapsed house. Ren on his knees, seen small. |
| 10 | The burn | 4 | Close on Ren’s right side. The burn is fresh on his neck. | Slow drift down from his eye to the burn. No text. | None | New: Ren close-up, hand at his neck. |
| 11 | Two voices in the smoke | 14 | Two armored silhouettes walk out of the smoke and stop, lit from behind. We never see faces. Ren overhears them from the ruins. | Smoke crosses in front of them. A slow sideways drift. | **CULPRIT 1:** That’s the last of the mountain border. Clear the ash by morning.<br>**CULPRIT 2:** All six island leaders signed off on burning every village on the rim—just to stretch their megacities wider for trade. Cold business.<br>**CULPRIT 1:** Doesn’t matter. More city, more output. Check the outer field for stragglers. | New: two culprit silhouettes. No detailed design needed. |
| 12 | The outer field | 4.6 | Ren staggers backward into the dark grass, eyes locked on the glow of the village. | He slides away from the fire as the light falls off him. | None | New: dark field background. Ren: existing stagger pose, relit. |
| 13 | The Rift | 4.7 | Space splits open right at his back, cold light in all that orange. | The tear snaps open, threads fan out, embers hang still in the air. | None | New: the Rift. Threads can reuse Ren’s existing effects. |
| 14 | Taut wire | 3.6 | It brushes his shoulder. Everything pulls into one line of light, then black. | Picture collapses to a line, the line snaps, hold on black. The game starts from here. | None | Effect only. |
| 15 | Title | 5 | The thread returns out of the dark and stitches the game's name. | The thread weaves through the letters, then pulls straight. | None | Effect only. Easy to remove. |

## Metroidvania fit
- **Gates / unlocks:** None. It sets up Ren's goal and his first Rift contact.
- **First encountered:** Start of a new game, before the Abandoned Sector.
- **Effect on backtracking:** Establishes the village the player returns to late in the game.

## Art & audio notes
- Every shot follows the approved sheets in [`Design/References/`](../References/README.md). When a sheet and a placeholder differ, the sheet wins.
- Ren has **no neck burn in shots 1–7**. He gets it on the right side in shot 8.
- The culprits stay as backlit silhouettes, so they need no full design.
- The culprits read as Japanese-cyberpunk soldiers: helmets with layered neck guards, plated shoulders and lit visors, one with a baton and one with a riot shield. On screen their names are "First voice" and "Second voice".
- The Rift and its threads use the same cyan as Ren's thread effects in the game.
- No music, sound effects or voices yet. Keep each shot's length editable on its own so voices can be added later.

## Open questions
- Can the player skip it?
- Does the title card stay? The finished scene has one after shot 14; the storyboard did not.

## Implementation notes (optional)
- The finished scene is a video, so a full-screen `VideoPlayer` can play it. Use the version without text if the game draws the dialogue itself.
