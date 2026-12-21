---
name: playtest
description: Play Threads of Vengeance headless, read the run, and fix what it shows. Use when asked to playtest, test or verify the game, check a change works, find or fix bugs by playing, review playtest output or logs, add or edit a scenario, or improve the playtest loop itself.
---

# Playtest

The procedure lives in one place so every agent follows the same one. Read
`Playtests/README.md` before doing anything, then follow it.

1. `python Tools/playtest.py run` plays every scenario. Add names or patterns to play some.
   It starts Unity, which cannot work inside a sandboxed terminal. If your commands run in a
   sandbox, run this one outside it, asking for that permission if you need to.
2. Read the verdict it prints, then `.playtest/runs/<time>/summary.json`. Open a scenario's
   `events.jsonl` and `shots/` only when the summary is not enough.
3. For each failure decide: the game is wrong, the scenario is wrong, or the loop is wrong.
   Fix that one. Never weaken a check to make a run pass.
4. Bugs you may fix on your own, on a `fix/...` branch, with a scenario that fails without the fix.
   Design and feel changes you propose instead (`Design/Concepts/` or a GitHub issue).
5. `python Tools/playtest.py check` must pass before a pull request.
6. Anything you found and did not fix: `gh issue create --label playtest` (`loop` for the tooling).
7. Leave the loop better than you found it: see "Improve the loop" in `Playtests/README.md`.
