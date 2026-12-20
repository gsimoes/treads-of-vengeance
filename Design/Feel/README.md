# Feel

How the game should feel to play, written as numbers that a playtest can check.

Feel is judged by playing, and Guilherme makes the call. The trouble with a call made by hand is
that it is forgotten: the jump that felt right in December is retuned by accident in March, and
nobody notices until it feels wrong again. So every call is written down here once, with the
number that produced it, and a scenario in `Playtests/scenarios/feel/` fails if the game drifts.
After that, every later change is held to the same feel without anyone having to remember it.

## One file per character or system

Each file, such as [ren.md](ren.md), has two parts:

- **Targets.** A table of what a player feels, the number for it, how far it may drift, and the
  scenario that checks it.
- **Feedback log.** Every piece of feel feedback, newest first: the date, what was said in
  Guilherme's words, what was changed, and the target it produced.

## Turning feedback into a target

When Guilherme says how something feels ("the jump is floaty", "the jab should hit sooner"):

1. **Write it down first.** Add a line to that file's feedback log with the date and his words,
   before changing anything.
2. **Find the number behind it.** Play the scenario and read the timeline to see what the game
   does now. "Floaty" usually means air time; "sluggish" usually means the delay between the key
   press and the move. If more than one number could explain it, ask which he means.
3. **Change the game** and let him play it. Repeat until he says it is right.
4. **Record the number he approved** in the targets table, with a tolerance tight enough to catch
   a change he would notice and loose enough to survive an unrelated one.
5. **Check it.** Add or update the `expect` in the matching `feel/` scenario, with a `note` that
   points back to the file. Run `python Tools/playtest.py run "feel/*"`.
6. **Finish the log line** with what changed and which target it produced.

All six land in one pull request, so the reason, the number and the check stay together.

## Rules

- A target changes only because of feedback, and the log says which.
- A failing `feel/` scenario means the game drifted. Restore the game. Do not edit the target.
- A tuned number lives in a `[SerializeField]` field or a `ScriptableObject`, never in code, so
  retuning is a one-line change that the scenario then confirms.
- A target with the status *measured* was read off the game and has not been approved as feel.
  It still guards against accidents. It becomes *approved* when Guilherme has played it and said so.
- What cannot be measured yet (how a hit sounds, whether an animation reads) still gets a log
  line, marked *not checked*, so it is not lost.
