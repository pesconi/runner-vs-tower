"""D43 = A: the Scrap King ("Rei Sucata"), the villain the crowd assaults, photographed as toon stickers.

Run: blender -b --factory-startup -P Tools/blender/rei_sucata.py -- <output folder>
Writes rei_<state>.png (transparent, the same outline and 2-tone finish as the Bibopzi): idle0 and idle1 (two frames of
his grumbling idle), hit (flinching), hurt1 and hurt2 (losing the crown and plates as his health drops) and down (beaten:
keeled over, eye out). A vain junkyard compactor on tank treads: one red eye under heavy brows, a grille mouth with
square teeth, a crooked crown of golden bolts, a smoking chimney, a crane claw and a magnet for hands, cages at his sides.
Own design, modelled by this script; nothing here is AI generated.
"""

import math
import os
import sys

import bpy
from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
# The shared toon helpers are the studio cast package's (studiokit K.v4f): side by side; STUDIOCAST_BLENDER overrides.
sys.path.insert(0, os.environ.get("STUDIOCAST_BLENDER") or os.path.normpath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "studiokit", "com.jungledegree.studiocast", "Tools~", "blender")))
import bibopzi_conceitos as K  # noqa: E402  (shared toon materials, outline and primitives)

ARGS = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else ["."]
OUT = ARGS[0]
STATES = ("idle0", "idle1", "hit", "hurt1", "hurt2", "down")
OUTLINE = 0.07

SLATE, SLATE_DARK = K.hexc("4a4f6a"), K.hexc("2f3148")
RUST, OLIVE, PLATE = K.hexc("c8643a"), K.hexc("8a9a4e"), K.hexc("7d86a6")
GOLD, RED, CREAM = K.hexc("ffc428"), K.hexc("ff3b3b"), K.hexc("f4f0ec")
SMOKE = K.hexc("d9d4e6")


def box(loc, size, mat, bevel=0.12, rot=(0, 0, 0), taper=None, outline=OUTLINE):
    return K.box(loc, size, mat, bevel=bevel, rot=rot, outline=outline, taper=taper)


def sphere(loc, scale, mat, outline=OUTLINE):
    return K.sphere(loc, scale, mat, outline=outline)


def cylinder(loc, r, depth, mat, rot=(0, 0, 0), outline=OUTLINE):
    return K.cylinder(loc, r, depth, mat, rot=rot, outline=outline)


def limb(p0, p1, r, mat):
    p0, p1 = Vector(p0), Vector(p1)
    d = p1 - p0
    bpy.ops.mesh.primitive_cylinder_add(vertices=20, radius=r, depth=d.length, location=(p0 + p1) / 2)
    o = bpy.context.object
    o.rotation_euler = d.to_track_quat('Z', 'Y').to_euler()
    K.finish(o, mat, OUTLINE)
    sphere(p0, r * 1.25, mat)
    sphere(p1, r * 1.25, mat)


