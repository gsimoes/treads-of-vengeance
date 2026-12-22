"""Stage 1 look test: the Meshy Ren through the existing painterly sprite stage, beside the current Ren.

blender -b --factory-startup <scratch copy of ren.blend> -P stage1_look.py -- <ren.fbx> <out_dir> <repo Tools dir>

Works on a scratch copy only. Saves that copy with the Meshy Ren added in its own collection.
"""
import math
import sys
from pathlib import Path

import bpy
import imbuf
import numpy as np
from mathutils import Matrix, Vector

args = sys.argv[sys.argv.index("--") + 1:]
FBX, OUT, TOOLS = Path(args[0]), Path(args[1]), Path(args[2])
OUT.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(TOOLS))
import render_sprites as rs  # noqa: E402  (the repo's exporter: same passes, same checks)

HIRES = 3
BG = np.array([118, 122, 150], dtype=np.uint8)

scene = next(s for s in bpy.data.scenes if s.get("sprite_actions"))
if bpy.context.scene != scene and bpy.context.window:
    bpy.context.window.scene = scene
assert bpy.context.scene == scene, "sprite stage is not the active scene"
rs.check_stage(scene, 20)
rig = scene.objects["Ren"]
tmp = OUT / "_frame.png"
normal_mat = rs.build_normal_override_material()
comp_tree = scene.compositing_node_group
ink_nodes = [n for n in comp_tree.nodes if n.type == "DILATEERODE"] if comp_tree else []


def render_rgba():
    bpy.ops.render.render()
    bpy.data.images["Render Result"].save_render(str(tmp), scene=scene)
    im = imbuf.load(str(tmp))
    with im.with_buffer() as buf:
        return np.array(buf)  # bottom-up RGBA8


def render_normal(alpha):
    vl = scene.view_layers[0]
    saved = rs.toggle_inverted_hulls(scene, False)
    vt, comp = scene.view_settings.view_transform, scene.render.use_compositing
    try:
        vl.material_override = normal_mat
        scene.render.use_compositing = False
        scene.view_settings.view_transform = "Raw"
        n = render_rgba()
    finally:
        vl.material_override = None
        scene.render.use_compositing = comp
        scene.view_settings.view_transform = vt
        rs.restore_modifiers(saved)
    return rs.dilate_normals_and_fill(n, alpha, radius=5)


def render_hires():
    r = scene.render
    sizes = [n.inputs["Size"].default_value for n in ink_nodes]
    r.resolution_x = r.resolution_y = rs.CELL * HIRES
    for n, s in zip(ink_nodes, sizes):
        n.inputs["Size"].default_value = s * HIRES  # keep the ink contour the same relative width
    try:
        return render_rgba()
    finally:
        r.resolution_x = r.resolution_y = rs.CELL
        for n, s in zip(ink_nodes, sizes):
            n.inputs["Size"].default_value = s


def three(label):
    a = render_rgba()
    n = render_normal(a[:, :, 3])
    hi = render_hires()
    ys, xs = np.nonzero(a[:, :, 3] > 16)
    print(f"{label}: sprite covers x[{xs.min()},{xs.max()}] y[{ys.min()},{ys.max()}] "
          f"-> {ys.max() - ys.min() + 1} px tall", flush=True)
    return a, n, hi


# ---------------------------------------------------------------- current Ren, idle frame 1
action = bpy.data.actions["idle"]
anim = rig.animation_data_create()
anim.use_nla = False
anim.action = action
anim.action_slot = action.slots[0]
scene.frame_set(1)
bpy.context.view_layer.update()


def yaw_of(name):
    pb, rest = rig.pose.bones[name], rig.data.bones[name].matrix_local
    d = (pb.matrix @ rest.inverted()).to_3x3() @ Vector((1, 0, 0))
    return math.atan2(d.y, d.x)


yaws = {b: round(math.degrees(yaw_of(b)), 1) for b in ("hips", "spine", "chest", "head")}
print("idle frame 1 yaw (deg, negative = toward camera):", yaws)
YAW = yaw_of("chest")

