"""D45 = B: the final "athlete robot" Bibopzi, photographed as toon stickers (frames) for the game and the docs.

Run: blender -b --factory-startup -P Tools/blender/bibopzi_figurinhas.py -- <output folder> [hat ...]
Hats (default: all): base (the spring), chef, heli, fire - the shop's accessories, in place of the spring.
For every hat and both views (back = the run camera, from behind and above; front) it writes 10 cells: 8 run frames,
standing and cheering, each one two ways:
  <hat>_<view>_<nn>_tint.png   body and accent parts in neutral greys, to be multiplied by the paints in the game shader
  <hat>_<view>_<nn>_mask.png   red where the body paint goes, green where the accent goes (same alpha)
plus <hat>_figure_tint.png / _mask.png (the shop figures, standing in three-quarter view; `figures` as an argument
renders only these) and hero_rosa.png / cheer_rosa.png, the showcase colours (brand magenta) for the docs.
Own identity (similarity search of 2026-12-02): pill head wider than tall with a sweatband and two tails at the back,
cream face plate with ink eyes, spring antenna, brand magenta instead of green. Nothing here is AI generated.
"""

import math
import os
import sys

import bpy
from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bibopzi_conceitos as K  # noqa: E402  (shared toon materials, outline and primitives)

ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else ["."]
OUT = ARGS[0]
RUN_FRAMES = 8
NEUTRAL = (0.80, 0.80, 0.80)
HATS = ("base", "chef", "heli", "fire")


def run_pose(t):
    """Run cycle at phase t in [0, 1): thigh/knee per leg, shoulder/elbow per arm, lean and roll (the sink is the game's).

    User, 2026-12-03 ("o andar dele parece que ele está deslizando ao invés de correndo"): the game no longer hops, so the
    stride has to be read in the frames themselves - a long, heavy stride (the thigh swings wide, the knee comes up high),
    arms pumping against the legs, and the body rolling onto the leg that carries it. Before: thigh 0.2 + 0.8 sin,
    knee 0.35 + 0.95, shoulder 0.05 + 0.95 sin, lean 0.22, no roll.
    """
    out = {"legs": [], "arms": [], "lean": 0.26, "roll": 0.09 * math.sin(2 * math.pi * t)}
    for off in (0.0, 0.5):
        ph = 2 * math.pi * (t + off)
        thigh = 0.12 + 1.1 * math.sin(ph)
        knee = -(0.3 + 1.3 * max(0.0, math.cos(ph + 0.9)))
        out["legs"].append((thigh, knee))
    for off in (0.5, 0.0):
        ph = 2 * math.pi * (t + off)
        out["arms"].append((0.05 + 1.25 * math.sin(ph), 1.5))
    return out


def band(loc, size, corner, height, mat):
    """Rounded-rectangle ring slab: a box bevelled on its vertical edges only, then flattened to `height`."""
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o = bpy.context.object
    o.scale = (size[0], size[1], 1.0)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    b = o.modifiers.new("bevel", 'BEVEL')
    b.width, b.segments, b.limit_method = corner, 6, 'ANGLE'
    bpy.ops.object.modifier_apply(modifier=b.name)
    o.scale = (1, 1, height)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return K.finish(o, mat)


