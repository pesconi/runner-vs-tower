# Guia de estilo do estúdio — rascunho (2026-12-02)

Rascunho escrito pela sessão "padrão de arte" a pedido do usuário, que jogou a versão D41.5c e achou que o jogo
"ainda tem cara de jogo low cost". O objetivo dele: um **motor que gere jogos relevantes**; decidida a arte, ela é
espelhada em outros jogos, modos e vídeos, reaproveitando sprites, artes e menus. O Gigabolt é o teste desse padrão.

Este guia **não está aprovado**: vira regra quando o usuário responder a D42 (caminho de produção), a D43 (vilão e
megazord) e a D44 (objetivo do jogo), em `riscos-e-decisoes.md`. Depois de aprovado, a parte comum a todos os jogos
vai para o `studiokit` (sem nome de jogo nem tema) e a parte do Gigabolt fica aqui.

Marcas de origem: **[F]** fato com fonte, **[I]** inferência nossa, **[O]** observação direta das imagens.

Imagens próprias deste guia (feitas por `Tools/art/d42_d44_esbocos.py`, sem IA): `docs/art/d42/`
- `diagnostico.jpg` — o jogo hoje, com os 12 pontos que deixam "low cost";
- `estilo-regras.jpg` — as regras aplicadas a um personagem e a um botão (esboço, não arte final).

## 1. As referências do usuário

