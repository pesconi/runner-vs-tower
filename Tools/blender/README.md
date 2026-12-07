# Tools/blender — fotos por Blender das figuras deste jogo

Blender **5.3 fixo** (`C:\Program Files\Blender Foundation\Blender 5.3`), sem interface (`blender -b`).

Desde a K.v4f do studiokit (2026-12-06) **o Bibopzi não mora mais aqui**: o modelo (`bibopzi.py`, `run.sh`, os dados
simples em `out/`), as fotos de figurinha (`bibopzi_figurinhas.py`) e os materiais toon partilhados (`bibopzi_conceitos.py`)
são do pacote de conteúdo do estúdio, `../studiokit/com.jungledegree.studiocast/Tools~/blender` (README lá). O jogo lê os
dados por `BibopziModel` e as folhas por `BibopziStickers`, e grava as próprias malhas no passo `scene`.

| Arquivo | O que é |
|---|---|
| `sucata_maquinas.py` | Fotos das máquinas do rei (empacotadas por `Tools/art/rei_atlas.py`) |
| `rei_sucata.py` | Fotos do rei de sucata |
| `bau_sucata.py` | Fotos do baú (empacotadas por `Tools/art/bau_sprites.py`) |
| `icone_capa.py` | Renders de capa do Bibopzi para os ícones da loja D, E, F (compostos por `Tools/art/icone_capa.py`) |

Os quatro importam o `bibopzi_conceitos` do pacote (repositórios lado a lado; `STUDIOCAST_BLENDER` aponta outro lugar).
