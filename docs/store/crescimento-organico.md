# Gigabolt — plano de crescimento orgânico (sem orçamento de publicidade)

Escrito em 2026-12-06 a partir da ficha publicada (lida na Play em 2026-12-06, en-US), de `ficha/en-US.md`,
`declaracoes.md`, `docs/decisoes.md` e do código. **Nada aqui foi enviado ao Play Console, ao AdMob nem a rede
nenhuma.** Contas, envios e posts são do usuário; a IA prepara textos, imagens e vídeos no repositório.

## Situação (atualizada em 2026-12-06)

O usuário aprovou a recomendação de todas as fichas, F0 a F9 (`docs/decisoes.md`, 2026-12-06).

| Ficha | Situação |
|---|---|
| F0 Segurança dos dados, F1 nome de programador, F2 traduções | **Passos do usuário no Console**: [`passo-a-passo-crescimento.md`](passo-a-passo-crescimento.md), passos 1, 2 e 5 |
| F3 texto en-US, F4 capturas e ícones | **Feito no repositório** (`ficha/en-US.md`, `graficos/capturas/`, gerados por `Tools/store/make_store_v2.py` a partir de uma captura nova do jogo; ícones de capa `graficos/icone-d-512.png`, `icone-e-512.png`, `icone-f-512.png`, de 2026-12-07, no lugar de B e C); envio e experiência: passos 3, 4 e 6 do usuário |
| F5 pedido de avaliação | **Feito no jogo** em 2026-12-07 (versionCode 4, `docs/decisoes.md`); falta o AAB e o envio do usuário (passo 7 de `passo-a-passo-crescimento.md`). A parte genérica vai para o kit numa entrega própria |
| F6 vídeos | Aprovado; espera a avaliação do projeto youtubeGen |
| F7 comunidades e imprensa | Aprovado |
| F8 promoção cruzada | Aprovado; quando o 2.º jogo tiver pré-registo |
| F9 estudo do intersticial | Estudo feito (`docs/estudo-intersticial.md`); **opção B escolhida e feita no jogo** em 2026-12-07, no mesmo AAB da F5 (versionCode 4); falta a unidade no AdMob, o AAB e o envio do usuário ([`passo-a-passo-crescimento.md`](passo-a-passo-crescimento.md), passo 7) |

Ponto de partida: 17 instalações, ~0,70 € de receita (~0,04 € por instalação), só anúncios premiados (o intersticial
está desligado pela D6), sem compras no app, sem orçamento de publicidade.

Regras deste plano: nada de instalações ou avaliações compradas, trocadas ("avalio o teu se avaliares o meu") ou
incentivadas (moedas por avaliação), nada de grupos de "instala e desinstala", nada de cliques próprios em anúncios
nem de pedir a amigos que cliquem (tráfego inválido fecha a conta AdMob). Arte só do próprio jogo, sem IA externa.

---

## 0. Antes de crescer: três coisas da página publicada que não batem com o repositório

Encontradas ao ler a página da loja em 2026-12-06. A primeira é um risco para o app, não só para o crescimento.

| # | O que a loja mostra hoje | O que o repositório diz | Risco |
|---|---|---|---|
| U1 | **Segurança dos dados: "No data collected" e "No data shared with third parties"** | `declaracoes.md`: o app **recolhe e partilha** (AdMob: IP/localização aproximada, interações, diagnóstico, ID de publicidade; Firebase Analytics) | **Alto.** Declaração de Segurança dos dados incorreta é violação da política da Play (pode dar aviso, bloqueio de atualizações ou remoção). Corrigir no Console com as respostas de `declaracoes.md`, seção 1. |
| U2 | Nome de programador = nome pessoal do usuário | A empresa é a Jungle Degree (D7: conta de organização) | Médio. A página de programador é onde a promoção cruzada vai apontar; o nome pessoal também fica exposto. Trocar o nome de programador para "Jungle Degree" (Console > Definições > Página do programador). |
| U3 | Descrição longa diz "STORM THE TOWER" | `ficha/en-US.md` aprovada diz "STORM THE MACHINES" | Baixo. Colar de novo a descrição aprovada (ou a nova da seção 1). |

Também vista: categoria **Arcade** (o passo a passo previa Ação). Arcade serve: o gênero "corrida de multidão" aparece
tanto em Arcade como em Casual; não vale uma ficha.

---

## 1. ASO — auditoria e propostas

### 1.1 Auditoria da página atual

