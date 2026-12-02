"""D45: three concept models of a redesigned Bibopzi (robot with parts, real legs and arms), rendered as toon "stickers".

Run: blender -b --factory-startup -P Tools/blender/bibopzi_conceitos.py -- <output folder>
Writes <concept>_<view>_<paint>.png with a transparent background (EEVEE, 2-tone toon shading through Shader-to-RGB, dark
outline by inverted hull). Concepts: evo (the capsule with real limbs), atleta (head + torso, visor face), mecha (action
figure). Views: hero (3/4 front, standing), runfront, runback (the run camera, from behind and above).
Concept art for a decision card only: nothing here is read by the game, and nothing is AI generated.
"""

import math
import os
import sys

import bpy
from mathutils import Vector

OUT = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "."
INK = (0.15, 0.12, 0.20)
OUTLINE = 0.032


def lin(c):
    return tuple(((v + 0.055) / 1.055) ** 2.4 if v > 0.04045 else v / 12.92 for v in c)


def hexc(h):
    return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))


PAINTS = {"verde": hexc("4fc46a"), "rosa": hexc("ff46a0")}
ACCENT = hexc("ffc428")
STEEL = hexc("5a5f7a")
WHITE = hexc("f4f0ec")
VISOR = hexc("2a2440")
GLOW = hexc("b8f4ff")

_mats = {}


def toon(name, rgb):
    if name in _mats:
        return _mats[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    diff = nt.nodes.new("ShaderNodeBsdfDiffuse")
    s2r = nt.nodes.new("ShaderNodeShaderToRGB")
    ramp = nt.nodes.new("ShaderNodeValToRGB")
    ramp.color_ramp.interpolation = 'CONSTANT'
    dark = tuple(v * f for v, f in zip(rgb, (0.66, 0.58, 0.74)))  # shadow leans to purple, never grey
    light = tuple(v + (1 - v) * 0.45 for v in rgb)
    e = ramp.color_ramp.elements
    e[0].position, e[0].color = 0.0, (*lin(dark), 1)
    e[1].position, e[1].color = 0.28, (*lin(rgb), 1)
    hi = e.new(0.86)
    hi.color = (*lin(light), 1)
    em = nt.nodes.new("ShaderNodeEmission")
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    nt.links.new(diff.outputs[0], s2r.inputs[0])
    nt.links.new(s2r.outputs[0], ramp.inputs[0])
    nt.links.new(ramp.outputs[0], em.inputs[0])
    nt.links.new(em.outputs[0], out.inputs[0])
    _mats[name] = m
    return m


def flat(name, rgb):
    if name in _mats:
        return _mats[name]
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    nt = m.node_tree
    nt.nodes.clear()
    em = nt.nodes.new("ShaderNodeEmission")
    em.inputs[0].default_value = (*lin(rgb), 1)
    out = nt.nodes.new("ShaderNodeOutputMaterial")
    nt.links.new(em.outputs[0], out.inputs[0])
    _mats[name] = m
    return m


def ink():
    m = flat("ink", INK)
    m.use_backface_culling = True
    return m


def finish(obj, mat, outline=OUTLINE, smooth=True):
    obj.data.materials.append(mat)
    if smooth:
        for p in obj.data.polygons:
            p.use_smooth = True
    if outline:
        obj.data.materials.append(ink())
        mod = obj.modifiers.new("outline", 'SOLIDIFY')
        mod.thickness = outline
        mod.offset = 1
        mod.use_flip_normals = True
        mod.material_offset = 1
        mod.use_rim = False
    return obj


def sphere(loc, scale, mat, outline=OUTLINE, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=64, ring_count=32, location=loc, rotation=rot)
    o = bpy.context.object
    o.scale = scale if isinstance(scale, tuple) else (scale,) * 3
    bpy.ops.object.transform_apply(scale=True)
    return finish(o, mat, outline)


def box(loc, size, mat, bevel=0.08, rot=(0, 0, 0), outline=OUTLINE, taper=None):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc, rotation=rot)
    o = bpy.context.object
    o.scale = size
    bpy.ops.object.transform_apply(scale=True)
    if taper:  # narrower at the bottom (taper < 1) or at the top (taper > 1)
        for v in o.data.vertices:
            if v.co.z < 0:
                v.co.x *= taper
                v.co.y *= (1 + taper) / 2
    b = o.modifiers.new("bevel", 'BEVEL')
    b.width = bevel
    b.segments = 5
    b.limit_method = 'ANGLE'
    o.modifiers.new("wn", 'WEIGHTED_NORMAL')
    return finish(o, mat, outline)


