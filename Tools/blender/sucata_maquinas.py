"""D42.4 (D43 = A): the Scrap King's machines - one family per world - and the King as each world's boss.

Run: blender -b --factory-startup -P Tools/blender/sucata_maquinas.py -- <output folder> [names...]
Writes <name>_<state>.png for every machine (the same six states, framing and finish as rei_sucata.py):
  vault    world 1, the park: a safe on stubby legs with a cage on top (the eye in the dial of its door)
  press    the second machine of the early worlds: two columns and a hammer head
  crane    world 2, the docks: a cabin on a mast with a boom and a magnet
  furnace  world 3, the foundry: a fat boiler with a glowing mouth and two stacks
  freezer  world 4, the cold store: a tall frosted locker with a drill
  rei1..rei4  the Scrap King wearing the scrap of worlds 1 to 4 (the bosses)
Own designs, modelled by this script; nothing here is AI generated.
"""

import math
import os
import sys

from mathutils import Vector

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
# The shared toon helpers are the studio cast package's (studiokit K.v4f): side by side; STUDIOCAST_BLENDER overrides.
sys.path.insert(0, os.environ.get("STUDIOCAST_BLENDER") or os.path.normpath(os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "studiokit", "com.jungledegree.studiocast", "Tools~", "blender")))
import bibopzi_conceitos as K  # noqa: E402
import rei_sucata as R  # noqa: E402

box, sphere, cylinder, limb = R.box, R.sphere, R.cylinder, R.limb


def mats():
    return dict(
        slate=K.toon("slate", R.SLATE), dark=K.toon("slate_dark", R.SLATE_DARK), rust=K.toon("rust", R.RUST),
        plate=K.toon("plate", R.PLATE), gold=K.toon("gold", R.GOLD), red=K.toon("red", R.RED),
        cream=K.toon("cream", R.CREAM), smoke=K.toon("smoke", R.SMOKE), ink=K.flat("eye", K.INK),
        glow=K.flat("glow", (1.0, 0.85, 0.6)), ember=K.flat("ember", (1.0, 0.55, 0.15)))


def level(state):
    """hurt 0..3, hit, breathe (the lift of the second idle frame)."""
    return {"hurt1": 1, "hurt2": 2, "down": 3}.get(state, 0), state == "hit", 0.07 if state == "idle1" else 0.0


def face(m, x, y, z, r, state, brows=True):
    """The family's face: one red eye in a dark socket on the plane y, heavy brows; a cross when beaten."""
    hurt, hit, _ = level(state)
    cylinder((x, y, z), r * 1.38, 0.2, m["dark"], rot=(math.pi / 2, 0, 0))
    if hurt == 3:
        for a in (0.78, -0.78):
            box((x, y - 0.14, z), (r * 1.7, 0.06, r * 0.3), m["ink"], bevel=0.03, rot=(0, a, 0), outline=0)
    else:
        squint = 0.55 if hit else 1.0
        sphere((x, y - 0.04, z), (r, r * 0.3, r * squint), m["red"], outline=0.03)
        sphere((x + r * 0.15, y - 0.19, z - 0.02), (r * 0.38, 0.05, r * 0.38 * squint), m["ink"], outline=0)
        sphere((x - r * 0.27, y - 0.22, z + r * 0.27 * squint), (r * 0.15, 0.03, r * 0.15 * squint), m["glow"], outline=0)
    if brows:
        tilt = 0.5 if hit else (0.12 if hurt == 3 else 0.32)
        for sx in (-1, 1):
            box((x + sx * r * 1.2, y - 0.1, z + r * 1.4 + (0.1 if hit else 0)), (r * 1.9, 0.22, r * 0.5), m["dark"], bevel=0.08,
                rot=(0, -sx * tilt, 0))


def teeth(m, x, y, z, width, state, count=4):
    hurt, _, _ = level(state)
    box((x, y, z), (width, 0.16, 0.56), m["dark"], bevel=0.1)
    for i in range(count):
        if hurt >= 2 and i == count - 2:
            continue
        tx = x + (i - (count - 1) / 2) * (width - 0.3) / count
        box((tx, y - 0.1, z + (0.05 if i % 2 else -0.04)), (0.26, 0.08, 0.3), m["cream"], bevel=0.05, outline=0.03)


def puffs(m, x, y, z, state, big=1.0):
    hurt, _, _ = level(state)
    shape = ((0.0, 0.3, 0.3), (0.3, 0.75, 0.38), (-0.1, 1.3, 0.46)) if state != "idle1" else ((0.1, 0.4, 0.34), (-0.25, 0.9, 0.4), (0.2, 1.45, 0.5))
    for dx, dz, r in shape:
        sphere((x + dx, y, z + dz), r * big * (1.3 if hurt >= 2 else 1.0), m["smoke"], outline=0.04)


