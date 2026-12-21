# Visual Concept Log — Tokage (Playable Partner)

- **Design Doc:** [story-characters.md](../../Concepts/story-characters.md)
- **Art Pipeline:** Lush hand-painted 2D living-illustration aesthetic—Blender 3D-to-2D painterly NPR sprites (`512×512` @ `256 PPU` + `_n.png` normal maps) + hand-painted 2D illustrated dialogue portraits ([0005](../../Decisions/0005-painterly-living-illustration-art-direction.md))
- **Canon Anchors:** Age **17** (younger, leaner, noticeably more agile than Ren); **street-smart and sly**; Koji's youngest brother raised on Courage by **Rui**; commands Rui's lower enforcers and guides Ren from the shadows before joining the playable crew after M1. Wears a **black shadow-like jacket** and **black scarf**; has a controllable **Komodo dragon / lizard tail** extending from his back for combat. **Dark emerald heatproof scales with a red glint** appear **strictly on his wrists only** (none on his face or the rest of his body).
- **Readability Constraint:** Must match **Ren's** lush hand-painted living-illustration anime art style ([ren-turnaround.jpg](../character-ren/approved/ren-turnaround.jpg)) while contrasting sharply with Ren's white/purple/crimson silhouette so mid-combat tag-switching (`Ren ↔ Tokage`) reads in a single frame.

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
- **Status:** `Superseded` *(Cropped jacket base carried forward into `v05`)*

### `v04` — [v04-shadowcoat-dark-teal.jpg](iterations/v04-shadowcoat-dark-teal.jpg)
- **Date:** 2026-12-19
- **Source / Base:** Evolved from `v02` (split shadow-coat silhouette) per Matheus's revision notes
- **Intent / Changes:**
  - Updated hair color to rich **dark teal**, reduced wrist scales to a small subtle dark-emerald patch on the outer wrists (consistent across Front, Side, and Back), and attempted a shorter/choppier layered cut + Ellen Joe (*ZZZ*)–style thick-base tapering tail.
- **Notes / Feedback:**
  - Pass 1 nailed the **dark teal hair** color and **subtle outer-wrist scale patch** (cleanly readable without looking like armor cuffs); image-gen quota hit before a second pass could push the tail root even thicker at the base and shorten the hair further.
  - **Review decision:** `v04`'s subtle outer-wrist scale patch is carried forward into `v05`, while `v03`'s cropped jacket silhouette is selected as the `v05` base.
- **Status:** `Superseded` *(Subtle outer-wrist scale patch carried forward into `v05`)*

### `v05` — [v05-painterly-ellen-tail.jpg](iterations/v05-painterly-ellen-tail.jpg)
- **Date:** 2026-12-20
- **Source / Base:** Fresh painterly turnaround combining `v03` cropped shadow jacket + `v04` subtle outer-wrist scales + Matheus's hair/tail revisions, aligned to the new [0005](../../Decisions/0005-painterly-living-illustration-art-direction.md) **lush hand-painted 2D living-illustration** art direction (`ren_lighting.png`).
- **Intent / Changes:**
  - **Tail (Ellen Joe *ZZZ* taper silhouette):** Significantly thicker, broader Komodo dragon tail root emerging cleanly below the cropped black jacket and tapering smoothly to a sleek agile tip (dark obsidian-emerald scales with warm crimson-red dorsal glints).
  - **Hair:** Noticeably **shorter, choppier, tousled layered dark-teal hair** cropped cleanly around the ears and tapered nape.
  - **Wrist Scales:** Small, subtle, understated outer-wrist dark-emerald/red-glint patches consistent across Front, Side, and Back (100% clean human skin on face, neck, and hands).
  - **Art Direction (`0005`):** Lush hand-painted gouache brushwork, deep chromatic indigo-plum ink linework, hue-shifted shadows, and a rich painted 2D dialogue portrait bust.
- **Notes / Feedback:**
  - Approved as Tokage's canonical design and promoted to [approved/tokage-turnaround.jpg](approved/tokage-turnaround.jpg).
  - Strict anatomical, height, and ground-line alignment across Front, Side, and Back views—ready for Blender painterly NPR modeling (`512×512 @ 256 PPU`, `~320–344 px` standing height) and 2D dialogue portraits.
- **Status:** `Approved`

---

## Locked Production Spec (Blender & 2D Portraits)
- **Canonical Ref:** [approved/tokage-turnaround.jpg](approved/tokage-turnaround.jpg)
- **Art Style:** Lush hand-painted 2D living illustration ([0005](../../Decisions/0005-painterly-living-illustration-art-direction.md)) — gouache brushwork, deep chromatic indigo-plum linework, paired tangent-space `_n.png` normal maps.
- **Silhouette & Proportions:** Lean, agile 17-year-old build (shorter & slimmer than Ren: `~320–344 px` inside `512×512` cell @ `256 PPU`); cropped black shadow-techwear jacket leaving full clearance for his tail root; slim strapped cargo-shinobi trousers and agile laced black parkour boots.
- **Locked Palette & Anchors:**
  - Hair: **Short, choppy, tousled layered dark teal** (cropped clean around ears & tapered short nape)
  - Eyes & Expression: Sharp **amber-gold eyes**, street-smart sly half-smirk; **100% clean unscaled skin on face, neck, and hands**
  - Scarf & Jacket: Wrapped **black scarf** with trailing back tail + cropped matte obsidian-black shadow-techwear jacket over dark charcoal shirt
  - Wrist Scales (**strictly wrists only**): Small, subtle, sparse **dark emerald hardened scale patch with faint crimson-red glint** tucked neatly on the **outer edges of both wrists only**
  - Tail: **Heavy, broad Ellen Joe (*ZZZ*)–style thick-root Komodo dragon tail** emerging cleanly from his lower back beneath the cropped jacket and tapering smoothly to a sleek agile tip; dark obsidian-emerald scales with subtle warm crimson-red dorsal glints
