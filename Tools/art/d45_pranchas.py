"""D45 (Bibopzi redesenhado): pranchas da ficha a partir dos renders de Tools/blender/bibopzi_conceitos.py.

Uso:
  blender -b --factory-startup -P Tools/blender/bibopzi_conceitos.py -- <pasta dos renders>
  python -X utf8 Tools/art/d45_pranchas.py <pasta dos renders> [pasta de saida]   (padrao docs/art/d45)

Saidas:
- conceitos.jpg     o Bibopzi de hoje (captura real) x os 3 conceitos (parado, correndo de frente, correndo de costas)
- corrida-300.jpg   MONTAGEM: 300 figurinhas de cada conceito sobre a pista real (nao e captura do jogo)
- figurinhas/*.png  as figurinhas recortadas (fundo transparente), para reuso em fichas e videos
Sem IA; os renders sao modelos proprios feitos por script.
"""
import os
import random
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ART = os.path.join(ROOT, "docs", "art")
SRC = sys.argv[1]
OUT = sys.argv[2] if len(sys.argv) > 2 else os.path.join(ART, "d45")
FONT = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Fonts", "Baloo2-ExtraBold.ttf")
INK = (38, 30, 52)
PAPER = (250, 244, 232)
RED = (200, 40, 70)

CONCEPTS = [
    ("evo", "A  CAPSULA COM PERNAS", ["o corpo de sempre, agora com", "joelho, cotovelo e olhar decidido"]),
    ("atleta", "B  ROBO ATLETA", ["cabeca e tronco separados, rosto", "numa placa clara, tenis, mola"]),
    ("mecha", "C  MINI MECHA", ["boneco de acao: ombreiras, nucleo", "no peito, crista, visor estreito"]),
]


def font(size):
    return ImageFont.truetype(FONT, size)


def sprite(name):
    im = Image.open(os.path.join(SRC, name + ".png")).convert("RGBA")
    return im.crop(im.getbbox())


def fit_h(im, h):
    return im.resize((max(1, int(im.width * h / im.height)), h), Image.LANCZOS)