def rivets(m, y, points):
    for x, z in points:
        sphere((x, y, z), 0.07, m["cream"], outline=0.03)


def vault(state):
    m = mats()
    hurt, hit, up = level(state)
    body = K.toon("vault", K.hexc("5b7f8a"))
    for sx in (-1, 1):
        for y in (-0.7, 0.7):
            box((sx * 1.2, y, 0.4), (0.7, 0.7, 0.8), m["dark"], bevel=0.2)
    bz = 2.5 + up
    box((0, 0, bz), (3.6, 2.4, 3.4), body, bevel=0.3)
    box((0, -1.1, bz), (3.0, 0.3, 2.8), m["slate"], bevel=0.2)
    # the door: a dial with the eye in it, four handles; it hangs open when hurt
    swing = (0, 0, 0) if hurt < 2 else (0, 0.12, 0.0)
    dz = bz + 0.25
    cylinder((0.0, -1.3, dz), 1.15, 0.24, m["plate"], rot=(math.pi / 2 + swing[1], 0, 0))
    face(m, 0.0, -1.42, dz, 0.5, state)
    for k in range(4):
        a = k * math.pi / 2 + math.pi / 4 + (0.5 if hurt >= 1 else 0)
        sphere((math.cos(a) * 1.0, -1.5, dz + math.sin(a) * 1.0), 0.16, m["gold"])
    teeth(m, 0.0, -1.3, bz - 1.25, 1.7, state)
    rivets(m, -1.28, ((-1.3, bz + 1.2), (1.3, bz + 1.2), (-1.3, bz - 1.2), (1.3, bz - 1.2)))
    if hurt >= 1:
        box((1.2, -1.3, bz + 0.9), (0.8, 0.12, 0.7), m["rust"], bevel=0.06, rot=(0, 0.5 if hurt >= 2 else 0.1, 0))
    # the cage on top, with a padlock
    top = bz + 1.7
    lean = 0.0 if hurt < 2 else 0.35
    box((0.0 + lean, 0, top + 0.1), (2.2, 1.6, 0.16), m["dark"], bevel=0.05)
    box((0.0 + lean * 2.4, 0, top + 1.5), (2.2, 1.6, 0.16), m["dark"], bevel=0.05, rot=(0, lean, 0))
    for i in range(6):
        x = -0.95 + i * 0.38
        limb((x + lean, -0.75, top + 0.15), (x + lean * 2.4, -0.75, top + 1.45), 0.05, m["plate"])
    box((0.1 + lean * 1.5, -0.86, top + 0.55), (0.34, 0.1, 0.3), m["gold"], bevel=0.05, outline=0.03)
    # turnstile arms at the sides
    for sx in (-1, 1):
        drop = -0.9 if hurt == 3 else (0.5 if hit else 0.0)
        sphere((sx * 1.95, 0, bz + 0.3), 0.36, m["plate"])
        limb((sx * 1.95, 0, bz + 0.3), (sx * 3.0, -0.5, bz + 0.5 + drop), 0.14, m["rust"])
        limb((sx * 1.95, 0, bz + 0.3), (sx * 2.8, -0.6, bz - 0.7 + drop * 0.3), 0.14, m["rust"])
    if hurt >= 2:
        puffs(m, -0.9, 0.6, top + 1.4, state, 0.8)


def press(state):
    m = mats()
    hurt, hit, up = level(state)
    body = K.toon("press", K.hexc("8a6f9e"))
    box((0, 0, 0.5), (4.4, 2.6, 1.0), m["dark"], bevel=0.25)
    box((0, -0.2, 1.25), (2.2, 2.0, 0.5), m["plate"], bevel=0.12)  # the anvil
    bend = 0.0 if hurt < 2 else 0.14
    for sx in (-1, 1):
        cylinder((sx * 1.75, 0.2, 3.3), 0.3, 4.6, m["plate"], rot=(0, sx * bend, 0))
        cylinder((sx * 1.75, 0.2, 1.3), 0.42, 0.5, m["dark"])
    box((0, 0.2, 5.6), (4.6, 1.5, 0.9), body, bevel=0.2, rot=(0, bend * 0.6, 0))
    rivets(m, -0.58, ((-1.8, 5.6), (1.8, 5.6)))
    # the hammer head: it is the face
    hz = 3.6 + up * 3 - (0.7 if hit else 0.0) - (1.3 if hurt == 3 else 0.0)
    cylinder((0, 0.2, (hz + 5.2) / 2 + 0.6), 0.34, max(0.4, 5.2 - hz), m["rust"])
    box((0, 0, hz), (2.6, 2.0, 1.9), body, bevel=0.25, taper=1.2)
    face(m, 0.0, -1.02, hz + 0.25, 0.42, state)
    teeth(m, 0.0, -1.02, hz - 0.62, 1.5, state)
    if hurt >= 1:
        box((0.85, -1.02, hz + 0.5), (0.6, 0.12, 0.5), m["rust"], bevel=0.06, rot=(0, 0.6 if hurt >= 2 else 0.1, 0))
    cylinder((1.6, 0.9, 6.5), 0.28, 1.0, m["rust"])
    cylinder((1.6, 0.9, 7.02), 0.34, 0.14, m["dark"])
    puffs(m, 1.6, 0.9, 7.1, state, 0.8)


