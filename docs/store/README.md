# Loja (Google Play) — Gigabolt

Material da RT-9a (2026-11-24), **refeito em 2026-12-03 a partir do jogo de hoje** (robôs Bibopzi, Rei Sucata, robô
gigante; pacote `com.jungledegree.gigabolt`). **Nada foi enviado ao Play Console nem ao AdMob**: quem envia é o
usuário, seguindo [`passo-a-passo-console.md`](passo-a-passo-console.md).

| O quê | Arquivo | Limite da Play hoje | Situação |
|---|---|---|---|
| Nome, descrição curta, descrição longa (en-US) | [`ficha/en-US.md`](ficha/en-US.md) | 30 / 80 / 4.000 caracteres | 25 / 79 / 1.548 (`Tools/store/check_listing.py`: PASS); textos aprovados pelo usuário em 2026-12-03 |
| Ícone | [`graficos/icone-512.png`](graficos/icone-512.png) | 512×512 PNG 32 bits, até 1.024 KB | 512×512 RGBA, ~127 KB (o líder Bibopzi com o exército atrás); é também o ícone do celular (T-RT9a-4) |
| Gráfico de destaque | [`graficos/destaque-1024x500.png`](graficos/destaque-1024x500.png) | 1024×500 JPEG/PNG 24 bits, sem alfa | 1024×500 RGB, ~277 KB, sem texto por cima |
| Capturas de telemóvel | [`graficos/capturas/`](graficos/capturas/) | 2–8; ≥ 3 em 9:16 ≥ 1080×1920 para promoção de jogos | 8 × 1080×1920 (9:16) |
| Declarações (Segurança dos dados, IARC, público, anúncios, acesso, ID de publicidade) | [`declaracoes.md`](declaracoes.md) | — | respostas com evidência do código |
| Política de privacidade | [`../politica-de-privacidade.md`](../politica-de-privacidade.md) + [`site/gigabolt/privacy/index.html`](site/gigabolt/privacy/index.html) | URL pública https | texto completo, sem campo por preencher; **falta publicar no endereço novo** (passo 1; em 2026-12-03 o endereço dava 404) |
| Regras vigentes da Play (fontes e datas) | [`requisitos-play.md`](requisitos-play.md) | — | pesquisa de 2026-11-24 |
| Plano de crescimento orgânico (ASO, traduções, avaliações, vídeos, comunidades, métricas) e fichas F0–F9 | [`crescimento-organico.md`](crescimento-organico.md) | — | 2026-12-06, por decidir |
| Traduções da ficha (pt-BR, es-419, id, pt-PT, fr-FR, de-DE) | [`ficha/`](ficha/) | os mesmos | **rascunhos**, não aprovados nem enviados; passam no `check_listing.py` |
| Passo a passo do Console | [`passo-a-passo-console.md`](passo-a-passo-console.md) | — | para o usuário |

## Capturas (ordem da loja)

Ordem nova de 2026-12-06 (plano de crescimento, F4 aprovada; passo a passo em `passo-a-passo-crescimento.md`):

1. `01-army-of-300` — "GROW AN ARMY OF 300": mundo 4, o exército no teto de 300.
2. `02-pick-the-gate` — "PICK THE RIGHT GATE": mundo 3, ×2 ou −30 de perto.
3. `03-storm-the-machine` — "STORM THE KING'S MACHINE": o exército contra a máquina do Rei Sucata.
4. `04-build-the-giant` — "BUILD THE GIANT": vitória no mundo 2, o robô gigante.
5. `05-dodge-the-traps` — "DODGE THE TRAPS": tronco de espinhos a cortar a multidão.
6. `06-chest` — "OPEN CHESTS, PAINT YOUR ARMY": cartão de vitória com o baú aberto.
7. `07-lead-the-army` — "LEAD THE BIBOPZI": o líder e o exército na largada.

Todas são quadros desenhados pelo próprio jogo, de fases reais jogadas a partir do botão PLAY. A única coisa por cima
é a legenda: placa cor de tinta do estúdio (`UiRoleColors.Ink`) com a fonte do jogo (Baloo 2 ExtraBold) e uma palavra
em amarelo (`Reward`), feita por `Tools/store/make_store_v2.py`. Sem IA externa. A captura grava o save com os avisos de
"novo desafio" já vistos, para os cartões não entrarem nos quadros.

Ícones para a experiência de gráficos do Console (F4, passo 6): desde 2026-12-07, os **ícones de capa**
`icone-d-512.png` (o rosto do capitão a dar um soco), `icone-e-512.png` (o capitão à frente do exército) e
`icone-f-512.png` (o gigante, de reserva); a experiência usa D e E. São renders do Bibopzi do jogo no Blender, com
contorno grosso, luz de recorte e fundo com raios, sem texto nem IA. A folha `icones-comparacao.png` compara-os com os
anteriores em 512, 96 e 48 px. Os primeiros, `icone-b-512.png` (o exército no portão ×2) e `icone-c-512.png` (o
gigante), recortes de quadros do jogo, ficam só como histórico. O ícone atual (`icone-512.png`, também o do celular) e
o destaque não mudam.

## Como refazer

```text
Unity -batchmode -buildTarget Android -projectPath <projeto> -runTests -testPlatform PlayMode \
  -testFilter Claybreak.Tests.StoreCaptureTests -storeCaptureDir C:/temp/store/cap      (com GPU: sem -nographics)
python -X utf8 Tools/store/make_store_art.py C:/temp/store/cap      (destaque, ícone da loja e do celular)
python -X utf8 Tools/store/make_store_v2.py C:/temp/store/cap       (capturas com legenda na ordem nova, ícones B e C)
timeout 900 "<Blender 5.3>/blender.exe" -b --factory-startup -P Tools/blender/icone_capa.py -- C:/temp/store/capa
python -X utf8 Tools/art/icone_capa.py C:/temp/store/capa            (ícones de capa D, E, F e a folha de leitura)
python -X utf8 Tools/store/check_listing.py                          (limites e palavras da ficha)
python -X utf8 Tools/store/make_privacy_html.py [--check]            (página da política)
python Tools/store/check_16kb.py <apk ou aab>                         (bibliotecas prontas para páginas de 16 KB)
```

Se o jogo mudar, os quadros escolhidos podem mudar: olhar a pasta da captura e atualizar `PICKS`/`ICON_CROP` em
`make_store_art.py`. Depois de gerar o ícone, reconstruir a cena/build (o `ProjectConfiguration` aplica o ícone).
