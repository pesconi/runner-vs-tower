# D40 — Destaque das skins e do líder (implementação)

Decisão do usuário em 2026-11-29: **A**, com a vitória montada com os robozinhos como peças (ficha e resposta em
`riscos-e-decisoes.md` seção 2 e `decisoes.md`). Três entregas:

| Entrega | O que é | Status |
|---|---|---|
| D40.1 | Líder por patamar + montagem da vitória (peças → brilho → gigante liso com a skin) + derrota com o líder triste | concluída 2026-11-30 |
| D40.2 | Abertura curta (câmera perto do líder vestido, 1x por sessão e depois de trocar de skin) | concluída 2026-11-30 (gate 3x no OPPO passou) |
| D40.3 | Provador da loja (o Bibopzi girando com a pintura/acessório antes de comprar) | concluída 2026-11-30 (gate 3x no OPPO passou) |

## D40.1 — o que mudou no jogo

- **Líder por patamar** (`LeaderTiers`): 1,9x até 24 unidades, 2,25x a partir de 25, 2,6x a partir de 100, com
  transição suave (`CrowdLeader.SetTier`). A formação recua o que o líder cresce (`LeaderTiers.ExtraClearance`).
  A conta, os portões e a câmera da corrida não mudam.
- **Vitória** (`VictoryShowcase` + regras puras em `VictoryBuild`): cada sobrevivente (a multidão na linha de tiro e as
  unidades no ar, até 300) vira uma peça. As peças saem do lugar onde estavam, de baixo para cima, giram para a câmera
  e se encaixam num ovo do tamanho do gigante, em camadas desencontradas como tijolos: dá para ver que o gigante é a
  soma delas. O tamanho do gigante cresce com a raiz cúbica do número de sobreviventes (3x a 6x uma unidade); com poucos
  sobreviventes as peças ficam maiores. Aos 2,0 s as peças brilham brancas; aos 2,2 s o gigante liso (o próprio líder,
  com pintura, acessório e contorno) as substitui e dança. O cartão aparece aos 2,5 s (antes: 1,5 s) e a câmera abre para
  deixar o gigante inteiro em cima do cartão.
- **Derrota**: o líder fica sozinho, virado para a câmera, com a cara triste, em cima do cartão.
- Durante o show, os obstáculos da corrida e as portas de faixa do assalto ficam escondidos (estavam entre a câmera e o
  gigante); a fase seguinte os mostra de novo.
- Sem objetos criados em jogo (regra 2.2.1): as peças são instâncias da malha e do material da multidão num único
  desenho pré-alocado; o gigante é o líder num "palco" (`CrowdLeader.Stage`).
- Enquadramentos como dados (`Data/SwarmCameraVictoryBuild/VictoryResult/Defeat.asset`, regravados pelo construtor da
  cena a partir das constantes de `VictoryShowcase`). O teste `VictoryBuildTests` confere que o maior gigante e o líder
  triste cabem acima do cartão no celular mais alto e que nenhum portão das 40 fases fica entre essas câmeras e o show
  (o mais perto fica 2 m antes delas).

Imagens (capturas reais do jogo, OPPO 1080×2354 a meia resolução, pintura MINT CHIP + CHEF BOP):
`docs/art/d40/vitoria-montagem.jpg` (saída, meio do voo, montado, brilho, gigante, cartão), `docs/art/d40/derrota.jpg`
e `docs/art/d40/lider-patamares.jpg` (10, 40 e 300 unidades). Refazer:
`-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.VictoryCaptureTests -victoryCaptureDir <pasta>` com GPU.

## Validação D40.1 (2026-11-30, cópia irmã `C:\projects\games\rvt-d40` feita do HEAD; a sessão universo-bibopzi escrevia no checkout)

`Tools/rt4-check.sh /c/temp/d40 "scene validate isolation editmode playmode apk"`: tudo PASS. EditMode 827/827
(8 ignorados, 15 novos em `VictoryBuildTests`), PlayMode 30 passaram, 0 falhas (as capturas ficam ignoradas sem pasta),
`VictoryCaptureTests` 2/2 com GPU, APKs sem erro de shader.

Gate 3x no OPPO CPH2791 (limite: GPU p95 ≤ 11 ms, CPU principal p95 ≤ 11 ms, quadro p95 ≤ 33 ms, PSS ≤ 450 MB):

| Rodada | GPU p95 | CPU principal p95 | Quadros | PSS |
|---|---|---|---|---|
| Assalto mundo 4 (chefe, 300 em voo, 12 projéteis), Vulkan | 5,6–7,1 ms | ≤ 4,0 ms | 62,5 fps, 0 perdidos | 321 MB |
| Vitória com 300 peças (novo modo `RT2_EXTRA="--ez victory true"`, repete a cada 4 s), Vulkan | 5,6–6,8 ms | ≤ 3,0 ms | 62,5 fps, 0 perdidos | 325 MB |
| Vitória com 300 peças, GLES em blocos | 7,3–8,0 ms | ≤ 3,4 ms | 62,5 fps, 0 perdidos | 328 MB |

APK do jogo instalado no OPPO (`/c/temp/d40/Claybreak.apk`) para o aceite: jogue uma fase até derrubar a torre e perca
uma de propósito.

## D40.2 — abertura curta

A primeira fase de cada sessão, e a primeira depois de trocar a pintura ou o acessório, abre com a câmera 4,2 m à frente
do líder vestido (de frente, feliz, balançando, o exército atrás) por 1,5 s; um toque pula (depois de 0,2 s, para o
toque do PLAY não pular). A corrida só começa quando a abertura acaba (o tempo da fase também). No editor, os testes
que apertam PLAY sozinhos não veem a abertura, a não ser que peçam (`ClaybreakFlow.EditorPlaysIntro`). Captura:
`docs/art/d40/abertura.jpg` (abertura e a corrida 1 s depois).

