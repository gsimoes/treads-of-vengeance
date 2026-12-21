---
name: design-concept
description: Turn a rough game idea (ability, enemy, area, boss, item, mechanic, story beat) into a concept doc in Design/Concepts/. Use when asked to sketch, pitch, or write up a design concept.
---

# Design concept

1. Read `Design/GDD.md` and list `Design/Concepts/` so the new concept fits what exists
   and doesn't duplicate one.
2. Copy `Design/Concepts/_TEMPLATE.md` to `Design/Concepts/<type>-<kebab-name>.md`
   (types: `ability`, `enemy`, `boss`, `area`, `item`, `mechanic`, `story`, `art`).
3. Fill every section. Keep it to one page. Where the idea is vague, propose a concrete
   answer and mark it `(proposal)` rather than leaving blanks.
4. For metroidvania fit, always answer: what does this **gate or unlock**, where does the
   player **first meet it**, and how does it **change backtracking**?
5. Set `Status: Draft`. Add a row to the index table in `Design/Concepts/README.md`.
6. If reference images are provided, save them under `Design/References/<concept-name>/`
   and link them.
7. Don't write code or touch `Game/` in this step. Implementation comes after the concept
   is accepted and logged in `Design/Decisions/`.
