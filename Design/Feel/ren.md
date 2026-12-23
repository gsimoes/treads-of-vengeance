# Feel: Ren

How Ren should feel to control. See [README.md](README.md) for how targets are made and changed.

**Scope.** These numbers describe the `RenPreview` practice stage, which is where Ren's moveset
can be played today. When Ren gets a real controller, carry each target over deliberately: keep
it, or change it with a feedback log line.

The real controller now exists, in `AbandonedSector_Greybox.unity`, with its numbers in
`Assets/_Project/ScriptableObjects/RenConfig.asset`. It keeps the run, jump, landing and combo targets
below, checked by `feel/fight-run`, `feel/fight-jump` and `feel/fight-combo`. Threads are not in it yet.
It adds what the preview lacks, as starting values nobody has approved: letting go of jump early halves
the upward speed, a jump works up to 0.1 s after a ledge, and a jump press is remembered for 0.12 s
before landing and skips the landing recovery. An air attack ends when Ren lands.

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
| | *No feel feedback recorded yet.* | | |