| Elemento | Hoje | Diagnóstico |
|---|---|---|
| **Título** | "Gigabolt: Robot Army Run" (24/30) | Bom: nome + o que o jogo é. Cobre "robot", "army", "run". Não cobre "crowd" nem "math/number gates", que é como o gênero é procurado. Sobram 6 caracteres. |
| **Descrição curta** | "Grow a robot army through number gates, build a giant and smash the Scrap King." (79/80) | Boa e honesta. "number gates" é menos procurado que "math gates"; "crowd" não aparece. |
| **Descrição longa** | 1.551/4.000, seções em maiúsculas | Bem escrita, sem palavras proibidas. Fraca em palavras-chave na primeira linha (é a que a Play mostra antes do "mais"): "Lead up to 300 Bibopzi robots" usa um nome que ninguém procura. |
| **Ícone** | O líder Bibopzi de frente, exército rosa atrás | Rosto forte e legível, cores limpas. Mas, em 48 px na lista de resultados, não diz "exército" nem "números": parece um jogo de personagem. Os ícones que mais convertem no gênero mostram multidão grande + um número (×2) ou o confronto com o chefe. |
| **Gráfico de destaque** | Quadro da corrida com ×2 e +23, sem texto | Só aparece em poucos lugares (e como capa do vídeo, quando houver). Bom como está. |
| **Capturas** | 8 quadros reais 9:16, sem legendas | Honestas e bonitas, mas: (a) a 1.ª é o líder parado — a primeira captura é a que mais pesa e não mostra o jogo; (b) sem legendas, quem passa o dedo não lê o "porquê"; (c) a captura mais impressionante (300 robôs, o gigante "GIGA!") está em 3.º e 7.º. |
| **Vídeo** | Nenhum | Maior lacuna. No gênero, o movimento (multidão a crescer, a cair, a voar no chefe) vende mais que qualquer quadro parado. |
| **Avaliações** | Nenhuma visível | Abaixo de ~5 avaliações a Play não mostra nota; sem nota, a conversão cai. Ver seção 3. |
| **Instalações** | "10+" | Normal no começo. |

### 1.2 Propostas concretas (en-US)

**Título** — manter "Gigabolt: Robot Army Run". Trocar o título mexe na marca e no reconhecimento; o ganho de pôr
"Crowd" seria pequeno. (Se um dia se testar: "Gigabolt: Robot Crowd Run", 25.)

**Descrição curta** — proposta (79/80):

```
Multiply your robot army at math gates, build a giant and smash the Scrap King.
```

Troca "Grow … through number gates" por "Multiply … at math gates" (verbo do gênero + termo mais procurado). Alternativa
com "crowd runner" explícito (80/80): `Crowd runner with math gates: grow a robot army to 300 and smash the Scrap King.`

**Descrição longa** — mudanças pequenas, o resto fica como aprovado:

1. Primeira linha: `A robot crowd runner: pass the math gates, grow your army to 300, build a giant and bring the Scrap King's machines down.`
2. Na seção PICK THE RIGHT GATE: "Every math gate changes your army…" (uma vez só; repetir palavras-chave não ajuda e a
   política de metadados proíbe "keyword stuffing").
3. Repor "STORM THE MACHINES" (U3).

Tudo continua a passar em `Tools/store/check_listing.py` (sem "free", "best", "new", "top", emojis, chamadas para
instalar). Depois de aprovado, a sessão atualiza `ficha/en-US.md` e as traduções.

**Capturas** — mesma arte, nova ordem e legenda curta no topo de cada uma (faixa na cor do jogo, fonte Baloo 2 do
próprio jogo, escrita pelo `make_store_art.py`; nada inventado, cada legenda descreve o quadro):

| Ordem nova | Quadro | Legenda |
|---|---|---|
| 1 | `03-army-of-300` | GROW AN ARMY OF 300 |
| 2 | `02-pick-the-gate` | PICK THE RIGHT GATE |
| 3 | `05-storm-the-boss` | STORM THE KING'S MACHINE |
| 4 | `06-build-the-giant` + `07-the-giant` | BUILD THE GIANT |
| 5 | `04-dodge-the-traps` | DODGE THE TRAPS |
| 6 | `08-chest` | OPEN CHESTS, PAINT YOUR ARMY |
| 7 | `01-robot-army` | LEAD THE BIBOPZI |

Legendas são permitidas pela Play desde que não prometam o que o jogo não tem e não usem rankings/preços. Por idioma, as
capturas podem ter a legenda traduzida (as fichas traduzidas aceitam capturas próprias): fica para depois da 1.ª
experiência.

**Ícone** — primeiro, duas variantes tiradas de quadros do próprio jogo (captura de teste em PlayMode, como o ícone
atual; sem desenho externo):

- **B — "Exército + ×2":** o líder à frente de uma multidão densa a atravessar um portão verde "×2".
- **C — "Gigante":** o robô gigante em pose ("GIGA!") sobre a máquina caída.

**Substituídas em 2026-12-07 por ícones de capa** (pedido do usuário: "mais acabamento"). B e C eram capturas: moles,
com pouco contraste, sem contorno; o B vira uma mancha em 48 px. Os novos são renders do mesmo Bibopzi do jogo (o robô
atleta do pacote do elenco do estúdio), com contorno grosso, luz de recorte e fundo em degradê com raios. Saem de
`Tools/blender/icone_capa.py` (render) e `Tools/art/icone_capa.py` (fundo, contorno, 512 px e folha), sem texto, selos
nem IA:

