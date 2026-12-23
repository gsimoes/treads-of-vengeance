# Feel: Ren

How Ren should feel to control. See [README.md](README.md) for how targets are made and changed.

**Scope.** These numbers describe the `RenPreview` practice stage, which is where Ren's moveset
can be played today. When Ren gets a real controller, carry each target over deliberately: keep
it, or change it with a feedback log line.

The real controller now exists, in `AbandonedSector_Greybox.unity`, with its numbers in
`Assets/_Project/ScriptableObjects/RenConfig.asset`. It keeps the run speed and jump
targets below. Its combo, run start, run stop and landing changed after the feedback of 23 December 2026, so those
have their own table. Threads are not in it yet.
It adds what the preview lacks, as starting values nobody has approved: letting go of jump early halves
the upward speed, a jump works up to 0.1 s after a ledge, and a jump press is remembered for 0.12 s
before landing. Air attacks end when Ren lands.

**Status: measured, not yet approved.** Every target below was read off the game on
20 December 2026 by playing the scenarios. They are the tuning that exists, not a judgement that
it feels right. They guard against accidental change until Guilherme plays and approves or
retunes them.

## Targets

Times start at the key press, which reaches the game one frame (0.017 s) later.

| What the player feels | Target | May drift | Comes from | Checked by | Status |
|---|---|---|---|---|---|
| Run speed | 2.5 units/s | ±0.06 over 1 s | `runSpeed` | `feel/ren-run` | measured |
| Run has no acceleration | 0.5 units in the first 0.2 s | ±0.06 | movement code | `feel/ren-run` | measured |
| Run stops dead | 0 units of slide after release | ±0.001 | movement code | `feel/ren-run` | measured |
| Jump height | 1.9 units | ±0.02 | `jumpHeight` | `feel/ren-jump` | measured |
| Jump air time | 0.88 s | ±0.04 | `jumpDuration` | `feel/ren-jump` | measured |
| Landing recovery | 0.25 s | ±0.03 | 6 frames at 24 fps | `feel/ren-jump` | measured |
| Jab length (press to cross) | 0.42 s | ±0.03 | 10 frames at 24 fps | `feel/ren-combo` | measured |
| Cross length | 0.42 s | ±0.03 | 10 frames at 24 fps | `feel/ren-combo` | measured |
| Kick length | 0.5 s | ±0.03 | 12 frames at 24 fps | `feel/ren-combo` | measured |
| Teleport range | 4 units | ±0.001 | `teleportRange` | `feel/ren-teleport` | measured |
| Teleport dissolve (press to reappearing) | 0.33 s | ±0.03 | 8 frames at 24 fps | `feel/ren-teleport` | measured |
| Teleport total (press to control) | 0.67 s | ±0.03 | 16 frames at 24 fps | `feel/ren-teleport` | measured |
| Time Freeze wind-up (press to the room freezing) | 0.21 s | ±0.03 | frame 5 of the freeze | `feel/ren-threads` | measured |
| Time Freeze length | 1.25 s | ±0.03 | `freezeSeconds` | `feel/ren-threads` | measured |
| Connection Strike wind-up (press to shockwave) | 0.33 s | ±0.03 | frame 8 of the strike | `feel/ren-threads` | measured |
| Death to respawn | 1.12 s | ±0.04 | 16 frames at 24 fps + `respawnDelay` | `feel/ren-threads` | measured |

The scenarios are in `Playtests/scenarios/feel/`. The tuned fields are on the `Ren` object in
`Assets/_Project/Scenes/RenPreview.unity`; frame counts come from the sprite sheets
([0006](../Decisions/0006-ren-animation-and-thread-effects.md)).

### In the fight

What the feedback of 23 December 2026 changed in `AbandonedSector_Greybox.unity`. `RenPreview` keeps the values above.
Guilherme asked for the direction. The numbers are proposals until he has played them.

