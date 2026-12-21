---
name: feel-feedback
description: Turn feedback about how the game feels into a recorded target and a scenario that checks it. Use when Guilherme says how something feels or should feel (floaty, sluggish, too slow, snappier, heavier, should hit sooner), asks to retune a speed, height or timing, or approves the current feel.
---

# Feel feedback

Feel is judged by playing and Guilherme makes the call. Your job is to make each call stick.
Read `Design/Feel/README.md` before doing anything, then follow it.

1. Write his words in the feedback log of the matching file in `Design/Feel/` first.
2. Find the number behind the words by playing the `feel/` scenario and reading its timeline.
   If more than one number could explain it, ask which he means.
3. Change the tuned field, never a constant in code, and let him play it. Repeat until he says it is right.
4. Record the approved number and tolerance in the targets table, with the status `approved`.
5. Add or update the `expect` in `Playtests/scenarios/feel/`, with a `note` pointing to the file.
6. `python Tools/playtest.py run "feel/*"`, then finish the log line.

A failing `feel/` scenario means the game drifted. Restore the game; never edit the target to match.
