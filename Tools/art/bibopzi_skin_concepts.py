"""Concept renders of the Bibopzi skin family (universo-bibopzi, 2026-11-29): paints, accessories and sibling bodies.

Blender script (the pinned 5.3, no UI). It loads the detailed Bibopzi (the studio cast package's Tools~/blender/out/bibopzi_detail.json,
the leader's mesh), paints its vertex colors per concept, puts the painted face of the game's atlas on the front
(Assets/Claybreak/Content/Style/BibopziFaces.png, cell 0, the same UV0 and face mask as the game) and adds the accessory of the
concept from simple primitives. EEVEE with a glossy vinyl material, 3/4 view, one PNG per concept. These are CONCEPTS for the
user's decision (docs/decisoes.md), not game assets: the chosen ones are modelled in the package's bibopzi.py afterwards.

Run (Git Bash, repository root):
  "/c/Program Files/Blender Foundation/Blender 5.3/blender.exe" -b --factory-startup -P Tools/art/bibopzi_skin_concepts.py -- <out folder>
Then: python -X utf8 Tools/art/bibopzi_skin_sheet.py <out folder> docs/art/universo-bibopzi
"""

import json
import math
import os
import sys

import bpy
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
# The studio cast package (studiokit K.v4f): the repositories sit side by side; STUDIOCAST overrides.
CAST = os.environ.get("STUDIOCAST") or os.path.join(ROOT, "..", "studiokit", "com.jungledegree.studiocast")
DETAIL = os.path.join(CAST, "Tools~", "blender", "out", "bibopzi_detail.json")
ATLAS = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Style", "BibopziFaces.png")
COLUMNS, ROWS, INSET = 4, 2, 0.06  # BibopziFaceArt: FaceRules.AtlasColumns/Rows and Inset

HEAD_TOP = 0.624


def srgb(hexcode):
    h = hexcode.lstrip("#")
    c = [int(h[i:i + 2], 16) / 255.0 for i in (0, 2, 4)]
    return tuple(x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c)


# Default look of the game's renders: the pink of the reference sheet (D36), the orange parts, the cream belly.
BASE = {"body": "#F0559A", "orange": "#FF8A3D", "cream": "#FFF1DC", "key": "#2E3E55", "steel": "#C8CED6"}

# id: (title, group, colors over BASE, accessory, body scale (x, y, z) in Blender axes)
CONCEPTS = [
    ("atual", "BIBOPZI (hoje)", "base", {}, None, (1, 1, 1)),
    # Paints: the same robot, two or three vinyl colors (body, parts, belly).
    ("menta", "MINT CHIP", "pintura", {"body": "#7FDCC0", "orange": "#6B4232", "cream": "#FFF6E6"}, None, (1, 1, 1)),
    ("planta", "BLUEPRINT", "pintura", {"body": "#4C78F0", "orange": "#FFD23F", "cream": "#EAF2FF", "key": "#FFD23F"}, None, (1, 1, 1)),
    ("uva", "GRAPE", "pintura", {"body": "#9C6BFF", "orange": "#FFD23F", "cream": "#F3EDFF", "key": "#FFD23F"}, None, (1, 1, 1)),
    ("sorvete", "SORBET", "pintura", {"body": "#FFB48A", "orange": "#2FB3C4", "cream": "#FFF6EC", "key": "#2FB3C4"}, None, (1, 1, 1)),
    ("banana", "BANANA", "pintura", {"body": "#FFD84A", "orange": "#3F8CFF", "cream": "#FFFFFF"}, None, (1, 1, 1)),
    ("chiclete", "BUBBLE POP", "pintura", {"body": "#C49BFF", "orange": "#7FE3B8", "cream": "#FFFFFF", "key": "#7FE3B8"}, None, (1, 1, 1)),
    # Accessories: the default robot (any paint) with one piece.
    ("bombeiro", "FIREBOP", "acessorio", {}, "firehat", (1, 1, 1)),
    ("chef", "CHEF BOP", "acessorio", {}, "chef", (1, 1, 1)),
    ("astro", "ASTRO BOP", "acessorio", {}, "astro", (1, 1, 1)),
    ("obra", "BUILDER BOP", "acessorio", {}, "hardhat", (1, 1, 1)),
    ("dj", "DJ BOP", "acessorio", {}, "headphones", (1, 1, 1)),
    ("helice", "HELI BOP", "acessorio", {}, "propeller", (1, 1, 1)),
    # Siblings: the same parts on another body proportion.
    ("bibolao", "BIBOLAO (alto)", "familia", {"body": "#6FA8FF"}, None, (0.86, 0.86, 1.28)),
    ("bibolinha", "BIBOLINHA (redondo)", "familia", {"body": "#FFC94A"}, None, (1.3, 1.3, 0.8)),
]