def crane(state):
    m = mats()
    hurt, hit, up = level(state)
    body = K.toon("crane", K.hexc("3f8fa8"))
    for sx in (-1, 1):
        box((sx * 1.4, 0, 0.45), (0.8, 3.0, 0.9), m["dark"], bevel=0.3)
    box((0, 0, 0.8), (2.4, 2.4, 0.5), m["dark"], bevel=0.1)
    box((0, 0.2, 2.6), (1.2, 1.2, 3.4), m["plate"], bevel=0.12)  # the mast
    for z in (1.6, 2.5, 3.4):
        box((0, -0.42, z), (1.0, 0.1, 0.12), m["dark"], bevel=0.03, rot=(0, 0.6, 0), outline=0.03)
    cz = 5.0 + up
    box((0, 0, cz), (3.0, 2.2, 1.9), body, bevel=0.3)  # the cabin
    face(m, -0.2, -1.12, cz + 0.15, 0.45, state)
    teeth(m, -0.2, -1.12, cz - 0.62, 1.5, state)
    rivets(m, -1.12, ((-1.25, cz + 0.7), (1.25, cz + 0.7), (1.25, cz - 0.7)))
    box((0.3, 0, cz + 1.1), (1.6, 1.6, 0.3), m["red"], bevel=0.12)  # a buoy-red roof
    # the boom to his left, a cable and the magnet
    droop = -1.4 if hurt == 3 else (0.6 if hit else 0.0)
    root, tip = Vector((1.3, 0.1, cz + 0.4)), Vector((3.6, -0.2, cz + 1.6 + droop))
    limb(root, tip, 0.2, m["rust"])
    hang = tip + Vector((0.0, -0.1, -2.6 if hurt < 3 else -0.9))
    limb(tip, hang, 0.05, m["dark"])
    for sx in (-1, 1):
        box(hang + Vector((sx * 0.32, 0, -0.45)), (0.26, 0.32, 0.8), m["red"], bevel=0.08)
        box(hang + Vector((sx * 0.32, 0, -0.95)), (0.28, 0.34, 0.22), m["cream"], bevel=0.06)
    box(hang + Vector((0, 0, -0.1)), (0.9, 0.32, 0.28), m["red"], bevel=0.08)
    # a counterweight and a short hook arm on the other side
    box((-1.9, 0.3, cz - 0.2), (1.0, 1.2, 1.0), m["slate"], bevel=0.15, rot=(0, 0.0 if hurt < 2 else -0.4, 0))
    if hurt >= 2:
        puffs(m, -0.8, 0.5, cz + 1.2, state, 0.8)


def furnace(state):
    m = mats()
    hurt, hit, up = level(state)
    body = K.toon("furnace", K.hexc("9a5a3c"))
    for sx in (-1, 1):
        box((sx * 1.3, 0, 0.4), (0.9, 2.2, 0.8), m["dark"], bevel=0.25)
    bz = 2.9 + up
    cylinder((0, 0, bz), 1.95, 4.2, body)
    for z in (-1.5, 1.5):
        cylinder((0, 0, bz + z), 2.02, 0.26, m["dark"])
    sphere((0, 0, bz + 2.1), (1.95, 1.95, 0.7), body)
    face(m, 0.0, -1.95, bz + 0.9, 0.46, state)
    # the glowing mouth: a grate over the fire
    box((0, -1.9, bz - 0.7), (2.0, 0.3, 1.0), m["ember"] if hurt < 3 else m["dark"], bevel=0.2, outline=0.06)
    for i in range(5):
        if hurt >= 2 and i == 3:
            continue
        box((-0.72 + i * 0.36, -2.07, bz - 0.7), (0.12, 0.08, 1.04), m["dark"], bevel=0.03, outline=0)
    # two stacks, pipes at the sides
    for sx, h in ((-1, 1.5), (1, 1.0)):
        lean = 0.0 if hurt < 2 or sx < 0 else 0.5
        cylinder((sx * 1.0 + lean * 0.4, 0.5, bz + 2.6 + h / 2), 0.36, h, m["rust"], rot=(0, lean, 0))
        cylinder((sx * 1.0 + lean * 0.9, 0.5, bz + 2.6 + h), 0.44, 0.16, m["dark"], rot=(0, lean, 0))
        puffs(m, sx * 1.0 + lean, 0.5, bz + 2.7 + h, state, 0.7 if sx > 0 else 0.95)
    for sx in (-1, 1):
        drop = -1.0 if hurt == 3 else (0.5 if hit else 0.0)
        sphere((sx * 2.0, 0, bz + 0.6), 0.4, m["plate"])
        limb((sx * 2.0, 0, bz + 0.6), (sx * 3.0, -0.4, bz - 0.3 + drop), 0.17, m["plate"])
        box((sx * 3.0, -0.5, bz - 0.9 + drop), (0.7, 0.7, 0.8), m["slate"], bevel=0.15)
    if hurt >= 1:
        box((1.1, -1.75, bz + 1.3), (0.7, 0.12, 0.6), m["plate"], bevel=0.06, rot=(0, 0.6 if hurt >= 2 else 0.1, 0.5))


