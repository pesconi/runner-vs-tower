"""D40 (destaque da multidão): monta as imagens da ficha a partir de capturas reais já versionadas.

Uso: python -X utf8 Tools/art/destaque_crowd.py [pasta de saída]  (padrão docs/art/destaque-crowd)

Fontes (todas capturas reais do jogo ou renders do Bibopzi, já no repositório):
- docs/art/universo-bibopzi/lider-antes-depois.jpg  (linha "Depois": corrida com o líder 1,9x e contorno)
- docs/art/rt6t17/telas-resultado-vitoria.png      (tela de vitória)
- docs/art/universo-bibopzi/conceitos-todos.jpg     (conceitos de skin, D39)

Saídas:
- camera-perto.jpg     captura real x recorte 1,45x centrado na multidão (simula câmera mais perto por zoom)
- merge-montagem.jpg   captura real x MONTAGEM do "Bibopzão" (não é captura; escala pelo volume, raiz cúbica de N)
- vitrine-resultado.jpg tela de vitória real x MONTAGEM com o líder vestindo a skin acima do cartão
Não mexe no jogo: só lê imagens e grava JPEGs.
"""
import math
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ART = os.path.join(ROOT, "docs", "art")
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ART, "destaque-crowd")

PAPER = (245, 240, 232)
INK = (40, 40, 40)
RED = (200, 40, 40)


def font(size):
    for name in ("arialbd.ttf", "DejaVuSans-Bold.ttf"):
        try:
            return ImageFont.truetype(name, size)
        except OSError:
            continue
    return ImageFont.load_default()


def run_frames():
    """Os 5 quadros da linha 'Depois' de lider-antes-depois.jpg (2732x3414)."""
    sheet = Image.open(os.path.join(ART, "universo-bibopzi", "lider-antes-depois.jpg")).convert("RGB")
    s = sheet.width / 1601.0  # a folha foi medida na escala 1601 px de largura
    frames = []
    for i in range(5):
        x0 = int(round((i * 320.75) * s)) + 4
        x1 = int(round((i * 320.75 + 316) * s)) - 4
        frames.append(sheet.crop((x0, int(752 * s), x1, int(1436 * s))))
    return frames


def zoom(frame, factor, cx, cy):
    """Recorte de 1/factor do quadro centrado em (cx, cy) (frações), ampliado ao tamanho original."""
    w, h = frame.size
    cw, ch = w / factor, h / factor
    x0 = min(max(cx * w - cw / 2, 0), w - cw)
    y0 = min(max(cy * h - ch / 2, 0), h - ch)
    return frame.crop((int(x0), int(y0), int(x0 + cw), int(y0 + ch))).resize((w, h), Image.LANCZOS)


def board(columns, title, notes, label_h=70):
    """Junta colunas [(rótulo, imagem)] com o mesmo alto, título no topo e notas embaixo."""
    h = max(img.height for _, img in columns)
    imgs = [(lab, img.resize((int(img.width * h / img.height), h), Image.LANCZOS)) for lab, img in columns]
    gap = 14
    width = sum(img.width for _, img in imgs) + gap * (len(imgs) + 1)
    probe = ImageDraw.Draw(Image.new("RGB", (1, 1)))
    width = max([width, int(probe.textlength(title, font=font(44))) + 2 * gap]
                + [int(probe.textlength(n, font=font(30))) + 2 * gap for n in notes])
    note_h = 44 * len(notes) + 20
    canvas = Image.new("RGB", (width, 90 + label_h + h + note_h + gap), PAPER)
    d = ImageDraw.Draw(canvas)
    d.text((gap, 20), title, fill=INK, font=font(44))
    x = gap
    for lab, img in imgs:
        d.text((x, 100), lab, fill=RED if lab.startswith("MONTAGEM") or lab.startswith("SIMULA") else INK, font=font(30))
        canvas.paste(img, (x, 90 + label_h))
        x += img.width + gap
    y = 90 + label_h + h + 16
    for n in notes:
        d.text((gap, y), n, fill=INK, font=font(30))
        y += 44
    return canvas


def cutout(tile, threshold=60):
    """Recorta um conceito do fundo azul-escuro liso (cor do canto) por distância de cor; devolve RGBA aparado."""
    tile = tile.convert("RGBA")
    bg = tile.getpixel((4, 4))
    px = tile.load()
    for y in range(tile.height):
        for x in range(tile.width):
            r, g, b, _ = px[x, y]
            dist = math.sqrt((r - bg[0]) ** 2 + (g - bg[1]) ** 2 + (b - bg[2]) ** 2)
            if dist < threshold:
                px[x, y] = (r, g, b, 0)
            elif dist < threshold * 1.6:
                px[x, y] = (r, g, b, int(255 * (dist - threshold) / (threshold * 0.6)))
    return tile.crop(tile.getbbox())