def load_detail():
    with open(DETAIL, encoding="utf-8") as f:
        d = json.load(f)
    n = d["vertexCount"]
    pos = d["positions"]
    verts = [(-pos[3 * i], -pos[3 * i + 2], pos[3 * i + 1]) for i in range(n)]  # unity -> blender
    idx = d["indices"]
    faces = [(idx[3 * i], idx[3 * i + 2], idx[3 * i + 1]) for i in range(len(idx) // 3)]
    return d, verts, faces


def atlas_uv(u, v):
    # ToonFaceUV for cell 0 (column 0, row 0 at the top), the game's inset.
    lu = INSET + min(max(u, 0.0), 1.0) * (1 - 2 * INSET)
    lv = INSET + min(max(v, 0.0), 1.0) * (1 - 2 * INSET)
    return (lu / COLUMNS, 1.0 - (1.0 - lv) / ROWS)


def build_bibopzi(d, verts, faces, colors, scale):
    mesh = bpy.data.meshes.new("Bibopzi")
    sx, sy, sz = scale
    mesh.from_pydata([(x * sx, y * sy, z * sz) for x, y, z in verts], [], faces)
    nor = d["normals"]
    n = d["vertexCount"]
    mesh.normals_split_custom_set_from_vertices([(-nor[3 * i], -nor[3 * i + 2], nor[3 * i + 1]) for i in range(n)])
    for poly in mesh.polygons:
        poly.use_smooth = True
    col = mesh.color_attributes.new("Col", 'FLOAT_COLOR', 'POINT')
    mask = mesh.attributes.new("FaceMask", 'FLOAT', 'POINT')
    palette = d["palette"]
    look = dict(BASE)
    look.update(colors)
    for i in range(n):
        entry = palette[d["colors"][i]]
        name = entry["name"]
        rgb = srgb(look[name]) if name in look else tuple(entry["linear"])
        col.data[i].color = (*rgb, 1.0)
        mask.data[i].value = d["uv2"][4 * i + 3]
    uv_layer = mesh.uv_layers.new(name="Face")
    uv = d["uv"]
    for loop in mesh.loops:
        vi = loop.vertex_index
        uv_layer.data[loop.index].uv = atlas_uv(uv[2 * vi], uv[2 * vi + 1])
    obj = bpy.data.objects.new("Bibopzi", mesh)
    bpy.context.scene.collection.objects.link(obj)
    obj.data.materials.append(vinyl_body())
    return obj


def vinyl_body():
    mat = bpy.data.materials.new("VinylBody")
    mat.use_nodes = True
    nodes, links = mat.node_tree.nodes, mat.node_tree.links
    bsdf = nodes["Principled BSDF"]
    bsdf.inputs["Roughness"].default_value = 0.32
    attr = nodes.new("ShaderNodeVertexColor")
    attr.layer_name = "Col"
    mask = nodes.new("ShaderNodeAttribute")
    mask.attribute_name = "FaceMask"
    uvmap = nodes.new("ShaderNodeUVMap")
    uvmap.uv_map = "Face"
    tex = nodes.new("ShaderNodeTexImage")
    tex.image = bpy.data.images.load(ATLAS)
    tex.interpolation = 'Linear'
    tex.extension = 'CLIP'
    links.new(uvmap.outputs["UV"], tex.inputs["Vector"])
    amount = nodes.new("ShaderNodeMath")
    amount.operation = 'MULTIPLY'
    links.new(tex.outputs["Alpha"], amount.inputs[0])
    links.new(mask.outputs["Fac"], amount.inputs[1])
    mix = nodes.new("ShaderNodeMix")
    mix.data_type = 'RGBA'
    links.new(amount.outputs[0], mix.inputs["Factor"])
    links.new(attr.outputs["Color"], mix.inputs["A"])
    links.new(tex.outputs["Color"], mix.inputs["B"])
    links.new(mix.outputs["Result"], bsdf.inputs["Base Color"])
    return mat


def plastic(name, hexcode, roughness=0.3, alpha=1.0, transmission=0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (*srgb(hexcode), 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    if alpha < 1.0:
        bsdf.inputs["Alpha"].default_value = alpha
        mat.surface_render_method = 'BLENDED'
    if transmission > 0.0:
        bsdf.inputs["Transmission Weight"].default_value = transmission
    return mat


def add(obj, mat):
    obj.data.materials.append(mat)
    for poly in obj.data.polygons:
        poly.use_smooth = True
    return obj


def uv_sphere(loc, scale, mat, segments=32, rings=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=1.0, location=loc)
    o = bpy.context.active_object
    o.scale = scale
    return add(o, mat)


def cylinder(loc, radius, depth, mat, rotation=(0, 0, 0), vertices=32):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=loc, rotation=rotation)
    return add(bpy.context.active_object, mat)


def torus(loc, major, minor, mat, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, location=loc, rotation=rotation)
    return add(bpy.context.active_object, mat)


def cone(loc, r1, r2, depth, mat, rotation=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=32, radius1=r1, radius2=r2, depth=depth, location=loc, rotation=rotation)
    return add(bpy.context.active_object, mat)


def hide_spring(obj):
    # The accessories that sit on the head replace the spring topknot: drop the vertices above the head.
    import bmesh
    bm = bmesh.new()
    bm.from_mesh(obj.data)
    gone = [v for v in bm.verts if v.co.z > HEAD_TOP + 0.005 and abs(v.co.x) < 0.06 and abs(v.co.y) < 0.06]
    bmesh.ops.delete(bm, geom=gone, context='VERTS')
    bm.to_mesh(obj.data)
    bm.free()


def accessory(kind, body):
    top = HEAD_TOP
    if kind == "firehat":
        hide_spring(body)
        red = plastic("FireRed", "#E8352E", 0.28)
        uv_sphere((0, 0, top - 0.035), (0.165, 0.17, 0.11), red)
        cylinder((0, 0.02, top - 0.075), 0.2, 0.018, red)  # brim, longer at the back
        cylinder((0, -0.13, top - 0.01), 0.045, 0.012, plastic("Badge", "#FFD23F", 0.25), rotation=(math.radians(80), 0, 0))
        uv_sphere((0, 0, top + 0.07), (0.018, 0.12, 0.022), red)  # crest front to back
    elif kind == "chef":
        hide_spring(body)
        white = plastic("ChefWhite", "#FBF7F0", 0.45)
        cylinder((0, 0, top + 0.02), 0.115, 0.1, white)
        for a in range(6):
            ang = a * math.pi / 3
            uv_sphere((math.cos(ang) * 0.07, math.sin(ang) * 0.07, top + 0.12), (0.075, 0.075, 0.065), white)
        uv_sphere((0, 0, top + 0.15), (0.09, 0.09, 0.07), white)
    elif kind == "astro":
        glass = plastic("Glass", "#BFE8FF", 0.05, alpha=0.28)
        uv_sphere((0, 0, 0.55), (0.215, 0.215, 0.235), glass, 48, 24)
        torus((0, 0, 0.37), 0.185, 0.028, plastic("Collar", "#F4F7FB", 0.3))
        uv_sphere((0, 0, 0.8), (0.025, 0.025, 0.025), plastic("Beacon", "#FF5446", 0.2))
    elif kind == "hardhat":
        hide_spring(body)
        yellow = plastic("Yellow", "#FFC21A", 0.3)
        uv_sphere((0, 0, top - 0.03), (0.16, 0.165, 0.11), yellow)
        cylinder((0, -0.03, top - 0.07), 0.2, 0.016, yellow)
        uv_sphere((0, 0, top + 0.075), (0.02, 0.15, 0.02), yellow)
        cylinder((0, -0.15, top - 0.02), 0.022, 0.03, plastic("Lamp", "#FFF6C9", 0.1), rotation=(math.radians(90), 0, 0))
    elif kind == "headphones":
        dark = plastic("Phones", "#2E2E3A", 0.3)
        accent = plastic("PhonesCup", "#3FD3C4", 0.25)
        torus((0, 0, 0.48), 0.19, 0.016, dark, rotation=(0, math.radians(90), 0))
        for side in (-1, 1):
            cylinder((side * 0.17, 0, 0.47), 0.06, 0.05, accent, rotation=(0, math.radians(90), 0))
    elif kind == "propeller":
        hide_spring(body)
        cap = plastic("Cap", "#4C78F0", 0.3)
        uv_sphere((0, 0, top - 0.025), (0.15, 0.155, 0.09), cap)
        cylinder((0, 0, top + 0.08), 0.008, 0.1, plastic("Stem", "#C8CED6", 0.2))
        blade = plastic("Blade", "#FFD23F", 0.25)
        for side in (-1, 1):
            uv_sphere((side * 0.09, 0, top + 0.13), (0.095, 0.042, 0.014), blade)
        uv_sphere((0, 0, top + 0.135), (0.018, 0.018, 0.014), plastic("Hub", "#E8352E", 0.25))


def setup_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE'
    scene.render.resolution_x = 520
    scene.render.resolution_y = 640
    scene.render.film_transparent = False
    scene.view_settings.view_transform = 'Standard'
    world = bpy.data.worlds.new("World")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs["Color"].default_value = (*srgb("#2A3557"), 1.0)
    world.node_tree.nodes["Background"].inputs["Strength"].default_value = 0.9
    scene.world = world
    key = bpy.data.lights.new("Key", 'SUN')
    key.energy = 3.2
    key.color = srgb("#FFE9D2")
    k = bpy.data.objects.new("Key", key)
    k.rotation_euler = (math.radians(50), math.radians(-10), math.radians(-35))
    scene.collection.objects.link(k)
    rim = bpy.data.lights.new("Rim", 'SUN')
    rim.energy = 2.0
    rim.color = srgb("#B9D4FF")
    r = bpy.data.objects.new("Rim", rim)
    r.rotation_euler = (math.radians(60), 0, math.radians(160))
    scene.collection.objects.link(r)
    cam_data = bpy.data.cameras.new("Cam")
    cam_data.type = 'ORTHO'
    cam_data.ortho_scale = 1.12
    cam = bpy.data.objects.new("Cam", cam_data)
    scene.collection.objects.link(cam)
    scene.camera = cam
    a, p = math.radians(25), math.radians(10)
    target = Vector((0, 0, 0.42))
    d = Vector((math.sin(a) * math.cos(p), -math.cos(a) * math.cos(p), math.sin(p)))
    cam.location = target + d * 4
    cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler()
    floor = bpy.data.meshes.new("Floor")
    floor.from_pydata([(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [], [(0, 1, 2, 3)])
    fo = bpy.data.objects.new("Floor", floor)
    fo.data.materials.append(plastic("FloorMat", "#3A4870", 0.8))
    scene.collection.objects.link(fo)
    return scene


def main():
    out = sys.argv[sys.argv.index("--") + 1]
    os.makedirs(out, exist_ok=True)
    d, verts, faces = load_detail()
    manifest = []
    for cid, title, group, colors, acc, scale in CONCEPTS:
        scene = setup_scene()
        body = build_bibopzi(d, verts, faces, colors, scale)
        if acc:
            accessory(acc, body)
        path = os.path.join(out, f"{cid}.png")
        scene.render.filepath = path
        bpy.ops.render.render(write_still=True)
        manifest.append({"id": cid, "title": title, "group": group, "png": f"{cid}.png"})
        print(f"[concepts] {cid}")
    with open(os.path.join(out, "concepts.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump(manifest, f, ensure_ascii=False, indent=1)


main()
