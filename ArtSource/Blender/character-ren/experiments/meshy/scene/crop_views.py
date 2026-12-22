"""Split a turnaround sheet into one square image per full-body view, same scale and ground line.

blender -b --factory-startup -P crop_views.py -- <sheet.jpg> <out_dir>
Reads the sheet, writes PNGs. Never touches the sheet.
"""
import sys
from pathlib import Path

import bpy
import numpy as np

src, out_dir = sys.argv[sys.argv.index("--") + 1:][:2]
out_dir = Path(out_dir)
out_dir.mkdir(parents=True, exist_ok=True)
NAMES = ["front", "side", "back"]
SIZE = 1536

img = bpy.data.images.load(src)
w, h = img.size
a = np.empty(w * h * 4, dtype=np.float32)
img.pixels.foreach_get(a)
a = a.reshape(h, w, 4)[::-1].copy()  # rows top-down
rgb = a[..., :3]

corners = np.concatenate([rgb[:20, :20].reshape(-1, 3), rgb[:20, -20:].reshape(-1, 3),
                          rgb[-20:, :20].reshape(-1, 3), rgb[-20:, -20:].reshape(-1, 3)])
bg = np.median(corners, axis=0)
dist = np.abs(rgb - bg).max(axis=2)
chroma = rgb.max(axis=2) - rgb.min(axis=2)
lum = rgb.mean(axis=2)
strong = (dist > 0.30) | (chroma > 0.12)
print("size", w, h, "bg", np.round(bg * 255).astype(int))

cols = strong.sum(axis=0) >= 3
runs, start = [], None
for x in range(w):
    if cols[x] and start is None:
        start = x
    if start is not None and (not cols[x] or x == w - 1):
        end = x if not cols[x] else x + 1
        if runs and start - runs[-1][1] < 12:
            runs[-1][1] = end
        else:
            runs.append([start, end])
        start = None
runs = [r for r in runs if r[1] - r[0] > 30]
print("column runs", runs)
figs = runs[:3]

boxes = []
for x0, x1 in figs:
    rows = np.where(strong[:, x0:x1].sum(axis=1) >= 2)[0]
    boxes.append((x0, x1, int(rows[0]), int(rows[-1]) + 1))
print("boxes x0,x1,y0,y1", boxes)
top = min(b[2] for b in boxes)
bottom = max(b[3] for b in boxes)
height = bottom - top
side = int(round(height * 1.12))
pad_y = (side - height) // 2
print("top", top, "bottom", bottom, "height", height, "square", side)

for i, (x0, x1, y0, y1) in enumerate(boxes):
    left = 0 if i == 0 else (figs[i - 1][1] + x0) // 2
    right = (x1 + runs[i + 1][0]) // 2 if i + 1 < len(runs) else w
    band = rgb[:, left:right].copy()
    bdist, bchroma, blum = dist[:, left:right], chroma[:, left:right], lum[:, left:right]
    band[bdist < 0.06] = bg                      # exact flat background
    foot = np.zeros(band.shape[:2], dtype=bool)  # ground shadow lives only near the soles
    foot[bottom - int(height * 0.14):] = True
    band[foot & (bchroma < 0.08) & (blum > 0.55)] = bg

    canvas = np.empty((side, side, 4), dtype=np.float32)
    canvas[..., :3] = bg
    canvas[..., 3] = 1.0
    cx = (x0 + x1) // 2
    r0, r1 = max(0, top - pad_y), min(h, top - pad_y + side)
    c0 = cx - side // 2
    for xs in range(left, right):
        xd = xs - c0
        if 0 <= xd < side:
            canvas[r0 - (top - pad_y):r1 - (top - pad_y), xd, :3] = band[r0:r1, xs - left]

    out = bpy.data.images.new(f"ren_{NAMES[i]}", side, side, alpha=False)
    out.pixels.foreach_set(canvas[::-1].ravel())
    out.scale(SIZE, SIZE)
    out.filepath_raw = str(out_dir / f"ren_{NAMES[i]}.png")
    out.file_format = "PNG"
    out.save()
    print("wrote", out.filepath_raw, "figure px", x1 - x0, "x", y1 - y0)
