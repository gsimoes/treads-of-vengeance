"""Render painterly 512x512 sprite Actions + normal maps with Blender 5.3.

From the repository root, with Blender on PATH:
    blender -b --factory-startup ArtSource/Blender/character-ren/ren.blend \
        --python-exit-code 1 -P Tools/render_sprites.py -- \
        --preview ArtSource/Blender/character-ren/ren_actions.png

Exports paired horizontal sprite strips for Unity URP 2D (256 PPU, Bilinear):
    Game/Assets/_Project/Art/Characters/<Char>/<prefix>_<action>.png
    Game/Assets/_Project/Art/Characters/<Char>/<prefix>_<action>_n.png

The scene stores sprite_armature, sprite_prefix and a space-separated sprite_actions
list. Override these with --armature, --prefix and --actions. Actions have one
object slot and an inclusive frame range. Looping Actions omit a duplicate end pose.
This runs in a disposable background session and never saves the open .blend.
"""

import argparse
from pathlib import Path
import re
import sys
from tempfile import TemporaryDirectory

import blf
import bpy
import imbuf
import numpy as np
from bpy_extras.object_utils import world_to_camera_view
from mathutils import Vector


ROOT = Path(__file__).resolve().parents[1]
CHARACTERS = ROOT / "Game/Assets/_Project/Art/Characters"
CELL = 512
PPU = 256
PIVOT = (256, 24)  # normalized (0.5, 0.046875) -> 24 px above cell bottom
NEUTRAL_NORMAL = np.array([128, 128, 255], dtype=np.uint8)


def options(scene):
    parser = argparse.ArgumentParser(
        description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter
    )
    parser.add_argument("--armature", default=scene.get("sprite_armature"))
    parser.add_argument("--prefix", default=scene.get("sprite_prefix"))
    parser.add_argument("--actions", nargs="+", default=scene.get("sprite_actions", "").split())
    parser.add_argument("--output-dir", type=Path, help="Default is the character's Unity art directory")
    parser.add_argument("--preview", type=Path, help="Also write a labeled PNG contact sheet outside Unity")
    parser.add_argument("--samples", type=int, default=24, help="Eevee render samples (default: 24)")
    parser.add_argument("--fps", type=int, choices=(12, 24), default=scene.render.fps,
                        help="Default is the native scene rate. Alternate rates go beside the .blend.")
    parser.add_argument("--no-normals", action="store_true", help="Skip paired _n.png normal map export")
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
    if not args.armature or not args.prefix or not args.actions:
        parser.error("Set the sprite scene properties or supply --armature, --prefix and --actions")
    for name in [args.prefix, *args.actions]:
        if not re.fullmatch(r"[A-Za-z0-9_-]+", name):
            parser.error(f"Invalid sprite file component {name!r}")
    if len(set(args.actions)) != len(args.actions):
        parser.error("Duplicate Action names")
    if args.preview and args.preview.suffix.lower() != ".png":
        parser.error("--preview requires a PNG path")
    if args.samples < 1:
        parser.error("--samples must be >= 1")
    if args.output_dir is None:
        args.output_dir = (CHARACTERS / args.prefix.capitalize() if args.fps == scene.render.fps
                           else Path(bpy.data.filepath).parent / f"{args.fps}fps")
    return args


def check_stage(scene, samples):
    render = scene.render
    camera = scene.camera
    if (
        not camera
        or camera.data.type != "ORTHO"
        or camera.data.ortho_scale != 2
        or render.engine != "BLENDER_EEVEE"
        or render.fps_base != 1 or render.fps not in (12, 24)
        or render.pixel_aspect_x != render.pixel_aspect_y
    ):
        raise ValueError("Expected the 2-unit orthographic Eevee stage, square pixels and 12 or 24 fps")
    render.resolution_x = render.resolution_y = CELL
    render.resolution_percentage = 100
    # World origin is the pivot. +X and +Z must each project to exactly 256 pixels.
    for point, offset in [((0, 0, 0), (0, 0)), ((1, 0, 0), (PPU, 0)), ((0, 0, 1), (0, PPU))]:
        position = world_to_camera_view(scene, camera, Vector(point))
        if not np.allclose(np.array(position.xy) * CELL, np.add(PIVOT, offset), atol=0.02):
            raise ValueError("Camera no longer matches the 256 PPU side view and (256, 24) pivot")
    render.use_border = False
    render.use_motion_blur = False
    render.film_transparent = True
    render.image_settings.file_format = "PNG"
    render.image_settings.color_mode = "RGBA"
    render.image_settings.color_depth = "8"
    render.image_settings.color_management = "FOLLOW_SCENE"
    render.dither_intensity = 0
    render.filter_size = 1.5
    scene.eevee.taa_render_samples = samples
    scene.eevee.use_shadows = True


