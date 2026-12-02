"""D42-D44 (direcao de arte, vilao/megazord, objetivo): esbocos proprios e pranchas de diagnostico.

Uso: python -X utf8 Tools/art/d42_d44_esbocos.py [pasta de saida]   (padrao docs/art/d42)

Tudo aqui e desenhado por codigo (PIL, formas vetoriais com contorno grosso e sombra em 2 tons),
sem IA e sem copiar nada das referencias. As pranchas de diagnostico so recortam capturas reais do
jogo ja versionadas (docs/art/d40, docs/art/d41, docs/art/telas).

Saidas:
- diagnostico.jpg        capturas reais do jogo hoje + o que deixa "low cost" em cada uma
- estilo-regras.jpg      Bibopzi de hoje (render real) x esboco nas regras do guia (contorno, 2 tons, brilho)
- vilao-conceitos.jpg    3 conceitos de vilao robotico (D43), com o Bibopzi em escala
- megazord-montagem.jpg  hoje (torre de bonecos, captura real) x storyboard da montagem em 5 quadros (D43)
- premissas.jpg          as 3 premissas da D44 em quadrinhos de 3 quadros, sem texto longo
Nao mexe no jogo: so le imagens e grava JPEGs.
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ART = os.path.join(ROOT, "docs", "art")
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ART, "d42")
FONT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Fonts", "Baloo2-ExtraBold.ttf")

SS = 2  # supersampling
INK = (38, 30, 52)
PAPER = (250, 244, 232)
WHITE = (255, 255, 255)


def font(size):
    try:
        return ImageFont.truetype(FONT, size * SS)
    except OSError:
        return ImageFont.load_default()


def darker(c, f=0.72):
    return tuple(int(v * f) for v in c[:3])


def lighter(c, f=0.45):
    return tuple(int(v + (255 - v) * f) for v in c[:3])


class Canvas:
    """Desenho em coordenadas logicas; tudo multiplicado por SS e reduzido no fim."""

    def __init__(self, w, h, bg=PAPER):
        self.w, self.h = w, h
        self.img = Image.new("RGB", (w * SS, h * SS), bg)
        self.d = ImageDraw.Draw(self.img)

    # ---- formas --------------------------------------------------------------------------
    @staticmethod
    def _grow(spec, g):
        kind = spec[0]
        if kind == "ellipse":
            x0, y0, x1, y1 = spec[1]
            return ("ellipse", (x0 - g, y0 - g, x1 + g, y1 + g))
        if kind == "rrect":
            x0, y0, x1, y1 = spec[1]
            return ("rrect", (x0 - g, y0 - g, x1 + g, y1 + g), spec[2] + g)
        if kind == "poly":
            return ("polyline", spec[1], g)
        return spec

    @staticmethod
    def _draw(d, spec, fill, dx=0, dy=0):
        kind = spec[0]
        s = lambda v: int(round(v * SS))
        if kind == "ellipse":
            x0, y0, x1, y1 = spec[1]
            d.ellipse((s(x0) + dx, s(y0) + dy, s(x1) + dx, s(y1) + dy), fill=fill)
        elif kind == "rrect":
            x0, y0, x1, y1 = spec[1]
            d.rounded_rectangle((s(x0) + dx, s(y0) + dy, s(x1) + dx, s(y1) + dy), radius=s(spec[2]), fill=fill)
        elif kind == "poly":
            d.polygon([(s(x) + dx, s(y) + dy) for x, y in spec[1]], fill=fill)
        elif kind == "polyline":
            pts = [(s(x) + dx, s(y) + dy) for x, y in spec[1]]
            d.polygon(pts, fill=fill)
            g = s(spec[2])
            d.line(pts + [pts[0]], fill=fill, width=2 * g, joint="curve")
            for p in pts:
                d.ellipse((p[0] - g, p[1] - g, p[0] + g, p[1] + g), fill=fill)

    def part(self, specs, fill, shade=None, ow=5, ink=INK, shadow=0.22, hi=None, light=(-1, -1)):
        """Um volume: contorno grosso, cor base, sombra em crescente (luz de cima-esquerda), brilho."""
        if isinstance(specs, tuple):
            specs = [specs]
        if ow:
            for sp in specs:
                self._draw(self.d, self._grow(sp, ow), ink)
        for sp in specs:
            self._draw(self.d, sp, fill)
        if shade is not False:
            shade = shade or darker(fill, 0.78)
            # sombra = forma menos a forma deslocada para a luz, recortada na propria forma
            xs, ys = [], []
            for sp in specs:
                pts = sp[1] if sp[0] == "poly" else [(sp[1][0], sp[1][1]), (sp[1][2], sp[1][3])]
                xs += [p[0] for p in pts]
                ys += [p[1] for p in pts]
            x0, y0, x1, y1 = min(xs), min(ys), max(xs), max(ys)
            k = shadow * min(x1 - x0, y1 - y0)
            pad = int((k + 4) * SS)
            w, h = int((x1 - x0) * SS) + 2 * pad, int((y1 - y0) * SS) + 2 * pad
            m = Image.new("L", (w, h), 0)
            md = ImageDraw.Draw(m)
            ox, oy = -int(x0 * SS) + pad, -int(y0 * SS) + pad
            for sp in specs:
                self._draw(md, sp, 255, ox, oy)
            moved = Image.new("L", (w, h), 0)
            moved.paste(m, (int(light[0] * k * SS), int(light[1] * k * SS)))
            from PIL import ImageChops
            crescent = ImageChops.subtract(m, moved)
            self.img.paste(shade, (int(x0 * SS) - pad, int(y0 * SS) - pad), crescent)
        if hi:
            for e in hi:
                self.d.ellipse([int(v * SS) for v in e], fill=lighter(fill, 0.75))

    def line(self, pts, fill=INK, width=5):
        self.d.line([(x * SS, y * SS) for x, y in pts], fill=fill, width=int(width * SS), joint="curve")

    def text(self, xy, txt, size, fill=INK, anchor="la", stroke=0, stroke_fill=WHITE):
        self.d.text((xy[0] * SS, xy[1] * SS), txt, font=font(size), fill=fill, anchor=anchor,
                    stroke_width=int(stroke * SS), stroke_fill=stroke_fill)

    def rect(self, box, fill, r=0, outline=None, width=0):
        self.d.rounded_rectangle([v * SS for v in box], radius=r * SS, fill=fill, outline=outline,
                                 width=int(width * SS))

    def paste(self, im, xy):
        im = im.resize((im.width * SS, im.height * SS), Image.LANCZOS)
        self.img.paste(im, (xy[0] * SS, xy[1] * SS))

    def burst(self, cx, cy, r, txt, color=(255, 214, 64), size=26):
        import math
        pts = []
        for i in range(20):
            a = math.pi * 2 * i / 20
            rr = r if i % 2 == 0 else r * 0.68
            pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a)))
        self.part(("poly", pts), color, shade=False, ow=4)
        self.text((cx, cy), txt, size, anchor="mm")

    def save(self, name, quality=88):
        os.makedirs(OUT, exist_ok=True)
        im = self.img.resize((self.w, self.h), Image.LANCZOS)
        path = os.path.join(OUT, name)
        im.save(path, quality=quality, optimize=True)
        print(path, im.size)


# ---- personagens ---------------------------------------------------------------------------

def bibopzi(c, cx, base, h, color=(255, 70, 160), accent=(255, 196, 40), mood="happy", ow=None):
    """Bibopzi chibi: capsula, barriga clara, mola na cabeca, parafuso na testa, pes redondos."""
    ow = ow if ow is not None else max(2, h * 0.035)
    w = h * 0.62
    top = base - h
    body = ("ellipse", (cx - w / 2, top + h * 0.18, cx + w / 2, base - h * 0.08))
    # pes
    for sx in (-1, 1):
        fx = cx + sx * w * 0.24
        c.part(("ellipse", (fx - w * 0.2, base - h * 0.14, fx + w * 0.2, base)), accent, ow=ow, shadow=0.3)
    # mola + bola
    sy = top + h * 0.2
    for i in range(3):
        y = sy - i * h * 0.055
        c.part(("ellipse", (cx - w * 0.11, y - h * 0.035, cx + w * 0.11, y + h * 0.02)), accent, ow=ow * 0.7,
               shade=False)
    c.part(("ellipse", (cx - w * 0.12, sy - h * 0.25, cx + w * 0.12, sy - h * 0.12)), accent, ow=ow,
           hi=[(cx - w * 0.07, sy - h * 0.23, cx - w * 0.02, sy - h * 0.19)])
    # maos
    for sx in (-1, 1):
        hx = cx + sx * w * 0.55
        c.part(("ellipse", (hx - w * 0.12, base - h * 0.48, hx + w * 0.12, base - h * 0.3)), accent, ow=ow)
    c.part(body, color, ow=ow, shadow=0.2,
           hi=[(cx - w * 0.33, top + h * 0.3, cx - w * 0.2, top + h * 0.45)])
    # barriga
    c.part(("ellipse", (cx - w * 0.26, base - h * 0.42, cx + w * 0.26, base - h * 0.12)), (250, 238, 236),
           ow=0, shadow=0.15)
    # rosto
    ey = top + h * 0.42
    face_ink = (30, 24, 40)
    if mood in ("happy", "proud"):
        for sx in (-1, 1):
            ex = cx + sx * w * 0.17
            c.d.arc([int(v * SS) for v in (ex - w * 0.09, ey - h * 0.03, ex + w * 0.09, ey + h * 0.06)], 200, 340,
                    fill=face_ink, width=int(max(2, h * 0.025) * SS))
        c.part(("ellipse", (cx - w * 0.14, ey + h * 0.06, cx + w * 0.14, ey + h * 0.15)), (200, 40, 70), ow=0,
               shade=False)
        c.part(("ellipse", (cx - w * 0.07, ey + h * 0.1, cx + w * 0.07, ey + h * 0.15)), (255, 120, 140), ow=0,
               shade=False)
        c.rect((cx - w * 0.14, ey + h * 0.055, cx + w * 0.14, ey + h * 0.085), color)
    elif mood == "sad":
        for sx in (-1, 1):
            ex = cx + sx * w * 0.17
            c.part(("ellipse", (ex - w * 0.06, ey - h * 0.02, ex + w * 0.06, ey + h * 0.06)), face_ink, ow=0,
                   shade=False)
        c.d.arc([int(v * SS) for v in (cx - w * 0.1, ey + h * 0.09, cx + w * 0.1, ey + h * 0.17)], 200, 340,
                fill=face_ink, width=int(max(2, h * 0.02) * SS))
    else:  # olhos abertos
        for sx in (-1, 1):
            ex = cx + sx * w * 0.17
            c.part(("ellipse", (ex - w * 0.07, ey - h * 0.04, ex + w * 0.07, ey + h * 0.07)), face_ink, ow=0,
                   shade=False, hi=[(ex - w * 0.04, ey - h * 0.025, ex, ey + h * 0.005)])
        c.d.chord([int(v * SS) for v in (cx - w * 0.12, ey + h * 0.05, cx + w * 0.12, ey + h * 0.15)], 0, 180,
                  fill=(200, 40, 70))
    for sx in (-1, 1):  # bochechas
        bx = cx + sx * w * 0.3
        c.part(("ellipse", (bx - w * 0.06, ey + h * 0.04, bx + w * 0.06, ey + h * 0.08)), lighter((255, 90, 140), .3),
               ow=0, shade=False)
    # parafuso
    c.part(("ellipse", (cx - w * 0.045, top + h * 0.27, cx + w * 0.045, top + h * 0.32)), (200, 205, 215),
           ow=ow * 0.5, shade=False)


def crowd(c, x0, y0, cols, rows, step, h, colors):
    for r in range(rows):
        for q in range(cols):
            col = colors[(r * cols + q) % len(colors)]
            bibopzi(c, x0 + q * step + (r % 2) * step / 2, y0 + r * step * 0.8, h, color=col, ow=max(1.5, h * 0.05))


STEEL = (96, 98, 122)
RUST = (214, 112, 52)
VISOR = (255, 60, 70)
PURPLE = (92, 60, 140)


def rei_sucata(c, cx, base, H):
    """V1: Rei Sucata - robo-ferro-velho de esteira, olho-visor unico, garra de guindaste, coroa de parafusos."""
    W = H * 0.62
    # esteira
    c.part(("rrect", (cx - W * 0.55, base - H * 0.16, cx + W * 0.55, base), H * 0.07), (60, 60, 74))
    for i in range(5):
        x = cx - W * 0.42 + i * W * 0.21
        c.part(("ellipse", (x - H * 0.045, base - H * 0.125, x + H * 0.045, base - H * 0.035)), (150, 150, 165), ow=3)
    # chamine com fumaca
    c.part(("rrect", (cx + W * 0.18, base - H * 1.02, cx + W * 0.32, base - H * 0.7), 6), RUST)
    for i, (dx, r) in enumerate(((0.0, 0.06), (0.08, 0.08), (0.2, 0.1))):
        x = cx + W * 0.25 + dx * H
        y = base - H * (1.08 + i * 0.09)
        c.part(("ellipse", (x - r * H, y - r * H, x + r * H, y + r * H)), (180, 180, 190), ow=3, shadow=0.3)
    # corpo trapezio
    body = ("poly", [(cx - W * 0.42, base - H * 0.15), (cx + W * 0.42, base - H * 0.15),
                     (cx + W * 0.5, base - H * 0.78), (cx - W * 0.5, base - H * 0.78)])
    c.part(body, STEEL, shadow=0.16, hi=[(cx - W * 0.4, base - H * 0.74, cx - W * 0.3, base - H * 0.55)])
    # remendos de ferrugem e rebites
    c.part(("rrect", (cx - W * 0.38, base - H * 0.38, cx - W * 0.12, base - H * 0.22), 6), RUST, ow=3)
    c.part(("rrect", (cx + W * 0.16, base - H * 0.32, cx + W * 0.36, base - H * 0.2), 6), (140, 150, 70), ow=3)
    for i in range(6):
        x = cx - W * 0.4 + i * W * 0.16
        c.part(("ellipse", (x - 5, base - H * 0.75 - 5, x + 5, base - H * 0.75 + 5)), (190, 190, 205), ow=2,
               shade=False)
    # boca de grade
    c.part(("rrect", (cx - W * 0.25, base - H * 0.5, cx + W * 0.25, base - H * 0.42), 6), (40, 36, 50), ow=3,
           shade=False)
    for i in range(7):
        x = cx - W * 0.21 + i * W * 0.07
        c.rect((x, base - H * 0.5, x + W * 0.035, base - H * 0.455), (235, 235, 240))
    # visor
    c.part(("rrect", (cx - W * 0.36, base - H * 0.7, cx + W * 0.36, base - H * 0.56), H * 0.07), (40, 30, 50), ow=4,
           shade=False)
    c.part(("ellipse", (cx - W * 0.12, base - H * 0.69, cx + W * 0.12, base - H * 0.57)), VISOR, ow=0, shadow=0.25,
           hi=[(cx - W * 0.07, base - H * 0.675, cx - W * 0.02, base - H * 0.645)])
    # sobrancelha de chapa (bravo)
    c.part(("poly", [(cx - W * 0.4, base - H * 0.76), (cx - W * 0.05, base - H * 0.69),
                     (cx - W * 0.05, base - H * 0.665), (cx - W * 0.4, base - H * 0.72)]), (60, 60, 74), ow=3,
           shade=False)
    c.part(("poly", [(cx + W * 0.4, base - H * 0.76), (cx + W * 0.05, base - H * 0.69),
                     (cx + W * 0.05, base - H * 0.665), (cx + W * 0.4, base - H * 0.72)]), (60, 60, 74), ow=3,
           shade=False)
    # coroa de parafusos
    for i in range(5):
        x = cx - W * 0.3 + i * W * 0.15
        hh = H * (0.1 if i % 2 == 0 else 0.07)
        c.part(("poly", [(x - W * 0.05, base - H * 0.78), (x + W * 0.05, base - H * 0.78), (x, base - H * 0.78 - hh)]),
               (255, 200, 60), ow=4)
    # braco-guindaste com garra
    c.part(("rrect", (cx - W * 0.78, base - H * 0.66, cx - W * 0.46, base - H * 0.58), 10), RUST)
    c.part(("rrect", (cx - W * 0.84, base - H * 0.66, cx - W * 0.74, base - H * 0.36), 10), RUST)
    c.part(("poly", [(cx - W * 0.95, base - H * 0.36), (cx - W * 0.63, base - H * 0.36), (cx - W * 0.68, base - H * 0.22),
                     (cx - W * 0.74, base - H * 0.3), (cx - W * 0.84, base - H * 0.3), (cx - W * 0.9, base - H * 0.22)]),
           (150, 150, 165))
    # braco direito curto com ima
    c.part(("rrect", (cx + W * 0.46, base - H * 0.6, cx + W * 0.7, base - H * 0.52), 10), STEEL)
    c.part(("poly", [(cx + W * 0.66, base - H * 0.66), (cx + W * 0.8, base - H * 0.66), (cx + W * 0.8, base - H * 0.42),
                     (cx + W * 0.66, base - H * 0.42), (cx + W * 0.66, base - H * 0.48), (cx + W * 0.74, base - H * 0.48),
                     (cx + W * 0.74, base - H * 0.6), (cx + W * 0.66, base - H * 0.6)]), (230, 60, 60))


def doutor_engrenagem(c, cx, base, H):
    """V2: Dr. Engrenagem - primo malvado do Bibopzi pilotando a torre-fortaleza que anda."""
    W = H * 0.6
    # pernas da fortaleza
    for sx in (-1, 1):
        x = cx + sx * W * 0.3
        c.part(("poly", [(x - W * 0.06, base - H * 0.42), (x + W * 0.06, base - H * 0.42),
                         (x + sx * W * 0.16 + W * 0.06, base - H * 0.08), (x + sx * W * 0.16 - W * 0.06, base - H * 0.08)]),
               (70, 64, 96))
        c.part(("rrect", (x + sx * W * 0.16 - W * 0.13, base - H * 0.09, x + sx * W * 0.16 + W * 0.13, base), 10),
               (50, 46, 70))
        c.part(("ellipse", (x - W * 0.07, base - H * 0.47, x + W * 0.07, base - H * 0.37)), (200, 180, 90), ow=4)
    # corpo-torre com engrenagem
    c.part(("rrect", (cx - W * 0.42, base - H * 0.72, cx + W * 0.42, base - H * 0.4), 26), PURPLE, shadow=0.16,
           hi=[(cx - W * 0.36, base - H * 0.69, cx - W * 0.26, base - H * 0.55)])
    import math
    gx, gy, gr = cx, base - H * 0.56, H * 0.1
    pts = []
    for i in range(24):
        a = math.pi * 2 * i / 24
        rr = gr if (i // 2) % 2 == 0 else gr * 0.78
        pts.append((gx + rr * math.cos(a), gy + rr * math.sin(a)))
    c.part(("poly", pts), (255, 196, 40), ow=4)
    c.part(("ellipse", (gx - gr * 0.35, gy - gr * 0.35, gx + gr * 0.35, gy + gr * 0.35)), (60, 50, 80), ow=3,
           shade=False)
    # canhoes
    for sx in (-1, 1):
        c.part(("rrect", (cx + sx * W * 0.42 - W * 0.12, base - H * 0.64, cx + sx * W * 0.42 + W * 0.12, base - H * 0.56),
                10), (70, 64, 96))
        c.part(("ellipse", (cx + sx * W * 0.56 - W * 0.05, base - H * 0.65, cx + sx * W * 0.56 + W * 0.05, base - H * 0.55)),
               VISOR, ow=3, shade=False)
    # cupula de vidro com o vilao dentro
    c.part(("rrect", (cx - W * 0.3, base - H * 0.76, cx + W * 0.3, base - H * 0.7), 8), (200, 180, 90))
    dome = ("ellipse", (cx - W * 0.3, base - H * 1.06, cx + W * 0.3, base - H * 0.66))
    c.part(dome, (170, 220, 245), ow=5, shade=False)
    vb = base - H * 0.73
    vh = H * 0.27
    vw = vh * 0.62
    # vilao: capsula escura, sobrancelhas bravas, monoculo vermelho, bigode de fios
    c.part(("ellipse", (cx - vw / 2, vb - vh * 0.9, cx + vw / 2, vb)), (54, 44, 70), ow=4,
           hi=[(cx - vw * 0.32, vb - vh * 0.8, cx - vw * 0.18, vb - vh * 0.62)])
    ey = vb - vh * 0.58
    for sx in (-1, 1):
        ex = cx + sx * vw * 0.18
        c.part(("ellipse", (ex - vw * 0.1, ey - vh * 0.06, ex + vw * 0.1, ey + vh * 0.08)), WHITE, ow=0, shade=False)
        c.part(("ellipse", (ex - vw * 0.05, ey - vh * 0.02, ex + vw * 0.05, ey + vh * 0.06)), INK, ow=0, shade=False)
        c.line([(ex - sx * vw * 0.12, ey - vh * 0.09), (ex + sx * vw * 0.14, ey - vh * 0.19)], width=5)
    c.d.ellipse([int(v * SS) for v in (cx + vw * 0.05, ey - vh * 0.09, cx + vw * 0.31, ey + vh * 0.11)],
                outline=VISOR, width=int(4 * SS))
    c.line([(cx - vw * 0.25, ey + vh * 0.2), (cx, ey + vh * 0.14), (cx + vw * 0.25, ey + vh * 0.2)],
           fill=(200, 200, 210), width=6)
    # antena-chave de corda torta
    c.line([(cx, vb - vh * 0.9), (cx + vw * 0.15, vb - vh * 1.05)], width=5)
    c.part(("ellipse", (cx + vw * 0.08, vb - vh * 1.15, cx + vw * 0.25, vb - vh * 1.0)), VISOR, ow=3, shade=False)
    c.d.arc([int(v * SS) for v in (cx - W * 0.22, base - H * 1.02, cx - W * 0.05, base - H * 0.88)], 180, 260,
            fill=WHITE, width=int(6 * SS))


def megazord_sombrio(c, cx, base, H):
    """V3: o gemeo sombrio - um megazord do vilao feito de Bibopzis capturados (cinzas, tristes)."""
    megazord(c, cx, base, H, stage=5, body=(78, 76, 96), trim=(130, 40, 60), visor=VISOR, captured=True)


def megazord(c, cx, base, H, stage=5, body=(255, 90, 170), trim=(255, 196, 40), visor=(140, 220, 255),
             captured=False, pose=True):
    """Mega Bibopzi montado por partes. stage: 1 pernas, 2 +tronco, 3 +bracos, 4 +cabeca, 5 pose final."""
    W = H * 0.62
    tiny = (150, 150, 165) if captured else body

    def studs(x0, y0, x1, y1, n):
        # cabecinhas de Bibopzi aparecendo nas pecas: mostra que a peca E a multidao
        step = (x1 - x0) / n
        for i in range(n):
            x = x0 + step * (i + 0.5)
            r = step * 0.38
            c.part(("ellipse", (x - r, y0, x + r, y0 + r * 1.6)), lighter(tiny, 0.25), ow=2, shade=False)
            if not captured:
                c.d.arc([int(v * SS) for v in (x - r * 0.5, y0 + r * 0.6, x + r * 0.5, y0 + r * 1.2)], 20, 160,
                        fill=INK, width=int(2 * SS))
            else:
                c.line([(x - r * 0.4, y0 + r * 0.7), (x - r * 0.1, y0 + r * 0.9)], width=2)
                c.line([(x + r * 0.4, y0 + r * 0.7), (x + r * 0.1, y0 + r * 0.9)], width=2)

    if stage >= 1:  # pernas
        for sx in (-1, 1):
            x = cx + sx * W * 0.2
            c.part(("rrect", (x - W * 0.12, base - H * 0.42, x + W * 0.12, base - H * 0.08), 18), body)
            c.part(("rrect", (x - W * 0.17, base - H * 0.12, x + W * 0.19 * (1 if sx > 0 else 1), base), 20), trim)
            c.part(("ellipse", (x - W * 0.08, base - H * 0.3, x + W * 0.08, base - H * 0.2)), trim, ow=4)
            studs(x - W * 0.11, base - H * 0.42, x + W * 0.11, base - H * 0.38, 3)
    if stage >= 2:  # tronco
        c.part(("rrect", (cx - W * 0.3, base - H * 0.46, cx + W * 0.3, base - H * 0.38), 14), trim)
        c.part(("poly", [(cx - W * 0.28, base - H * 0.42), (cx + W * 0.28, base - H * 0.42),
                         (cx + W * 0.46, base - H * 0.76), (cx - W * 0.46, base - H * 0.76)]), body, shadow=0.14,
               hi=[(cx - W * 0.4, base - H * 0.74, cx - W * 0.3, base - H * 0.62)])
        studs(cx - W * 0.42, base - H * 0.76, cx + W * 0.42, base - H * 0.72, 7)
        # emblema no peito
        er = H * 0.075
        ey = base - H * 0.6
        c.part(("ellipse", (cx - er, ey - er, cx + er, ey + er)), trim, ow=5,
               hi=[(cx - er * 0.6, ey - er * 0.7, cx - er * 0.2, ey - er * 0.3)])
        if captured:
            c.part(("poly", [(cx - er * 0.6, ey - er * 0.2), (cx + er * 0.6, ey - er * 0.2), (cx, ey + er * 0.6)]),
                   (40, 30, 50), ow=0, shade=False)
        else:
            c.d.arc([int(v * SS) for v in (cx - er * 0.55, ey - er * 0.5, cx + er * 0.55, ey + er * 0.55)], 20, 160,
                    fill=INK, width=int(6 * SS))
            for sx in (-1, 1):
                c.part(("ellipse", (cx + sx * er * 0.35 - 5, ey - er * 0.35, cx + sx * er * 0.35 + 5, ey - er * 0.05)),
                       INK, ow=0, shade=False)
    if stage >= 3:  # bracos
        for sx in (-1, 1):
            sx_ = cx + sx * W * 0.5
            sy = base - H * 0.72
            c.part(("ellipse", (sx_ - W * 0.12, sy - W * 0.1, sx_ + W * 0.12, sy + W * 0.12)), trim)
            raised = pose and stage >= 5 and sx > 0
            if raised:
                c.part(("rrect", (sx_ - W * 0.08, sy - H * 0.3, sx_ + W * 0.08, sy - W * 0.02), 16), body)
                studs(sx_ - W * 0.07, sy - H * 0.22, sx_ + W * 0.07, sy - H * 0.19, 2)
                c.part(("rrect", (sx_ - W * 0.12, sy - H * 0.4, sx_ + W * 0.12, sy - H * 0.29), 22), trim,
                       hi=[(sx_ - W * 0.08, sy - H * 0.39, sx_ - W * 0.02, sy - H * 0.36)])
            else:
                c.part(("rrect", (sx_ - W * 0.08, sy + W * 0.04, sx_ + W * 0.08, sy + H * 0.27), 16), body)
                studs(sx_ - W * 0.07, sy + H * 0.07, sx_ + W * 0.07, sy + H * 0.1, 2)
                c.part(("rrect", (sx_ - W * 0.12, sy + H * 0.25, sx_ + W * 0.12, sy + H * 0.36), 22), trim,
                       hi=[(sx_ - W * 0.08, sy + H * 0.26, sx_ - W * 0.02, sy + H * 0.29)])
    if stage >= 4:  # cabeca com o lider na cabine
        hy0, hy1 = base - H * 0.98, base - H * 0.77
        # mola gigante
        for i in range(3):
            y = hy0 - i * H * 0.03
            c.part(("ellipse", (cx - W * 0.08, y - H * 0.022, cx + W * 0.08, y + H * 0.012)), trim, ow=3, shade=False)
        c.part(("ellipse", (cx - W * 0.09, hy0 - H * 0.16, cx + W * 0.09, hy0 - H * 0.07)), trim)
        c.part(("rrect", (cx - W * 0.26, hy0, cx + W * 0.26, hy1), 40), body,
               hi=[(cx - W * 0.21, hy0 + H * 0.02, cx - W * 0.13, hy0 + H * 0.07)])
        for sx in (-1, 1):
            c.part(("ellipse", (cx + sx * W * 0.28 - W * 0.06, hy0 + H * 0.06, cx + sx * W * 0.28 + W * 0.06,
                                hy0 + H * 0.14)), trim, ow=4)
        c.part(("rrect", (cx - W * 0.2, hy0 + H * 0.04, cx + W * 0.2, hy1 - H * 0.04), 30), visor, ow=4, shade=False)
        if captured:
            c.part(("rrect", (cx - W * 0.16, hy0 + H * 0.08, cx + W * 0.16, hy0 + H * 0.12), 8), (255, 200, 200), ow=0,
                   shade=False)
        else:
            bibopzi(c, cx, hy1 - H * 0.04, H * 0.15, color=(60, 200, 220), accent=(255, 196, 40), mood="open", ow=2)
            c.d.rounded_rectangle([int(v * SS) for v in (cx - W * 0.18, hy0 + H * 0.05, cx - W * 0.05, hy0 + H * 0.08)],
                                  radius=6 * SS, fill=(235, 250, 255))


# ---- pranchas ------------------------------------------------------------------------------

def load(rel):
    return Image.open(os.path.join(ART, rel)).convert("RGB")


def fit(im, w, h):
    r = min(w / im.width, h / im.height)
    return im.resize((int(im.width * r), int(im.height * r)), Image.LANCZOS)


def caption_block(c, x, y, w, title, lines, color=(200, 40, 70)):
    c.text((x, y), title, 22, fill=color)
    yy = y + 34
    for ln in lines:
        c.text((x, yy), ln, 16, fill=INK)
        yy += 24
    return yy


def diagnostico():
    # capturas reais, todas ja versionadas
    shots = [
        ("d41/A-parque.jpg", (0, 1185, 540, 2362), "CORRIDA (mundo 1, dia)",
         ["1 pista e chao lisos, sem textura nem", "  detalhe: parece cena em branco",
          "2 arvores de cone, nuvem nenhuma,", "  horizonte vazio", "3 multidao vira pontinhos; o lider", "  e o unico com leitura",
          "4 portoes = placas translucidas", "  sem moldura, sem brilho, sem vida"]),
        ("d41/chefes-rosto.jpg", (0, 0, 545, 1177), "ASSALTO (chefe com rosto)",
         ["5 'torre com olhos': caixas empilhadas", "  sem silhueta de personagem",
          "6 cores chapadas, sem sombra nem", "  material (pedra? metal? nao se le)",
          "7 sem contorno no cenario: tudo", "  se mistura com o ceu"]),
        ("d40/vitoria-montagem.jpg", (1642, 0, 2184, 1177), "VITORIA (montagem)",
         ["8 300 bonecos iguais empilhados =", "  'torre de bonecos', nao um robo",
          "9 nada encaixa, nada brilha, sem", "  CLANK: a recompensa nao se sente"]),
        ("telas/jogo-menu.png", (0, 0, 1080, 1920), "MENU (26/11)",
         ["10 botoes chapados (pilula lisa):", "  sem relevo, brilho nem moldura",
          "11 sem personagem, sem loja/bau na", "  tela: menu de prototipo",
          "12 HUD com texto solto, sem icones", "  grandes nem barras desenhadas"]),
    ]
    W, H = 2200, 1300
    c = Canvas(W, H)
    c.text((40, 26), "D42 - O jogo hoje: o que deixa 'low cost' (capturas reais, 30/11-02/12)", 34)
    c.text((40, 76), "O problema principal nao e o numero de poligonos: e falta de contorno, de material, de luz desenhada, "
                     "de detalhe e de UI com acabamento.", 18, fill=(90, 80, 100))
    x = 40
    colw = 520
    for rel, box, title, lines in shots:
        im = load(rel).crop(box)
        im = fit(im, colw - 20, 900)
        c.paste(im, (x, 120))
        caption_block(c, x, 120 + im.height + 16, colw, title, lines)
        x += colw + 20
    c.save("diagnostico.jpg")


def estilo_regras():
    W, H = 2000, 1240
    c = Canvas(W, H)
    c.text((40, 24), "Guia de estilo (rascunho) - as regras num personagem e num botao", 34)
    c.text((40, 72), "Esquerda: recorte ampliado do jogo hoje. Direita: desenho por codigo (nao e arte final nem a foto do Blender"
                     " da opcao A: mostra as REGRAS; perdeu tracos do Bibopzi como a sobrancelha).", 18, fill=(90, 80, 100))
    im = fit(load("d41/A-parque.jpg").crop((60, 260, 480, 760)), 560, 700)
    c.paste(im, (40, 120))
    c.text((40, 120 + im.height + 14), "HOJE: 3D liso, contorno so no lider,", 20)
    c.text((40, 120 + im.height + 42), "sombra quase invisivel, sem material", 20)
    # esboco grande
    c.rect((640, 120, 1180, 1000), (190, 230, 255), r=30)
    c.rect((640, 760, 1180, 1000), (140, 210, 110), r=30)
    bibopzi(c, 910, 900, 600, color=(255, 70, 160), mood="open")
    c.text((640, 1016), "REGRAS: contorno escuro grosso (nao preto puro),", 20)
    c.text((640, 1044), "sombra em 2 tons (crescente), brilho de plastico,", 20)
    c.text((640, 1072), "cabeca grande (chibi), olhos com brilho, cor saturada", 20)
    # paleta e regras
    x0 = 1240
    c.text((x0, 130), "1 Forma", 26, fill=(200, 40, 70))
    c.text((x0, 166), "silhueta legivel em 1 cm: cabeca/corpo 1:1,", 18)
    c.text((x0, 190), "formas redondas p/ amigos, quinas p/ vilao", 18)
    c.text((x0, 230), "2 Contorno", 26, fill=(200, 40, 70))
    c.text((x0, 266), "tinta roxo-escura, mais grosso por fora", 18)
    c.text((x0, 290), "(silhueta) e fino por dentro (detalhes)", 18)
    c.text((x0, 330), "3 Luz", 26, fill=(200, 40, 70))
    c.text((x0, 366), "2 tons + 1 brilho; luz de cima-esquerda;", 18)
    c.text((x0, 390), "sombra colorida (nunca cinza)", 18)
    c.text((x0, 430), "4 Cor", 26, fill=(200, 40, 70))
    pal = [(255, 70, 160), (60, 200, 220), (255, 196, 40), (120, 210, 90), (92, 60, 140), (255, 60, 70), INK, PAPER]
    for i, col in enumerate(pal):
        c.part(("rrect", (x0 + i * 88, 470, x0 + i * 88 + 72, 540), 14), col, ow=3)
    c.text((x0, 556), "saturadas p/ herois e premio; frias e escuras", 18)
    c.text((x0, 580), "p/ vilao; fundo mais claro e menos saturado", 18)
    c.text((x0, 620), "5 UI 'chunky'", 26, fill=(200, 40, 70))
    # botao com relevo
    c.part(("rrect", (x0, 666, x0 + 330, 756), 30), (230, 130, 20), shade=False, ow=5)
    c.part(("rrect", (x0, 656, x0 + 330, 738), 30), (255, 176, 40), shade=False, ow=5)
    c.rect((x0 + 24, 666, x0 + 306, 690), lighter((255, 176, 40), 0.5), r=12)
    c.text((x0 + 165, 698), "PLAY", 40, fill=WHITE, anchor="mm", stroke=4, stroke_fill=INK)
    c.part(("rrect", (x0 + 360, 656, x0 + 690, 756), 26), (255, 214, 64), ow=5, shade=False)
    c.part(("rrect", (x0 + 374, 670, x0 + 676, 742), 20), (110, 60, 160), ow=0, shade=False)
    c.text((x0 + 525, 706), "LEVEL UP!", 34, fill=WHITE, anchor="mm", stroke=4, stroke_fill=INK)
    c.text((x0, 776), "botao com 'degrau' embaixo, faixa de brilho,", 18)
    c.text((x0, 800), "texto branco com contorno; moldura dourada", 18)
    c.text((x0, 840), "6 Efeitos", 26, fill=(200, 40, 70))
    c.burst(x0 + 80, 970, 66, "x2!", size=34)
    c.burst(x0 + 260, 970, 58, "+50", color=(120, 210, 90), size=28)
    c.burst(x0 + 430, 970, 62, "CLANK", color=(255, 140, 60), size=22)
    c.text((x0, 1050), "numero e estrela explodem; tudo que da premio", 18)
    c.text((x0, 1074), "pisca, pula e faz barulho", 18)
    c.save("estilo-regras.jpg")


def vilao_conceitos():
    W, H = 2100, 1240
    c = Canvas(W, H)
    c.text((40, 24), "D43 - Vilao robotico no lugar da 'torre com olhos' (esbocos do maestro, por codigo)", 34)
    c.text((40, 72), "O Bibopzi ao lado de cada um, em escala. Mesmo traco do guia: contorno grosso, 2 tons, "
                     "cores frias e quinas para o vilao.", 18, fill=(90, 80, 100))
    panels = [
        ("A  REI SUCATA", "robo de ferro-velho de esteira; olho-visor;", "cada fase e uma maquina dele (chefe = ele)",
         rei_sucata, (205, 225, 240)),
        ("B  DR. ENGRENAGEM", "primo malvado do Bibopzi pilotando a", "torre-fortaleza que anda (a torre vira o mech)",
         doutor_engrenagem, (225, 215, 240)),
        ("C  MEGA SOMBRIO", "robo gigante do vilao feito de Bibopzis", "capturados: vencer = libertar e ganhar pecas",
         megazord_sombrio, (230, 220, 225)),
    ]
    x = 40
    pw = 660
    for title, l1, l2, fn, bg in panels:
        c.rect((x, 120, x + pw, 1020), bg, r=30)
        c.rect((x, 900, x + pw, 1020), lighter(bg, -0.2) if False else darker(bg, 0.9), r=30)
        fn(c, x + pw * (0.58 if fn is rei_sucata else 0.52), 960, 640 if fn is rei_sucata else 700)
        bibopzi(c, x + 80, 960, 130, color=(60, 200, 220), mood="open")
        c.text((x + 10, 1040), title, 30, fill=(200, 40, 70))
        c.text((x + 10, 1086), l1, 20)
        c.text((x + 10, 1114), l2, 20)
        x += pw + 20
    c.save("vilao-conceitos.jpg")


def megazord_montagem():
    W, H = 2400, 1300
    c = Canvas(W, H)
    c.text((40, 24), "D43 - Vitoria: a multidao monta um robo gigante (storyboard do maestro, por codigo)", 34)
    c.text((40, 72), "Hoje (captura real): os bonecos se empilham. Proposta: grupos da multidao viram PECAS que encaixam "
                     "com CLANK - pernas, tronco, bracos, cabeca - e o lider entra na cabine.", 18, fill=(90, 80, 100))
    im = fit(load("d40/vitoria-montagem.jpg").crop((1640, 0, 2187, 1177)), 330, 1000)
    c.paste(im, (40, 120))
    c.text((40, 130 + im.height), "HOJE: torre de bonecos", 22, fill=(200, 40, 70))
    frames = [
        (1, "1 PERNAS", "2 grupos de 60 viram botas"),
        (2, "2 TRONCO", "90 viram o peito com o emblema"),
        (3, "3 BRACOS", "2 x 30 viram bracos e punhos"),
        (4, "4 CABECA", "30 viram o capacete; lider entra"),
        (5, "5 MEGA BIBOPZI!", "pose, brilho, golpe final na base"),
    ]
    x = 400
    fw = 390
    for st, title, sub in frames:
        c.rect((x, 120, x + fw, 1080), (205, 228, 250), r=26)
        c.rect((x, 960, x + fw, 1080), (150, 205, 120), r=26)
        if st == 1:
            crowd(c, x + 40, 930, 8, 3, 42, 46, [(255, 90, 170)])
        megazord(c, x + fw * 0.46, 1010, 470, stage=st)
        burst = {1: ("CLANK", 0.3, 0.72), 2: ("CLANK", 0.75, 0.42), 3: ("CLANK", 0.2, 0.3), 4: ("ZING", 0.78, 0.17),
                 5: ("MEGA!", 0.22, 0.18)}[st]
        c.burst(x + fw * burst[1], 300 + 700 * burst[2], 54, burst[0], size=20)
        c.text((x + 10, 1096), title, 26, fill=(200, 40, 70))
        c.text((x + 10, 1136), sub, 18)
        x += fw + 10
    c.text((400, 1190), "Tamanho do exercito = tamanho/armadura do robo (mais Bibopzis, robo maior e mais enfeitado); "
                        "a cabine sempre e do lider com a skin comprada.", 18, fill=(90, 80, 100))
    c.save("megazord-montagem.jpg")


def premissas():
    W, H = 2100, 1420
    c = Canvas(W, H)
    c.text((40, 24), "D44 - Por que o Bibopzi corre? 3 premissas contadas em 3 quadros, sem texto longo", 34)
    rows = [
        ("A  RESGATE: o Rei Sucata capturou a fabrica de Bibopzis",
         ["vilao rouba Bibopzis", "corrida junta a turma", "torre cai, presos voltam"]),
        ("B  PECAS: cada chefe guarda uma parte do Mega Bibopzi (4 mundos = 4 partes)",
         ["parte brilha no chefe", "assalto arranca a parte", "robo cresce no menu"]),
        ("C  FABRICA: resgate + gastar moedas para reconstruir a fabrica (meta real)",
         ["fabrica quebrada", "fases rendem moedas", "voce reconstroi, ala por ala"]),
    ]
    y = 90
    for title, beats in rows:
        c.text((40, y), title, 26, fill=(200, 40, 70))
        y += 44
        x = 40
        for i, beat in enumerate(beats):
            c.rect((x, y, x + 660, y + 330), (210, 230, 250), r=24)
            c.rect((x, y + 250, x + 660, y + 330), (150, 205, 120), r=24)
            if title.startswith("A"):
                if i == 0:
                    rei_sucata(c, x + 420, y + 312, 215)
                    bibopzi(c, x + 260, y + 120, 60, color=(150, 150, 165), mood="sad")
                    bibopzi(c, x + 200, y + 150, 60, color=(150, 150, 165), mood="sad")
                elif i == 1:
                    crowd(c, x + 160, y + 170, 7, 3, 52, 60, [(255, 90, 170), (60, 200, 220)])
                else:
                    c.burst(x + 450, y + 150, 90, "LIVRES!", size=26)
                    for k in range(4):
                        bibopzi(c, x + 90 + k * 70, y + 300, 90, color=(60, 200, 220), mood="happy")
            elif title.startswith("B"):
                if i == 0:
                    megazord(c, x + 330, y + 310, 280, stage=0)
                    c.part(("rrect", (x + 260, y + 60, x + 400, y + 300), 18), (96, 98, 122))
                    c.burst(x + 330, y + 120, 50, "BRACO", color=(255, 214, 64), size=18)
                elif i == 1:
                    crowd(c, x + 100, y + 200, 6, 2, 52, 60, [(255, 90, 170)])
                    c.burst(x + 500, y + 130, 70, "CLANK", size=22)
                else:
                    megazord(c, x + 330, y + 320, 300, stage=3, pose=False)
                    c.text((x + 520, y + 80), "3/4", 40, fill=(200, 40, 70), anchor="mm")
            else:
                gray = (150, 150, 165)
                if i == 0:
                    for k in range(5):
                        c.part(("rrect", (x + 80 + k * 110, y + 120 - (k % 2) * 40, x + 170 + k * 110, y + 260), 12), gray)
                    bibopzi(c, x + 560, y + 300, 90, color=gray, mood="sad")
                elif i == 1:
                    crowd(c, x + 150, y + 170, 7, 3, 52, 60, [(255, 90, 170)])
                else:
                    cols = [(255, 90, 170), (60, 200, 220), (255, 196, 40), (120, 210, 90), (92, 60, 140)]
                    for k in range(5):
                        c.part(("rrect", (x + 80 + k * 110, y + 120 - (k % 2) * 40, x + 170 + k * 110, y + 260), 12),
                               cols[k])
                    bibopzi(c, x + 560, y + 300, 90, color=(60, 200, 220), mood="happy")
            c.text((x + 16, y + 16), beat, 22, fill=INK)
            x += 680
        y += 360
    c.save("premissas.jpg")


if __name__ == "__main__":
    diagnostico()
    estilo_regras()
    vilao_conceitos()
    megazord_montagem()
    premissas()
