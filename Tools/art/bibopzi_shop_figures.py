"""D42.2: this game's pictures made from the Bibopzi sticker frames: the shop figures and the docs showcase.

Run: python -X utf8 Tools/art/bibopzi_shop_figures.py <folder with the frames>
The frames are photographed by the studio cast package (K.v4f of the studiokit:
studiokit/com.jungledegree.studiocast/Tools~/blender/bibopzi_figurinhas.py), which also packs them into the sticker
sheets the game draws (its Tools~/art/bibopzi_atlas.py, sheets in its Stickers folder). Here: the shop figures, three layers
per shape (body to tint with the paint, accent parts to tint with its second colour, and the fixed colours with the outline
on top), 256 x 256, where ShapeFigures expects them; and the showcase image of the docs (docs/art/d45/bibopzi-final.jpg).
"""

import os
import sys

import numpy as np
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DOCS = os.path.join(ROOT, "docs", "art", "d45")
HATS = ("base", "chef", "heli", "fire")
SHAPE_IDS = ("bibopzi", "chef", "heli", "fire")  # the shop's shape ids, in the hats' order (WorldContent.Shapes)
FIGURES = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Generated", "ShapeFigures")
NEUTRAL = 0.8  # the grey the body and the accent are photographed in (bibopzi_figurinhas.NEUTRAL)


def main():
    src = sys.argv[1]
    os.makedirs(FIGURES, exist_ok=True)
    for hat, shape in zip(HATS, SHAPE_IDS):
        tint = np.asarray(Image.open(os.path.join(src, f"{hat}_figure_tint.png")).convert("RGBA")).astype(np.float32)
        m = np.asarray(Image.open(os.path.join(src, f"{hat}_figure_mask.png")).convert("RGBA")).astype(np.float32) / 255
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
    print("[figures]", FIGURES)

    os.makedirs(DOCS, exist_ok=True)
    sheet = Image.new("RGB", (1632, 1024), (250, 243, 232))
    for i, name in enumerate(("hero_rosa.png", "cheer_rosa.png")):
        im = Image.open(os.path.join(src, name)).convert("RGBA")
        sheet.paste(im, (i * 816, 0), im)
    sheet.save(os.path.join(DOCS, "bibopzi-final.jpg"), quality=90)
    print("[figures]", os.path.join(DOCS, "bibopzi-final.jpg"))


if __name__ == "__main__":
    main()
