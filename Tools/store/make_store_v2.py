"""Growth plan F4 (2026-12-06, docs/store/crescimento-organico.md): the store screenshots in the new order with a short
caption on an ink plate, and the two icon variants for the Play Console graphics experiment. Everything comes from
frames the game drew (StoreCaptureTests); the caption uses the game's own font (Baloo 2 ExtraBold) and the studio's
ink colour. No mock-ups, no outside art.

Input: the folder written by
  Unity -batchmode -buildTarget Android -runTests -testPlatform PlayMode -testFilter Claybreak.Tests.StoreCaptureTests
        -storeCaptureDir <folder>      (GPU, no -nographics)

Output:
  docs/store/graficos/capturas/0N-*.png      phone screenshots 1080x1920 RGB, captioned, in the new store order
  docs/store/graficos/icone-b-512.png        icon variant B: the army crossing a x2 gate (512x512 32-bit, opaque)
  docs/store/graficos/icone-c-512.png        icon variant C: the giant robot (512x512 32-bit, opaque)
The current icon (icone-512.png, also the launcher icon) and the feature graphic are not touched: make_store_art.py.

Usage: python -X utf8 Tools/store/make_store_v2.py <capture folder>
"""
import pathlib
import sys

from PIL import Image, ImageDraw, ImageFont

import kit_store
import store_art

ROOT = kit_store.ROOT
OUT = ROOT / "docs" / "store" / "graficos"
FONT = ROOT / "Assets" / "Claybreak" / "Content" / "Fonts" / "Baloo2-ExtraBold.ttf"

INK = (0x3B, 0x2F, 0x4A)      # UiRoleColors.Ink (studio standard)
REWARD = (0xFF, 0xCF, 0x3A)   # UiRoleColors.Reward, for the highlighted word
WHITE = (255, 255, 255)
MARGIN = 60                   # ScreenFit.SideMargin
PLATE_TOP = 64
PLATE_HEIGHT = 250
PLATE_ALPHA = 255             # opaque: the HUD under it must not show through

# Store order (F4). (output name, frame, caption, highlighted word, plate at "top" or "bottom"). Captions describe what the frame shows.
PICKS = [
    ("01-army-of-300", "w4-l10-14-run", "GROW AN ARMY OF 300", "300", "top"),
    ("02-pick-the-gate", "w3-l8-07-run", "PICK THE RIGHT GATE", "GATE", "top"),
    ("03-storm-the-machine", "w4-l10-27-assault", "STORM THE KING'S MACHINE", "MACHINE", "top"),
    ("04-build-the-giant", "w2-l4-v08-victory", "BUILD THE GIANT", "GIANT", "bottom"),
    ("05-dodge-the-traps", "w3-l8-13-run", "DODGE THE TRAPS", "TRAPS", "top"),
    ("06-chest", "w2-l4-v15-victory", "OPEN CHESTS, PAINT YOUR ARMY", "CHESTS,", "bottom"),
    ("07-lead-the-army", "w1-l6-00-run", "LEAD THE BIBOPZI", "BIBOPZI", "top"),
]

# Square crops of 1080x1920 frames (left, top, right, bottom), checked by eye on the 2026-12-07 capture.
ICON_B = ("w3-l8-07-run", (140, 700, 940, 1500))       # the crowd at the x2 / -30 gates, leader ahead
ICON_C = ("w2-l4-v08-victory", (140, 460, 940, 1260))  # the giant's head and chest, the fallen machine in hand


def fit_font(draw, words, width):
    for size in range(110, 40, -2):
        font = ImageFont.truetype(str(FONT), size)
        if draw.textlength(" ".join(words), font=font) <= width:
            return font
    return ImageFont.truetype(str(FONT), 40)


def caption(image, text, highlight, where="top"):
    image = image.convert("RGBA")
    top = PLATE_TOP if where == "top" else image.height - PLATE_TOP - PLATE_HEIGHT
    plate = Image.new("RGBA", image.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(plate)
    box = (MARGIN, top, image.width - MARGIN, top + PLATE_HEIGHT)
    draw.rounded_rectangle(box, radius=56, fill=INK + (PLATE_ALPHA,))
    image = Image.alpha_composite(image, plate)
    draw = ImageDraw.Draw(image)
    words = text.split(" ")
    font = fit_font(draw, words, box[2] - box[0] - 2 * 50)
    space = draw.textlength(" ", font=font)
    total = draw.textlength(text, font=font)
    x = (image.width - total) / 2
    y = top + PLATE_HEIGHT / 2
    for word in words:
        colour = REWARD if word == highlight else WHITE
        draw.text((x, y), word, font=font, fill=colour, anchor="lm")
        x += draw.textlength(word, font=font) + space
    return image.convert("RGB")


def icon(folder, frame, crop, target):
    if crop[2] - crop[0] != crop[3] - crop[1]:
        raise SystemExit(f"the icon crop {crop} is not square")
    square = store_art.load(folder, frame).crop(crop).resize((512, 512), Image.LANCZOS)
    square.convert("RGBA").save(target, optimize=True)


def main():
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    folder = pathlib.Path(sys.argv[1])
    shots = OUT / "capturas"
    shots.mkdir(parents=True, exist_ok=True)
    for old in shots.glob("*.png"):
        old.unlink()
    for name, frame, text, highlight, where in PICKS:
        image = store_art.load(folder, frame)
        if image.size != store_art.SCREENSHOT:
            raise SystemExit(f"{frame} is {image.size}, expected 1080x1920")
        caption(image, text, highlight, where).save(shots / f"{name}.png", optimize=True)
    icon(folder, *ICON_B, OUT / "icone-b-512.png")
    icon(folder, *ICON_C, OUT / "icone-c-512.png")
    store_art.report(OUT, ROOT)


if __name__ == "__main__":
    main()