- **D — "Soco":** o rosto do capitão (o líder, pintura ardósia com faixa dourada) a dar um soco, raios dourados.
  A melhor leitura em 48 px.
- **E — "À frente do exército":** o capitão a correr à frente do exército rosa, fundo dourado a roxo. Diz "exército",
  como pedia a auditoria acima.
- **F — "O gigante":** o gigante laranja e azul (a pintura do exército), de baixo, sobre pinheiros pequenos e céu azul.
  Fica de reserva.

A experiência usa **D e E** (o Console compara até 2 variantes com a atual). Folha de leitura em 512, 96 e 48 px, em
fundo claro e escuro: [`graficos/icones-comparacao.png`](graficos/icones-comparacao.png).

### 1.3 Experiências de página no Play Console

O Console tem dois tipos (um de cada vez): **gráficos padrão** (ícone, destaque, capturas, vídeo) e **localizadas**
(descrição curta e longa por idioma). Cada experiência compara até 2 variantes com a atual e para sozinha aos 6 meses.

**Realismo:** com poucas dezenas de visitas à página por semana, uma experiência demora meses a dar resultado com
confiança; o Console mostra quando "precisa de mais dados". Por isso: aplicar já, sem teste, o que é boa prática
indiscutível (descrição curta, legendas, ordem das capturas, vídeo) e usar a experiência só para o que é aposta.

| Ordem | Experiência | Variantes | Público | Quando |
|---|---|---|---|---|
| 1 | **Ícone** (gráficos padrão) | atual × B × C | 50% dos visitantes | Já, depois de aplicar textos e capturas; deixar correr 8–12 semanas |
| 2 | **Primeira captura** | "300" × "gigante" na 1.ª posição | 50% | Depois da 1, se houver tráfego |
| 3 | **Descrição curta** (localizada, en-US) | "math gates" × "crowd runner" | 50% | Quando passar de ~100 visitas/semana |

Métrica de decisão: "instaladores retidos" (o Console recomenda esta, não as instalações de primeiro dia). Ganha só a
variante que o Console marcar como melhor com confiança; empate = fica a atual.

---

## 2. Traduções da ficha

**Conflito com uma decisão:** a D10 (2026-11-24) diz "traduções da página entram quando o próprio jogo for traduzido".
Este plano propõe revê-la (ficha F2): a ficha traduzida aparece a quem procura no próprio idioma, e o jogo tem pouco
texto (botões curtos, números). Para não enganar ninguém, cada tradução diz numa linha que **os textos do jogo estão
em inglês**. Custo: zero (só texto); manter = cada mudança da ficha en-US tem de ser repetida (a IA faz).

Rascunhos prontos (todos passam em `check_listing.py`; nomes próprios do jogo ficam em inglês; "Scrap King" traduzido
só na loja):

| Ordem | Idioma | Arquivo | Porquê nesta ordem |
|---|---|---|---|
| 1 | Português do Brasil | [`ficha/pt-BR.md`](ficha/pt-BR.md) | Um dos maiores mercados da Play em instalações de jogos casuais; público muito ativo no gênero. |
| 2 | Espanhol (América Latina; o mesmo texto em es-ES e es-US) | [`ficha/es-419.md`](ficha/es-419.md) | Um texto cobre a América Latina, Espanha e os EUA hispânicos. |
| 3 | Indonésio | [`ficha/id.md`](ficha/id.md) | Mercado enorme de Android e de jogos casuais com anúncios (eCPM baixo, mas volume). Pede revisão de um falante nativo. |
| 4 | Português de Portugal | [`ficha/pt-PT.md`](ficha/pt-PT.md) | Mercado pequeno, mas é a casa do estúdio (imprensa e comunidade PT, seção 5). |
| 5 | Francês | [`ficha/fr-FR.md`](ficha/fr-FR.md) | eCPM alto (França, Canadá, Bélgica, Suíça); serve fr-CA. |
| 6 | Alemão | [`ficha/de-DE.md`](ficha/de-DE.md) | eCPM alto (Alemanha, Áustria, Suíça). |
| depois | Turco, russo, japonês, coreano, hindi, vietnamita | — | Fazer só se as seis primeiras mostrarem visitas a crescer nesses países (Console > Aquisição por país). |

Português do Brasil e espanhol trazem volume; francês e alemão trazem receita por instalação maior. Como a receita
por instalação é pequena em todo o lado, volume vem primeiro.

**Passo do usuário (por idioma, ~10 min):** Play Console > Presença na loja > Ficha principal > Gerir traduções >
Adicionar a sua tradução > colar título, descrição curta e longa do arquivo. Se o Console oferecer tradução
automática da ficha, preferir estes rascunhos, que foram escritos para o gênero e conferidos contra a política.

