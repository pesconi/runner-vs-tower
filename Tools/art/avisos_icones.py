"""The icons of the "new challenge" notices (2026-12-03, user: "novos desafios devem ser corretamente mostrados...
eu nem sabia que tinha escudo os chefes"): one sticker pictogram per mechanic, drawn here in the machines' palette
with the ink line of the stickers.

    python Tools/art/avisos_icones.py [folder]      # default: Assets/Claybreak/Content/Style/Callouts

Writes <Name>.png (256 px, transparent) for every name in ICONS; the names are the game's Mechanic enum plus Boss,
Pointer (the arrow over the thing in the world) and the tutorial's Hand and Ring (GestureTutor).
Own drawings by code; nothing here is AI generated.
"""
import math
import os
import sys

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Style", "Callouts")
FONT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Fonts", "Baloo2-ExtraBold.ttf")
BIG, SIZE, LINE = 1024, 256, 26

INK = (38, 31, 51)
SLATE, DARK, PLATE, STEEL = (74, 79, 106), (47, 49, 72), (125, 134, 166), (91, 127, 138)
RUST, GOLD, RED, CREAM = (200, 100, 58), (255, 196, 40), (255, 59, 59), (244, 240, 236)
WOOD, BLUE, SKY, PURPLE, GREEN = (156, 104, 62), (64, 150, 255), (150, 215, 255), (140, 96, 220), (96, 200, 110)


def light(color, amount=0.35):
    return tuple(int(c + (255 - c) * amount) for c in color)