Validação (cópia irmã): scene, validate, isolation, EditMode 827/827, PlayMode 31, `VictoryCaptureTests` 3/3 com GPU,
APKs sem erro de shader. Gate 3x no OPPO: **passou** (rodadas finais abaixo, em "Gate 3x final").

## D40.3 — provador da loja

Nas abas PAINTS e HATS, um cartão no lugar do cartão de loadout mostra o líder (2,6x) girando no chão atrás da largada,
desenhado por uma câmera própria numa textura (`Data/FittingRoom.renderTexture`, criada pelo construtor da cena; a câmera
só liga com o cartão na tela e só enxerga 12 m). O primeiro toque num item que o jogador não tem **prova** o item (grátis:
a multidão e o líder vestem a pintura ou o chapéu; a linha diz "Trying it on · tap again to buy" ou "need more coins"); o
segundo toque compra, como antes. Itens já comprados continuam sendo vestidos com um toque. Trocar de aba ou sair da loja
devolve o visual vestido. Os testes de ponta a ponta da loja (`ClaybreakSceneTests`) passaram a tocar duas vezes para
comprar e conferem a prova. Captura: `docs/art/d40/provador.jpg` (CHEF BOP provado na aba HATS; SORBET na aba PAINTS).
Nota técnica: com o palco a 300 m de altura os sombreadores toon não desenhavam o líder; no chão atrás da largada, sim.

Validação (cópia irmã): scene, validate, isolation, EditMode 827/827, PlayMode 32 (+ `ClaybreakSceneTests` 10/10 depois da
última correção), `VictoryCaptureTests` 4/4 com GPU, APKs sem erro de shader. Gate 3x no OPPO: **passou** (rodadas finais abaixo, em "Gate 3x final").

## Gate 3x final (D40.1 + D40.2 + D40.3), 2026-11-30

APKs gerados de novo na cópia irmã com o código idêntico ao `main` em `bfca2da` (`Tools/rt4-check.sh /c/temp/d40b "apk"`:
PASS, sem erro de shader). OPPO CPH2791, 60 fps alvo, 20 s por rodada; limite: GPU p95 ≤ 11 ms, CPU principal p95 ≤ 11 ms,
quadro p95 ≤ 33 ms, PSS ≤ 450 MB.

| Rodada | GPU p95 | CPU principal p95 | Quadros | PSS |
|---|---|---|---|---|
| Assalto mundo 4 (chefe, 300 em voo, 12 projéteis), Vulkan | 5,6–6,3 ms | ≤ 4,0 ms | 62,4 fps, 0 perdidos, 0 > 50 ms | 309 MB |
| Corrida mundo 4 (`run:4`: exército 300, líder no maior patamar 2,6x), Vulkan | 4,8–6,2 ms | ≤ 2,4 ms | 62,4 fps, 0 perdidos | 315 MB |
| Vitória com 300 peças (`--ez victory true`), Vulkan | 5,5–6,9 ms | ≤ 4,5 ms | 62,5 fps, 0 perdidos, máx 16 ms | 321 MB |
| Vitória com 300 peças, GLES em blocos | 7,2–9,6 ms | ≤ 3,3 ms | 62,4 fps, 0 perdidos | 322 MB |

A abertura (D40.2) e o provador (D40.3) não têm modo próprio no gate: a abertura é a corrida parada com o líder no palco
e a câmera mais perto (menos do que a rodada de corrida acima), e o provador desenha um Bibopzi numa textura de 688×320
só no menu. Ambos ficam abaixo das rodadas medidas. A GLES subiu para 9,1–9,6 ms nas duas últimas janelas (aparelho
aquecendo depois de 4 rodadas seguidas), ainda dentro do limite.

APK do jogo (`/c/temp/d40b/Claybreak.apk`) instalado no OPPO e o app fechado, para o aceite: jogue uma fase até a vitória
(montagem do gigante), perca uma de propósito (líder triste), veja a abertura no primeiro PLAY e prove um chapéu na aba
HATS da loja.

## Correção 2026-11-30: o app fechava na vitória

No celular, a vitória numa fase de verdade derrubava o app (SIGSEGV no job de animação das unidades em voo,
`LooseSwarmAnimateJob`). Causa: a unidade que derruba a torre faz isso de dentro do laço do `AssaultField`; a vitória
(D40.1) esvazia o campo ali mesmo e o laço seguia removendo unidades que o renderizador já não tinha, levando a contagem
a −1; no quadro seguinte o job lia fora do vetor. O gate não via isso porque a vitória de medição começa antes de haver
unidades no ar. Correção: o laço para quando o golpe encerra o campo (`AssaultField`, depois de `tower.Hit`). Teste novo
`ClaybreakSceneTests.AUnitBringingTheTowerDownLeavesTheFieldEmptyAndWhole` (falhava com `Index -1` antes da correção).
Validação na cópia irmã: validate, isolation, EditMode 827/827, PlayMode 33 sem falhas, APKs PASS
(`/c/temp/d40c/full/`). Gate 3x no OPPO com o APK corrigido (assalto mundo 4, Vulkan): GPU p95 5,9–7,1 ms, CPU
principal p95 ≤ 3,1 ms, 62,5 fps, 0 perdidos, PSS 306 MB. APK do jogo corrigido instalado no OPPO e o app fechado.