Dez capturas de jogos publicados, enviadas pelo usuário em 2026-12-02. Ficam **fora do repositório**
(`..\_privado\runner-vs-tower\referencias-arte-2026-12-02\`), servem só de estudo e nada delas é copiado.

| # | O que é [O] | O que ensina |
|---|---|---|
| 1–5 | RPG casual 2D: heróis "chibi" (cabeça grande), contorno grosso, telas de escolha de habilidade, tabuleiro, mascotes, batalha e forja | Personagem com atitude, contorno, sombra em 2 tons; cartões com moldura por raridade; faixa dourada de título; barra de recursos com ícones; telas de coleção que mostram a arte |
| 6 | Jogo "cozy" de gatos e comidas, cartoon 2D | Traço grosso e uniforme, rostos mínimos, humor no texto; tudo é personagem (até a batata frita) |
| 7 | Tabuleiro clássico com menu dourado | UI "de vitrine": molduras douradas com relevo, brilho, selos, muitos ícones; passa "produto grande" (e também poluição: é o limite do aceitável) |
| 8 | Batalha 2D pintada com muitos personagens | Muitos bonecos na tela continuam legíveis: silhueta forte, barra de vida, efeitos grandes, fundo escuro e menos saturado |
| 9–10 | Corrida de multidão 3D "premium" e construção de base | O **nosso gênero** com acabamento: modelos arredondados, luz suave com sombra de contato, materiais (metal, madeira, água), multidão densa, objeto de desejo brilhando |

## 2. O padrão comum (o que é "moderno e relevante")

Oito regras que **todas** as referências cumprem, 2D ou 3D [O]:

1. **Tudo é desenhado, nada é "padrão do programa".** Não há plano liso, cubo ou cone puro. Cada coisa tem
   silhueta própria, chanfro, detalhe secundário (rebite, remendo, folha, rachadura).
2. **Uma linguagem de luz escolhida e repetida.** Ou contorno escuro + sombra em 2 tons + 1 brilho (refs. 1–6),
   ou luz suave com sombra de contato e material (refs. 9–10). Nunca cor chapada sem sombra.
3. **Personagem com atitude.** Proporção chibi (cabeça ≈ metade da altura), olhos grandes com brilho, sobrancelha
   que conta o humor, pose. Vilão é **alguém**, com rosto e corpo, não um prédio.
4. **Contraste figura × fundo.** Personagens e prêmios saturados; cenário mais claro ou mais escuro e menos
   saturado, com detalhe mas sem competir.
5. **UI com volume ("chunky").** Botão com degrau embaixo e faixa de brilho em cima; painel com moldura;
   título em faixa; dourado para prêmio; ícone grande para cada recurso, com "+" ao lado.
6. **Tipografia de jogo.** Fonte gorda e arredondada, branca ou amarela, com contorno escuro e sombra; números
   de dano/ganho saltam da tela.
7. **Efeito em tudo que dá prêmio.** Estouro, brilho, raio, número voando. O jogador *vê* que ganhou.
8. **Telas de coleção.** Loja, mascotes, forja, base: lugares onde a arte fica parada e grande para ser desejada.
   É aí que o jogo "parece caro" e é aí que nascem as imagens da loja e dos vídeos.

O que **não** é o padrão: quantidade de polígonos, 2D contra 3D, realismo. As refs. 9–10 são 3D e passam; as
refs. 1–6 são 2D simples e passam. **[I]** "Low poly" incomoda porque, do jeito que fizemos, ele vem junto com
as faltas da lista abaixo — não por ser 3D.

## 3. O Gigabolt hoje, lado a lado (`docs/art/d42/diagnostico.jpg`)

Capturas reais já versionadas (corrida e chefes de 30/11–02/12; montagem da vitória de 30/11; menu de 26/11, antes
das cores de dia da D41 — a estrutura dos botões é a mesma). O OPPO estava bloqueado nesta sessão, por isso não há
captura nova do aparelho.

| Regra | Hoje no Gigabolt [O] | Nota |
|---|---|---|
| 1 Desenhado | Pista e chão são planos lisos; árvores são cones; torres são caixas empilhadas | ✗ |
| 2 Luz | Vinil suave no Bibopzi (bom); cenário e torres sem sombra nem material; contorno só no líder | ½ |
| 3 Personagem | O Bibopzi tem rosto e humor (bom), mas na corrida vira pontinho; o vilão é "torre com olhos" | ½ |
| 4 Figura × fundo | Multidão rosa sobre pista branca funciona; torre pastel se mistura com o céu | ½ |
| 5 UI | Pílulas de cor chapada, sem moldura, relevo mínimo; nenhum ícone grande; HUD é texto solto | ✗ |
| 6 Tipografia | Baloo 2 com contorno (bom); falta hierarquia (tudo do mesmo peso) e número que salta | ½ |
| 7 Efeitos | Pop do portão e moedas existem; vitória sem encaixe, sem clarão, sem "CLANK" | ½ |
| 8 Coleção | Loja e provador existem, mas o menu não mostra personagem, baú, nem meta | ✗ |

Resumo: **o que nos deixa "low cost" é ausência de acabamento em cenário, vilão, UI e recompensa**, não o Bibopzi.
O personagem aprovado na D36/D39 é o que temos de mais próximo do padrão.

## 4. Regras propostas (valem depois da D42)

Independentes do caminho de produção; o caminho decide *como* se chega nelas.

- **Forma:** cabeça/corpo ≈ 1:1; redondo para amigos, quina para vilão; silhueta reconhecível com 1 cm de altura
  na tela do celular (teste: a figura em preto ainda se lê).
- **Contorno:** tinta roxo-escura (não preto puro), mais grossa na silhueta e fina nos detalhes internos. Vale para
  personagens, portões, obstáculos, prêmios e ícones. Cenário de fundo pode ficar sem contorno.
- **Luz:** 2 tons + 1 brilho, luz de cima-esquerda, sombra colorida (nunca cinza), sombra de contato no chão.
- **Cor:** heróis e prêmios saturados; vilão frio e escuro com um acento vermelho; fundo com 60–70% da saturação
  dos personagens. Cada mundo troca o fundo, não a paleta dos personagens.
- **Material:** três materiais desenhados e só três — plástico (Bibopzi), metal (vilão, peças), papel/madeira
  (cenário). Cada um com o seu brilho.
- **UI:** kit único de peças (botão com degrau, painel com moldura, faixa de título, cartão com raridade, barra de
  recurso com ícone e "+", selo de novidade). Dourado só para prêmio. O mesmo kit serve a todos os jogos do estúdio.
- **Tipografia:** uma fonte de título (a Baloo 2 serve) com contorno + sombra; três tamanhos e só três.
- **Efeitos:** todo ganho tem estouro + número + som; todo encaixe tem clarão + tremor curto.
- **Leitura em tela pequena:** nada importante menor que 1 cm; no máximo 3 coisas saturadas por tela; texto de
  botão ≤ 2 palavras.
- **Público (R8):** rosto fofo e cores claras aumentam a leitura "para crianças" na Play. O guia mantém: humor e
  atitude de adolescente/adulto, vilão com cara de vilão, sem bebês, sem cenário de creche; vitrine da loja revista
  pela lista da R8 antes de publicar.

## 5. O que sobe para o `studiokit`

Depois da D42, como entregas K (o kit nunca nomeia jogo nem tema):

- o **kit de UI** (peças, cores por papel, tipografia) como prefabs e sprites neutros;
- o **fluxo de produção** da arte escolhida (scripts, conferência de hash, pranchas de aceite);
- as **regras deste guia** em forma de validador (contorno presente, contraste figura × fundo, tamanho mínimo);
- os **modelos de tela** (menu com palco de personagem, coleção, resultado com recompensa, mapa de progresso).

Personagens, vilões, nomes e cenários são de cada jogo.
