"""Store icon key art (F4, 2026-12-07): composes the Blender renders of Tools/blender/icone_capa.py into the 512x512 icons
D, E and F, and draws the reading sheet that compares them with the current icons at 512, 96 and 48 px on light and dark
backgrounds, as the Play search shows them.

Run (from the repository root, after the Blender step wrote <renders>/capa_{d,e,f}.png and multidao_{0..3}.png):
  python -X utf8 Tools/art/icone_capa.py <renders> [--out docs/store/graficos]
Writes <out>/icone-{d,e,f}-512.png (512x512 32-bit, opaque) and <out>/icones-comparacao.png. Deterministic for the same renders.

Everything is drawn here (gradients, rays, the sticker stroke, pine silhouettes): no AI, no outside art. No text, badge
or claim goes into an icon (Play metadata policy). The key content stays inside the circle of 80 % of the icon (the Play
rounds the corners; the launcher icon is not touched).

Kit-ready part (generic): radial, rays, sticker, fit, mask_rounded, reading sheet. The game part is VARIANTS.
"""

import argparse
import math
import os

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

W = 1024          # working size; the icon is W/2
INK = (38, 31, 51)


def hexc(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def lerp(a, b, t):
    return tuple(int(round(x + (y - x) * t)) for x, y in zip(a, b))


# ---------------------------------------------------------------- generic drawing (kit-ready) ----------------------

def radial(size, center, inner, outer, radius):
    """Radial gradient from `inner` at `center` to `outer` at `radius` px (smoothstep)."""
    img = Image.new("RGB", (size, size))
    px = img.load()
    cx, cy = center
    for y in range(size):
        for x in range(size):
            t = min(1.0, math.hypot(x - cx, y - cy) / radius)
            t = t * t * (3 - 2 * t)
            px[x, y] = lerp(inner, outer, t)
    return img


def rays(size, center, count, color, alpha, phase=0.0):
    """Sunburst: `count` wedges of `color` at `alpha` (0-255) from `center`, over the whole square."""
    layer = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    cx, cy = center
    far = size * 2
    step = 2 * math.pi / count
    for i in range(count):
        a0 = phase + i * step
        a1 = a0 + step * 0.5
        d.polygon([(cx, cy), (cx + far * math.cos(a0), cy + far * math.sin(a0)),
                   (cx + far * math.cos(a1), cy + far * math.sin(a1))], fill=(*color, alpha))
    return layer


def sticker(img, stroke, color=INK):
    """The figure with an outer stroke of `stroke` px around its alpha (the poster contour that holds at 48 px)."""
    a = img.getchannel("A").point(lambda v: 255 if v > 40 else 0)
    grown = a
    left = stroke
    while left > 0:  # MaxFilter grows by (size-1)/2; steps of at most 7 keep it quick
        k = min(left, 7)
        grown = grown.filter(ImageFilter.MaxFilter(2 * k + 1))
        left -= k
    grown = grown.filter(ImageFilter.GaussianBlur(1.2))
    out = Image.new("RGBA", img.size, (*color, 0))
    out.putalpha(grown)
    out.alpha_composite(img)
    return out


def fit(img, height, top, cx, size=W):
    """Scale the figure so its alpha box is `height` px tall, top edge at `top`, centered on `cx`; on a size x size
    transparent canvas (parts outside are cropped)."""
    box = img.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
    fig = img.crop(box)
    s = height / fig.height
    fig = fig.resize((max(1, round(fig.width * s)), max(1, round(fig.height * s))), Image.LANCZOS)
    canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    canvas.paste(fig, (round(cx - fig.width / 2), round(top)), fig)  # an empty canvas: paste clips what falls outside
    return canvas


def tint(img, color, amount):
    """Mix the figure's colours toward `color` by `amount` (0-1), keeping its alpha (silhouettes of the army)."""
    rgb = img.convert("RGB")
    flat = Image.new("RGB", img.size, color)
    out = Image.blend(rgb, flat, amount).convert("RGBA")
    out.putalpha(img.getchannel("A"))
    return out


def mask_rounded(img, radius_frac=0.2):
    """The icon as the Play shows it: corners rounded (radius 20 % of the side)."""
    s = img.width
    m = Image.new("L", (s * 4, s * 4), 0)
    ImageDraw.Draw(m).rounded_rectangle((0, 0, s * 4 - 1, s * 4 - 1), radius=int(s * 4 * radius_frac), fill=255)
    m = m.resize((s, s), Image.LANCZOS)
    out = img.convert("RGBA")
    out.putalpha(ImageChops.multiply(out.getchannel("A"), m))
    return out


def pine(d, x, base, h, color):
    """A low-poly pine like the game's track side: three stacked triangles and a trunk."""
    w = h * 0.42
    d.rectangle((x - w * 0.09, base - h * 0.14, x + w * 0.09, base), fill=color)
    for i, (y0, ww) in enumerate(((0.12, 1.0), (0.38, 0.8), (0.62, 0.58))):
        yb = base - h * y0
        yt = yb - h * 0.42
        d.polygon([(x - w * ww / 2 * 1.0, yb), (x + w * ww / 2, yb), (x, yt)], fill=color)


# ---------------------------------------------------------------- this game's three icons --------------------------

def icon_d(r):
    """D: the captain's face up close, throwing a punch, on a hot gold burst."""
    c = (500, 470)
    bg = radial(W, c, hexc("fff1a8"), hexc("ff7a1f"), 760).convert("RGBA")
    bg.alpha_composite(rays(W, c, 18, hexc("ffffff"), 70, phase=0.1))
    bg.alpha_composite(rays(W, c, 18, hexc("ff5a1f"), 40, phase=0.1 + math.pi / 18))
    hero = sticker(fit(Image.open(os.path.join(r, "capa_d.png")), 1120, 80, 512), 12)
    bg.alpha_composite(hero)
    return bg


def icon_e(r):
    """E: the captain running at the front of the magenta army, on a gold-to-purple burst."""
    c = (512, 380)
    bg = radial(W, c, hexc("ffe36b"), hexc("6a1fb0"), 700).convert("RGBA")
    bg.alpha_composite(rays(W, c, 16, hexc("ffffff"), 55, phase=0.05))
    army = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    sprites = [Image.open(os.path.join(r, f"multidao_{i}.png")) for i in range(4)]
    # back rows first: smaller, darker (silhouettes), spread across; front rows bigger at the sides
    rows = [(290, 360, 0.42, [60, 200, 824, 964]),
            (400, 470, 0.18, [110, 914])]
    k = 0
    for h, top, dark, xs in rows:
        for x in xs:
            s = tint(sprites[k % 4], hexc("4a1a7a"), dark)
            k += 1
            army.alpha_composite(sticker(fit(s, h, top, x), 6))
    bg.alpha_composite(army)
    hero = sticker(fit(Image.open(os.path.join(r, "capa_e.png")), 960, 50, 512), 12)
    bg.alpha_composite(hero)
    return bg


def icon_f(r):
    """F: the giant (the army built into one robot, in the crowd's paint), seen from below over tiny pines, sky burst."""
    c = (512, 400)
    bg = radial(W, c, hexc("d9fbff"), hexc("1673ff"), 760).convert("RGBA")
    bg.alpha_composite(rays(W, c, 20, hexc("ffffff"), 60, phase=0.0))
    ground = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    d = ImageDraw.Draw(ground)
    d.rectangle((0, 900, W, W), fill=(*hexc("e9f3f7"), 255))
    for x, h in ((40, 150), (120, 110), (200, 140), (820, 140), (900, 115), (985, 155)):
        pine(d, x, 915, h, (*hexc("1f7a6a"), 255))
    bg.alpha_composite(ground)
    hero = sticker(fit(Image.open(os.path.join(r, "capa_f.png")), 1500, 95, 512), 12)
    bg.alpha_composite(hero)
    return bg


VARIANTS = {"d": icon_d, "e": icon_e, "f": icon_f}


# ---------------------------------------------------------------- reading sheet (kit-ready) ------------------------

def font(size, bold=False):
    for name in (("segoeuib.ttf", "arialbd.ttf") if bold else ("segoeui.ttf", "arial.ttf")):
        p = os.path.join(os.environ.get("WINDIR", "C:/Windows"), "Fonts", name)
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def sheet(icons, title, app_name, developer, path):
    """Rows: one icon each. Columns: the 512 at half size, then a light and a dark panel with the icon at 96 and 48 px and
    a search result line (48 px icon, name, developer), as the Play search draws it on a phone."""
    row_h, label_w, big = 232, 150, 192
    panel_w = 560
    width = label_w + big + 40 + panel_w * 2 + 40
    height = 90 + row_h * len(icons) + 20
    img = Image.new("RGB", (width, height), (246, 246, 248))
    d = ImageDraw.Draw(img)
    d.text((24, 22), title, fill=(30, 30, 40), font=font(30, True))
    x_light = label_w + big + 40
    x_dark = x_light + panel_w + 20
    d.text((x_light + 12, 64), "fundo claro: 96 px, 48 px, linha da busca", fill=(90, 90, 100), font=font(17))
    d.text((x_dark + 12, 64), "fundo escuro: 96 px, 48 px, linha da busca", fill=(90, 90, 100), font=font(17))
    for i, (label, im) in enumerate(icons):
        y = 90 + i * row_h
        d.text((24, y + 80), label, fill=(30, 30, 40), font=font(26, True))
        img.paste(mask_rounded(im.resize((big, big), Image.LANCZOS)), (label_w, y + 10),
                  mask_rounded(im.resize((big, big), Image.LANCZOS)))
        for x0, bg, fg, sub in ((x_light, (255, 255, 255), (32, 33, 36), (95, 99, 104)),
                                (x_dark, (32, 33, 36), (232, 234, 237), (154, 160, 166))):
            d.rounded_rectangle((x0, y + 4, x0 + panel_w, y + row_h - 12), radius=18, fill=bg)
            i96 = mask_rounded(im.resize((96, 96), Image.LANCZOS))
            i48 = mask_rounded(im.resize((48, 48), Image.LANCZOS))
            img.paste(i96, (x0 + 20, y + 22), i96)
            img.paste(i48, (x0 + 140, y + 46), i48)
            # search result line
            ly = y + 140
            img.paste(i48, (x0 + 20, ly), i48)
            d.text((x0 + 82, ly + 1), app_name, fill=fg, font=font(19))
            d.text((x0 + 82, ly + 26), developer, fill=sub, font=font(16))
    img.save(path, optimize=True)
    print("[icone_capa]", path)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("renders")
    ap.add_argument("--out", default=os.path.join("docs", "store", "graficos"))
    a = ap.parse_args()
    made = {}
    for name, fn in VARIANTS.items():
        big = fn(a.renders).convert("RGB")
        small = big.resize((W // 2, W // 2), Image.LANCZOS).filter(ImageFilter.UnsharpMask(1.0, 60, 2))
        path = os.path.join(a.out, f"icone-{name}-512.png")
        small.convert("RGBA").save(path, optimize=True)  # the Play asks for a 32-bit PNG (opaque here)
        made[name] = small
        print("[icone_capa]", path)
    current = [("A (atual)", "icone-512.png"), ("B", "icone-b-512.png"), ("C", "icone-c-512.png")]
    rows = [(lab, Image.open(os.path.join(a.out, f)).convert("RGB")) for lab, f in current]
    rows += [(n.upper() + " (nova)", made[n]) for n in VARIANTS]
    sheet(rows, "Gigabolt - ícones de capa D, E, F contra os atuais (cantos como no Play)",
          "Gigabolt: Robot Army Run", "Jungle Degree", os.path.join(a.out, "icones-comparacao.png"))


if __name__ == "__main__":
    main()