def king(state, kit=1):
    """kit: the world whose scrap he wears as a boss (1 plain, 2 the docks' hook and anchor, 3 the foundry's furnace,
    4 the cold store's frost and drill)."""
    slate, dark = K.toon("slate", SLATE), K.toon("slate_dark", SLATE_DARK)
    patch = {1: OLIVE, 2: K.hexc("3f8fa8"), 3: K.hexc("e0842e"), 4: K.hexc("a9dcec")}[kit]
    rust, olive, plate = K.toon("rust", RUST), K.toon("olive", patch), K.toon("plate", PLATE)
    gold, red, cream, smoke = K.toon("gold", GOLD), K.toon("red", RED), K.toon("cream", CREAM), K.toon("smoke", SMOKE)
    ink, glow = K.flat("eye", K.INK), K.flat("glow", (1.0, 0.85, 0.6))
    hurt = {"hurt1": 1, "hurt2": 2, "down": 3}.get(state, 0)
    hit = state == "hit"
    breathe = 0.06 if state == "idle1" else 0.0

    # treads
    for sx in (-1, 1):
        box((sx * 1.55, 0, 0.45), (0.8, 3.0, 0.9), dark, bevel=0.3)
        for y in (-1.0, 0.0, 1.0):
            cylinder((sx * 1.98, y, 0.45), 0.3, 0.12, plate, rot=(0, math.pi / 2, 0))
    box((0, 0, 0.75), (2.6, 2.6, 0.5), dark, bevel=0.1)

    # body: a compactor of patched plates, wider at the top
    bz = 2.55 + breathe
    box((0, 0, bz), (3.5, 2.4, 3.2), slate, bevel=0.3, taper=0.8)
    box((-0.95, -1.17, bz + 0.95), (1.1, 0.14, 0.8), rust, bevel=0.06, rot=(0, 0.08, 0))
    if hurt < 2:
        box((1.05, -1.17, bz - 0.9), (0.9, 0.14, 0.9), olive, bevel=0.06, rot=(0, -0.1, 0))
    else:  # the plate hangs by one rivet
        box((1.25, -1.2, bz - 1.25), (0.9, 0.14, 0.9), olive, bevel=0.06, rot=(0, 0.7, 0))
        box((1.05, -1.12, bz - 0.9), (0.8, 0.08, 0.8), dark, bevel=0.04)
    box((1.2, -1.17, bz + 1.1), (0.7, 0.14, 0.5), plate, bevel=0.06, rot=(0, -0.05, 0))
    for x, z in ((-1.4, 1.25), (-0.5, 1.25), (-1.4, 0.65), (1.4, -0.55), (0.7, -1.25), (1.45, 1.3), (-1.5, -1.3), (-0.9, -1.3)):
        sphere((x, -1.24, bz + z), 0.07, cream, outline=0.03)

    # face: one red eye under heavy brows, a grille mouth with square teeth
    ez = bz + 0.35
    cylinder((0.0, -1.2, ez), 0.72, 0.2, dark, rot=(math.pi / 2, 0, 0))
    if hurt == 3:
        for a in (0.78, -0.78):  # eye out: a cross
            box((0, -1.34, ez), (0.9, 0.06, 0.16), ink, bevel=0.03, rot=(0, a, 0), outline=0)
    else:
        squint = 0.55 if hit else 1.0
        sphere((0.0, -1.24, ez), (0.52, 0.16, 0.52 * squint), red, outline=0.03)
        sphere((0.08, -1.39, ez - 0.02), (0.2, 0.05, 0.2 * squint), ink, outline=0)
        sphere((-0.14, -1.42, ez + 0.14 * squint), (0.08, 0.03, 0.08 * squint), glow, outline=0)
    brow = 0.5 if hit else (0.12 if hurt == 3 else 0.32)
    for sx in (-1, 1):
        box((sx * 0.62, -1.3, ez + 0.72 + (0.12 if hit else 0)), (1.0, 0.22, 0.26), dark, bevel=0.08, rot=(0, -sx * brow, 0))
    mz = bz - 0.95
    box((0, -1.2, mz), (1.9, 0.16, 0.62), dark, bevel=0.1)
    teeth = 5
    for i in range(teeth):
        if hurt >= 2 and i == 3:
            continue  # a tooth is gone
        x = (i - (teeth - 1) / 2) * 0.34
        box((x, -1.3, mz + (0.06 if i % 2 else -0.04)), (0.26, 0.08, 0.32), cream, bevel=0.05, outline=0.03)

    # crown of golden bolts, crooked; it flies off when he is hurt
    top = bz + 1.6
    if hurt == 0:
        crown_at, crown_rot = (0.25, 0, top + 0.12), (0, 0.16, 0)
    elif hurt == 1:
        crown_at, crown_rot = (1.2, 0, top + 0.5), (0, 0.9, 0)
    else:
        crown_at, crown_rot = None, None
    if crown_at:
        ring = box(crown_at, (1.5, 1.1, 0.26), gold, bevel=0.1, rot=crown_rot)
        for i in range(4):
            ox = (i - 1.5) * 0.42
            c, s = math.cos(crown_rot[1]), math.sin(crown_rot[1])
            px, pz = crown_at[0] + ox * c + 0.32 * s, crown_at[2] - ox * s + 0.32 * c
            cylinder((px, -0.5, pz), 0.11, 0.5, gold, rot=crown_rot)
            sphere((px + 0.27 * s, -0.5, pz + 0.27 * c), 0.17, gold)

    # chimney and its smoke
    cylinder((-1.15, 0.7, top + 0.45), 0.34, 1.1, rust)
    cylinder((-1.15, 0.7, top + 1.02), 0.4, 0.16, dark)
    puffs = ((0.0, 0.5, 0.3), (0.3, 0.95, 0.38), (-0.1, 1.5, 0.46)) if state != "idle1" else ((0.1, 0.6, 0.34), (-0.25, 1.1, 0.4), (0.2, 1.65, 0.5))
    for dx, dz, r in puffs[:3 if hurt < 3 else 3]:
        sphere((-1.15 + dx, 0.7, top + 1.1 + dz), r * (1.3 if hurt >= 2 else 1.0), smoke, outline=0.04)

    # crane arm with a claw (his right), short arm with a magnet (his left)
    lift = 0.5 if hit else 0.0
    sho = Vector((-1.85, 0, bz + 0.8))
    elb = sho + Vector((-1.0, -0.2, 1.1 + lift))
    wrist = elb + Vector((-0.5, -0.9, -1.2 + lift * 0.5))
    if hurt == 3:
        elb, wrist = sho + Vector((-1.1, -0.2, -0.6)), sho + Vector((-1.3, -0.9, -1.9))
    sphere(sho, 0.42, plate)
    limb(sho, elb, 0.17, rust)
    limb(elb, wrist, 0.15, rust)
    for a in (-0.7, 0.0, 0.7):
        box(wrist + Vector((math.sin(a) * 0.3, -0.1, -0.35)), (0.16, 0.2, 0.6), plate, bevel=0.06, rot=(0, -a, 0))
    sho2 = Vector((1.85, 0, bz + 0.5))
    hand2 = sho2 + (Vector((0.9, -0.5, -0.6)) if hurt < 3 else Vector((0.7, -0.3, -1.4)))
    sphere(sho2, 0.42, plate)
    limb(sho2, hand2, 0.2, rust)
    for sx in (-1, 1):
        box(hand2 + Vector((sx * 0.3, -0.15, -0.5)), (0.24, 0.3, 0.7), red, bevel=0.08)
        box(hand2 + Vector((sx * 0.3, -0.15, -0.95)), (0.26, 0.32, 0.22), cream, bevel=0.06)
    box(hand2 + Vector((0, -0.15, -0.15)), (0.84, 0.3, 0.26), red, bevel=0.08)

    if kit == 2:  # the docks: an anchor on a chain across his chest, a buoy ring on the chimney
        limb((-1.3, -1.3, bz + 1.4), (0.2, -1.42, bz - 0.2), 0.07, plate)
        box((0.25, -1.45, bz - 0.55), (0.16, 0.12, 0.8), plate, bevel=0.05)
        box((0.25, -1.45, bz - 0.95), (0.8, 0.12, 0.18), plate, bevel=0.06)
        for sx in (-1, 1):
            box((0.25 + sx * 0.4, -1.45, bz - 0.8), (0.16, 0.12, 0.4), plate, bevel=0.05, rot=(0, sx * 0.5, 0))
        cylinder((-1.15, 0.7, top + 0.3), 0.5, 0.22, red)
    elif kit == 3:  # the foundry: a glowing furnace door in his belly, a second stack
        ember = K.flat("ember", (1.0, 0.55, 0.15))
        box((-0.9, -1.22, bz - 0.95), (0.9, 0.12, 0.7), ember, bevel=0.1, outline=0.05)
        for i in range(3):
            box((-1.2 + i * 0.3, -1.3, bz - 0.95), (0.08, 0.06, 0.74), dark, bevel=0.02, outline=0)
        cylinder((1.2, 0.7, top + 0.3), 0.28, 0.8, rust)
        cylinder((1.2, 0.7, top + 0.72), 0.34, 0.14, dark)
        sphere((1.3, 0.7, top + 1.15), 0.3, smoke, outline=0.04)
    elif kit == 4:  # the cold store: a cap of frost with icicles, a drill on his shoulder
        ice = K.toon("ice", K.hexc("e8f6fb"))
        for x in (-1.3, -0.5, 0.4, 1.3):
            sphere((x, -0.6, top + 0.02), (0.55, 0.7, 0.3), ice, outline=0.04)
        for x, ln in ((-1.5, 0.5), (-0.8, 0.8), (0.1, 0.45), (0.9, 0.7), (1.5, 0.4)):
            K.box((x, -1.2, top - 0.1 - ln / 2), (0.2, 0.2, ln), ice, bevel=0.03, taper=0.15, outline=0.04)
        cylinder((2.0, -0.2, bz + 1.5), 0.34, 0.5, plate, rot=(math.pi / 2, 0, 0))
        K.box((2.0, -0.85, bz + 1.5), (0.5, 0.5, 0.9), ice, bevel=0.03, taper=0.1, rot=(-math.pi / 2, 0, 0), outline=OUTLINE)

    # a cage hanging at his side, with a padlock
    cz = bz - 0.6
    cage = Vector((-2.55, -0.4, cz - 0.7)) if hurt < 3 else Vector((-2.7, -0.4, 0.75))
    box(cage + Vector((0, 0, 0.62)), (1.0, 0.8, 0.14), dark, bevel=0.05)
    box(cage + Vector((0, 0, -0.62)), (1.0, 0.8, 0.14), dark, bevel=0.05)
    for i in range(4):
        cylinder(cage + Vector((-0.39 + i * 0.26, -0.36, 0)), 0.045, 1.2, plate, outline=0.03)
    box(cage + Vector((0, -0.45, -0.45)), (0.3, 0.1, 0.26), gold, bevel=0.05, outline=0.03)
    if hurt < 3:
        limb(cage + Vector((0, 0, 0.7)), Vector((-1.9, -0.2, bz + 0.2)), 0.05, dark)


