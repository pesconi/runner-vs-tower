"""D42.2: packs the Bibopzi sticker frames (Tools/blender/bibopzi_figurinhas.py) into the two textures the game reads.

Run: python -X utf8 Tools/art/bibopzi_atlas.py <folder with the frames>
Writes Assets/Claybreak/Content/Style/BibopziStickers.png (colour; body and accent parts in neutral greys) and
BibopziStickersMask.png (red = body paint, green = accent paint), both 2048 x 2048, BibopziStickers.json (the layout and, per
hat, the box that holds everything drawn in any of its frames: the quad the game draws), and the showcase images of the
docs (docs/art/d45/bibopzi-final.jpg). Layout, the same numbers as StickerRules in the game (Assets/Claybreak/Editor):
10 columns (8 run frames, standing, cheering) x 8 rows from the top (hat base, chef, heli, fire; each one back then
front), cells of 204 x 256. Colour under the transparent pixels is bled from the nearest drawn pixel, so the mipmaps
and the bilinear filter never pull black in at the silhouette. The packing itself is the kit's
(studiokit Tools~/art/sticker_atlas.py, K.v4c); this script keeps the lists (hats, views) and the shop figures.
"""

import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
# The packer is the kit's (sticker factory, K.v4c): the repositories sit side by side; STUDIOKIT_ART overrides.
sys.path.insert(0, os.environ.get("STUDIOKIT_ART") or os.path.normpath(
    os.path.join(ROOT, "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "art")))
import sticker_atlas  # noqa: E402
SRC = sys.argv[1]
OUT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Style")
DOCS = os.path.join(ROOT, "docs", "art", "d45")
SIZE, CELL, COLUMNS = 2048, (204, 256), 10
HATS = ("base", "chef", "heli", "fire")
SHAPE_IDS = ("bibopzi", "chef", "heli", "fire")  # the shop's shape ids, in the hats' order (WorldContent.Shapes)
FIGURES = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Generated", "ShapeFigures")
NEUTRAL = 0.8  # the grey the body and the accent are photographed in (bibopzi_figurinhas.NEUTRAL)
VIEWS = ("back", "front")


def frame(group, view, col):
    stem = os.path.join(SRC, f"{HATS[group]}_{VIEWS[view]}_{col:02d}_")
    return Image.open(stem + "tint.png"), Image.open(stem + "mask.png")


def pack(size, cell):
    """The colour atlas, the mask and the boxes (per hat) of the frames at this size (the same layout at any size)."""
    return sticker_atlas.pack_grid(size, cell, COLUMNS, len(HATS), len(VIEWS), frame)


def main():
    colour, mask, boxes = pack(SIZE, CELL)
    os.makedirs(OUT, exist_ok=True)
    sticker_atlas.write_layout(os.path.join(OUT, "BibopziStickers.json"),
                               sticker_atlas.grid_layout(SIZE, CELL, COLUMNS, len(HATS) * len(VIEWS), boxes))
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