| What the player feels | Target | May drift | Comes from | Checked by | Status |
|---|---|---|---|---|---|
| Jab into cross (from the press) | 0.27 s | ±0.03 | `jab.flowFrame` | `feel/fight-combo` | proposed |
| Cross into kick | 0.21 s | ±0.03 | `cross.flowFrame`, `entryFrame` | `feel/fight-combo` | proposed |
| Kick into the next jab | 0.29 s | ±0.03 | `kick.flowFrame`, `entryFrame` | `feel/fight-combo` | proposed |
| Run start | 0.43 units in the first 0.2 s | ±0.06 | `runAcceleration` | `feel/fight-run` | proposed |
| Run stop | 0.14 units of slide | ±0.05 | `runBraking` | `feel/fight-run` | proposed |
| Landing | Running or attacking takes over at once | under 0.05 s | controller | `feel/fight-jump` | proposed |
| Run speed, jump height, jump air time | as above | as above | `RenConfig.asset` | `feel/fight-run`, `feel/fight-jump` | measured |

## Not checked yet

Things that shape the feel and that no scenario measures. Add a target when feedback touches one.

- How far the jump can be steered, and whether it should be cut short when the key is released
  (the GDD calls for variable height, coyote time and a jump buffer; the preview has none).
- How late in a move the next input is accepted (the combo queues a press made any time during a jab or cross).
- Whether hits, the teleport and the freeze read clearly on screen, and how they sound.

## Feedback log

Newest first. One line per piece of feedback: date, Guilherme's words, what changed, the target it produced.

| Date | Feedback | Change | Target |
|---|---|---|---|
| 23 Dec 2026 | "looks good for now" | Said after playing the fight with the new jump attacks, block, counter and improved Ren. Nothing changed. | None pinned: this accepts the fight as a first version, not each number. The numbers stay proposals until he says how one of them should feel. |
| 23 Dec 2026 | "There is room for improvement, specially jump attacks. Also when defending seems the sprites don't graciously capture a defensive move or a counter attack." | Three jump attacks: a kick angled down, a second press that somersaults into a heel drop, and down + attack for a dive that bounces off its target. A kick pressed on the way up slows the rise, a hit holds Ren up for the next press, and hits only count once the foot is there. Blocking raises a crossed-arm guard that holds until the blow, is driven down by it and throws it off. The counter is its own spinning back kick. A wrong key raises the guard too, but it does not hold. | None yet: numbers under "Jump attacks" and "Timed block" in `RenConfig.asset` are proposals until he has played them. Checked by `fight/air-combo`, `fight/air-dive`, `fight/air-dive-miss` and `fight/block-counter`. |
| 23 Dec 2026 | "I think maybe we can review Rey design and improve it? The enforcer is looking much better and more natural" | New proportions, cloth folds, colours and idle stance on Ren's model, and every clip rendered again. Hands and feet reach 0.01 to 0.05 units further when they hit. The hit areas already reached past them, except the dive's, which is 0.02 short of the boot, so none changed. | Art only, no numbers. |
| 23 Dec 2026 | "it is improved, but the forearm looks odd" | Corrected the right arm in the new moves: while the guard is held the forearm stays in front of his face instead of going into his neck, the parry ends with the fist at his ribs and the elbow behind it, and the jump attacks no longer start with the forearm folded backwards. | Art only, no numbers. |
| 23 Dec 2026 | "I think that the fighting needs more fluidity, and you when you land a punch, you don't become stiff, and your everything is more fluid and like close to each other instead of being separate actions. And also we need more movement, or maybe different sprites depending on what attacks hit you. Like if it hits you in the stomach or hits you in the head, the character movement should be a little bit different." | In the fight: each attack flows into the next, a run or a jump once it has landed (the combo went from 1.33 s to about 0.75 s). Ren steps into range and can move as he swings. Running starts and stops with a little weight, and landing no longer holds him. Both fighters have head, stomach and body reactions, and every hit of a combo shows one. The enforcer chains his jabs, gives ground, and breaks out of long combos. | "In the fight" table above. Waiting for him to play it. Whether the reactions read well: *not checked*. |
