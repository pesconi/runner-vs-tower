"""D42.2: packs the Bibopzi sticker frames (Tools/blender/bibopzi_figurinhas.py) into the two textures the game reads.

Run: python -X utf8 Tools/art/bibopzi_atlas.py <folder with the frames>
Writes Assets/Claybreak/Content/Style/BibopziStickers.png (colour; body and accent parts in neutral greys) and
BibopziStickersMask.png (red = body paint, green = accent paint), both 2048 x 2048, BibopziStickers.json (the layout and, per
hat, the box that holds everything drawn in any of its frames: the quad the game draws), and the showcase images of the
docs (docs/art/d45/bibopzi-final.jpg). Layout, the same numbers as StickerRules in the game (Assets/Claybreak/Editor):
10 columns (8 run frames, standing, cheering) x 8 rows from the top (hat base, chef, heli, fire; each one back then
front), cells of 204 x 256. Colour under the transparent pixels is bled from the nearest drawn pixel, so the mipmaps
and the bilinear filter never pull black in at the silhouette.
"""

import json
import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SRC = sys.argv[1]
OUT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Style")
DOCS = os.path.join(ROOT, "docs", "art", "d45")
SIZE, CELL, COLUMNS = 2048, (204, 256), 10
HATS = ("base", "chef", "heli", "fire")
SHAPE_IDS = ("bibopzi", "chef", "heli", "fire")  # the shop's shape ids, in the hats' order (WorldContent.Shapes)
FIGURES = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Generated", "ShapeFigures")
NEUTRAL = 0.8  # the grey the body and the accent are photographed in (bibopzi_figurinhas.NEUTRAL)
VIEWS = ("back", "front")


def bleed(image, rounds=8):
    """Spreads the colour of the drawn pixels into the transparent ones around them (alpha untouched)."""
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
    out = np.dstack([rgb, alpha]).round().clip(0, 255).astype(np.uint8)
    return Image.fromarray(out)


def pack(size, cell):
    """The colour atlas, the mask and the boxes (per hat) of the frames at this size (the same layout at any size)."""
    colour = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    mask = Image.new("RGB", (size, size), (0, 0, 0))
    boxes = []
    for h, hat in enumerate(HATS):
        drawn = np.zeros((cell[1], cell[0]), bool)
        for v, view in enumerate(VIEWS):
            row = h * 2 + v
            for col in range(COLUMNS):
                stem = os.path.join(SRC, f"{hat}_{view}_{col:02d}_")
                tint = Image.open(stem + "tint.png").convert("RGBA").resize(cell, Image.LANCZOS)
                m = Image.open(stem + "mask.png").convert("RGBA").resize(cell, Image.LANCZOS)
                box = (col * cell[0], row * cell[1])
                colour.paste(bleed(tint), box)
                drawn |= np.asarray(tint.getchannel("A")) > 8
                mask.paste(bleed(m).convert("RGB"), box)
        ys, xs = np.nonzero(drawn)
        pad = 3  # pixels around everything drawn in any frame of this hat: the quad the game draws
        x0, x1 = max(0, xs.min() - pad), min(cell[0], xs.max() + 1 + pad)
        y0, y1 = max(0, ys.min() - pad), min(cell[1], ys.max() + 1 + pad)
        boxes += [x0 / cell[0], 1 - y1 / cell[1], x1 / cell[0], 1 - y0 / cell[1]]  # u0, v0, u1, v1 (v from the bottom)
    return colour, mask, boxes


def main():
    colour, mask, boxes = pack(SIZE, CELL)
    os.makedirs(OUT, exist_ok=True)
    with open(os.path.join(OUT, "BibopziStickers.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump({"size": SIZE, "cellWidth": CELL[0], "cellHeight": CELL[1], "columns": COLUMNS, "rows": len(HATS) * 2,
                   "boxes": [round(float(b), 5) for b in boxes]}, f, indent=1)
        f.write("\n")
    colour.save(os.path.join(OUT, "BibopziStickers.png"))
    mask.save(os.path.join(OUT, "BibopziStickersMask.png"))
    # D42.7: the leader is seen close (the opening shot, the fitting room): the same sheet at twice the size, the frames as
    # they were photographed. Same layout in UV, so the same quads and the same shader read it.
    big, big_mask, _ = pack(SIZE * 2, (CELL[0] * 2, CELL[1] * 2))
    big.save(os.path.join(OUT, "BibopziStickersLeader.png"))
    big_mask.save(os.path.join(OUT, "BibopziStickersLeaderMask.png"))
    print("[atlas]", OUT)

    # The shop figures (three layers per shape: body to tint with the paint, accent parts to tint with its second colour,
    # and the fixed colours with the outline on top), 256 x 256, where ShapeFigures expects them.
    os.makedirs(FIGURES, exist_ok=True)
    for hat, shape in zip(HATS, SHAPE_IDS):
        tint = np.asarray(Image.open(os.path.join(SRC, f"{hat}_figure_tint.png")).convert("RGBA")).astype(np.float32)
        m = np.asarray(Image.open(os.path.join(SRC, f"{hat}_figure_mask.png")).convert("RGBA")).astype(np.float32) / 255
        ys, xs = np.nonzero(tint[..., 3] > 8)
        x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1
        side = int(max(x1 - x0, y1 - y0) / 0.9)
        white = np.clip(tint[..., :3] / NEUTRAL, 0, 255)
        layers = {
            "body": np.dstack([white, tint[..., 3] * m[..., 0]]),
            "parts": np.dstack([white, tint[..., 3] * m[..., 1]]),
            "detail": np.dstack([tint[..., :3], tint[..., 3] * np.clip(1 - m[..., 0] - m[..., 1], 0, 1)]),
        }
        for name, data in layers.items():
            cut = Image.fromarray(data.round().clip(0, 255).astype(np.uint8)).crop((x0, y0, x1, y1))
            square = Image.new("RGBA", (side, side), (0, 0, 0, 0))
            square.paste(cut, ((side - cut.width) // 2, (side - cut.height) // 2))
            square.resize((256, 256), Image.LANCZOS).save(os.path.join(FIGURES, f"{shape}-{name}.png"))
    print("[atlas]", FIGURES)

    os.makedirs(DOCS, exist_ok=True)
    sheet = Image.new("RGB", (1632, 1024), (250, 243, 232))
    for i, name in enumerate(("hero_rosa.png", "cheer_rosa.png")):
        im = Image.open(os.path.join(SRC, name)).convert("RGBA")
        sheet.paste(im, (i * 816, 0), im)
    sheet.save(os.path.join(DOCS, "bibopzi-final.jpg"), quality=90)
    print("[atlas]", os.path.join(DOCS, "bibopzi-final.jpg"))


if __name__ == "__main__":
    main()
