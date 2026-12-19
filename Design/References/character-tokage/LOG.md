# Visual Concept Log — Tokage (Playable Partner)

- **Design Doc:** [story-characters.md](../../Concepts/story-characters.md)
- **Art Pipeline:** Blender 3D-to-2D rendered stylized sprites + 2D illustrated dialogue portraits ([0002](../../Decisions/0002-combat-abilities-checkpoints-and-art-pipeline.md))
- **Canon Anchors:** Age **17** (younger, leaner, noticeably more agile than Ren); **street-smart and sly**; Koji's youngest brother raised on Courage by **Rui**; commands Rui's lower enforcers and guides Ren from the shadows before joining the playable crew after M1. Wears a **black shadow-like jacket** and **black scarf**; has a controllable **Komodo dragon / lizard tail** extending from his back for combat. **Dark emerald heatproof scales with a red glint** appear **strictly on his wrists only** (none on his face or the rest of his body).
- **Readability Constraint:** Must match **Ren's** exact cel-shaded anime art style ([ren-turnaround.jpg](../character-ren/approved/ren-turnaround.jpg)) while contrasting sharply with Ren's white/purple/crimson silhouette so mid-combat tag-switching (`Ren ↔ Tokage`) reads in a single frame.

---

## Iterations

### `v01` — [v01-sleek-shadow-jacket.jpg](iterations/v01-sleek-shadow-jacket.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Initial generation from Matheus's brief, style-matched to approved [Ren v04](../character-ren/approved/ren-turnaround.jpg)
- **Intent / Changes:**
  - **Sleek cropped black shadow-techwear jacket** + clean wrapped black scarf + strapped dark street-shinobi cargo pants + agile black boots.
  - Younger (17), leaner agile build; messy jet-black hair with subtle slate-green tint, sly street-smart smirk, sharp amber-gold eyes; completely clean face & neck.
  - **Dark emerald heatproof scales with crimson-red glint strictly on both wrists** (and along the muscular Komodo dragon tail emerging cleanly below the cropped jacket).
- **Notes / Feedback:**
  - Very clean silhouette for Blender rigging/animation (zero long-coat clipping with the prehensile Komodo tail) and ultra-sleek cyberpunk street-guide vibe.
- **Status:** `Superseded` *(Evolved into `v03` with dark teal hair & reduced wrist scales)*

### `v02` — [v02-flowing-shadow-coat.jpg](iterations/v02-flowing-shadow-coat.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Alternative shadow-cloak silhouette from Matheus's brief, style-matched to approved [Ren v04](../character-ren/approved/ren-turnaround.jpg)
- **Intent / Changes:**
  - **Split jagged-hem black shadow coat** + **tattered trailing black scarf** + tapered dark shinobi trousers with ankle wraps.
  - Keeps the exact 17yo lean agile build, sly smirk, clean face/neck, **dark emerald scales with red glint strictly on both wrists**, and Komodo dragon tail parting cleanly through the split coat back.
- **Notes / Feedback:**
  - Stronger mysterious "shadow-guide" silhouette with dynamic ragged coat/scarf movement in 2D sprites; darker, sharper visual contrast next to Ren's hoodie.
- **Status:** `Superseded` *(Evolved into `v04`; cropped `v03` jacket chosen as base for `v05`)*

### `v03` — [v03-cropped-dark-teal.jpg](iterations/v03-cropped-dark-teal.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Evolved from `v01` (cropped shadow-jacket silhouette) per Matheus's revision notes
- **Intent / Changes:**
  - Updated hair color to rich **dark teal**, drastically reduced wrist scales to subtle sparse marks on the outer wrists, and attempted a shorter/choppier haircut + Ellen Joe (*ZZZ*)–style thick-base tapering tail.
- **Notes / Feedback:**
  - Pass 1 nailed the **dark teal hair** palette and minimal wrist-scale footprint, though image-gen quota halted a second refinement pass before widening the tail base further or cropping the hair even shorter (also left wrist marks slightly too faint on the Side view).
- **Status:** `Exploring`

### `v04` — [v04-shadowcoat-dark-teal.jpg](iterations/v04-shadowcoat-dark-teal.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Evolved from `v02` (split shadow-coat silhouette) per Matheus's revision notes
- **Intent / Changes:**
  - Updated hair color to rich **dark teal**, reduced wrist scales to a small subtle dark-emerald patch on the outer wrists (consistent across Front, Side, and Back), and attempted a shorter/choppier layered cut + Ellen Joe (*ZZZ*)–style thick-base tapering tail.
- **Notes / Feedback:**
  - Pass 1 nailed the **dark teal hair** color and **subtle outer-wrist scale patch** (cleanly readable without looking like armor cuffs); image-gen quota hit before a second pass could push the tail root even thicker at the base and shorten the hair further.
  - **Review decision:** `v04`'s subtle outer-wrist scale patch is carried forward into `v05`, while `v03`'s cropped jacket silhouette is selected as the `v05` base.
- **Status:** `Exploring`

---

## Next Iteration Plan (`v05` — Pending Image-Gen Quota Refresh)
- **Base silhouette:** `v03` (cropped black shadow-techwear jacket, wrapped black scarf, strapped cargo pants, agile boots)
- **Wrist scales:** `v04`'s small, understated dark-emerald/crimson-glint outer-wrist patch (consistent across Front, Side, and Back)
- **Hair:** Keep `v03`/`v04`'s rich **dark teal** shade, cut **noticeably shorter, choppier, and tousled/layered** around the sides and nape
- **Tail:** Much **thicker, broader root at the base** slowly and smoothly tapering to a sleek tip (Ellen Joe *ZZZ* taper silhouette)