def capsule(p0, p1, r, mat, r1=None):
    p0, p1 = Vector(p0), Vector(p1)
    d = p1 - p0
    r1 = r if r1 is None else r1
    bpy.ops.mesh.primitive_cone_add(vertices=28, radius1=r, radius2=r1, depth=d.length, location=(p0 + p1) / 2)
    o = bpy.context.object
    o.rotation_euler = d.to_track_quat('Z', 'Y').to_euler()
    finish(o, mat)
    sphere(p0, r, mat)
    sphere(p1, r1, mat)


def cylinder(loc, r, depth, mat, rot=(0, 0, 0), outline=OUTLINE):
    bpy.ops.mesh.primitive_cylinder_add(vertices=28, radius=r, depth=depth, location=loc, rotation=rot)
    return finish(bpy.context.object, mat, outline)


def torus(loc, R, r, mat):
    bpy.ops.mesh.primitive_torus_add(location=loc, major_radius=R, minor_radius=r, major_segments=28, minor_segments=10)
    return finish(bpy.context.object, mat, outline=OUTLINE * 0.6)


def spring(base, mat, scale=1.0):
    x, y, z = base
    for i in range(3):
        torus((x, y, z + (0.035 + i * 0.05) * scale), 0.075 * scale, 0.026 * scale, mat)
    sphere((x, y, z + 0.27 * scale), 0.095 * scale, mat)


def swing(p, length, angle, side=0.0):
    """Next joint from p: angle 0 = straight down, positive = forward (-Y); side = outward lean in X."""
    return Vector(p) + Vector((side * length, -math.sin(angle) * length, -math.cos(angle) * length))


POSES = {
    # (thigh, knee) left/right, (shoulder, elbow) left/right, lean
    "stand": dict(legs=((0.06, -0.05), (-0.04, -0.05)), arms=((0.25, 0.5), (-0.1, 0.35)), lean=0.0),
    "run": dict(legs=((0.95, -0.75), (-0.55, -1.15)), arms=((-0.9, 1.5), (1.0, 1.4)), lean=0.2),
}


def limbs(hip_z, hip_x, thigh, shin, sho_z, sho_x, upper, fore, pose):
    P = POSES[pose]
    out = {}
    for i, sx in enumerate((-1, 1)):
        a, k = P["legs"][i]
        hip = Vector((sx * hip_x, 0, hip_z))
        knee = swing(hip, thigh, a)
        foot = swing(knee, shin, a + k)
        s, e = P["arms"][i]
        sho = Vector((sx * sho_x, 0, sho_z))
        elb = swing(sho, upper, s, side=sx * 0.22)
        hand = swing(elb, fore, s + e, side=sx * 0.05)
        out[sx] = (hip, knee, foot, sho, elb, hand, a + k)
    return out


def shoe(p, pitch, mat, size=(0.2, 0.34, 0.14)):
    box((p.x, p.y - size[1] * 0.22 * math.cos(pitch), p.z - 0.02), size, mat, bevel=0.06, rot=(-pitch * 0.6, 0, 0))


def surface_y(x, dz, rx, ry, rz):
    return -ry * math.sqrt(max(0.0, 1 - (x / rx) ** 2 - (dz / rz) ** 2))


def brow(x, y, z, sx, mat, w=0.17):
    box((x, y, z), (w, 0.05, 0.05), mat, bevel=0.02, rot=(0, -sx * 0.38, 0), outline=0)


# ---- concepts ---------------------------------------------------------------------------------------------------