def build_normal_override_material():
    """Camera-aligned tangent-space normal material with subtle painterly brushwork relief.

    Stage camera sits at -Y looking along +Y (+X right, +Z up, -Y toward camera).
    Mapping World Normal (Nx, Ny, Nz) -> Tangent Normal (+Nx, +Nz, -Ny) yields Unity URP 2D
    OpenGL normals where flat camera-facing surfaces encode as (0.5, 0.5, 1.0)
    -> (128, 128, 255) under Raw view transform.
    """
    mat = bpy.data.materials.new("__TOV_NormalPass__")
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    nodes.clear()

    out = nodes.new("ShaderNodeOutputMaterial")
    emit = nodes.new("ShaderNodeEmission")
    emit.inputs["Strength"].default_value = 1.0

    geom = nodes.new("ShaderNodeNewGeometry")
    tex_coord = nodes.new("ShaderNodeTexCoord")
    attr = nodes.new("ShaderNodeAttribute")
    attr.attribute_name = "rest_position"

    # Fall back to Object coordinates if rest_position attribute is absent.
    vlen = nodes.new("ShaderNodeVectorMath")
    vlen.operation = "LENGTH"
    gt = nodes.new("ShaderNodeMath")
    gt.operation = "GREATER_THAN"
    gt.inputs[1].default_value = 0.0001
    coord_mix = nodes.new("ShaderNodeMix")
    coord_mix.data_type = "VECTOR"

    mapping = nodes.new("ShaderNodeMapping")
    mapping.inputs["Rotation"].default_value = (0.0, 0.45, 0.0)
    mapping.inputs["Scale"].default_value = (1.0, 1.0, 0.30)

    noise = nodes.new("ShaderNodeTexNoise")
    noise.inputs["Scale"].default_value = 34.0
    noise.inputs["Detail"].default_value = 5.0
    noise.inputs["Roughness"].default_value = 0.62
    noise.inputs["Distortion"].default_value = 0.7

    bump = nodes.new("ShaderNodeBump")
    bump.inputs["Strength"].default_value = 0.16
    bump.inputs["Distance"].default_value = 0.012

    # Explicitly map World (+X right, +Z up, -Y toward camera) -> Unity 2D Tangent (X, Y, Z)
    sep = nodes.new("ShaderNodeSeparateXYZ")
    neg_y = nodes.new("ShaderNodeMath")
    neg_y.operation = "MULTIPLY"
    neg_y.inputs[1].default_value = -1.0
    z_clamp = nodes.new("ShaderNodeMath")
    z_clamp.operation = "MAXIMUM"
    z_clamp.inputs[1].default_value = 0.05
    comb = nodes.new("ShaderNodeCombineXYZ")

    norm = nodes.new("ShaderNodeVectorMath")
    norm.operation = "NORMALIZE"

    # Map [-1, 1] -> [0, 1]
    scale_bias = nodes.new("ShaderNodeVectorMath")
    scale_bias.operation = "MULTIPLY_ADD"
    scale_bias.inputs[1].default_value = (0.5, 0.5, 0.5)
    scale_bias.inputs[2].default_value = (0.5, 0.5, 0.5)

    links.new(attr.outputs["Vector"], vlen.inputs[0])
    links.new(vlen.outputs["Value"], gt.inputs[0])
    links.new(gt.outputs["Value"], coord_mix.inputs[0])
    links.new(tex_coord.outputs["Object"], coord_mix.inputs[4])
    links.new(attr.outputs["Vector"], coord_mix.inputs[5])

    links.new(coord_mix.outputs[1], mapping.inputs["Vector"])
    links.new(mapping.outputs["Vector"], noise.inputs["Vector"])
    links.new(noise.outputs["Fac"], bump.inputs["Height"])
    links.new(geom.outputs["Normal"], bump.inputs["Normal"])

    links.new(bump.outputs["Normal"], sep.inputs["Vector"])
    links.new(sep.outputs["X"], comb.inputs["X"])
    links.new(sep.outputs["Z"], comb.inputs["Y"])
    links.new(sep.outputs["Y"], neg_y.inputs[0])
    links.new(neg_y.outputs["Value"], z_clamp.inputs[0])
    links.new(z_clamp.outputs["Value"], comb.inputs["Z"])
    links.new(comb.outputs["Vector"], norm.inputs[0])
    links.new(norm.outputs["Vector"], scale_bias.inputs[0])
    links.new(scale_bias.outputs["Vector"], emit.inputs["Color"])
    links.new(emit.outputs["Emission"], out.inputs["Surface"])
    return mat