---

## 3. Pedido de avaliação no app (Play In-App Review API) — proposta, não implementado

### O que a API faz e as regras da Google

- Abre por cima do jogo o cartão de avaliação da própria Play (estrelas + comentário), sem sair do jogo.
- A Google limita quantas vezes o cartão aparece por pessoa (cota com prazo, não divulgada): chamar duas vezes no mesmo
  mês pode não mostrar nada. A API **não diz** se o cartão apareceu nem se a pessoa avaliou: o jogo não pode reagir ao
  resultado.
- Proibido: perguntar antes "gostas do jogo?" e só mostrar o cartão a quem diz sim (filtrar avaliações); oferecer
  moedas, baús ou qualquer coisa por avaliar; pedir 5 estrelas. Não pôr um botão "avaliar" que chame a API (pode não
  abrir nada por causa da cota): um botão "RATE" nas Settings abre a página da loja, o que é permitido.

### O momento feliz

Depois de uma **vitória**, quando o gigante acabou a dança e o cartão de resultado está na tela, ao tocar **NEXT**
(antes de carregar a fase seguinte; não interrompe a jogada nem o show). Condições, todas verdadeiras:

1. Primeiro pedido: depois de **vencer o chefe do mundo 1** (fase 10) ou à 7.ª vitória, o que vier primeiro — a pessoa
   já viu o jogo inteiro (corrida, assalto, gigante, baú).
2. Nunca na primeira sessão do dia de instalação; nunca depois de um "continuar" pago com anúncio nessa fase; nunca na
   mesma transição de um anúncio.
3. No máximo 1 pedido a cada 30 dias e 3 na vida do save (o limite da Google pode ser mais apertado; o nosso só evita
   pedir à toa).
4. Estrelas da vitória ≥ 2 (vitória "folgada", não à justa).

### Proposta técnica

| Peça | Onde | O quê |
|---|---|---|
| Ponte da API | **studiokit**, módulo novo `Runtime/Review` (genérico, sem nome de jogo) | `StoreReview.Prepare()` (pede o `ReviewInfo` à Play, em segundo plano, quando a vitória começa) e `StoreReview.Launch()` (mostra o cartão no NEXT). Dependência `com.google.android.play:review` pelo `mainTemplate.gradle`, chamada por `AndroidJavaObject` + `AndroidJavaProxy` para os retornos; no Editor e fora do Android não faz nada. Alternativa: o plugin Unity oficial da Google ("Play In-app Review", play-unity-plugins) — mais pacotes para manter; a ponte própria é ~150 linhas. |
| Regra do momento | **studiokit**, `ReviewPacing` (puro, testado) | Recebe: vitórias, se venceu o 1.º chefe, sessão, dias desde a instalação, último pedido, pedidos feitos, estrelas, se houve anúncio. Devolve sim/não. Números do jogo passados por parâmetro. |
| Ligação no jogo | `ClaybreakFlow` (vitória e NEXT) + save | Dois campos novos no save (`reviewAskedCount`, `reviewLastAskedDay`), migração sem perder progresso. |
| Botão RATE | Settings do jogo | Abre `market://details?id=com.jungledegree.gigabolt` (com recurso ao endereço https). Texto novo "RATE" — por aprovar. |
| Medição | `PlayerMetrics` | Evento `review_prompt` (só quando há consentimento, como os outros). Não muda a Segurança dos dados (mesma análise já declarada — depois de corrigir U1). |
| Testes | EditMode | `ReviewPacing` em todos os casos; a ponte testada com o `FakeReviewManager` da biblioteca só no aparelho. |
| Conferência | aparelho | O cartão só aparece em builds instaladas pela Play (teste interno ou partilha interna de apps). Gate 3× no Mi 9T Pro como em qualquer mudança que roda no aparelho. |

**Custo:** 2 sessões — (1) kit: ponte + `ReviewPacing` + testes, versão nova do studiokit com a aceitação do Wild
Pack; (2) jogo: ligação, save, botão RATE, evento, testes, gate 3×. Depois, do usuário: gerar o AAB (versionCode
seguinte), subir ao teste interno, ver o cartão uma vez, promover para produção. Expectativa: com poucas instalações,
poucos pedidos; o efeito real é que as primeiras 5–20 avaliações chegam sem pedir a ninguém, e a nota passa a
aparecer na página.

---

## 4. Vídeos curtos (TikTok, YouTube Shorts, Instagram Reels) e o vídeo da loja

### 4.1 Como gravar do próprio jogo

Já existe a base: os testes de captura (`StoreCaptureTests`, `VictoryCaptureTests`) jogam fases reais em PlayMode e
gravam quadros. Proposta: um **modo trailer** no Editor.

- **Piloto automático:** um "bot" que joga fases escolhidas — escolhe o portão que mais aumenta o exército (ou o pior,
  para vídeos de falha), desvia das armadilhas, mira e segura no assalto. Semente fixa: o mesmo vídeo sai igual sempre.