def evo(pose, paint):
    """The capsule everyone knows, now with a waist, knees and elbows; determined eyes, chest plate instead of a belly."""
    body = toon("body_" + paint, PAINTS[paint])
    acc, steel = toon("accent", ACCENT), toon("steel", STEEL)
    L = limbs(0.62, 0.2, 0.3, 0.3, 1.22, 0.47, 0.3, 0.28, pose)
    cz, rx, ry, rz = 1.2, 0.47, 0.42, 0.66
    sphere((0, 0, cz), (rx, ry, rz), body)
    for sx in (-1, 1):
        hip, knee, foot, sho, elb, hand, pitch = L[sx]
        capsule(hip, knee, 0.085, steel)
        capsule(knee, foot, 0.085, steel)
        sphere(knee, 0.1, acc)
        shoe(foot, pitch, acc)
        capsule(sho, elb, 0.07, steel)
        capsule(elb, hand, 0.07, steel)
        sphere(hand, 0.125, acc)
        sphere(sho, 0.11, acc)
        ex, ez = sx * 0.17, cz + 0.2
        ey = surface_y(ex, ez - cz, rx, ry, rz)
        sphere((ex, ey - 0.01, ez), (0.075, 0.03, 0.1), flat("eye", INK), outline=0)
        sphere((ex - 0.02, ey - 0.04, ez + 0.035), (0.025, 0.012, 0.03), flat("glint", (1, 1, 1)), outline=0)
        brow(ex, ey - 0.03, ez + 0.14, sx, flat("eye", INK))
    my = surface_y(0, 0.02, rx, ry, rz)
    box((0, my - 0.005, cz + 0.02), (0.2, 0.04, 0.045), flat("eye", INK), bevel=0.015, outline=0)
    py = surface_y(0, -0.3, rx, ry, rz)
    box((0, py + 0.03, cz - 0.3), (0.34, 0.1, 0.22), toon("white", WHITE), bevel=0.05, rot=(-0.45, 0, 0), outline=0.012)
    spring((0, 0, cz + rz - 0.02), acc)


def atleta(pose, paint):
    """Head and torso apart: helmet head with a dark visor and light eyes, shoulders, sneakers. About 3 heads tall."""
    body = toon("body_" + paint, PAINTS[paint])
    acc, steel, white = toon("accent", ACCENT), toon("steel", STEEL), toon("white", WHITE)
    L = limbs(0.74, 0.17, 0.34, 0.36, 1.3, 0.4, 0.3, 0.3, pose)
    box((0, 0, 1.06), (0.58, 0.38, 0.56), body, bevel=0.14, taper=0.72)
    box((0, -0.19, 1.12), (0.3, 0.06, 0.2), white, bevel=0.04, outline=0.012)
    cylinder((0, 0, 0.76), 0.2, 0.1, steel)
    hz = 1.72
    box((0, 0, hz), (0.78, 0.62, 0.58), body, bevel=0.2)
    box((0, -0.29, hz - 0.02), (0.62, 0.1, 0.36), white, bevel=0.1, outline=0.014)  # light face plate, ink eyes
    for sx in (-1, 1):
        hip, knee, foot, sho, elb, hand, pitch = L[sx]
        capsule(hip, knee, 0.09, steel)
        capsule(knee, foot, 0.1, body, r1=0.12)
        sphere(knee, 0.105, acc)
        shoe(foot, pitch, white, size=(0.23, 0.4, 0.16))
        sphere(sho, 0.14, acc)
        capsule(sho, elb, 0.075, steel)
        capsule(elb, hand, 0.085, body, r1=0.1)
        sphere(hand, 0.13, white)
        cylinder((sx * 0.4, 0, hz), 0.1, 0.08, acc, rot=(0, math.pi / 2, 0))
        sphere((sx * 0.16, -0.345, hz - 0.02), (0.07, 0.025, 0.095), flat("eye", INK), outline=0)
        sphere((sx * 0.16 - 0.02, -0.37, hz + 0.015), (0.022, 0.01, 0.028), flat("glint", (1, 1, 1)), outline=0)
        brow(sx * 0.16, -0.36, hz + 0.115, sx, flat("eye", INK), w=0.19)
    box((0.03, -0.345, hz - 0.15), (0.16, 0.03, 0.035), flat("eye", INK), bevel=0.012, rot=(0, -0.18, 0), outline=0)
    spring((0, 0, hz + 0.28), acc, scale=0.8)


