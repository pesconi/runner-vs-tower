"""Key art for the store icon (F4, 2026-12-07): the game's own Bibopzi (D45 = B, the athlete robot of the studio cast
package) rendered as a poster: thicker ink outline, a rim light, bigger framing, poses with more energy.

Run (Git Bash, from the repository root; Blender 5.3 pinned, always under a time limit):
  timeout 600 "/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup \
      -P Tools/blender/icone_capa.py -- <output folder> [d e f crowd]
Writes <output>/capa_<variant>.png (1024x1024, transparent background: the character only) and, for `crowd`,
<output>/multidao_<n>.png (the army seen from the front, to be pasted behind the leader). The backgrounds, the outer
sticker stroke and the 512 px icons are drawn by Tools/art/icone_capa.py.

Nothing here is AI generated: the model, the materials and the primitives are the studio cast package's
(bibopzi_conceitos.py, bibopzi_figurinhas.py; STUDIOCAST_BLENDER points elsewhere). This script only poses the same robot,
paints it in the game's own colours and lights it.

Kit-ready part (generic, no game name; candidate for the studio cast package as "poster" render): thicken_outline,
add_rim, poster_scene, poster_render. The game part is VARIANTS (paints, poses, cameras) and the crowd sprites.
"""

import math
import os
import sys

import bpy
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
CAST = os.environ.get("STUDIOCAST_BLENDER") or os.path.normpath(
    os.path.join(HERE, "..", "..", "..", "studiokit", "com.jungledegree.studiocast", "Tools~", "blender"))
sys.path.insert(0, CAST)
ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else ["."]
OUT = ARGS[0]
sys.argv = [sys.argv[0], "--", OUT]  # the cast scripts read their own arguments at import
import bibopzi_conceitos as K  # noqa: E402
import bibopzi_figurinhas as F  # noqa: E402


# ---------------------------------------------------------------- generic poster render (kit-ready) -----------------

def thicken_outline(factor):
    """The inverted-hull ink of every part, `factor` times thicker (a poster reads at 48 px only with a heavy line)."""
    for o in bpy.context.scene.objects:
        mod = o.modifiers.get("outline") if o.type == 'MESH' else None
        if mod:
            mod.thickness *= factor


def add_rim(rim_rgb, rim_from, edge=0.52, strength=0.9):
    """A hard rim light on every toon material: where the surface turns away from the camera (Layer Weight facing above
    `edge`) AND faces `rim_from` (world direction the rim light comes from), the toon colour is pushed to `rim_rgb`."""
    d = Vector(rim_from).normalized()
    for m in bpy.data.materials:
        if not m.use_nodes:
            continue
        nt = m.node_tree
        ramp = next((n for n in nt.nodes if n.type == 'VALTORGB'), None)
        em = next((n for n in nt.nodes if n.type == 'EMISSION'), None)
        if ramp is None or em is None:
            continue
        lw = nt.nodes.new("ShaderNodeLayerWeight")
        lw.inputs["Blend"].default_value = 0.5
        geo = nt.nodes.new("ShaderNodeNewGeometry")
        dot = nt.nodes.new("ShaderNodeVectorMath")
        dot.operation = 'DOT_PRODUCT'
        dot.inputs[1].default_value = d
        nt.links.new(geo.outputs["Normal"], dot.inputs[0])
        g1 = nt.nodes.new("ShaderNodeMath")
        g1.operation = 'GREATER_THAN'
        g1.inputs[1].default_value = edge
        nt.links.new(lw.outputs["Facing"], g1.inputs[0])
        g2 = nt.nodes.new("ShaderNodeMath")
        g2.operation = 'GREATER_THAN'
        g2.inputs[1].default_value = 0.15
        nt.links.new(dot.outputs["Value"], g2.inputs[0])
        both = nt.nodes.new("ShaderNodeMath")
        both.operation = 'MULTIPLY'
        nt.links.new(g1.outputs[0], both.inputs[0])
        nt.links.new(g2.outputs[0], both.inputs[1])
        k = nt.nodes.new("ShaderNodeMath")
        k.operation = 'MULTIPLY'
        k.inputs[1].default_value = strength
        nt.links.new(both.outputs[0], k.inputs[0])
        mix = nt.nodes.new("ShaderNodeMix")
        mix.data_type = 'RGBA'
        nt.links.new(k.outputs[0], mix.inputs["Factor"])
        nt.links.new(ramp.outputs[0], mix.inputs[6])
        mix.inputs[7].default_value = (*K.lin(rim_rgb), 1)
        nt.links.new(mix.outputs[2], em.inputs[0])


def poster_scene(size):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    K._mats.clear()
    scene = bpy.context.scene
    engines = [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items]
    scene.render.engine = 'BLENDER_EEVEE_NEXT' if 'BLENDER_EEVEE_NEXT' in engines else 'BLENDER_EEVEE'
    scene.render.film_transparent = True
    scene.view_settings.view_transform = 'Standard'
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_mode = 'RGBA'
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 64
    return scene


def pose_root(scene, pivot_at, rotation):
    """Parent everything to one empty and turn it: lean (X), roll (Y), twist (Z)."""
    pivot = bpy.data.objects.new("pivot", None)
    scene.collection.objects.link(pivot)
    pivot.location = pivot_at
    bpy.context.view_layer.update()
    for o in list(scene.objects):
        if o is not pivot:
            o.parent = pivot
            o.matrix_parent_inverse = pivot.matrix_world.inverted()
    pivot.rotation_euler = rotation