- **Gravação:** Unity Recorder (pacote da própria Unity, gratuito) a 1080×1920, 60 fps, com o som do jogo. Opção de
  esconder HUD e de pôr a pintura/chapéu que se quiser mostrar.
- **Cortes prontos:** `Tools/video/` corta e junta com ffmpeg os momentos (abaixo) em clipes de 7–20 s, mais o vídeo
  da loja de 30 s (16:9 ou 9:16 — a Play aceita vídeo do YouTube em qualquer um; 16:9 fica melhor na página).
- **Alternativa barata, já hoje:** gravar a tela do celular (gravador do Android, ou `adb shell screenrecord` como nas
  medições) jogando à mão. Bom para o primeiro mês; o modo trailer dá qualidade e repetição.
- **Onde fica:** a parte genérica (gravar, cortar, pastas de saída) vai para o studiokit (`Tools~/video` e um
  `TrailerRecorder` de Editor); o bot e a lista de cenas ficam no jogo.

**Custo:** 2 sessões (bot + gravação; cortes + vídeo da loja). Nenhum código no build do jogo (só Editor): sem gate 3×.

**Estado (2026-12-07, F6 feita no jogo):**
- O modo trailer existe:
  - o bot e os takes estão em `Assets/Claybreak/Tests/PlayMode/TrailerTakes.cs`;
  - a gravação é feita pelo Unity Recorder 5.1.8, só no Editor e com o Editor em janela, porque o Recorder não grava em
    batchmode;
  - os cortes estão em `Tools/video/make_videos.py`, com o lote em `Tools/video/lote01.py`;
  - o passo a passo está em `Tools/video/README.md`.