def mecha(pose, paint):
    """Action figure: shoulder pads, chest core, thick forearms and shins, helmet with a fin and a visor band."""
    body = toon("body_" + paint, PAINTS[paint])
    acc, steel, white = toon("accent", ACCENT), toon("steel", STEEL), toon("white", WHITE)
    L = limbs(0.86, 0.19, 0.38, 0.42, 1.5, 0.46, 0.32, 0.34, pose)
    box((0, 0, 1.24), (0.74, 0.42, 0.6), body, bevel=0.08, taper=0.6)
    box((0, 0, 0.9), (0.42, 0.3, 0.16), steel, bevel=0.05)
    sphere((0, -0.2, 1.3), (0.12, 0.07, 0.12), acc)
    hz = 1.84
    box((0, 0, hz), (0.5, 0.48, 0.44), body, bevel=0.1)
    box((0, -0.22, hz + 0.03), (0.44, 0.08, 0.13), flat("visor", VISOR), bevel=0.03, outline=0.012)
    for sx in (-1, 1):
        hip, knee, foot, sho, elb, hand, pitch = L[sx]
        capsule(hip, knee, 0.085, steel)
        mid = (knee + foot) / 2
        capsule(knee, foot, 0.08, steel)
        box(mid, (0.2, 0.22, 0.34), body, bevel=0.06, rot=(-(pitch) * 1.0, 0, 0))
        sphere(knee, 0.11, acc)
        shoe(foot, pitch, steel, size=(0.24, 0.42, 0.16))
        box((sho.x + sx * 0.06, 0, sho.z + 0.06), (0.3, 0.36, 0.2), steel, bevel=0.07, rot=(0, sx * 0.3, 0))
        capsule(sho, elb, 0.07, steel)
        capsule(elb, hand, 0.11, body, r1=0.13)
        box(hand, (0.2, 0.2, 0.2), steel, bevel=0.06)
        box((sx * 0.1, -0.265, hz + 0.03), (0.13, 0.02, 0.06), flat("glow", GLOW), bevel=0.012, rot=(0, -sx * 0.25, 0),
            outline=0)
        box((0, 0.02, hz + 0.3), (0.07, 0.36, 0.22), acc, bevel=0.03)  # one crest, front to back
    box((0, -0.23, hz - 0.13), (0.2, 0.06, 0.1), steel, bevel=0.03, outline=0.012)


CONCEPTS = {"evo": (evo, 2.25), "atleta": (atleta, 2.3), "mecha": (mecha, 2.5)}
VIEWS = {
    "hero": ("stand", (-2.6, -7.0, 2.0), (-3, -4, 6)),
    "runfront": ("run", (2.2, -7.0, 1.8), (-3, -4, 6)),
    "runback": ("run", (0.0, 6.0, 4.6), (-3, 4, 6)),
}


def render(concept, view, paint):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    _mats.clear()
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE_NEXT' if 'BLENDER_EEVEE_NEXT' in [
        e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE'
    scene.render.film_transparent = True
    scene.view_settings.view_transform = 'Standard'
    scene.render.resolution_x, scene.render.resolution_y = 640, 800
    scene.render.image_settings.file_format = 'PNG'
    scene.render.image_settings.color_mode = 'RGBA'
    fn, height = CONCEPTS[concept]
    pose, cam_pos, sun_from = VIEWS[view]
    fn(pose, paint)
    lean = POSES[pose]["lean"]
    if lean:
        pivot = bpy.data.objects.new("pivot", None)
        scene.collection.objects.link(pivot)
        pivot.location = (0, 0, 0.7)
        for o in list(scene.objects):
            if o is not pivot:
                o.parent = pivot
                o.matrix_parent_inverse = pivot.matrix_world.inverted()
        pivot.rotation_euler = (lean, 0, 0)
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam"))
    scene.collection.objects.link(cam)
    cam.data.type = 'ORTHO'
    cam.data.ortho_scale = 3.3 if pose == 'stand' else 3.7
    cam.location = cam_pos
    target = Vector((0, 0, height * 0.47))
    cam.rotation_euler = (target - Vector(cam_pos)).to_track_quat('-Z', 'Y').to_euler()
    scene.camera = cam
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", 'SUN'))
    scene.collection.objects.link(sun)
    sun.data.energy = 3.2
    sun.data.use_shadow = False
    if hasattr(scene, 'eevee') and hasattr(scene.eevee, 'taa_render_samples'):
        scene.eevee.taa_render_samples = 64
    sun.rotation_euler = (-Vector(sun_from)).to_track_quat('-Z', 'Y').to_euler()
    scene.render.filepath = os.path.join(OUT, f"{concept}_{view}_{paint}.png")
    bpy.ops.render.render(write_still=True)
    print("[conceitos]", scene.render.filepath)


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for c in CONCEPTS:
        for v in VIEWS:
            render(c, v, "verde")
        render(c, "runback", "rosa")
