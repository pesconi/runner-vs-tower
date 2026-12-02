"""D42.3: packs the Scrap King states (Tools/blender/rei_sucata.py) into the sheet the game reads, and draws the three
panels of the rescue opening (D44 = A) from our own Blender photos (the Scrap King and the Bibopzi frames).

Run: python -X utf8 Tools/art/rei_atlas.py <folder with <machine>_<state>.png> <folder with the Bibopzi frames>
(the machines are the photos of Tools/blender/sucata_maquinas.py: vault, press, crane, furnace, freezer, rei1..rei4).
Writes, per machine, Assets/Claybreak/Content/Style/Scrap/<machine>.png (2048 x 2048, 3 columns x 2 rows from the top:
idle0, idle1, hit / hurt1, hurt2, down; every state cut by the same box, so the wheels never slide between states) and
<machine>.json (the layout: the drawn part of a cell and where the ground is in it), and
Assets/Claybreak/Content/Style/Opening1..3.png.
Nothing here comes from a generator or from a third party's image.
"""

import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
KING, CREW = sys.argv[1], sys.argv[2]
OUT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Style")
STATES = ("idle0", "idle1", "hit", "hurt1", "hurt2", "down")
SIZE, COLUMNS, ROWS = 2048, 3, 2
CELL = (SIZE // COLUMNS, SIZE // ROWS)
MACHINES = ("vault", "press", "crane", "furnace", "freezer", "rei1", "rei2", "rei3", "rei4")
INK = (38, 30, 58)
NEUTRAL = 0.8


def bleed(image, rounds=8):
    data = np.asarray(image.convert("RGBA")).astype(np.float32)
    rgb, alpha = data[..., :3].copy(), data[..., 3]
    cover = alpha > 8
    rgb[~cover] = 0
    for _ in range(rounds):
        total = np.zeros_like(rgb)
        count = np.zeros(cover.shape, np.float32)
        for dy in (-1, 0, 1):
            for dx in (-1, 0, 1):
                total += np.roll(np.roll(rgb, dy, 0), dx, 1)
                count += np.roll(np.roll(cover, dy, 0), dx, 1)
        grow = ~cover & (count > 0)
        rgb[grow] = total[grow] / count[grow][:, None]
        cover = cover | grow
    return Image.fromarray(np.dstack([rgb, alpha]).round().clip(0, 255).astype(np.uint8))


def shot(machine, state):
    return Image.open(os.path.join(KING, f"{machine}_{state}.png")).convert("RGBA")


def king(state):
    return shot("rei1", state)


def sheet(machine):
    photos = [shot(machine, s) for s in STATES]
    ground = int(np.nonzero(np.asarray(photos[0].getchannel("A")) > 128)[0].max()) + 1  # where the standing machine ends
    drawn = np.zeros((1024, 1024), bool)
    for photo in photos:
        drawn |= np.asarray(photo.getchannel("A")) > 8
    ys, xs = np.nonzero(drawn)
    pad = 6
    x0, x1, y0, y1 = max(0, xs.min() - pad), min(1024, xs.max() + 1 + pad), max(0, ys.min() - pad), min(1024, ys.max() + 1 + pad)
    scale = min(CELL[0] / (x1 - x0), CELL[1] / (y1 - y0))
    w, h = int(round((x1 - x0) * scale)), int(round((y1 - y0) * scale))
    atlas = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    for i, photo in enumerate(photos):
        cut = bleed(photo.crop((x0, y0, x1, y1)).resize((w, h), Image.LANCZOS))
        atlas.paste(cut, ((i % COLUMNS) * CELL[0], (i // COLUMNS) * CELL[1] + CELL[1] - h))
    os.makedirs(os.path.join(OUT, "Scrap"), exist_ok=True)
    atlas.save(os.path.join(OUT, "Scrap", machine + ".png"))
    layout = {"size": SIZE, "columns": COLUMNS, "rows": ROWS, "states": list(STATES),
              "u1": round(w / CELL[0], 5), "v1": round(h / CELL[1], 5),
              "ground": round(float((y1 - ground) * scale / CELL[1]), 5), "aspect": round(w / h, 5)}
    with open(os.path.join(OUT, "Scrap", machine + ".json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump(layout, f, indent=1)
        f.write("\n")
    print("[rei]", machine, layout)


def crew(name, paint, accent=(255, 196, 40)):
    """A Bibopzi frame wearing a paint (the same recipe as the game's shader: neutral x paint where the mask says)."""
    tint = np.asarray(Image.open(os.path.join(CREW, name + "_tint.png")).convert("RGBA")).astype(np.float32)
    mask = np.asarray(Image.open(os.path.join(CREW, name + "_mask.png")).convert("RGBA")).astype(np.float32) / 255
    rgb = tint[..., :3] / 255
    body = np.array(paint, np.float32) / 255 / NEUTRAL
    gold = np.array(accent, np.float32) / 255 / NEUTRAL
    r, g = mask[..., 0:1], mask[..., 1:2]
    rgb = rgb * (1 - r + r * body) * (1 - g + g * gold)
    return Image.fromarray(np.dstack([rgb.clip(0, 1) * 255, tint[..., 3]]).round().astype(np.uint8))


def fit(image, height, flip=False, turn=0.0):
    box = image.getbbox()
    image = image.crop(box)
    image = image.resize((max(1, round(image.width * height / image.height)), height), Image.LANCZOS)
    if flip:
        image = image.transpose(Image.FLIP_LEFT_RIGHT)
    if turn:
        image = image.rotate(turn, Image.BICUBIC, expand=True)
    return image


def gradient(size, top, bottom):
    ramp = np.linspace(0, 1, size[1])[:, None, None]
    data = np.array(top, np.float32) * (1 - ramp) + np.array(bottom, np.float32) * ramp
    return Image.fromarray(np.repeat(data, size[0], 1).round().astype(np.uint8)).convert("RGBA")


def shadow(panel, x, y, width):
    blot = Image.new("RGBA", panel.size, (0, 0, 0, 0))
    ImageDraw.Draw(blot).ellipse((x - width // 2, y - width // 8, x + width // 2, y + width // 8), fill=INK + (110,))
    panel.alpha_composite(blot)


def stand(panel, figure, x, feet, cast=True):
    if cast:
        shadow(panel, x, feet - 4, int(figure.width * 0.8))
    panel.alpha_composite(figure, (x - figure.width // 2, feet - figure.height))


def frame(panel, name):
    """Rounded corners and the thick ink line of the style guide around a panel."""
    w, h = panel.size
    radius, line = 44, 12
    cut = Image.new("L", (w, h), 0)
    ImageDraw.Draw(cut).rounded_rectangle((0, 0, w - 1, h - 1), radius, fill=255)
    panel.putalpha(cut)
    ImageDraw.Draw(panel).rounded_rectangle((line // 2, line // 2, w - 1 - line // 2, h - 1 - line // 2), radius - line // 2,
                                            outline=INK + (255,), width=line)
    panel.save(os.path.join(OUT, name))
    print("[rei]", name)


def rays(panel, centre, colour, count=14):
    layer = Image.new("RGBA", panel.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    reach = panel.width * 1.5
    for i in range(count):
        a0, a1 = 2 * np.pi * i / count, 2 * np.pi * (i + 0.5) / count
        draw.polygon([centre, (centre[0] + np.cos(a0) * reach, centre[1] + np.sin(a0) * reach),
                      (centre[0] + np.cos(a1) * reach, centre[1] + np.sin(a1) * reach)], fill=colour)
    panel.alpha_composite(layer)


def openings():
    size = (960, 560)
    pink, sky, lime, orange = (255, 70, 160), (60, 190, 255), (150, 220, 60), (255, 140, 40)

    # 1. The happy factory: the crew coming off the belt, hands up.
    panel = gradient(size, (255, 226, 130), (255, 170, 90))
    rays(panel, (480, 300), (255, 240, 170, 90))
    draw = ImageDraw.Draw(panel)
    draw.rectangle((0, 430, 960, 560), fill=(88, 78, 120))
    draw.rectangle((0, 418, 960, 436), fill=INK)
    for x in range(-20, 980, 80):
        draw.rounded_rectangle((x, 452, x + 50, 474), 8, fill=(120, 110, 160))
    stand(panel, fit(crew("base_figure", sky), 250, flip=True), 190, 452)
    stand(panel, fit(crew("base_front_09", lime), 250), 770, 452)
    stand(panel, fit(crew("chef_front_09", orange), 270), 610, 470)
    stand(panel, fit(crew("base_front_09", pink), 330), 400, 500)
    frame(panel, "Opening1.png")

    # 2. The theft: the Scrap King over everything, one Bibopzi falling out of the claw.
    panel = gradient(size, (70, 44, 110), (150, 60, 90))
    rays(panel, (600, 250), (255, 80, 80, 50), 10)
    big = fit(king("idle1"), 540)
    glow = Image.new("RGBA", size, (0, 0, 0, 0))
    glow.alpha_composite(big, (600 - big.width // 2, 20))
    dark = Image.new("RGBA", size, INK + (255,))
    dark.putalpha(glow.getchannel("A").filter(ImageFilter.MaxFilter(15)))
    panel.alpha_composite(dark)
    panel.alpha_composite(glow)
    stand(panel, fit(crew("base_figure", pink), 210, turn=38), 170, 400, cast=False)
    draw = ImageDraw.Draw(panel)
    for x, y, r in ((110, 110, 10), (250, 170, 7), (90, 300, 8), (290, 420, 9)):  # speed marks of the fall
        draw.line((x, y, x - 30, y - 60), fill=(255, 255, 255, 200), width=r)
    frame(panel, "Opening2.png")

    # 3. The start: the one that fell, on the track, the machine on the horizon.
    panel = gradient(size, (120, 205, 255), (215, 240, 255))
    draw = ImageDraw.Draw(panel)
    draw.rectangle((0, 300, 960, 560), fill=(120, 200, 110))
    draw.polygon([(420, 300), (540, 300), (900, 560), (60, 560)], fill=(245, 228, 200))
    draw.line([(420, 300), (60, 560)], fill=INK, width=8)
    draw.line([(540, 300), (900, 560)], fill=INK, width=8)
    far = fit(king("idle0"), 150)
    panel.alpha_composite(far, (480 - far.width // 2, 300 - far.height + 12))
    stand(panel, fit(crew("base_back_08", pink), 320), 330, 536)
    frame(panel, "Opening3.png")


if __name__ == "__main__":
    os.makedirs(OUT, exist_ok=True)
    for each in MACHINES:
        sheet(each)
    openings()