- O primeiro lote está fora do repositório, em `C:\temp\gigabolt-videos\`:
  - 8 vídeos 9:16 de 16 a 26 s, cada um com o seu `.txt` (título, legenda, descrição e hashtags);
  - o vídeo da loja `loja-30s.mp4`, em 16:9 com 29,4 s.
- O usuário revê os vídeos antes de qualquer post.
- Ajuda de dano nos takes de chefe:
  - nos takes W2-L10, W4-L10 e W3-L8, cada golpe real na máquina conta 3, 10 e 2 vezes, respetivamente;
  - motivo: um vídeo curto não mostra as tentativas nem os power-ups que um jogador gasta num chefe;
  - o resto é jogo real: os portões, as unidades, os golpes, a máquina a cair, o gigante e o baú;
  - o fator fica registado no JSON de cada take.
- Fica para depois:
  - mover a parte genérica (gravar e cortar) para o studiokit, como entrega do kit;
  - os lotes seguintes (semanas 4 a 8);
  - o agendamento pelo youtubeGen.

### 4.2 Que momentos mostrar

Os vídeos do gênero que funcionam seguem um padrão: **pergunta nos 2 primeiros segundos, desfecho satisfatório no fim**.

1. **"×2 ou −30?"** — o exército chega aos dois portões, pausa de meio segundo, escolha, número a explodir. (Gancho:
   escrever na tela "Which gate?".)
2. **De 1 a 300** — corrida inteira acelerada, só o contador a subir.
3. **300 robôs contra o chefe** — o assalto em câmara lenta no impacto.
4. **O gigante a montar-se** — peças a voar e encaixar ("GIGA!"). O mais "satisfatório"; bom para repetir em loop.
5. **Falhas** — o tronco de espinhos a cortar metade do exército; perder por um robô.
6. **Pinturas e chapéus** — o mesmo exército em 5 pinturas, corte a cada batida.
7. **Bastidores do estúdio** — "somos um casal em Portugal a fazer jogos" + antes/depois da arte. Conteúdo de
   criador costuma correr melhor que anúncio disfarçado, e é a história real.

### 4.3 Cadência e divisão de trabalho

- **Cadência:** 3 vídeos por semana durante 8 semanas (24 vídeos), o **mesmo vídeo nas três redes** no mesmo dia.
  Depois, olhar o que teve mais visualizações e fazer variações disso; cortar o resto.
- **A IA faz:** os clipes (modo trailer), a legenda de cada post (em inglês, curta, sem "download now"/"free"), 3–5
  hashtags (#indiegame #gamedev #mobilegame #androidgame…), uma pasta por semana (`C:\temp\shorts\semana-NN` ou no
  Drive do usuário) com tudo pronto.
- **O usuário faz:** cria as contas (TikTok, canal do YouTube, Instagram) em nome do estúdio, posta (de preferência
  pelo celular, que as redes favorecem), responde aos comentários nas primeiras horas, põe o link da Play na bio.
- **O vídeo da loja:** o de 30 s vai para o canal do YouTube do estúdio (público ou não listado, sem anúncios do
  YouTube) e o link entra em Ficha principal > Vídeo. Fazer isso logo que haja o canal.
- **Regras das redes:** marcar como conteúdo próprio, não pagar visualizações ou seguidores, não usar música com
  direitos (o jogo tem música própria: usar essa).

---

## 5. Comunidades e imprensa indie

Regra geral: **mostrar, não anunciar.** Um GIF ou vídeo curto, o que se aprendeu, e o link só onde o lugar deixa.
Nunca postar o mesmo conteúdo em vários subreddits na mesma hora (moderação lê isso como spam). As regras abaixo são as
conhecidas em 2026-12-06; **ler a barra lateral/regras de cada lugar no dia do post**, porque mudam.

### Reddit

| Lugar | O que lá cabe | Regras de autopromoção (resumo) |
|---|---|---|
| r/AndroidGaming | Anúncio do lançamento, uma vez; depois só atualizações grandes | Comunidade de jogadores; aceita post de programador se for honesto e participativo. Conferir se há dia ou tópico próprio para devs. |
| r/IndieGaming | GIF do gigante/assalto | Autopromoção tolerada com moderação de frequência (um post por marco, não por semana). |
| r/indiegames | GIF/vídeo curto | Idem; posts só com link sem contexto são removidos. |
| r/playmygame | Pedido de opinião com link | Feito para isso; espera-se que o dev responda aos comentários. |
| r/gamedev | Só nos tópicos semanais (feedback, "Screenshot Saturday") e posts de aprendizagem | Autopromoção fora dos tópicos é removida. Post-mortem honesto ("lançámos, 17 instalações, o que aprendemos") é bem recebido. |
| r/Unity3D | Mostrar a técnica (300 unidades a 60 fps num celular de 2019, montagem do gigante) | Aceita "showcase" com flair; foco em desenvolvimento. |
| r/MobileGaming | Anúncio do jogo | Pequeno; conferir regras. |
| r/portugal / r/devpt | História do estúdio português | Conferir se autopromoção é permitida; preferir r/devpt e o ângulo "como fizemos". |

Norma antiga do Reddit (a "regra dos 10%"): a maior parte da atividade da conta não deve ser autopromoção. Usar a
conta pessoal do usuário com histórico, comentar noutros posts, e não só largar links.

### Outras redes e fóruns

- **Bluesky / X / Mastodon (gamedev.place):** #screenshotsaturday (sábado), #indiedev, #gamedev, #madewithunity. Feitos
  para isto; autopromoção normal.
- **Discord:** servidores de gamedev têm canais "showcase"/"self-promo"; postar só nesses canais.
- **TIGSource (fórum DevLogs), IndieDB:** página do jogo e diário de desenvolvimento; autopromoção é o propósito.
- **itch.io:** a página de devlog pode apontar para a Play (sem build lá, para não manter duas versões).

### Imprensa

Expectativa honesta: a imprensa de jogos móveis raramente escreve sobre corridas de multidão de estúdios pequenos. Vale
mandar **um e-mail curto por veículo, uma vez**, com: uma frase do que é, o ângulo humano (casal em Portugal, primeiro
jogo, sem publicidade), link da Play, link de um kit de imprensa (página no site do estúdio com capturas, ícone, vídeo,
logo — a IA monta no `jungledegree-site`).

- **Móvel internacional:** Pocket Gamer (formulário de envio de jogos), Droid Gamers, Android Police (raramente
  casual), Gamezebo, TouchArcade (foco iOS, aceita dicas).
- **Portugal:** imprensa e sites de videojogos portugueses (por ex. IGN Portugal, Rubber Chicken, Echo Boomer — confirmar
  contactos), associações e comunidades de devs portugueses; eventos (Lisboa Games Week, encontros de gamedev
  locais). O ângulo "estúdio português" é o mais forte aqui.
- **Criadores de conteúdo:** canais pequenos de YouTube/TikTok que mostram jogos móveis novos. Oferecer o jogo, sem
  pagar e sem pedir opinião favorável (pagar sem marcação de publicidade viola as regras das redes e a lei).

---

## 6. Promoção cruzada entre os jogos do estúdio (o que pôr no studiokit)

Hoje há um jogo; o valor aparece no 2.º (o lutador em plano) e cresce com cada jogo seguinte: cada jogador de um jogo
é um potencial jogador do próximo, de graça.

| Peça no kit (genérica, nunca nomeia um jogo) | O que faz |
|---|---|
| `StudioCatalog` (ScriptableObject) | Lista de jogos do estúdio: id do pacote, nome, ícone, frase curta. **O conteúdo da lista fica em cada jogo**, não no kit. |
| `CrossPromoLink` | Abre `market://details?id=<pacote>&referrer=utm_source%3D<jogo de origem>%26utm_medium%3Dcrosspromo` (recurso: endereço https). O Console mostra as instalações por `utm_source` em Aquisição. Também abre a página de programador (`market://dev?id=…`) para "MORE GAMES". |
| `CrossPromoCard` (peça de interface do `UiBuilder`) | Cartão "MORE GAMES" nas Settings e, uma vez, no início, quando sai um jogo novo do estúdio (nunca a meio de uma fase, nunca parecido com um anúncio ou um botão do sistema). |
| `CrossPromoPacing` (puro) | Quando mostrar o cartão no início: depois de N vitórias, uma vez por jogo novo, nunca na 1.ª sessão. |
| Evento `cross_promo` | Mostrado/tocado, para saber se vale. |