deps = bpy.context.evaluated_depsgraph_get()
zs = []
for o in scene.objects:
    if o.type == "MESH" and any(m.type == "ARMATURE" for m in o.modifiers):
        ev = o.evaluated_get(deps)
        m = ev.to_mesh()
        if len(m.vertices):
            c = np.empty(len(m.vertices) * 3, dtype=np.float32)
            m.vertices.foreach_get("co", c)
            w = c.reshape(-1, 3) @ np.array(ev.matrix_world.to_3x3()).T + np.array(ev.matrix_world.translation)
            zs.append((w[:, 2].min(), w[:, 2].max()))
        ev.to_mesh_clear()
cur_lo, cur_hi = min(z[0] for z in zs), max(z[1] for z in zs)
print(f"current Ren at idle f1: z[{cur_lo:.3f},{cur_hi:.3f}]")

cur = three("current")
current_meshes = [o for o in scene.objects if o.type == "MESH"]

# ---------------------------------------------------------------- import the Meshy mesh
before = set(bpy.data.objects)
bpy.ops.wm.fbx_import(filepath=str(FBX))
new = [o for o in bpy.data.objects if o not in before]
ob = next(o for o in new if o.type == "MESH")
col = bpy.data.collections.new("09   /   Meshy Ren   •   experiment")
scene.collection.children.link(col)
for c in list(ob.users_collection):
    c.objects.unlink(ob)
col.objects.link(ob)
for o in new:
    if o is not ob:
        bpy.data.objects.remove(o)
ob.name = "Meshy Ren"
me = ob.data
me.name = "Meshy Ren"
me.transform(ob.matrix_world)
ob.matrix_world = Matrix.Identity(4)

nv = len(me.vertices)
co = np.empty(nv * 3, dtype=np.float32)
me.vertices.foreach_get("co", co)
co = co.reshape(-1, 3)
zmin, zmax = float(co[:, 2].min()), float(co[:, 2].max())
H0 = zmax - zmin
zn_v = (co[:, 2] - zmin) / H0
feet_y = co[zn_v < 0.05, 1].mean()
hips = co[(zn_v > 0.45) & (zn_v < 0.55) & (np.abs(co[:, 0]) < 0.25 * H0 / 2)]
cx, cy = float(hips[:, 0].mean()), float(hips[:, 1].mean())
faces_neg_y = feet_y < cy  # toes are ahead of the hips
print(f"meshy: height {H0:.3f}, hips centre ({cx:+.3f},{cy:+.3f}), faces {'-Y' if faces_neg_y else '+Y'}")
RIGHT = -1.0 if faces_neg_y else 1.0  # sign of X on his right-hand side
FWD = -1.0 if faces_neg_y else 1.0    # sign of Y in front of him

# ---------------------------------------------------------------- texel positions (UV raster)
src_mat = me.materials[0]
base = next(l.from_node.image for l in src_mat.node_tree.links
            if l.to_socket.name == "Base Color" and l.from_node.type == "TEX_IMAGE")
R = base.size[0]
assert base.size[0] == base.size[1]
tex = np.empty(R * R * 4, dtype=np.float32)
base.pixels.foreach_get(tex)
srgb = tex.reshape(R, R, 4)[..., :3]

npoly, nloop = len(me.polygons), len(me.loops)
uv = np.empty(nloop * 2, dtype=np.float32)
me.uv_layers.active.data.foreach_get("uv", uv)
uv = uv.reshape(-1, 2)
lv = np.empty(nloop, dtype=np.int32)
me.loops.foreach_get("vertex_index", lv)
ls = np.empty(npoly, dtype=np.int32)
lt = np.empty(npoly, dtype=np.int32)
me.polygons.foreach_get("loop_start", ls)
me.polygons.foreach_get("loop_total", lt)
pc = np.add.reduceat(co[lv], ls, axis=0) / lt[:, None]
x0 = np.clip(np.floor(np.minimum.reduceat(uv[:, 0], ls) * R).astype(int), 0, R - 1)
x1 = np.clip(np.ceil(np.maximum.reduceat(uv[:, 0], ls) * R).astype(int) + 1, 1, R)
y0 = np.clip(np.floor(np.minimum.reduceat(uv[:, 1], ls) * R).astype(int), 0, R - 1)
y1 = np.clip(np.ceil(np.maximum.reduceat(uv[:, 1], ls) * R).astype(int) + 1, 1, R)
P = np.zeros((R, R, 3), dtype=np.float32)
cov = np.zeros((R, R), dtype=bool)
for i in np.argsort(-((x1 - x0) * (y1 - y0))):  # small faces last, so they win their own texels
    P[y0[i]:y1[i], x0[i]:x1[i]] = pc[i]
    cov[y0[i]:y1[i], x0[i]:x1[i]] = True
