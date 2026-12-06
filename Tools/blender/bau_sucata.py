"""The reward chest (2026-12-03, user: "por agora o baú parece um café... não tem nada a ver com baú"): a scrap-metal
strongbox in the sticker style of the machines (the same materials, ink outline, camera and light as rei_sucata.py).

Run: blender -b --factory-startup -P Tools/blender/bau_sucata.py -- <output folder>
Writes bau_closed.png (lid down, padlock) and bau_open.png (lid thrown back, gold and light inside).
Own design, modelled by this script; nothing here is AI generated.
"""

import math
import os
import sys

from mathutils import Matrix, Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
# The shared toon helpers are the studio cast package's (studiokit K.v4f): side by side; STUDIOCAST_BLENDER overrides.
sys.path.insert(0, os.environ.get("STUDIOCAST_BLENDER") or os.path.normpath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "studiokit", "com.jungledegree.studiocast", "Tools~", "blender")))
import bibopzi_conceitos as K  # noqa: E402
import rei_sucata as R  # noqa: E402

box, sphere, cylinder = R.box, R.sphere, R.cylinder

WIDTH, DEPTH, BODY, LID = 5.6, 3.4, 2.5, 1.5
FLOOR = 1.0  # the body's bottom: the chest sits in the middle of the machines' framing
OPEN_ANGLE = -1.15  # the lid thrown back about its rear hinge (radians about x)


def chest(state):
    opened = state == "open"
    steel, dark = K.toon("chest", K.hexc("5b7f8a")), K.toon("slate_dark", R.SLATE_DARK)
    plate, gold, rust = K.toon("plate", R.PLATE), K.toon("gold", R.GOLD), K.toon("rust", R.RUST)
    ink, glow, cream = K.flat("eye", K.INK), K.flat("glow", (1.0, 0.9, 0.55)), K.flat("spark", (1.0, 0.98, 0.9))
    front, top = -DEPTH / 2, FLOOR + BODY

    for sx in (-1, 1):
        for y in (-1.0, 1.0):
            box((sx * 2.1, y, FLOOR - 0.25), (0.9, 0.8, 0.6), dark, bevel=0.15)
    box((0, 0, FLOOR + BODY / 2), (WIDTH, DEPTH, BODY), steel, bevel=0.22)
    box((0, 0, top - 0.2), (WIDTH + 0.2, DEPTH + 0.2, 0.42), gold, bevel=0.1)
    for sx in (-1, 1):
        box((sx * (WIDTH / 2 - 0.45), front - 0.02, FLOOR + BODY / 2 - 0.2), (0.62, 0.18, BODY - 0.5), gold, bevel=0.07)
        for z in (FLOOR + 0.45, FLOOR + 1.45):
            sphere((sx * (WIDTH / 2 - 0.45), front - 0.14, z), 0.13, plate, outline=0.03)
    for x in (-1.1, 1.1):
        box((x, front - 0.02, FLOOR + 0.55), (1.1, 0.12, 0.5), rust, bevel=0.06, rot=(0, 0.06 if x > 0 else -0.04, 0))

    # The lid, built closed and turned about the rear hinge when open.
    hinge = Vector((0, DEPTH / 2, top))
    turn = Matrix.Rotation(OPEN_ANGLE if opened else 0.0, 4, 'X')

    def on_lid(offset):
        return hinge + turn @ (Vector(offset) - hinge)

    lid_rot = (OPEN_ANGLE if opened else 0.0, 0, 0)
    box(on_lid((0, 0, top + LID / 2)), (WIDTH + 0.1, DEPTH + 0.1, LID), steel, bevel=0.55, rot=lid_rot)
    for x in (-(WIDTH / 2 - 0.45), 0.0, WIDTH / 2 - 0.45):
        box(on_lid((x, 0, top + LID / 2 + 0.02)), (0.62, DEPTH + 0.3, LID + 0.12), gold, bevel=0.5, rot=lid_rot)
    box(on_lid((0, 0, top + 0.16)), (WIDTH + 0.3, DEPTH + 0.3, 0.3), dark, bevel=0.08, rot=lid_rot)
    for sx in (-1, 1):
        cylinder((sx * 1.6, DEPTH / 2 + 0.12, top), 0.2, 0.7, plate, rot=(0, math.pi / 2, 0))

    # The lock plate with its keyhole; the padlock hangs open at the side when the chest is.
    box((0, front - 0.1, top - 0.55), (1.25, 0.22, 1.25), gold, bevel=0.16)
    sphere((0, front - 0.24, top - 0.45), (0.2, 0.05, 0.2), ink, outline=0)
    box((0, front - 0.24, top - 0.72), (0.14, 0.05, 0.36), ink, bevel=0.02, outline=0)
    if not opened:
        box((0, front - 0.16, top + 0.2), (0.6, 0.2, 0.5), plate, bevel=0.1)
        return

    box((0, 0, top - 0.05), (WIDTH - 0.5, DEPTH - 0.5, 0.2), glow, bevel=0.05, outline=0)
    coins = ((-1.5, -0.4, 0.2, 0.3), (-0.5, 0.2, 0.34, -0.2), (0.6, -0.3, 0.26, 0.5), (1.5, 0.3, 0.2, -0.4), (0.0, -0.9, 0.18, 0.1),
             (-1.0, 0.7, 0.3, 0.6), (1.0, 0.8, 0.36, -0.6))
    for x, y, lift, lean in coins:
        cylinder((x, y, top + lift), 0.5, 0.16, gold, rot=(0.5 + lean, lean, 0))
    cylinder((0.2, -0.2, top + 0.75), 0.42, 0.8, plate, rot=(0.3, 0.4, 0))  # a bolt among the gold: scrap treasure
    sphere((0.2, -0.2, top + 1.2), (0.6, 0.6, 0.3), plate)
    for x, z, r in ((-2.2, top + 1.7, 0.2), (2.4, top + 1.3, 0.16), (-0.9, top + 2.3, 0.14), (1.3, top + 2.5, 0.22), (0.1, top + 3.0, 0.12)):
        sphere((x, -0.6, z), (r, 0.04, r * 1.9), cream, outline=0.025)
        sphere((x, -0.6, z), (r * 1.9, 0.04, r), cream, outline=0.025)


if __name__ == "__main__":
    os.makedirs(R.OUT, exist_ok=True)
    for state in ("closed", "open"):
        R.render(state, chest, "bau")
