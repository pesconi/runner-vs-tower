"""Sheets of the Bibopzi skin concepts (universo-bibopzi): one sheet per group with the concept titles, phone-readable JPEGs.

Run after Tools/art/bibopzi_skin_concepts.py (Blender):
  python -X utf8 Tools/art/bibopzi_skin_sheet.py <renders folder> <out folder>
Writes <out>/conceitos-pinturas.jpg, conceitos-acessorios.jpg, conceitos-familia.jpg and conceitos-todos.jpg.
"""

import json
import os
import sys

from PIL import Image, ImageDraw, ImageFont

GROUPS = [
    ("pinturas", "Opção A: pinturas de vinil (o mesmo robô, 2-3 cores)", ["atual", "menta", "planta", "uva", "sorvete", "banana", "chiclete"]),
    ("acessorios", "Opção B: acessórios (o mesmo robô + 1 peça)", ["atual", "bombeiro", "chef", "astro", "obra", "dj", "helice"]),
    ("familia", "Opção C: família (outros corpos, mesmas peças)", ["atual", "bibolao", "bibolinha"]),
]


def font(size):
    for name in ("arialbd.ttf", "segoeuib.ttf", "DejaVuSans-Bold.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            continue
    return ImageFont.load_default()


def sheet(renders, titles, ids, heading, columns=4, tile=(390, 480)):
    rows = (len(ids) + columns - 1) // columns
    head = 70
    label = 46
    w, h = tile
    img = Image.new("RGB", (w * columns, head + rows * (h + label)), (245, 240, 232))
    draw = ImageDraw.Draw(img)
    draw.text((16, 18), heading, fill=(40, 34, 51), font=font(30))
    for k, cid in enumerate(ids):
        r, c = divmod(k, columns)
        x, y = c * w, head + r * (h + label)
        im = Image.open(os.path.join(renders, f"{cid}.png")).convert("RGB").resize(tile, Image.LANCZOS)
        img.paste(im, (x, y))
        draw.text((x + 12, y + h + 8), titles[cid], fill=(40, 34, 51), font=font(26))
    return img


def main():
    renders, out = sys.argv[1], sys.argv[2]
    os.makedirs(out, exist_ok=True)
    with open(os.path.join(renders, "concepts.json"), encoding="utf-8") as f:
        titles = {c["id"]: c["title"] for c in json.load(f)}
    for key, heading, ids in GROUPS:
        sheet(renders, titles, ids, heading).save(os.path.join(out, f"conceitos-{key}.jpg"), quality=88)
    every = [c for _, _, ids in GROUPS for c in ids if c != "atual"]
    sheet(renders, titles, ["atual"] + every, "Universo Bibopzi: todos os conceitos", columns=5, tile=(312, 384)).save(
        os.path.join(out, "conceitos-todos.jpg"), quality=88)


main()