side = P[..., 0] * RIGHT          # > 0 on his right
front = (P[..., 1] - cy) * FWD    # > 0 in front of the hips
zn = (P[..., 2] - zmin) / H0
print(f"uv raster: {cov.mean() * 100:.0f}% of texels covered")

# ---------------------------------------------------------------- classify texels by colour
lin = np.where(srgb <= 0.04045, srgb / 12.92, ((srgb + 0.055) / 1.055) ** 2.4).astype(np.float32)
mx, mn = srgb.max(-1), srgb.min(-1)
sat = (mx - mn) / np.maximum(mx, 1e-4)
lum = lin @ np.array([0.2126, 0.7152, 0.0722], dtype=np.float32)
GENERIC, HAIR, SKIN, PURPLE, LIME, CRIMSON, TEAL, IRIS, BOOT, KNEE = range(10)
protos = np.array([(252, 220, 185), (135, 45, 190), (130, 250, 40), (165, 15, 50), (30, 90, 115),
                   (205, 125, 45)], dtype=np.float32)
protos /= np.linalg.norm(protos, axis=1, keepdims=True)
unit = srgb / np.maximum(np.linalg.norm(srgb, axis=-1, keepdims=True), 1e-4)
chrom = (unit @ protos.T).argmax(-1).astype(np.uint8) + SKIN
ach = sat < 0.20
cls = np.where(ach, GENERIC, chrom).astype(np.uint8)
cls[ach & (lum > 0.45)] = HAIR
dark = ach & (lum <= 0.45)
cls[dark & (zn < 0.135)] = BOOT
cls[dark & (zn > 0.18) & (zn < 0.38)] = KNEE
amber = cls == IRIS
eye = amber & (zn > 0.865) & (zn < 0.935) & (sat > 0.60) & (front > 0)
cls[amber & ~eye] = SKIN


def grow(mask, n):
    for _ in range(n):
        g = mask.copy()
        g[1:] |= mask[:-1]
        g[:-1] |= mask[1:]
        g[:, 1:] |= mask[:, :-1]
        g[:, :-1] |= mask[:, 1:]
        mask = g
    return mask


# Meshy drew a grey line down the middle of the stripe: close the lime band over it.
lime = cls == LIME
closed = ~grow(~grow(lime, 14), 14)
fill = closed & ~lime & (side > 0.08)
cls[fill] = LIME
# Canon: one stripe, on his right. Meshy mirrored it onto the left sleeve.
wrong = (cls == LIME) & (side < -0.02)
cls[wrong] = PURPLE
print(f"texture fixes: stripe centre filled {int(fill.sum())} texels, left-sleeve stripe removed {int(wrong.sum())}, "
      f"iris recoloured {int(eye.sum())}")
names = ["generic", "hair", "skin", "purple", "lime", "crimson", "teal", "iris", "boot", "knee"]
print("classes (% of covered):", {n: round(float(((cls == i) & cov).sum() / cov.sum() * 100), 1)
                                   for i, n in enumerate(names)})

# ---------------------------------------------------------------- the locked colour stops, per class
by_name = {" ".join(m.name.split()): m for m in bpy.data.materials}
STOP_KEYS = ("Deep Shadow", "Shadow", "Midtone", "Highlight")


def locked(name):
    g = next(n for n in by_name[name].node_tree.nodes if n.type == "GROUP")
    return np.array([g.inputs[k].default_value[:3] for k in STOP_KEYS], dtype=np.float32)


