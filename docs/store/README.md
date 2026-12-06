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

1. `01-robot-army` — mundo 1: o líder e o exército de Bibopzis na largada.
2. `02-pick-the-gate` — mundo 3: ×2 ou −30, a escolha de perto.
3. `03-army-of-300` — mundo 4, fase do chefe: o exército no teto de 300.
4. `04-dodge-the-traps` — mundo 3: tronco de espinhos a cortar a multidão.
5. `05-storm-the-boss` — mundo 4: o exército lançado contra a máquina do Rei Sucata e as defesas.
6. `06-build-the-giant` — mundo 2, vitória: os sobreviventes encaixam-se.
7. `07-the-giant` — o robô gigante em pose sobre a máquina caída.
8. `08-chest` — cartão de vitória com o baú aberto.

Todas são quadros desenhados pelo próprio jogo, de fases reais jogadas a partir do botão PLAY, sem retoque nem texto
por cima (o destaque também é só o quadro do jogo). Conferidas em 2026-12-03: nada cortado, nenhum nome antigo,
nenhuma marca de terceiros. A captura grava o save com os avisos de "novo desafio" já vistos, para os cartões não
entrarem nos quadros. Folha de contato para ver no celular: `Download/Gigabolt-loja-folha.jpg`.

## Como refazer

```text
Unity -batchmode -buildTarget Android -projectPath <projeto> -runTests -testPlatform PlayMode \
  -testFilter Claybreak.Tests.StoreCaptureTests -storeCaptureDir C:/temp/store/cap      (com GPU: sem -nographics)
python -X utf8 Tools/store/make_store_art.py C:/temp/store/cap      (capturas, destaque, ícone da loja e do celular)
python -X utf8 Tools/store/check_listing.py                          (limites e palavras da ficha)
python -X utf8 Tools/store/make_privacy_html.py [--check]            (página da política)
python Tools/store/check_16kb.py <apk ou aab>                         (bibliotecas prontas para páginas de 16 KB)
```

Se o jogo mudar, os quadros escolhidos podem mudar: olhar a pasta da captura e atualizar `PICKS`/`ICON_CROP` em
`make_store_art.py`. Depois de gerar o ícone, reconstruir a cena/build (o `ProjectConfiguration` aplica o ícone).