def concept(col, row):
    """Um ladrilho de conceitos-todos.jpg (5 colunas x 3 linhas, 312 px de largura)."""
    sheet = Image.open(os.path.join(ART, "universo-bibopzi", "conceitos-todos.jpg")).convert("RGB")
    rows = [(72, 450), (502, 880), (933, 1311)]
    return cutout(sheet.crop((col * 312 + 6, rows[row][0], col * 312 + 306, rows[row][1])))


def camera_board(frames):
    pairs = []
    for i, (cx, cy) in ((0, (0.5, 0.52)), (2, (0.5, 0.52)), (3, (0.5, 0.55))):
        pairs.append(("Hoje (captura)", frames[i]))
        pairs.append(("SIMULAÇÃO 1,45x", zoom(frames[i], 1.45, cx, cy)))
    return board(pairs, "D40 - câmera mais perto: captura real x recorte 1,45x (zoom)", [
        "Recorte da mesma captura (não é a câmera nova): o Bibopzi fica 1,45x maior na tela.",
        "Custo visível: as bordas da pista e metade dos portões próximos saem do quadro (o topo cortado é só do recorte).",
        "Hoje a câmera fica longe porque a pista de 8 m precisa caber em retrato; sem mexer no motor a folga é ~15%.",
    ])


def merge_board(frames):
    base = frames[0]  # começo da fase: líder + exército pequeno, pista vazia
    hero = concept(0, 0)  # BIBOPZI (hoje), render de perto
    w, h = base.size
    unit_h = h * 0.040  # altura aproximada de uma unidade comum neste quadro
    montage = base.copy()
    big = int(unit_h * 25 ** (1 / 3))  # mesmo volume de 25 unidades
    sprite = hero.resize((int(hero.width * big / hero.height), big), Image.LANCZOS)
    for fx, fy in ((0.36, 0.60), (0.64, 0.60), (0.50, 0.66)):
        montage.paste(sprite, (int(fx * w - sprite.width / 2), int(fy * h - sprite.height)), sprite)
    d = ImageDraw.Draw(montage)
    for fx, fy in ((0.36, 0.60), (0.64, 0.60), (0.50, 0.66)):
        d.text((int(fx * w - 22), int(fy * h - big - 34)), "25", fill=(255, 255, 255), font=font(30),
               stroke_width=3, stroke_fill=(30, 30, 30))
    return board([("Hoje (captura)", base), ("MONTAGEM N=25", montage)],
                 "D40 - merge: 3 Bibopzões (75) atrás do líder", [
        "Montagem sobre a captura: cada Bibopzão tem o volume de 25 (2,9x a altura).",
        "Ainda ilegível sem o número em cima: o jogador não conta corpos de tamanhos diferentes.",
    ])


def showcase_board():
    sheet = Image.open(os.path.join(ART, "rt6t17", "telas-resultado-vitoria.png")).convert("RGB")
    s = sheet.width / 2196.0
    screen = sheet.crop((int(556 * s), int(92 * s), int(1087 * s), int(1258 * s)))  # a tela 9:16 (2a da folha)
    w, h = screen.size
    montage = screen.copy()
    chef = concept(3, 1)  # CHEF BOP (D39)
    target_h = int(h * 0.24)
    chef = chef.resize((int(chef.width * target_h / chef.height), target_h), Image.LANCZOS)
    montage.paste(chef, (int(w / 2 - chef.width / 2), int(h * 0.255 - target_h)), chef)
    return board([("Hoje (captura)", screen), ("MONTAGEM vitrine", montage)],
                 "D40 - vitrine: o líder com a skin na vitória", [
        "Hoje a vitória não mostra nenhum Bibopzi. Montagem: o líder (CHEF BOP, D39) dança acima do cartão.",
    ])


def main():
    os.makedirs(OUT, exist_ok=True)
    frames = run_frames()
    for name, img in (("camera-perto.jpg", camera_board(frames)), ("merge-montagem.jpg", merge_board(frames)),
                      ("vitrine-resultado.jpg", showcase_board())):
        path = os.path.join(OUT, name)
        img.save(path, quality=86)
        print(path, img.size)


if __name__ == "__main__":
    main()