def derived(c):
    c = np.asarray(c, dtype=np.float32)
    return np.stack([c * (0.12, 0.14, 0.24), c * (0.36, 0.38, 0.52), c, c ** 0.6]).astype(np.float32)


iris_mat = by_name.get("Gouache / Iris | claret")
iris_col = next(n for n in iris_mat.node_tree.nodes if n.type == "EMISSION").inputs["Color"].default_value[:3]
STOPS = {HAIR: locked("Locks / cool silver"), SKIN: locked("Skin / warm"), PURPLE: locked("Hoodie / violet"),
         LIME: locked("Right / lime tape"), CRIMSON: locked("Cargo / oxblood"), TEAL: locked("Cargo / petrol"),
         BOOT: locked("Boot / charcoal"), KNEE: locked("Cargo / torn inset"), IRIS: derived(iris_col)}
# Painted lines and folds survive as a brightness ratio against the class's own flat colour.
RANGE = {HAIR: (0.70, 1.05), SKIN: (0.40, 1.08), PURPLE: (0.35, 1.10), LIME: (1.0, 1.0), CRIMSON: (0.35, 1.10),
         TEAL: (0.50, 1.10), BOOT: (0.35, 1.60), KNEE: (0.60, 1.30), IRIS: (0.25, 1.20)}
maps = [np.zeros((R, R, 3), dtype=np.float32) for _ in range(4)]
for cid, st in STOPS.items():
    m = cls == cid
    if not m.any():
        continue
    ref = float(np.median(lum[m & cov])) if (m & cov).any() else 1.0
    lo, hi = RANGE[cid]
    ratio = np.clip(lum[m] / max(ref, 1e-4), lo, hi)[:, None]
    for k in range(4):
        maps[k][m] = st[k][None, :] * ratio
g = cls == GENERIC
gen = derived(lin[g])
for k in range(4):
    maps[k][g] = gen[k]


def soften(a):  # 3x3 box: anti-aliases the class borders
    p = np.pad(a, ((1, 1), (1, 1), (0, 0)), mode="edge")
    return sum(p[dy:dy + R, dx:dx + R] for dy in range(3) for dx in range(3)) / 9.0


stop_images = []
for key, a in zip(STOP_KEYS, maps):
    img = bpy.data.images.new(f"Meshy Ren   /   {key}", R, R, alpha=False, float_buffer=True, is_data=True)
    rgba = np.ones((R, R, 4), dtype=np.float32)
    rgba[..., :3] = soften(a)
    img.pixels.foreach_set(rgba.ravel())
    img.pack()
    stop_images.append(img)

# ---------------------------------------------------------------- fit to the sprite stage
TARGET_H = cur_hi - cur_lo
turn = math.pi / 2 if faces_neg_y else -math.pi / 2
M = (Matrix.Translation((0, 0, cur_lo)) @ Matrix.Rotation(YAW, 4, "Z") @ Matrix.Rotation(turn, 4, "Z")
     @ Matrix.Scale(TARGET_H / H0, 4) @ Matrix.Translation((-cx, -cy, -zmin)))
me.transform(M)
me.vertices.foreach_get("co", co.reshape(-1))
attr = me.attributes.new("rest_position", "FLOAT_VECTOR", "POINT")
attr.data.foreach_set("vector", co.reshape(-1))
me.polygons.foreach_set("use_smooth", np.ones(npoly, dtype=bool))
me.update()
print(f"staged: x[{co[:, 0].min():+.3f},{co[:, 0].max():+.3f}] y[{co[:, 1].min():+.3f},{co[:, 1].max():+.3f}] "
      f"z[{co[:, 2].min():+.3f},{co[:, 2].max():+.3f}], scale {TARGET_H / H0:.4f}, yaw {math.degrees(YAW):.1f} deg")

# ---------------------------------------------------------------- painterly material fed by the stop maps
mat = bpy.data.materials.new("Meshy Ren   /   painterly from base colour")
nt = mat.node_tree
nt.nodes.clear()
outn = nt.nodes.new("ShaderNodeOutputMaterial")
core = nt.nodes.new("ShaderNodeGroup")
core.node_tree = bpy.data.node_groups["TOV_Painterly_Core"]
for key, img in zip(STOP_KEYS, stop_images):
    t = nt.nodes.new("ShaderNodeTexImage")
    t.image = img
    t.label = key
    nt.links.new(t.outputs["Color"], core.inputs[key])