def bibopzi(pose, mode, hat="base"):
    if mode == "mask":
        black = K.flat("m_b", (0, 0, 0))
        body, acc = K.flat("m_r", (1, 0, 0)), K.flat("m_g", (0, 1, 0))
        # blue: the ink line and the steel joints, which the game shades with a dark tone of the paint (a coloured line
        # keeps a crowd of 300 saturated on screen: the D36 contrast rule)
        blue = K.flat("m_bl", (0, 0, 1))
        cream = eye = glint = red = gold = black
        steel = blue
        K._mats["ink"] = blue
    else:
        body = K.toon("body", K.PAINTS["rosa"] if mode == "rosa" else NEUTRAL)
        acc = K.toon("accent", K.ACCENT if mode == "rosa" else NEUTRAL)
        steel, cream = K.toon("steel", K.STEEL), K.toon("white", K.WHITE)
        red, gold = K.toon("firered", K.hexc("d8392c")), K.toon("gold", K.hexc("ffd23f"))
        eye, glint = K.flat("eye", K.INK), K.flat("glint", (1, 1, 1))
    L = K.limbs(0.74, 0.17, 0.34, 0.36, 1.3, 0.4, 0.3, 0.3, pose)
    # torso: trapezoid, chest panel in front, number plate on the back
    K.box((0, 0, 1.06), (0.58, 0.38, 0.56), body, bevel=0.14, taper=0.72)
    K.box((0, -0.19, 1.12), (0.3, 0.06, 0.2), cream, bevel=0.04, outline=0.012)
    K.box((0, 0.19, 1.1), (0.34, 0.06, 0.3), cream, bevel=0.05, outline=0.012)
    K.sphere((0, 0.225, 1.1), (0.085, 0.02, 0.085), acc, outline=0)
    K.cylinder((0, 0, 0.76), 0.2, 0.1, steel)
    # head: a pill, wider than tall, with a sweatband; the spring stays as the signature
    hz = 1.71
    K.box((0, 0, hz), (0.9, 0.6, 0.6), body, bevel=0.2)
    K.box((0, -0.28, hz - 0.09), (0.66, 0.1, 0.3), cream, bevel=0.1, outline=0.014)
    if hat != "fire":
        band((0, 0, hz + 0.15), (0.93, 0.63), 0.21, 0.1, acc)
        for i, (ang, ln) in enumerate(((0.5, 0.26), (-0.15, 0.22))):  # band tails, flying behind
            K.box((0.1 - i * 0.16, 0.36 + ln * 0.4, hz + 0.12 - i * 0.07), (0.09, ln, 0.035), acc, bevel=0.015,
                  rot=(0.5 + i * 0.25, 0, ang))
        K.sphere((0, 0.31, hz + 0.15), 0.06, acc)
    for sx in (-1, 1):
        hip, knee, foot, sho, elb, hand, pitch = L[sx]
        K.capsule(hip, knee, 0.09, steel)
        K.capsule(knee, foot, 0.1, body, r1=0.12)
        K.sphere(knee, 0.105, acc)
        K.shoe(foot, pitch, cream, size=(0.23, 0.4, 0.16))
        K.sphere(sho, 0.14, acc)
        K.capsule(sho, elb, 0.075, steel)
        K.capsule(elb, hand, 0.085, body, r1=0.1)
        K.sphere(hand, 0.13, cream)
        K.sphere((sx * 0.17, -0.335, hz - 0.09), (0.07, 0.025, 0.09), eye, outline=0)
        K.sphere((sx * 0.17 - 0.02, -0.36, hz - 0.06), (0.022, 0.01, 0.028), glint, outline=0)
        K.brow(sx * 0.17, -0.35, hz + 0.015, sx, eye, w=0.19)
    K.box((0.03, -0.335, hz - 0.2), (0.16, 0.03, 0.035), eye, bevel=0.012, rot=(0, -0.18, 0), outline=0)
    top = hz + 0.3
    if hat == "base":
        K.spring((0, 0, top), acc, scale=0.8)
    elif hat == "chef":  # white toque: a band and a ring of puffs around a centre puff
        band((0, 0, top + 0.07), (0.52, 0.44), 0.2, 0.2, cream)
        for k in range(6):
            a = k * math.pi / 3
            K.sphere((math.cos(a) * 0.2, math.sin(a) * 0.17, top + 0.24), 0.15, cream)
        K.sphere((0, 0, top + 0.33), 0.17, cream)
    elif hat == "heli":  # beanie in the accent colour, steel stalk, red hub, two gold blades
        K.sphere((0, 0, top - 0.03), (0.3, 0.25, 0.14), acc)
        K.cylinder((0, 0, top + 0.19), 0.025, 0.2, steel)
        for sx in (-1, 1):
            K.box((sx * 0.2, 0, top + 0.29), (0.36, 0.13, 0.03), gold, bevel=0.012, rot=(0.25 * sx, 0, 0))
        K.sphere((0, 0, top + 0.29), 0.06, red)
    elif hat == "fire":  # red helmet with a brim, a crest and a gold badge
        K.box((0, 0, hz + 0.2), (0.96, 0.66, 0.3), red, bevel=0.14)
        band((0, 0.04, hz + 0.08), (1.06, 0.82), 0.3, 0.05, red)
        K.box((0, 0.02, hz + 0.39), (0.09, 0.5, 0.12), red, bevel=0.04)
        K.sphere((0, -0.33, hz + 0.23), (0.09, 0.03, 0.09), gold)


