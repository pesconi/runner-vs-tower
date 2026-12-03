"""Packs the reward chest's two renders (Tools/blender/bau_sucata.py) as the game's UI sprites.

    python Tools/art/bau_sprites.py <folder with bau_closed.png and bau_open.png>

Writes Assets/Claybreak/Content/Style/ChestClosed.png and ChestOpen.png: the same square crop for both (the union of
their boxes plus a margin), so the open chest sits exactly where the closed one was, at 512 px.
"""
import os
import sys

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Style")
SIZE, MARGIN = 512, 16


def main():
    source = sys.argv[1]
    images = {name: Image.open(os.path.join(source, f"bau_{name}.png")).convert("RGBA") for name in ("closed", "open")}
    boxes = [image.getbbox() for image in images.values()]
    left, top = min(b[0] for b in boxes), min(b[1] for b in boxes)
    right, bottom = max(b[2] for b in boxes), max(b[3] for b in boxes)
    side = max(right - left, bottom - top) + 2 * MARGIN
    for name, image in images.items():
        square = Image.new("RGBA", (side, side), (0, 0, 0, 0))
        # Centered across, standing on the bottom margin (the lid opens upward into the free space).
        square.alpha_composite(image.crop((left, top, right, bottom)), ((side - (right - left)) // 2, side - MARGIN - (bottom - top)))
        path = os.path.join(OUT, f"Chest{name.capitalize()}.png")
        square.resize((SIZE, SIZE), Image.LANCZOS).save(path)
        print("wrote", path)


if __name__ == "__main__":
    main()