def conceitos():
    W, H = 2200, 1360
    sheet = Image.new("RGB", (W, H), PAPER)
    d = ImageDraw.Draw(sheet)
    d.text((40, 20), "D45 - Bibopzi redesenhado: robo com partes, menos fofo (renders proprios, Blender, sem IA)", font=font(38),
           fill=INK)
    d.text((40, 76), "Mesmo acabamento do guia: contorno escuro e sombra em 2 tons. Cada um: parado, correndo de frente e "
                     "correndo de costas (a vista da corrida).", font=font(20), fill=(90, 80, 100))
    colw = 520
    x = 40
    # hoje: captura real (D41, mundo 1)
    today = Image.open(os.path.join(ART, "d41", "A-parque.jpg")).convert("RGB").crop((40, 330, 500, 880))
    today = today.resize((colw - 40, int(today.height * (colw - 40) / today.width)), Image.LANCZOS)
    d.rounded_rectangle((x, 130, x + colw - 20, 1150), radius=26, fill=(232, 226, 214))
    sheet.paste(today, (x + 10, 250))
    d.text((x + 10, 1166), "HOJE (captura real)", font=font(28), fill=RED)
    d.text((x + 10, 1206), "corpo unico, sem pernas: quica", font=font(20), fill=INK)
    d.text((x + 10, 1232), "em vez de correr; rosto de bebe", font=font(20), fill=INK)
    x += colw
    for key, title, lines in CONCEPTS:
        d.rounded_rectangle((x, 130, x + colw - 20, 1150), radius=26, fill=(214, 232, 248))
        d.rounded_rectangle((x, 1040, x + colw - 20, 1150), radius=26, fill=(160, 210, 130))
        hero = fit_h(sprite(f"{key}_hero_verde"), 600)
        sheet.paste(hero, (x + (colw - 20 - hero.width) // 2, 150), hero)
        rf = fit_h(sprite(f"{key}_runfront_verde"), 330)
        rb = fit_h(sprite(f"{key}_runback_verde"), 330)
        sheet.paste(rf, (x + 130 - rf.width // 2, 770), rf)
        sheet.paste(rb, (x + 370 - rb.width // 2, 770), rb)
        d.text((x + 10, 1166), title, font=font(28), fill=RED)
        d.text((x + 10, 1206), lines[0], font=font(20), fill=INK)
        d.text((x + 10, 1232), lines[1], font=font(20), fill=INK)
        x += colw
    d.text((40, 1290), "As cores trocam como hoje (pinturas da loja); chapeus e acessorios continuam encaixando na cabeca. "
                       "Sao conceitos para escolher a direcao, nao o modelo final.", font=font(20), fill=(90, 80, 100))
    os.makedirs(OUT, exist_ok=True)
    sheet.save(os.path.join(OUT, "conceitos.jpg"), quality=88, optimize=True)


def corrida():
    random.seed(45)
    bg0 = Image.open(os.path.join(ART, "d41", "A-parque.jpg")).convert("RGB").crop((0, 1185, 540, 2362))
    # apaga a multidao de hoje copiando uma faixa limpa da pista por cima (a pista e lisa)
    clean = bg0.crop((170, 780, 370, 800)).resize((200, 130))
    bg0.paste(clean, (170, 570))
    scale = 1.3
    bw, bh = int(540 * scale), int(1177 * scale)
    bg0 = bg0.resize((bw, bh), Image.LANCZOS)
    W, H = 40 + 3 * (bw + 30), bh + 250
    sheet = Image.new("RGB", (W, H), PAPER)
    d = ImageDraw.Draw(sheet)
    d.text((40, 18), "D45 - Como fica com 300 na corrida (MONTAGEM sobre a pista real; nao e captura do jogo)", font=font(36),
           fill=INK)
    d.text((40, 70), "300 figurinhas de costas, na vista da corrida, com a pintura rosa. Serve para julgar a leitura da "
                     "multidao, nao o desempenho.", font=font(20), fill=(90, 80, 100))
    x = 40
    for key, title, _ in CONCEPTS:
        bg = bg0.copy()
        sp = sprite(f"{key}_runback_rosa")
        units = []
        rows, cols = 15, 20
        for r in range(rows):
            for c in range(cols):
                t = r / (rows - 1)  # 0 = longe, 1 = perto
                y = (0.56 + 0.30 * t) * bh
                half = (0.105 + 0.17 * t) * bw
                jx = random.uniform(-0.3, 0.3)
                px = bw / 2 + (c - (cols - 1) / 2 + jx + (r % 2) * 0.5) / (cols / 2) * half
                h = int((34 + 58 * t) * scale * 0.8)
                units.append((y + random.uniform(-3, 3), px, h))
        units.sort()
        cache = {}
        for y, px, h in units:
            im = cache.get(h) or cache.setdefault(h, fit_h(sp, h))
            bg.paste(im, (int(px - im.width / 2), int(y - h)), im)
        lead = fit_h(sprite(f"{key}_runback_verde"), int(190 * scale))
        bg.paste(lead, (bw // 2 - lead.width // 2, int(0.93 * bh) - lead.height), lead)
        sheet.paste(bg, (x, 120))
        d.text((x, 130 + bh), title, font=font(30), fill=RED)
        x += bw + 30
    d.text((40, 180 + bh), "O lider (verde, maior) vai a frente como hoje. Limites da montagem: todos no mesmo quadro (sem movimento), em "
                           "grade arrumada e so de costas. Na corrida o rosto nao aparece em nenhum dos tres.", font=font(20), fill=(90, 80, 100))
    sheet.save(os.path.join(OUT, "corrida-300.jpg"), quality=86, optimize=True)


def figurinhas():
    out = os.path.join(OUT, "figurinhas")
    os.makedirs(out, exist_ok=True)
    for key, _, _ in CONCEPTS:
        for view in ("hero_verde", "runback_rosa"):
            fit_h(sprite(f"{key}_{view}"), 512).save(os.path.join(out, f"{key}_{view}.png"), optimize=True)


if __name__ == "__main__":
    conceitos()
    corrida()
    figurinhas()
    print("ok", OUT)