class Icon:
    """Shapes are filled flat with an ink edge; the whole drawing then gets one thick ink line around it."""

    def __init__(self):
        self.image = Image.new("RGBA", (BIG, BIG), (0, 0, 0, 0))
        self.draw = ImageDraw.Draw(self.image)

    def poly(self, points, fill, edge=True):
        self.draw.polygon(points, fill=fill + (255,))
        if edge:
            self.draw.line(list(points) + [points[0]], fill=INK + (255,), width=LINE // 2, joint="curve")

    def ellipse(self, cx, cy, rx, ry, fill, edge=True):
        self.draw.ellipse((cx - rx, cy - ry, cx + rx, cy + ry), fill=fill + (255,), outline=INK + (255,) if edge else None,
                          width=LINE // 2 if edge else 0)

    def box(self, x0, y0, x1, y1, fill, radius=30, edge=True):
        self.draw.rounded_rectangle((x0, y0, x1, y1), radius=radius, fill=fill + (255,), outline=INK + (255,) if edge else None,
                                    width=LINE // 2 if edge else 0)

    def line(self, points, width=LINE // 2, fill=INK):
        self.draw.line(points, fill=fill + (255,), width=width, joint="curve")
        for x, y in (points[0], points[-1]):
            self.draw.ellipse((x - width / 2, y - width / 2, x + width / 2, y + width / 2), fill=fill + (255,))

    def turned(self, angle, paint):
        """Paints with `paint(icon)` on a layer of its own and lays it turned by `angle` degrees about the middle."""
        layer = Icon()
        paint(layer)
        self.image.alpha_composite(layer.image.rotate(angle, resample=Image.BICUBIC))

    def text(self, cx, cy, what, size, fill):
        font = ImageFont.truetype(FONT, size)
        self.draw.text((cx, cy), what, font=font, fill=fill + (255,), anchor="mm", stroke_width=LINE // 2, stroke_fill=INK + (255,))

    def save(self, path):
        alpha = self.image.getchannel("A")
        rim = alpha.filter(ImageFilter.MaxFilter(LINE + 1)).filter(ImageFilter.GaussianBlur(1.5))
        out = Image.new("RGBA", (BIG, BIG), INK + (0,))
        out.putalpha(ImageChops.lighter(rim, alpha))
        out.alpha_composite(self.image)
        out.resize((SIZE, SIZE), Image.LANCZOS).save(path)


def star(cx, cy, outer, inner, points, turn=0.0):
    out = []
    for i in range(points * 2):
        r, a = (outer if i % 2 == 0 else inner), turn + math.pi * i / points
        out.append((cx + r * math.sin(a), cy - r * math.cos(a)))
    return out


def spikes(icon, x0, x1, y, height, count, fill, up=True):
    step = (x1 - x0) / count
    for i in range(count):
        x = x0 + step * i
        icon.poly([(x, y), (x + step / 2, y - height if up else y + height), (x + step, y)], fill)


def cannon(i):
    def barrel(layer):
        layer.box(300, 400, 800, 600, DARK, 60)
        layer.box(730, 370, 850, 630, GOLD, 30)
        layer.box(300, 430, 700, 480, light(DARK, 0.25), 20, edge=False)
    i.turned(28, barrel)
    i.box(250, 640, 760, 760, SLATE, 40)
    i.ellipse(400, 720, 150, 150, RUST)
    i.ellipse(400, 720, 55, 55, GOLD)
    i.ellipse(890, 250, 60, 60, RED)
    i.poly(star(890, 250, 120, 60, 8), GOLD)
    i.ellipse(890, 250, 45, 45, CREAM, edge=False)


def wall(i):
    i.box(130, 230, 894, 820, RUST, 36)
    i.box(130, 230, 894, 330, light(RUST), 36, edge=False)
    for row, y in enumerate((230, 427, 623)):
        if row:
            i.line([(140, y), (884, y)])
        offset = 0 if row % 2 == 0 else 127
        for x in (385 + offset - 127, 640 + offset - 127, 895 + offset - 127):
            if 160 < x < 870:
                i.line([(x, y + 6), (x, y + 191)])
    i.draw.rounded_rectangle((130, 230, 894, 820), radius=36, outline=INK + (255,), width=LINE // 2)
    spikes(i, 170, 854, 232, 110, 5, PLATE)


def sweeper(i):
    i.box(462, 520, 562, 860, SLATE, 30)
    i.box(380, 820, 644, 900, DARK, 30)

    def arm(layer):
        layer.box(120, 440, 904, 560, RED, 50)
        for x in (250, 420, 590, 760):
            layer.poly([(x, 446), (x + 60, 446), (x + 10, 554), (x - 50, 554)], CREAM, edge=False)
        layer.draw.rounded_rectangle((120, 440, 904, 560), radius=50, outline=INK + (255,), width=LINE // 2)
    i.turned(14, arm)
    i.ellipse(512, 500, 80, 80, GOLD)
    i.ellipse(512, 500, 26, 26, INK, edge=False)
    for sx in (-1, 1):
        cx = 512 + sx * 330
        i.line([(cx - sx * 60, 250), (cx, 200), (cx + sx * 60, 250)], width=34, fill=CREAM)


def shield(i):
    shape = [(512, 110), (850, 220), (850, 520), (760, 730), (512, 910), (264, 730), (174, 520), (174, 220)]
    i.poly(shape, BLUE)
    i.poly([(512, 110), (850, 220), (850, 520), (760, 730), (512, 910)], light(BLUE, 0.3), edge=False)
    i.draw.line(shape + [shape[0]], fill=INK + (255,), width=LINE // 2, joint="curve")
    i.line([(512, 130), (512, 890)])
    i.poly([(560, 300), (400, 540), (505, 540), (455, 740), (640, 470), (530, 470)], GOLD)


def swinging_log(i):
    i.line([(512, 60), (512, 520)], width=44)
    i.line([(512, 60), (512, 520)], width=18, fill=PLATE)
    i.ellipse(512, 90, 60, 60, SLATE)

    def log(layer):
        spikes(layer, 190, 834, 520, 120, 5, PLATE)
        spikes(layer, 190, 834, 720, 120, 5, PLATE, up=False)
        layer.box(140, 500, 884, 740, WOOD, 110)
        layer.box(200, 530, 780, 580, light(WOOD, 0.3), 25, edge=False)
        layer.ellipse(800, 620, 60, 95, light(WOOD, 0.45))
    i.turned(-12, log)


def saw(i):
    i.poly(star(512, 512, 420, 300, 12, 0.2), PLATE)
    i.ellipse(512, 512, 290, 290, light(PLATE, 0.3))
    i.ellipse(512, 512, 110, 110, RED)
    i.ellipse(512, 512, 34, 34, INK, edge=False)
    i.line([(330, 380), (420, 300)], width=30, fill=CREAM)


def hammer(i):
    def body(layer):
        layer.box(470, 380, 560, 930, WOOD, 30)
        layer.box(250, 130, 780, 420, SLATE, 50)
        layer.box(250, 130, 780, 210, light(SLATE, 0.3), 40, edge=False)
        layer.draw.rounded_rectangle((250, 130, 780, 420), radius=50, outline=INK + (255,), width=LINE // 2)
        layer.box(210, 110, 300, 440, GOLD, 26)
        layer.box(730, 110, 820, 440, GOLD, 26)
    i.turned(-22, body)
    for x, y in ((170, 800), (250, 900), (120, 920)):
        i.line([(x, y), (x + 60, y - 40)], width=30, fill=CREAM)


def hole(i):
    i.ellipse(512, 600, 430, 250, RUST)
    i.ellipse(512, 590, 350, 185, INK, edge=False)
    i.ellipse(512, 640, 250, 100, (20, 16, 30), edge=False)
    i.poly([(512, 150), (640, 380), (384, 380)], GOLD)
    i.box(494, 215, 530, 310, INK, 12, edge=False)
    i.ellipse(512, 345, 20, 20, INK, edge=False)


def roller(i):
    spikes(i, 200, 824, 360, 130, 5, PLATE)
    spikes(i, 200, 824, 700, 130, 5, PLATE, up=False)
    i.box(150, 340, 874, 720, SLATE, 150)
    i.box(240, 380, 780, 450, light(SLATE, 0.3), 35, edge=False)
    for x in (330, 512, 694):
        i.poly(star(x, 560, 90, 45, 4), PLATE)
    i.ellipse(830, 530, 55, 150, light(SLATE, 0.2))
    i.line([(150, 860), (350, 860)], width=30, fill=CREAM)
    i.line([(450, 900), (600, 900)], width=30, fill=CREAM)


def gate(i, panel, sign):
    i.box(130, 180, 250, 900, SLATE, 30)
    i.box(774, 180, 894, 900, SLATE, 30)
    i.box(210, 260, 814, 720, panel, 40)
    i.box(240, 290, 784, 380, light(panel, 0.4), 30, edge=False)
    i.text(512, 500, sign, 420, CREAM)
    for x in (190, 834):
        i.ellipse(x, 170, 80, 80, GOLD)


def gold_gates(i):
    gate(i, GOLD, "+")


def mystery_gates(i):
    gate(i, PURPLE, "?")


def turbo(i):
    for dx in (0, 190):
        i.poly([(150 + dx, 300), (330 + dx, 300), (470 + dx, 512), (330 + dx, 724), (150 + dx, 724), (290 + dx, 512)], CREAM)
    i.poly([(690, 110), (470, 530), (640, 530), (540, 920), (880, 420), (700, 420), (820, 110)], GOLD)


def wind(i):
    def gust(y, x0, x1, curl, color):
        points = [(x0, y), (x1, y)]
        for k in range(1, 15):
            a = -math.pi / 2 + k * (math.pi * 1.45) / 14
            points.append((x1 + curl * math.cos(a), y - curl + curl * -math.sin(a) + 0))
        i.line(points, width=96)
        i.line(points, width=52, fill=color)
    gust(400, 150, 640, 110, CREAM)
    gust(640, 250, 760, 95, SKY)
    gust(840, 130, 520, 0.01, CREAM)


def boss(i):
    for sx in (-1, 1):
        i.poly([(512 + sx * 250, 380), (512 + sx * 440, 110), (512 + sx * 330, 500)], PLATE)
    i.box(210, 300, 814, 800, DARK, 120)
    i.box(280, 330, 744, 420, light(DARK, 0.25), 45, edge=False)
    i.poly([(330, 300), (330, 150), (430, 240), (512, 110), (594, 240), (694, 150), (694, 300)], GOLD)
    for sx in (-1, 1):
        i.poly([(512 + sx * 70, 560), (512 + sx * 250, 470), (512 + sx * 230, 620)], RED)
    i.box(330, 690, 694, 860, SLATE, 30)
    for x in (421, 512, 603):
        i.line([(x, 700), (x, 850)])


def pointer(i):
    i.poly([(380, 110), (644, 110), (644, 520), (830, 520), (512, 930), (194, 520), (380, 520)], GOLD)
    i.poly([(420, 150), (500, 150), (500, 540), (420, 540)], light(GOLD, 0.5), edge=False)


def hand(i):
    """The tutorial's hand (2026-12-04): a glove pointing up, the finger tip at the top middle of the picture."""
    i.box(250, 520, 400, 780, CREAM, radius=70)                 # thumb
    i.box(340, 470, 720, 900, CREAM, radius=120)                # palm
    for x in (530, 610, 690):                                   # the three folded fingers
        i.box(x - 55, 420, x + 55, 620, CREAM, radius=52)
    i.box(385, 110, 515, 640, CREAM, radius=65)                 # the pointing finger
    i.box(372, 540, 700, 640, CREAM, radius=40, edge=False)     # the palm over the fingers' roots
    i.line([(470, 650), (690, 650)], width=LINE // 3)
    i.box(350, 860, 710, 950, BLUE, radius=40)                  # the cuff


def ring(i):
    """The press under the hand's finger: a ring that the game grows and fades."""
    i.draw.ellipse((152, 152, 872, 872), outline=CREAM + (255,), width=70)


ICONS = {
    "Cannon": cannon, "Wall": wall, "Sweeper": sweeper, "Shield": shield, "SwingingLog": swinging_log, "Saw": saw,
    "Hammer": hammer, "Hole": hole, "Roller": roller, "GoldGates": gold_gates, "Turbo": turbo, "MysteryGates": mystery_gates,
    "Wind": wind, "Boss": boss, "Pointer": pointer, "Hand": hand, "Ring": ring,
}


def main():
    out = sys.argv[1] if len(sys.argv) > 1 else OUT
    os.makedirs(out, exist_ok=True)
    for name, paint in ICONS.items():
        icon = Icon()
        paint(icon)
        icon.save(os.path.join(out, name + ".png"))
    names = list(ICONS)
    sheet = Image.new("RGBA", (SIZE * 8, SIZE * 2), (236, 228, 214, 255))
    for n, name in enumerate(names):
        sheet.alpha_composite(Image.open(os.path.join(out, name + ".png")), ((n % 8) * SIZE, (n // 8) * SIZE))
    if len(sys.argv) > 2:
        sheet.save(sys.argv[2])
    print("wrote", len(names), "icons to", out)


if __name__ == "__main__":
    main()