def freezer(state):
    m = mats()
    hurt, hit, up = level(state)
    body, ice = K.toon("freezer", K.hexc("7fc4dc")), K.toon("ice", K.hexc("e8f6fb"))
    for sx in (-1, 1):
        box((sx * 1.2, 0, 0.35), (0.9, 2.0, 0.7), m["dark"], bevel=0.25)
    bz = 3.2 + up
    box((0, 0, bz), (3.2, 2.2, 5.0), body, bevel=0.35)
    box((0, -1.05, bz + 1.0), (2.6, 0.2, 2.4), m["plate"], bevel=0.2)   # the upper door
    box((0, -1.05, bz - 1.5), (2.6, 0.2, 1.6), m["plate"], bevel=0.2, rot=(0, 0, 0.0 if hurt < 2 else 0.25))
    box((1.0, -1.2, bz + 1.0), (0.14, 0.12, 1.2), m["dark"], bevel=0.05)  # the handle
    face(m, -0.25, -1.22, bz + 1.3, 0.48, state)
    teeth(m, -0.1, -1.2, bz - 1.5, 1.7, state)
    # frost on top, icicles; they fall off as it is hurt
    top = bz + 2.5
    for i, x in enumerate((-1.2, -0.4, 0.5, 1.2)):
        if hurt >= 2 and i == 3:
            continue
        sphere((x, -0.4, top + 0.05), (0.6, 0.9, 0.34), ice, outline=0.04)
    for i, (x, ln) in enumerate(((-1.4, 0.6), (-0.7, 0.9), (0.2, 0.5), (0.9, 0.8), (1.4, 0.45))):
        if hurt >= 1 and i in (1, 3):
            continue
        K.box((x, -1.15, top - 0.15 - ln / 2), (0.22, 0.22, ln), ice, bevel=0.03, taper=0.15, outline=0.04)
    # the drill arm (his right) and a claw (his left)
    drop = -1.3 if hurt == 3 else (0.5 if hit else 0.0)
    sho = Vector((-1.75, 0, bz + 0.6))
    hand = sho + Vector((-1.2, -0.5, -0.2 + drop))
    sphere(sho, 0.4, m["plate"])
    limb(sho, hand, 0.18, m["rust"])
    cylinder(hand + Vector((0, -0.35, 0)), 0.36, 0.5, m["plate"], rot=(math.pi / 2, 0, 0))
    K.box(hand + Vector((0, -1.05, 0)), (0.56, 0.56, 1.0), ice, bevel=0.03, taper=0.1, rot=(-math.pi / 2, 0, 0), outline=R.OUTLINE)
    sho2 = Vector((1.75, 0, bz + 0.2))
    hand2 = sho2 + Vector((1.0, -0.4, -0.7 + drop))
    sphere(sho2, 0.4, m["plate"])
    limb(sho2, hand2, 0.18, m["rust"])
    for a in (-0.6, 0.6):
        box(hand2 + Vector((math.sin(a) * 0.3, -0.1, -0.35)), (0.16, 0.2, 0.6), m["plate"], bevel=0.06, rot=(0, -a, 0))
    if hurt >= 2:
        puffs(m, 0.9, 0.5, top + 0.2, state, 0.8)


MACHINES = {
    "vault": vault, "press": press, "crane": crane, "furnace": furnace, "freezer": freezer,
    "rei1": lambda s: R.king(s, 1), "rei2": lambda s: R.king(s, 2), "rei3": lambda s: R.king(s, 3), "rei4": lambda s: R.king(s, 4),
}

if __name__ == "__main__":
    os.makedirs(R.OUT, exist_ok=True)
    names = [a for a in R.ARGS[1:] if a in MACHINES] or list(MACHINES)
    states = [a for a in R.ARGS[1:] if a in R.STATES] or R.STATES
    for name in names:
        for state in states:
            R.render(state, MACHINES[name], name)