# Middle of the existing fabric and skin settings.
for key, v in {"Brush Scale": 36.0, "Brush Stretch": (1.0, 1.0, 0.26), "Brush Strength": 0.23,
               "Pigment Variation": 0.38, "Canvas Grain": 0.15, "AO Strength": 0.62, "Crevice Ink": 0.50,
               "Shadow Shift": 0.0, "Bump Strength": 0.15, "Key Rim Strength": 0.42,
               "Back Rim Strength": 0.30}.items():
    core.inputs[key].default_value = v
nt.links.new(core.outputs["Shader"], outn.inputs["Surface"])
ref_mat = by_name["Hoodie / violet"]
mat.surface_render_method = ref_mat.surface_render_method
mat.use_backface_culling = ref_mat.use_backface_culling
me.materials.clear()
me.materials.append(mat)
me.materials.append(by_name["MASTER / Ink • inverted hull"])
hull = ob.modifiers.new("Ink   /   inverted hull", "SOLIDIFY")
hull.thickness = 0.0051
hull.offset = 1.0
hull.use_flip_normals = True
hull.use_rim = False
hull.material_offset = 1

# ---------------------------------------------------------------- render the Meshy Ren alone
hidden = [(o, o.hide_render) for o in current_meshes]
for o in current_meshes:
    o.hide_render = True
new_ = three("meshy")


# ---------------------------------------------------------------- sheets
def over(rgba):
    bg = np.empty(rgba.shape[:2] + (3,), dtype=np.uint8)
    bg[:] = BG
    return rs.composite_over(bg, rgba)


def up(a, k):
    return np.repeat(np.repeat(a, k, axis=0), k, axis=1)


def save(name, rgb):
    out = np.empty(rgb.shape[:2] + (4,), dtype=np.uint8)
    out[..., :3] = rgb
    out[..., 3] = 255
    imbuf.write(rs.image_from_pixels(out), filepath=str(OUT / name))
    print("wrote", OUT / name, rgb.shape[1], "x", rgb.shape[0], flush=True)


C = rs.CELL
gap = np.empty((C, 8, 3), dtype=np.uint8)
gap[:] = (20, 19, 30)
albedo_row = np.concatenate([over(cur[0]), gap, over(new_[0])], axis=1)
normal_row = np.concatenate([cur[1][..., :3], gap, new_[1][..., :3]], axis=1)
save("stage1_sprite_size.png", up(np.concatenate([normal_row, albedo_row], axis=0), 2))  # bottom-up: albedo on top

big_gap = np.empty((C * HIRES, 12, 3), dtype=np.uint8)
big_gap[:] = (20, 19, 30)
save("stage1_enlarged.png", np.concatenate([over(cur[2]), big_gap, over(new_[2])], axis=1))

px = rs.PPU * HIRES  # pixels per unit in the enlarged render
base_y = rs.PIVOT[1] * HIRES


def crop(img, z0, z1, xc, half):
    r0, r1 = int(base_y + z0 * px), int(base_y + z1 * px)
    c0 = int(C * HIRES / 2 + (xc - half) * px)
    c1 = int(C * HIRES / 2 + (xc + half) * px)
    return over(img[r0:r1, c0:c1])


for name, (z0, z1, xc, half) in {"head": (1.02, 1.52, 0.0, 0.30), "torso": (0.55, 1.15, 0.0, 0.36),
                                 "legs": (0.0, 0.72, 0.02, 0.36)}.items():
    a, b = crop(cur[2], z0, z1, xc, half), crop(new_[2], z0, z1, xc, half)
    g = np.empty((a.shape[0], 8, 3), dtype=np.uint8)
    g[:] = (20, 19, 30)
    save(f"stage1_detail_{name}.png", up(np.concatenate([a, g, b], axis=1), 2))

tmp.unlink(missing_ok=True)
bpy.ops.wm.save_mainfile()
print("saved", bpy.data.filepath)