Fora do código, no Play Console: com o 2.º jogo, abrir a **pré-registo** dele e ligar o cartão do Gigabolt a essa
página (o jogador regista-se e recebe aviso no lançamento). O AdMob tem campanhas internas ("house ads") que mostram os
próprios jogos no espaço de anúncio sem custo — conferir no AdMob se continuam disponíveis antes de contar com isso.

**Custo:** 1 sessão no kit + meia no jogo. **Quando:** quando o 2.º jogo tiver página na Play (pré-registo); antes
disso, só o botão RATE (seção 3) e, se o usuário quiser, "MORE GAMES" a apontar para a página de programador (útil
só depois de U2).

---

## 7. Métricas a acompanhar e expectativa realista

### O que olhar, onde e com que frequência

| Métrica | Onde | Ritmo | Para quê |
|---|---|---|---|
| Visitantes da página e **conversão** (visitante → instalação) | Play Console > Estatísticas / Aquisição | Semanal | Mede a ficha (seção 1). O Console mostra a mediana de apps parecidos: o alvo é ficar acima dela. |
| Origem das visitas (pesquisa, navegação, externos/utm) | Play Console > Aquisição | Semanal | Diz se os vídeos e posts trazem gente. |
| Instalações e desinstalações por país | Play Console | Semanal | Ordem das traduções (seção 2). |
| Nota e nº de avaliações | Play Console > Classificações | Semanal | Responder a todas as avaliações (é permitido e ajuda). |
| **Falhas e ANR** (Android vitals) | Play Console > Qualidade | Semanal | Acima dos limites de "mau comportamento" da Play (≈1,09% falhas, ≈0,47% ANR percebidos) a Play esconde o jogo na pesquisa. |
| Retenção D1 / D7 | Firebase (`game_session` com dias desde a instalação) e Play Console | Quinzenal | Se ninguém volta, crescer custa caro. Só de quem aceitou a medição. |
| Funil das fases 1→10 (`level_start`/`level_end`) | Firebase | Quinzenal | Onde as pessoas desistem. |
| Anúncios premiados: oferecidos → aceites → ganhos | Firebase (`rewarded_ad`) e AdMob | Quinzenal | Receita por jogador. |
| Receita, eCPM, impressões por utilizador ativo | AdMob | Mensal | A conta final. |
| Visualizações e cliques no link por vídeo | TikTok / YouTube / Instagram | Por vídeo | Que tipo de vídeo repetir. |

A IA pode montar uma ficha mensal com estes números se o usuário exportar os relatórios (CSV do Console e do AdMob);
as sessões não entram nas contas dele.

### Expectativa realista

- O gênero é dominado por editoras que gastam muito em publicidade. Sem orçamento, o normal é **dezenas a poucas
  centenas de instalações por mês** depois de ASO, traduções e vídeos regulares; um vídeo que "pega" pode dar milhares
  numa semana, mas é sorte, não plano.
- Com a receita atual (~0,04 € por instalação, só premiados), **1.000 instalações ≈ 40 €**. Chegar a 1.000 € por mês
  pediria ~25.000 instalações por mês, o que nenhum plano orgânico promete.
- Por isso as alavancas que mais mexem na receita são três: (1) o número de instalações (este plano), (2) a **receita
  por instalação** — o intersticial está desligado (D6) e é a maior alavanca de receita por jogador; não é crescimento
  orgânico, por isso fica numa ficha à parte (F9) — e (3) o **catálogo**: cada jogo novo traz jogadores ao anterior
  (seção 6).
- Alvos para 90 dias (até ~2027-03-06), para saber se o plano funciona: conversão da página acima da mediana do
  Console; ≥ 20 avaliações com nota ≥ 4,2; retenção D1 ≥ 30%; 24 vídeos publicados; ≥ 500 instalações acumuladas
  (meta de esforço, não promessa).

---

## Custo total em sessões (técnico, a IA conduz)

| Entrega | Sessões | Depende de |
|---|---|---|
| Ficha en-US nova + legendas e nova ordem das capturas + ícones B e C (depois ícones de capa D, E, F) | 1 + 1 | F3, F4 |
| Pedido de avaliação (kit + jogo) | 2 | F5 |
| Modo trailer + clipes + vídeo da loja | 2 | F6 |
| Kit de imprensa no site | 0,5 | F7 |
| Promoção cruzada (kit + jogo) | 1,5 | F8, 2.º jogo |