def render(state, build=None, name="rei"):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    K._mats.clear()
    scene = bpy.context.scene
    engines = [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items]
    scene.render.engine = 'BLENDER_EEVEE_NEXT' if 'BLENDER_EEVEE_NEXT' in engines else 'BLENDER_EEVEE'
    scene.render.film_transparent = True
    scene.view_settings.view_transform = 'Standard'
    scene.render.resolution_x, scene.render.resolution_y = 1024, 1024
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_mode = 'RGBA'
    (build or king)(state)
    pivot = bpy.data.objects.new("pivot", None)
    scene.collection.objects.link(pivot)
    bpy.context.view_layer.update()
    for o in list(scene.objects):
        if o is not pivot:
            o.parent = pivot
    tilt = {"hit": (-0.12, 0, 0), "down": (0.1, 0.38, 0)}.get(state, (0, 0, 0))
    pivot.rotation_euler = tilt
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = 9.2
    aim = Vector((-0.2, 0, 3.1))
    direction = (aim - Vector((-3.0, -16.0, 6.5))).normalized()
    cam.location = aim - direction * 30.0
    cam.rotation_euler = direction.to_track_quat('-Z', 'Y').to_euler()
    scene.camera = cam
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", 'SUN'))
    scene.collection.objects.link(sun)
    sun.data.energy = 3.2
    sun.data.use_shadow = False
    sun.rotation_euler = (-Vector((-3, -4, 6))).to_track_quat('-Z', 'Y').to_euler()
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 64
    scene.render.filepath = os.path.join(OUT, f"{name}_{state}.png")
    bpy.ops.render.render(write_still=True)
    print("[rei]", scene.render.filepath)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for name in [a for a in ARGS[1:] if a in STATES] or STATES:
        render(name)
