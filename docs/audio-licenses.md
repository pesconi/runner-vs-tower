# Licenças de áudio e fonte — Gigabolt (RT-8; nome trocado na RT-6t.21, D29; som "robô de metal" desde a D50, 2026-12-03)

Registro de toda mídia de terceiros ou própria que vai no build. Regra (plano, RT-8): só fontes CC0
ou feitas por nós, nada pago, cada arquivo listado aqui. O validador do jogo
(`ClaybreakValidation` → `ClaybreakAudio.TryValidateLicensed`) falha se um clipe usado pelo jogo não
estiver nesta lista ou se houver arquivo de áudio sem uso na pasta.

## 1. Áudio — feito pela Jungle Degree (obra própria)

- **Origem:** síntese por código, sem amostras e sem áudio de terceiros, **nada gerado por serviço de IA** (D37 = C):
  [`Tools/audio/clay_siege_audio.py`](../Tools/audio/clay_siege_audio.py) e, desde a D50,
  [`Tools/audio/gigabolt_mech_audio.py`](../Tools/audio/gigabolt_mech_audio.py) (Python + numpy/scipy,
  sementes fixas: o mesmo script grava sempre os mesmos arquivos). Gerado em 2026-11-20; as 5 músicas e 15 efeitos do
  conjunto "robô de metal" em 2026-12-03 (D50 = D, aprovados pelo usuário na página de escuta), no lugar do conjunto
  "brinquedo de corda" da RT-6v3.9, que saiu do jogo e do repositório.
  Métricas (pico, volume aproximado, duração) e página de escuta: `python Tools/audio/audio_metrics.py [--page]`.
  Desde 2026-12-04 (K.v4e do kit) os blocos de síntese, as peças eletrônicas e a música em padrões vêm do kit do
  estúdio (`studiokit`, `Tools~/audio/synth.py`), também obra da Jungle Degree; os sons e as músicas continuam
  escritos nos dois scripts acima e os arquivos gravados são os mesmos, byte a byte.
- **Licença:** obra da Jungle Degree, todos os direitos do estúdio. Nenhuma atribuição a terceiros é
  devida. Os créditos do jogo (tela de ajustes) dizem "MUSIC AND SOUND: JUNGLE DEGREE".
- **Formato no repositório:** WAV mono 44,1 kHz 16 bits em `Assets/Claybreak/Content/Audio/`; no
  build, Vorbis (efeitos: descompactados ao carregar, qualidade 0,7; músicas: compactadas na memória,
  qualidade 0,45), definido por `Assets/Claybreak/Editor/ClaybreakAudio.cs`.
- **Alvos medidos (validador, guia de estilo):** pico -1 dBFS ± 1,5 nos efeitos e -8 ± 1,5 nas músicas (laços densos e saturados: a -8 soam tão alto quanto os antigos a -3); volume aproximado (RMS dos
  trechos acima de -40 dBFS) -15 ± 5 dBFS nos efeitos, -7 ± 3 no aviso de projétil (assobio contínuo) e -17 ± 3 nas músicas;
  duração 0,04–0,25 s nos toques de botão, 0,05–1,5 s nos efeitos, 0,5–3 s nas fanfarras e quedas, 10–25 s nas músicas.
  Clipe fora da lista abaixo ou fora desses alvos reprova no `ClaybreakValidation` (`StyleGuideValidation`).
- **Assinatura (D50):** música eletrônica de ação (bumbo forte, baixo de sintetizador com bombeio, percussão de metal) e
  efeitos mecânicos; sem sino, marimba, mola nem confete. Cada mundo tem tom, andamento, batida e solo próprios.
- **Substitui:** os sons sintetizados provisórios da RT-2/RT-4 (`PlaceholderAudio.cs`, removido).