Passos do usuário: Console (U1–U3, traduções, experiências, vídeo), contas das redes e posts, e-mails à imprensa.

---

# Fichas de decisão

Curtas, para o celular. Cada uma tem uma recomendação.

---

**F0 — Corrigir a Segurança dos dados na Play (urgente)**

A página pública diz "não recolhe nem partilha dados". O jogo usa AdMob e Firebase, que recolhem e partilham
(`declaracoes.md`). Declaração errada pode levar a Play a bloquear ou retirar o jogo.

- A) Corrigir hoje no Console, copiando as respostas de `declaracoes.md`.
- B) Deixar como está.

**Recomendação: A.** 15 minutos do usuário, sem custo. Não muda nada no jogo.

---

**F1 — Nome de programador "Jungle Degree"**

A loja mostra o seu nome pessoal como programador. A página de programador é para onde os próximos jogos vão apontar.

- A) Trocar para "Jungle Degree" no Console.
- B) Manter o nome pessoal.

**Recomendação: A.** Marca do estúdio e menos exposição pessoal. Sem custo.

---

**F2 — Fichas traduzidas antes do jogo traduzido (revê a D10)**

Rascunhos prontos em 6 idiomas, cada um diz "os textos do jogo estão em inglês".

- A) Publicar já pt-BR, espanhol e indonésio; pt-PT, francês e alemão na semana seguinte.
- B) Só pt-BR e pt-PT, ver o efeito.
- C) Manter a D10 (só inglês).

**Recomendação: A.** Custo zero, aparece na pesquisa em cada idioma. Reversível a qualquer momento.

---

**F3 — Descrição curta e primeira linha nova (en-US)**

- A) "Multiply your robot army at math gates, build a giant and smash the Scrap King." + primeira linha "A robot crowd
  runner…" + repor "STORM THE MACHINES".
- B) A variante "Crowd runner with math gates: grow a robot army to 300…".
- C) Manter os textos de hoje.

**Recomendação: A.** Usa as palavras que as pessoas procuram sem mudar o tom; B fica para a experiência.

---

**F4 — Capturas com legenda, nova ordem e dois ícones para testar**

- A) Sim: legendas curtas, "300 robôs" em 1.º; ícones B (exército + ×2) e C (gigante) para experiência de 8–12
  semanas. 1 sessão.
- B) Só a nova ordem, sem legendas nem ícones novos.
- C) Nada.

**Recomendação: A.** É o que mais pesa na primeira impressão da página.

---

**F5 — Pedido de avaliação depois de vencer o 1.º chefe**

Cartão oficial da Play ao tocar NEXT depois de uma vitória (1.ª vez: chefe do mundo 1 ou 7.ª vitória), no máximo 1×
por mês e 3× no total; botão RATE nas Settings. Sem prémios por avaliar.

- A) Fazer: 2 sessões + um AAB do usuário.
- B) Só o botão RATE (meia sessão).
- C) Não agora.

**Recomendação: A.** Sem nota visível, a página converte menos; é a forma permitida de chegar às primeiras avaliações.

---

**F6 — Vídeos: modo trailer, vídeo da loja e 3 posts por semana**

A IA grava do próprio jogo e entrega os clipes com legenda; o usuário cria as contas e posta.

- A) Modo trailer (2 sessões) + 3 vídeos/semana por 8 semanas + vídeo na loja.
- B) Começar gravando a tela à mão, 1 vídeo/semana; modo trailer depois.
- C) Sem vídeos.

**Recomendação: A.** É o único canal grátis com chance de alcance grande. Se o tempo do usuário for curto, B.

---

**F7 — Comunidades e imprensa**

- A) Um post de lançamento por comunidade (espaçados, um por dia), post-mortem em r/gamedev, #screenshotsaturday
  semanal, e-mail único a 5–8 veículos com kit de imprensa (meia sessão para o kit).
- B) Só redes próprias, sem Reddit nem imprensa.

**Recomendação: A.** Ângulo forte e verdadeiro: casal em Portugal, primeiro jogo, zero publicidade.

---

**F8 — Promoção cruzada no studiokit**

- A) Fazer quando o 2.º jogo tiver página de pré-registo (1,5 sessão): cartão "MORE GAMES", links com utm, evento.
- B) Fazer já, a apontar para a página de programador.

**Recomendação: A.** Com um jogo só, não há para onde mandar ninguém.

---

**F9 — Reabrir a D6 (intersticial) numa ficha à parte**

Não é crescimento orgânico, mas é a maior alavanca de receita por jogador: hoje só há anúncios premiados.

- A) Pedir um estudo à parte (frequência segura, efeito na retenção, regras da Play e do AdMob).
- B) Manter a D6 como está.

**Recomendação: A.** Só estudo, nada muda sem nova decisão.