def dilate_normals_and_fill(normal_rgba, albedo_alpha, radius=5):
    """Extend valid interior normal RGB over ink edges and fill transparent pixels cleanly.

    Eliminates dark Bilinear edge halos in Unity URP 2D when sampling _NormalMap.
    """
    rgb = normal_rgba[:, :, :3].copy()
    valid = normal_rgba[:, :, 3] >= 128

    # Iterative 8-neighbor dilation of valid interior normals into the ink border.
    for _ in range(radius):
        padded_rgb = np.pad(rgb, ((1, 1), (1, 1), (0, 0)), mode="edge")
        padded_valid = np.pad(valid, ((1, 1), (1, 1)), mode="constant", constant_values=False)
        acc = np.zeros((rgb.shape[0], rgb.shape[1], 3), dtype=np.int32)
        cnt = np.zeros((rgb.shape[0], rgb.shape[1]), dtype=np.int32)
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                if dy == 0 and dx == 0:
                    continue
                nv = padded_valid[1 + dy:1 + dy + rgb.shape[0], 1 + dx:1 + dx + rgb.shape[1]]
                nrgb = padded_rgb[1 + dy:1 + dy + rgb.shape[0], 1 + dx:1 + dx + rgb.shape[1]]
                acc += nrgb * nv[:, :, None]
                cnt += nv
        fill = (~valid) & (cnt > 0)
        if not np.any(fill):
            break
        rgb[fill] = (acc[fill] // cnt[fill, None]).astype(np.uint8)
        valid[fill] = True

    rgb[~valid] = NEUTRAL_NORMAL
    out = np.empty_like(normal_rgba)
    out[:, :, :3] = rgb
    out[:, :, 3] = albedo_alpha
    return out


def render_frame(scene, path):
    bpy.ops.render.render()
    # save_render treats temporary paths containing '#' or braces literally.
    bpy.data.images["Render Result"].save_render(str(path), scene=scene)
    # Keep Blender's display-encoded bytes and bottom-up order throughout.
    image = imbuf.load(str(path))
    with image.with_buffer() as buf:
        rgba = np.array(buf)
    if rgba.shape != (CELL, CELL, 4) or rgba.dtype != np.uint8:
        raise ValueError(f"Expected {CELL}-square RGBA8 render, got {rgba.shape} {rgba.dtype}")
    return rgba


def toggle_inverted_hulls(scene, enable):
    saved = []
    for obj in scene.objects:
        if obj.type != "MESH":
            continue
        for mod in obj.modifiers:
            if mod.type == "SOLIDIFY" and mod.use_flip_normals:
                saved.append((mod, mod.show_render))
                mod.show_render = enable
    return saved


def restore_modifiers(saved):
    for mod, state in saved:
        mod.show_render = state


def render_action(scene, rig, action, path, normal_mat=None, fps=None):
    start, end = action.frame_range
    if not start.is_integer() or not end.is_integer() or end < start:
        raise ValueError(f"{action.name} needs an inclusive, whole-frame range")
    if len(action.slots) != 1 or action.slots[0].target_id_type != "OBJECT":
        raise ValueError(f"{action.name} must have a single object slot for the armature")
    anim = rig.animation_data_create()
    anim.use_nla = False
    # Start from the rest pose, so a bone this clip does not key never keeps
    # where the clip rendered before it left off.
    anim.action = None
    for bone in rig.pose.bones:
        bone.matrix_basis.identity()
    anim.action = action
    anim.action_slot = action.slots[0]

    albedo_frames = []
    normal_frames = [] if normal_mat is not None else None
    view_layer = scene.view_layers[0]
    orig_view_transform = scene.view_settings.view_transform
    orig_compositing = scene.render.use_compositing

    # Sample the authored curves. Loops continue into a matching pose just beyond
    # the export range. One-shots hold their last pose for the full source frame.
    fps = fps or scene.render.fps
    native = scene.render.fps
    ticks = int(end - start + 1) * fps
    for tick in range(0, ticks, native):
        frame = start + tick / fps
        if frame > end and not action.use_cyclic:
            albedo_frames.append(albedo_frames[-1])
            if normal_frames is not None:
                normal_frames.append(normal_frames[-1])
            continue
        scene.frame_set(int(frame), subframe=frame % 1)

        # 1. Painted Albedo pass
        scene.view_settings.view_transform = orig_view_transform
        scene.render.use_compositing = orig_compositing
        view_layer.material_override = None
        rgba = render_frame(scene, path)
        alpha = rgba[:, :, 3]
        y, x = np.nonzero(alpha > 16)
        if not x.size or min(x.min(), y.min(), CELL - 1 - x.max(), CELL - 1 - y.max()) == 0:
            raise ValueError(f"{action.name} frame {frame} is empty or touches a cell edge")
        albedo_frames.append(rgba)

        # 2. Linear Tangent-Space Normal Map pass
        if normal_mat is not None:
            saved_mods = toggle_inverted_hulls(scene, False)
            try:
                view_layer.material_override = normal_mat
                scene.render.use_compositing = False
                scene.view_settings.view_transform = "Raw"
                n_raw = render_frame(scene, path)
            finally:
                view_layer.material_override = None
                scene.render.use_compositing = orig_compositing
                scene.view_settings.view_transform = orig_view_transform
                restore_modifiers(saved_mods)
            normal_frames.append(dilate_normals_and_fill(n_raw, alpha, radius=5))

    albedo_strip = np.concatenate(albedo_frames, axis=1)
    normal_strip = np.concatenate(normal_frames, axis=1) if normal_frames is not None else None
    return albedo_strip, normal_strip


def image_from_pixels(pixels):
    height, width, _ = pixels.shape
    image = imbuf.new((width, height), planes=32)
    with image.with_buffer(write=True) as buf:
        np.asarray(buf)[:] = pixels
    return image


def downsample_2x(rgba):
    """Premultiplied 2x2 area box filter for smooth 512 -> 256 contact-sheet tiles."""
    h, w, _ = rgba.shape
    f = rgba.astype(np.float32) / 255.0
    a = f[:, :, 3:4]
    premul = np.concatenate([f[:, :, :3] * a, a], axis=2)
    blk = premul.reshape(h // 2, 2, w // 2, 2, 4).mean(axis=(1, 3))
    out_a = blk[:, :, 3:4]
    out_rgb = np.where(out_a > 1e-5, blk[:, :, :3] / np.maximum(out_a, 1e-5), 0.0)
    out = np.concatenate([out_rgb, out_a], axis=2)
    return np.clip(np.round(out * 255.0), 0, 255).astype(np.uint8)


def composite_over(bg_rgb, fg_rgba):
    """Alpha-composite straight RGBA foreground onto opaque RGB tile."""
    a = fg_rgba[:, :, 3:4].astype(np.float32) / 255.0
    fg = fg_rgba[:, :, :3].astype(np.float32)
    bg = bg_rgb.astype(np.float32)
    return np.clip(np.round(fg * a + bg * (1.0 - a)), 0, 255).astype(np.uint8)


def contact_sheet(prefix, strips, subtitle="24 FPS   /   512 × 512 PX   /   256 PPU   /   PAINTERLY"):
    """Show every 512x512 cell smoothly downsampled to 256x256 with pivot ticks."""
    tile_sz = CELL // 2  # 256 px per tile
    piv_x, piv_y = PIVOT[0] // 2, PIVOT[1] // 2
    columns = max(strip.shape[1] // CELL for strip in strips.values())
    label, margin, header = 220, 28, 108
    width = label + tile_sz * columns + margin
    height = header + tile_sz * len(strips) + margin
    canvas = np.empty((height, width, 4), dtype=np.uint8)
    canvas[:] = (20, 19, 30, 255)
    ticks = (181, 244, 119, 255)

    for row, strip in enumerate(strips.values()):
        y = height - header - (row + 1) * tile_sz
        for col in range(strip.shape[1] // CELL):
            x = label + col * tile_sz
            tile = canvas[y:y + tile_sz, x:x + tile_sz]
            bg = (104, 108, 128) if (col + row) % 2 else (118, 122, 144)
            tile[1:, 1:, :3] = bg
            tile[1:, 1:, 3] = 255
            tile[1:piv_y, 1:, :3] = (64, 66, 88)
            tile[1:piv_y, piv_x - 1:piv_x + 1] = ticks
            frame = downsample_2x(strip[:, col * CELL:(col + 1) * CELL])
            tile[:, :, :3] = composite_over(tile[:, :, :3], frame)

    image = image_from_pixels(canvas)
    white, muted, accent = (0.96, 0.96, 1), (0.7, 0.72, 0.83), (0.71, 0.96, 0.47)

    def text(x, y, value, size, color, align=0):
        blf.size(0, size)
        blf.color(0, *color, 1)
        blf.position(0, round(x - align * blf.dimensions(0, value)[0]), y, 0)
        blf.draw_buffer(0, value)

    with blf.bind_imbuf(0, image):
        title_str = prefix.upper()
        text(margin, height - 46, title_str, 28, accent)
        blf.size(0, 28)
        title_x = max(label, margin + int(blf.dimensions(0, title_str)[0]) + 28)
        text(title_x, height - 45, "Threads of Vengeance", 24, white)
        text(width - margin, height - 44, subtitle, 15, muted, 1)
        text(margin, height - 92, "ACTION", 13, muted)
        for col in range(columns):
            text(label + (col + 0.5) * tile_sz, height - 92, f"{col + 1:02}", 15, muted, 0.5)
        for row, (action, strip) in enumerate(strips.items()):
            y = height - header - row * tile_sz - tile_sz // 2
            text(margin, y + 6, action.name, 22, white)
            mode = "LOOP" if action.use_cyclic else "ONCE"
            text(margin, y - 20, f"{strip.shape[1] // CELL} FRAMES   /   {mode}", 13, muted)
    return image


def main():
    scene = bpy.context.scene
    # Artists may save while inspecting a lighting study. Use the single
    # designated sprite camera and its view layer for both render passes.
    if not scene.get("sprite_actions"):
        stages = [s for s in bpy.data.scenes if s.get("sprite_actions")]
        if len(stages) == 1:
            scene = stages[0]
            bpy.context.window.scene = scene
    args = options(scene)
    check_stage(scene, args.samples)
    rig = scene.objects[args.armature]
    if rig.type != "ARMATURE":
        raise ValueError(f"{rig.name} is not an armature")
    actions = [bpy.data.actions[name] for name in args.actions]
    normal_mat = None if args.no_normals else build_normal_override_material()

    # Validate the whole batch before changing any Unity files.
    albedo_strips = {}
    normal_strips = {}
    with TemporaryDirectory(prefix="sprite-") as tmp:
        path = Path(tmp) / "frame.png"
        for action in actions:
            print(f"Rendering {action.name} at {args.fps} fps", flush=True)
            albedo, normal = render_action(scene, rig, action, path, normal_mat=normal_mat, fps=args.fps)
            albedo_strips[action] = albedo
            if normal is not None:
                normal_strips[action] = normal

    if args.preview:
        outputs = {
            (args.output_dir / f"{args.prefix}_{name}.png").resolve() for name in args.actions
        }
        outputs |= {
            (args.output_dir / f"{args.prefix}_{name}_n.png").resolve() for name in args.actions
        }
        if args.preview.resolve() in outputs:
            raise ValueError("Choose a separate file for the preview")
        args.preview.parent.mkdir(parents=True, exist_ok=True)
        caption = f"{args.fps} FPS   /   {CELL} × {CELL} PX   /   {PPU} PPU"
        imbuf.write(contact_sheet(args.prefix, albedo_strips, caption + "   /   PAINTERLY"),
                    filepath=str(args.preview))
        print(f"Preview: {args.preview}")
        if normal_strips:
            n_preview = args.preview.with_name(f"{args.preview.stem}_normals{args.preview.suffix}")
            imbuf.write(
                contact_sheet(
                    f"{args.prefix} NORMALS",
                    normal_strips,
                    subtitle=caption + "   /   LINEAR TANGENT NORMALS",
                ),
                filepath=str(n_preview),
            )
            print(f"Normal preview: {n_preview}")

    args.output_dir.mkdir(parents=True, exist_ok=True)
    for action, pixels in albedo_strips.items():
        target = args.output_dir / f"{args.prefix}_{action.name}.png"
        imbuf.write(image_from_pixels(pixels), filepath=str(target))
        print(f"{target}  {pixels.shape[1]} x {pixels.shape[0]}")
    for action, pixels in normal_strips.items():
        target = args.output_dir / f"{args.prefix}_{action.name}_n.png"
        imbuf.write(image_from_pixels(pixels), filepath=str(target))
        print(f"{target}  {pixels.shape[1]} x {pixels.shape[0]}")


if __name__ == "__main__":
    main()