| Arquivo | Papel no jogo | Onde toca |
|---|---|---|
| `Coin.wav` | moeda (papel `Coin` do kit): dois toques de metal | compra na loja |
| `GateGood.wav` | portão bom: subida curta de sintetizador | corrida, ao passar por portão que soma/multiplica |
| `GateBad.wav` | portão ruim: queda grave com ruído | corrida, portão que subtrai/divide e perda por obstáculo |
| `UnitLoss.wav` | unidade destruída: estalo de metal | assalto: pedra, muro, escudo |
| `Finish.wav` | chegada à linha de tiro (golpe de sintetizador + impacto) | fim da corrida |
| `Victory.wav` | vitória (acordes de sintetizador subindo) | resultado, vitória |
| `Defeat.wav` | derrota (queda grave, motor a desligar) | resultado, derrota |
| `ButtonClick.wav` | toque de botão (clique de relé) | menus |
| `ButtonBack.wav` | voltar (clique mais grave) | botões BACK |
| `AdReward.wav` | recompensa (subida de sintetizador + toque de metal) | anúncio premiado, presente diário |
| `CueCannonFire.wav` | disparo do canhão (estrondo) | assalto, defesa canhão |
| `CueProjectileWarning.wav` | aviso de projétil (assobio de queda) | assalto, 0,6 s antes da pedra cair |
| `CueStoneImpact.wav` | impacto da pedra no chão (sem vibração: o canhão atira a cada 1,6–3 s) | assalto, onde a sombra marcava |
| `CueTowerHit.wav` | soldado batendo na torre (baque de argila) | assalto, cada golpe |
| `CueFloorBreak.wav` | andar da torre desmoronando | assalto, a cada andar perdido |
| `CueTowerFall.wav` | queda da torre (estrondo + escombros) | vitória, a torre cai |
| `CueWallBreak.wav` | muro/escudo quebrando | assalto |
| `CueSweep.wav` | varredor passando (zunido) | assalto, defesa varredor |
| `CueCrate.wav` | caixote de reforço | corrida, ao pegar o caixote |
| `CueBoss.wav` | chefe (baixo rosnado + impactos de metal) | entrada do chefe e cada regra de chefe |
| `MenuLoop.wav` | música do menu: si menor, 100 BPM em meio tempo, 19 s em laço | menus |
| `CueKeyWind.wav` | motor arrancando (zunido que sobe + clunk) | início de cada fase |
| `CueNumberPop.wav` | número do portão pulando (bipe curto que sobe) | portão bom |
| `CueDock.wav` | peça grande encaixando (baque grave de metal + trava) | cada peça do Gigabolt que encaixa (D49) |
| `CueDockHeavy.wav` | encaixe forte (baque mais grave, ronco curto, duas travas) | cabeça do Gigabolt e pisão do gigante (D49) |
| `RunLoop.wav` | música do mundo 1: mi menor, 126 BPM, 15 s em laço, bumbo reto, solo de serra | corrida e assalto, mundo 1 |
| `RunLoopW2.wav` | música do mundo 2: lá menor, 132 BPM, 15 s em laço, batida quebrada, baixo ácido | corrida e assalto, mundo 2 |
| `RunLoopW3.wav` | música do mundo 3: fá sustenido menor, 118 BPM, 16 s em laço, bigorna e pistões | corrida e assalto, mundo 3 |
| `RunLoopW4.wav` | música do mundo 4: ré menor, 140 BPM, 14 s em laço, baixo em rolo | corrida e assalto, mundo 4 |

## 2. Fontes

| Arquivo | Fonte | Licença | Origem | Observação |
|---|---|---|---|---|
| `Assets/Claybreak/Content/Fonts/Baloo2-ExtraBold.ttf` | Baloo 2 ExtraBold 1.700, © 2019 The Baloo 2 Project Authors (Ek Type) | SIL Open Font License 1.1 (texto em `Baloo2-OFL.txt`, ao lado; aviso e licença também gravados na própria fonte, campos 0, 13 e 14 da tabela `name`) | `github.com/google/fonts`, pasta `ofl/baloo2`, commit `c13390277dfb1fcc7415d84ef7ef9cfc1e52f8c1` (baixado em 2026-11-22): `Baloo2[wght].ttf` (variável, peso 400–800), SHA-256 `d47a6852548059b1db49a1319d06d499d546c3fa2237cf9eee9c43c8abb025c2`, e `OFL.txt`, SHA-256 `ad09b05dc8bc678c9daf7c4c5f7ef1f55e5726127f4330b2e98e40b9dffcb860` (o `Baloo2-OFL.txt` é ele, sem mudança) | **Versão modificada** (permitido pela OFL): o repositório só tem a fonte variável; `python -I Tools/fonts/baloo2-extrabold.py <pasta baixada> <saída>` confere os dois hashes de origem e fixa o eixo de peso em 800 (fontTools 4.59, `instancer`), byte a byte reprodutível: SHA-256 `73e6a48f3fce3efdd0dea8f4f444279e87763be97be07310739b56cefe29d3e2`. A fonte não tem "Reserved Font Name", então o nome "Baloo 2" continua. Créditos na tela de ajustes: "FONT: BALOO 2 (SIL OFL 1.1)". |
| `Assets/Claybreak/Content/Fonts/Baloo2-ExtraBold SDF.asset` (+ 4 materiais `Baloo2 *.mat`) | atlas SDF do TextMeshPro gerado da `Baloo2-ExtraBold.ttf` acima (124 caracteres: ASCII, `− × ÷ · …` e acentos do português) | a mesma OFL 1.1 (obra derivada da fonte) | gerado no Editor por `GameFonts` (Claybreak.Editor) a cada reconstrução da cena, se faltar | O teste `GateFeedbackEditTests` confere os dois hashes (fonte e licença) e os glifos. |
| `Assets/TextMesh Pro/**` | "TMP Essential Resources" da Unity (shaders, configurações, LiberationSans SDF de reserva) | licença do pacote `com.unity.ugui` (Unity Companion License) e OFL da LiberationSans (`LiberationSans - OFL.txt`, ao lado) | importado do próprio pacote `com.unity.ugui` 2.6.0 do projeto (nada baixado) | Necessário para o TextMeshPro funcionar; o jogo só desenha com a Baloo 2. |

A OFL 1.1 permite uso comercial, embutir no app e modificar, desde que a licença acompanhe a fonte (cumprido pelo
`Baloo2-OFL.txt` e pela tabela `name` da própria fonte, que vai dentro do app), que a fonte não seja vendida sozinha e que
uma versão modificada não use nome reservado (não há). A Roboto Black (Apache 2.0, RT-8) saiu do jogo na RT-6t.9.

## 3. O que não entra

- Nada do Wild Pack (sons e fontes dele são conteúdo daquele jogo; regra do CLAUDE.md).
- Nada pago e nenhum pacote baixado de loja de assets.
- Trocar ou acrescentar um som: editar o script, rodar
  `python Tools/audio/clay_siege_audio.py` (ele chama o `gigabolt_mech_audio.py`), acrescentar a linha nesta tabela e reconstruir a cena.