K.POSES["cheer"] = dict(legs=((0.12, -0.2), (-0.1, -0.1)), arms=((2.7, 0.35), (2.5, 0.3)), lean=-0.06)
for _i in range(RUN_FRAMES):
    K.POSES[f"run{_i}"] = run_pose(_i / RUN_FRAMES)
MODES = ("mask",) if "masks" in sys.argv else ("tint", "mask")
CELLS = [f"run{i}" for i in range(RUN_FRAMES)] + ["stand", "cheer"]
VIEWS = {
    # name: (camera position, sun from, ortho scale)
    "back": ((0.0, 6.0, 4.6), (-3, 4, 6), 3.0),
    "front": ((0.0, -7.0, 2.4), (-3, -4, 6), 3.0),
    "hero": ((-2.6, -7.0, 2.0), (-3, -4, 6), 3.0),
}
AIM = Vector((0, 0, 1.25))  # the same framing in every cell: the game places the quad by it


def render(path, view, pose, mode, hat, size=(408, 512)):
    cam_pos, sun_from, ortho = VIEWS[view]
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
    bibopzi(pose, mode, hat)
    P = K.POSES[pose]
    pivot = bpy.data.objects.new("pivot", None)
    scene.collection.objects.link(pivot)
    pivot.location = (0, 0, 0.7)
    bpy.context.view_layer.update()
    for o in list(scene.objects):
        if o is not pivot:
            o.parent = pivot
            o.matrix_parent_inverse = pivot.matrix_world.inverted()
    pivot.rotation_euler = (P.get("lean", 0.0), P.get("roll", 0.0), 0)
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = ortho
    direction = (AIM - Vector(cam_pos)).normalized()
    cam.location = AIM - direction * 9.0
    cam.rotation_euler = direction.to_track_quat('-Z', 'Y').to_euler()
    scene.camera = cam
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", 'SUN'))
    scene.collection.objects.link(sun)
    sun.data.energy = 3.2
    sun.data.use_shadow = False
    sun.rotation_euler = (-Vector(sun_from)).to_track_quat('-Z', 'Y').to_euler()
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 16 if mode == "mask" else 48
    scene.render.filepath = path
    bpy.ops.render.render(write_still=True)
    print("[figurinhas]", path)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    hats = [a for a in ARGS[1:] if a in HATS] or list(HATS)
    # The shop figures: every hat standing in three-quarter view, the same two ways as the cells.
    for hat in HATS:
        for mode in MODES:
            render(os.path.join(OUT, f"{hat}_figure_{mode}.png"), "hero", "stand", mode, hat, size=(816, 1024))
    if "figures" in ARGS[1:]:
        sys.exit(0)
    render(os.path.join(OUT, "hero_rosa.png"), "hero", "stand", "rosa", "base", size=(816, 1024))
    render(os.path.join(OUT, "cheer_rosa.png"), "front", "cheer", "rosa", "base", size=(816, 1024))
    for hat in hats:
        for view in ("back", "front"):
            for i, pose in enumerate(CELLS):
                for mode in MODES:
                    render(os.path.join(OUT, f"{hat}_{view}_{i:02d}_{mode}.png"), view, pose, mode, hat)