def poster_render(scene, path, cam_pos, aim, lens, sun_from, ortho=None):
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    if ortho:
        cam.data.type = 'ORTHO'
        cam.data.ortho_scale = ortho
    else:
        cam.data.lens = lens
    cam.data.clip_start = 0.05
    cam.location = cam_pos
    cam.rotation_euler = (Vector(aim) - Vector(cam_pos)).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = cam
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", 'SUN'))
    scene.collection.objects.link(sun)
    sun.data.energy = 3.2
    sun.data.use_shadow = False
    sun.rotation_euler = (-Vector(sun_from)).to_track_quat('-Z', 'Y').to_euler()
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("[icone_capa]", path)


# ---------------------------------------------------------------- this game: paints, poses, cameras -----------------

SLATE = (0.29, 0.25, 0.36)          # CrowdLeader.CaptainSlate: the leader's own body paint (D48 = C)
GOLD = K.hexc("ffc428")             # the cast accent (band, joints, spring)
MAGENTA = K.hexc("ff46a0")          # the showcase crowd paint
ORANGE = K.hexc("ff6420")           # the giant's crowd paint in the store screenshot 04
BLUE = K.hexc("2f6bff")             # its accent

K.POSES["punch"] = dict(legs=((0.5, -0.6), (-0.45, -0.3)), arms=((0.75, 2.0), (1.78, 0.0)), lean=0.12)
K.POSES["flex"] = dict(legs=((0.3, -0.4), (-0.25, -0.2)), arms=((1.45, 1.65), (2.95, 0.05)), lean=-0.05,
                       arm_side=(1.5, 0.5))
_cast_limbs = K.limbs


def _limbs(hip_z, hip_x, thigh, shin, sho_z, sho_x, upper, fore, pose):
    """The cast's limbs, plus an optional outward spread of the arms (pose key arm_side, one per arm; the cast's own is 0.22)."""
    out = _cast_limbs(hip_z, hip_x, thigh, shin, sho_z, sho_x, upper, fore, pose)
    side = K.POSES[pose].get("arm_side")
    if side is None:
        return out
    for i, sx in enumerate((-1, 1)):
        hip, knee, foot, sho, elb, hand, pitch = out[sx]
        s, e = K.POSES[pose]["arms"][i]
        elb = K.swing(sho, upper, s, side=sx * side[i])
        hand = K.swing(elb, fore, s + e, side=sx * side[i] * 0.6)
        out[sx] = (hip, knee, foot, sho, elb, hand, pitch)
    return out


K.limbs = _limbs

VARIANTS = {
    # name: body, accent, pose, pivot rotation (lean, roll, twist), camera, aim, lens, sun from, rim colour, rim from,
    #       outline factor
    "d": dict(body=SLATE, acc=GOLD, pose="punch", rot=(0.14, 0.0, -0.22), cam=(-0.12, -1.62, 1.8), aim=(0.12, 0, 1.56),
              lens=22, sun=(-3, -4, 6), rim=(1.0, 0.93, 0.62), rim_from=(0.9, 0.5, 0.6), outline=1.5),
    "e": dict(body=SLATE, acc=GOLD, pose="run2", rot=None, cam=(-1.1, -4.3, 1.45), aim=(0, 0, 1.2),
              lens=55, sun=(-3, -4, 6), rim=(0.55, 0.95, 1.0), rim_from=(0.9, 0.6, 0.4), outline=1.6),
    "f": dict(body=ORANGE, acc=BLUE, pose="cheer", rot=(-0.06, 0.0, -0.28), cam=(-0.5, -2.5, 0.75), aim=(0, 0, 1.5),
              lens=26, sun=(-3, -4, 6), rim=(1.0, 0.95, 0.7), rim_from=(0.9, 0.7, 0.3), outline=1.5),
}


def character(variant, path, size=(1536, 1536)):
    v = VARIANTS[variant]
    scene = poster_scene(size)
    K.PAINTS["rosa"] = v["body"]
    K.ACCENT = v["acc"]
    F.bibopzi(v["pose"], "rosa", "base")
    P = K.POSES[v["pose"]]
    rot = v["rot"] or (P.get("lean", 0.0), P.get("roll", 0.0), 0.0)
    pose_root(scene, (0, 0, 0.7), rot)
    thicken_outline(v["outline"])
    add_rim(v["rim"], v["rim_from"])
    poster_render(scene, path, v["cam"], v["aim"], v["lens"], v["sun"])


def crowd(path, pose, size=(512, 640)):
    """One soldier of the army, from the front and slightly above, magenta with gold trim."""
    scene = poster_scene(size)
    K.PAINTS["rosa"] = MAGENTA
    K.ACCENT = GOLD
    F.bibopzi(pose, "rosa", "base")
    P = K.POSES[pose]
    pose_root(scene, (0, 0, 0.7), (P.get("lean", 0.0), P.get("roll", 0.0), 0.0))
    thicken_outline(1.4)
    poster_render(scene, path, (0.0, -7.0, 2.6), (0, 0, 1.15), 0, (-3, -4, 6), ortho=2.6)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    wanted = [a for a in ARGS[1:]] or ["d", "e", "f", "crowd"]
    for name in wanted:
        if name in VARIANTS:
            character(name, os.path.join(OUT, f"capa_{name}.png"))
        elif name == "crowd":
            for i, pose in enumerate(("run0", "run3", "run5", "run6")):
                crowd(os.path.join(OUT, f"multidao_{i}.png"), pose)
