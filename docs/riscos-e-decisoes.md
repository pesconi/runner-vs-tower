# Runner vs Tower — riscos e decisões pendentes

Data: 2026-11-19. **[F]** = fato com fonte (pesquisa de 2026-11-18, `SISTEMA.md`,
código); **[I]** = inferência nossa. Nenhuma decisão abaixo foi tomada. Este
documento não é aconselhamento jurídico: o que toca propriedade intelectual
precisa de revisão do usuário (e de advogado se houver dúvida real).

---

## 1. Riscos

Escala: probabilidade e impacto em Baixa/Média/Alta, **julgamento nosso [I]**,
sem medida.

### R1 — Clone percebido (Mob Control e similares)

- **Fato [F]:** Mob Control é do Voodoo, 302,1 mi de downloads totais, 81,6 mi
  em 2025, MAU máximo da série em abr/2026 (Udonis/AppMagic, 2026-07-02). A
  pesquisa já descreve o líder como "dono" do gênero e a saturação como média-
  alta. Count Masters passa de 100 mi de downloads no Play (listagem, baixa
  confiança).
- **Risco [I]:** jogador e loja compararem com o líder e preferirem o líder;
  ASO e UA mais caros contra marcas fortes. Probabilidade **Alta**, impacto
  **Alto**.
- **Mitigação:** gancho próprio (GDD 5, Opção A), arte e identidade próprias
  (massinha adulta, não neon de Voodoo), nome sem "Mob", "Count" ou "Crowd Run"
  genéricos; **critério de descarte** no portão RT-3 (3 de 5 testadores citam
  "igual a…"); varredura de loja em RT-0.
- **Gatilho de parada:** o protótipo falha o portão (ver plano RT-3).

### R2 — IP e semelhança com Mob Control

- **Fato [F]:** não há análise jurídica no repositório; a pesquisa só trata de
  mercado. Mecânicas de jogo em geral não são protegidas por direito autoral, mas
  **arte, nome, ícone, interface, sons, textos e a "aparência total" são**, e a
  Play tem política contra imitação e contra ficha que induz o usuário a
  confundir [I, a conferir na Central de Políticas; minha memória, não verifiquei
  nesta sessão].
- **Risco [I]:** denúncia por semelhança, remoção da ficha, perda de conta (a
  mesma conta publica o Wild Pack). Probabilidade **Média-baixa** se a identidade
  for própria; impacto **Alto** (a conta é única).
- **Mitigação:**
  1. **Não copiar** assets, nomes de modos, tipos de torre ou telas de nenhum
     jogo existente; referência só como categoria.
  2. Arte própria no pipeline de massinha do estúdio; todo asset externo só CC0
     com licença arquivada [F: SISTEMA.md 4.1].
  3. Nome, ícone e capturas diferentes **de propósito** (varredura em RT-0 e
     de novo em RT-9).
  4. Marcas registradas: pesquisar o nome final nas bases oficiais antes de
     comprar domínio, arte e ficha (decisão D1).
  5. Usar mecânicas genéricas do gênero (portões, multiplicar, lançar) e não
     imitar o conjunto específico de um título.
- **Nota:** o "Runner vs Tower" é só **nome de trabalho** e nunca vai à loja
  sem passar pela varredura de marca.

### R3 — Desempenho no celular fraco

- **Fatos [F]:** gate 3×: CPU principal p95 ≤ 11 ms, GPU p95 ≤ 11 ms, PSS ≤
  450 MB; medido com 300 corredores a ~7–10,5 ms de CPU (SISTEMA.md 5.4, 7.35).
  Não há aparelho fraco de referência; o alvo é Android 8+, ARM64, ~3 GB de RAM
  (decisão de 2026-11-16). O pico de 300 só existe no início da corrida do
  Wild Pack (7.35); neste jogo o assalto é o pico.
- **Risco [I]:** o assalto estoura a CPU principal; a margem é pequena (~1 ms).
  Probabilidade **Média**, impacto **Alto** (o jogo é inviável em aparelhos de
  entrada).
- **Mitigação:** movimento em lote de unidades em voo, sem física, projéteis em
  pool, limites por dados (reuso-tecnico.md 6.2 e 6.3); **medição no protótipo
  antes de arte**; se falhar, reduzir limites, não o gate.
- **Gatilho de parada:** protótipo não fecha o gate com no mínimo um número de
  unidades em voo que o jogo ainda considere "multidão" — **definido no RT-2
  (2026-11-20, T-RT2-6): 150 em voo**, a confirmar no RT-3; inferência.

### R4 — Monetização sem dados

- **Fatos [F]:** a receita citada nas fontes é IAP; a pesquisa **não achou**
  dado público de receita de anúncio por gênero, que é o que mais importa ao
  estúdio. Hoje o estúdio não tem IAP, intersticial, analytics nem backend. CPM
  de LatAm é bem menor que o de América do Norte (Adjust, 2026-04-15 [F]).
- **Risco [I]:** o jogo cair em D1/D7 aceitáveis mas não render o suficiente
  para justificar o ciclo; monetizar demais e derrubar a retenção; monetizar de
  menos e não cobrir o custo. Probabilidade **Alta** (incerteza estrutural),
  impacto **Médio**.
- **Mitigação:** monetização ética e **leve no início** (recompensado opcional,
  intersticial com limite, remover anúncios); calibrar por dados no soft
  launch; ter meta de receita só **depois** de medir eCPM real do AdMob (a
  conta do Wild Pack já gera esse dado; usar o aceite e o eCPM reais do Wild Pack
  como primeira medida **[I]**).
- **Gatilho de parada:** após soft launch, se o eCPM real e o D7 não suportarem
  nenhuma estimativa razoável, decidir parar ou mudar de gênero (candidatos 2
  e 3 da pesquisa).

### R5 — Sem analytics (bloqueio de validação)

- **Fato [F]:** SISTEMA.md lista "missões diárias, login ou analytics" como fora
  do escopo; a política de privacidade do Wild Pack **declara não usar
  analytics**; pesquisa: "sem dado de retenção/aceite não se valida nenhuma
  hipótese".
- **Risco [I]:** o soft launch não consegue medir D1/D7 (as metas pedem
  D1 ≥ 35%, D7 ≥ 12%). Probabilidade **Alta** se nada mudar, impacto **Alto**.
- **Mitigação:** decisão D4 antes do RT-7; opções: (a) analytics mínimo e
  consentido, (b) usar só retenção por instalações ativas do Play Console
  (limitada), (c) soft launch com medição manual em grupo pequeno.

### R6 — Prazo e capacidade de uma pessoa

- **Fato [F]:** um desenvolvedor com Claude Code; pesquisa estima M (4–6
  semanas) só para o jogo mínimo [I dela].
- **Risco [I]:** a janela até 30/jun tem folga de poucos dias (plano de
  entregas); o Wild Pack ainda pode consumir tempo; a extração do kit (RT-1) é
  a etapa mais incerta. Probabilidade **Média-alta**, impacto **Médio**.
- **Mitigação:** cortar escopo (menos mundos, sem passe), alternativa de fork,
  aceitar lançamento em jul/2027 se necessário.

### R7 — Regras da Play e conta única

- **Fato [F]:** a pesquisa registra que não investigou os requisitos de teste
  fechado para contas novas; a conta de organização do Wild Pack está em
  criação (P1 pendente).
- **Risco [I]:** novo app depende do que o Wild Pack aprender com a conta; uma
  violação em um app pode afetar a conta inteira. Probabilidade **Média**,
  impacto **Alto**.
- **Mitigação:** revisar a Central de Políticas e o questionário IARC com
  evidência de código; nunca publicar ficha sem checklist; manter 13+ e
  anúncios sem tag infantil.

### R8 — Percepção "infantil" ou violência

- **Fato [F]:** adultização do Wild Pack foi motivada pelo risco de a Play
  entender que o app apela a crianças (`docs/adultizacao-ideias.md`).
- **Risco [I]:** combate de bonecos pode ser lido como violência e mudar a
  classificação; massinha fofa pode ser lida como infantil. Probabilidade
  **Média**, impacto **Médio**.
- **Mitigação:** sem sangue; direção adulta; responder o IARC com o código na
  mão; revisar o ícone e a ficha com a mesma lista da adultização.
- **Atualização D41 (2026-11-30, usuário: A):** a direção passa a ser engraçada e
  alegre, "para adolescentes e adultos, que criança também pode ver", com personagem
  fofo e cenário claro. Isso **aumenta** o risco: visual fofo + cores claras é o que a
  Play lê como "apelo a crianças", mesmo declarado 13+; se reclassificar, entram a
  política de Famílias (só SDKs de anúncio certificados, sem ID de publicidade) e o
  consentimento de menores no RGPD, mexendo em D4/D7/D21. Probabilidade **Média**,
  impacto **Alto**. Nova mitigação: checar as regras de "apelo a crianças" da Play
  **antes** da entrega D41.3 (personagem + cenário); humor, ficha da loja e ícone
  voltados a adolescentes/adultos; responder o IARC com o código na mão.
- **Regras checadas (2026-11-30, antes da D41.3)** [F: support.google.com/googleplay/android-developer
  answer 9867159 e 9893335]: a Play avalia sobretudo o marketing da loja ("youthful animation or young characters"
  nas imagens podem levar à recusa de um app não infantil; saída: tirar esses elementos ou virar público infantil, com a
  política de Famílias inteira). Imagens e termos dentro do app também entram na avaliação do público declarado. A
  faixa 13–15 "pode contar como criança em alguns países". Estilo de desenho sozinho não decide. Mitigação mantida: a
  vitrine da RT-9 (ícone, capturas, vídeo, texto) mira adolescentes/adultos; avaliar declarar 16+ se a vitrine ficar fofa.

### R9 — Escopo oficial "apps quase idênticos"

- **Fato [F]:** SISTEMA.md veda "publicar vários apps quase idênticos".
- **Risco [I]:** conflito de regra com o próprio estúdio; Runner vs Tower **não**
  é quase idêntico (mecânica de assalto, outra meta), mas depende de reler a
  linha. Probabilidade **Baixa**, impacto **Baixo** (decisão simples, D3).

### R10 — Dependência de áudio/arte CC0 e de ferramentas

- **Fato [F]:** áudio e arte vêm de pacotes CC0 já usados no Wild Pack;
  `docs/audio-licenses.md`.
- **Risco [I]:** faltar arte de torre/defesa/chefe em CC0 com a direção adulta;
  gerar arte própria demanda tempo. Probabilidade **Média**, impacto **Médio**.
- **Mitigação:** priorizar formas simples de massinha geradas no Blender (como o
  corpo atual); só usar assets externos com licença arquivada.

---

## 2. Decisões pendentes do usuário

Cada decisão tem **por que importa**, **prazo** (antes de qual entrega) e
**recomendação [I]**. Marcar a resposta e a data. Situação em 2026-11-20 (fim da
RT-0): D1–D6, D11 e D14–D16 decididas; D7–D10, D12 e D13 seguem pendentes, cada
uma antes da entrega indicada.

| # | Decisão | Por que importa | Antes de | Recomendação [I] |
|---|---|---|---|---|
| **D1** | **Nome do jogo** (e checagem de marca) | Nome de trabalho "Runner vs Tower" é genérico, difícil de proteger e parecido com títulos de gênero; domínio, ícone e ficha dependem dele | RT-4 (arte), definitivo antes de RT-9 | Escolher 3 candidatos próprios e verificar marca antes de investir em arte; nome sem termos do líder — **decidido em 2026-11-20: nome de trabalho "Claybreak"**; **trocado em 2026-11-20 para "Clay Siege"** (D18, `decisoes.md`; checagem de marca em andamento) (checagem oficial de marca ainda pendente antes de arte/ícone/domínio, RT-4/RT-9) |
| **D2** | **Gancho** (A, B ou C do GDD 5) | Define o protótipo | RT-2 | **A**, com o traço B só em chefes — **decidido em 2026-11-20: D** (adiar até a varredura); **resolvida em 2026-11-20: A** (após `docs/varredura.md`) |
| **D3** | **Reler a regra "apps quase idênticos"** e aprovar o segundo app | Regra do SISTEMA.md; sem decisão não há entrega | RT-0 | Aprovar: o jogo é diferente — **decidido em 2026-11-20: A** (aprovado, com checagem de política da Play e identidade antes do soft launch) |
| **D4** | **Analytics** (nenhum / mínimo consentido / outro) | Sem dado não há D1/D7; muda política de privacidade, UMP e Data safety; contraria o "fora do escopo" | RT-7 (antes: RT-3 se medir no teste) | Analytics **mínimo** (só D1, D7, aceite de anúncio), com consentimento, e escolha da ferramenta pelo usuário (**sem chamadas pagas sem aprovação**) — **decidido em 2026-11-20: A** (mínimo consentido + funil de fases, ferramenta gratuita escolhida antes da RT-7; ver `decisoes.md`) |
| **D5** | **Escopo de retenção:** recompensa diária, missões, eventos | SISTEMA.md veda "missões diárias, login ou analytics" | RT-7 | Reabrir só recompensa diária e missões locais; eventos só depois do lançamento — **decidido em 2026-11-20: B** (só recompensa diária local; missões só se D7 < 12%; eventos pós-lançamento) |
| **D6** | **Monetização aprovada para v1:** intersticial? IAP remover anúncios? passe? | Cada item adiciona SDK, declarações, política e teste | RT-7 | v1 com recompensado + intersticial com limite + remover anúncios; passe só pós-lançamento — **decidido em 2026-11-20: B** (recompensado + intersticial pronto e desligado na 1ª turma do soft launch; sem IAP na v1) |
| **D7** | **Conta Play e conta AdMob:** usar as do Wild Pack ou separar; DUNS; risco de conta única | O Wild Pack ainda está criando a conta (P1) | RT-9b (criar o app) | A: mesma conta de organização e mesma conta AdMob business; app e unidade de anúncio próprios — ficha completa abaixo (RT-9a, 2026-11-24) — **decidido em 2026-11-24: A** |
| **D8** | **Orçamento de UA e de ferramentas** (se houver) | Sem orçamento, o gênero (CPI alto, descoberta difícil [F]) exige ASO e orgânico; não há dado para dimensionar | RT-10 | Soft launch **sem** UA paga ou com valor pequeno e fixo, definido por você |
| **D9** | **Países do soft launch** — orientação do usuário em 2026-11-21: **Europa** (D23); falta escolher quais | CPM e CPI variam muito por país [F: Adjust 2026-04-15] | RT-9b (produção) / RT-10 | A: Portugal, Irlanda, Países Baixos, Suécia, Dinamarca, Noruega, Finlândia (E: os mesmos em teste aberto) — ficha completa abaixo (RT-9a, 2026-11-24) — **decidido em 2026-11-24: A** |
| **D10** | **Idiomas** | Ficha e textos | RT-9b (criar o app) | A: só inglês (en-US) até o jogo ser traduzido; a ficha em inglês está pronta (`store/ficha/en-US.md`) — ficha completa abaixo (RT-9a, 2026-11-24) — **decidido em 2026-11-24: A** |
| **D11** | **Extração do kit:** pacote local (A), fork (B) | Reuso técnico, 5.2 | RT-1 | **Decidido em 2026-11-19: A** (ver `decisoes.md`, K1) |
| **D12** | **Quantidade de conteúdo no lançamento** (mundos, fases) | Define RT-6 e o prazo | RT-5 (trava a RT-6) | **4 mundos × 10 fases (40)**; se apertar, 3 + 1 no soft launch — ficha em `decisoes.md` (RT-5) — **decidido em 2026-11-20: A** (4 mundos × 10 fases) |
| **D13** | **Quem são os 5 testadores** do protótipo (portão) | Sem testadores não há portão | RT-3 | Gente fora do estúdio, que joga celular, com alguns que não conhecem o Wild Pack — **decidido em 2026-11-20: dispensado** (RT-3 cancelada; o usuário segue sem teste externo; ver `decisoes.md`) |
| **D14** | **Plataforma:** só Android | iOS exige conta Apple, build e revisão | RT-0 | Só Android na v1 — **decidido em 2026-11-20: A** (só Android na v1) |
| **D15** | **Prioridade em relação ao Wild Pack:** se o Wild Pack precisar de atualização, quem ganha as semanas | Uma pessoa só | RT-0 | Wild Pack tem prioridade nas semanas de incidente; o plano desliza — **decidido em 2026-11-20: B** (os dois jogos no mesmo ritmo) |
| **D16** | **Critério de "parar":** aceitar os gatilhos dos riscos R1, R3, R4 | Evita insistir em jogo que não funciona | RT-0 | Aceitar — **decidido em 2026-11-20: A** (só o portão RT-3; critérios pós-lançamento ficam para antes do RT-9); **portão RT-3 dispensado em 2026-11-20** — sem gatilho de parada antes do RT-9 |
| **D17** | **Direção de arte da torre e do chefe** (opções A/B/C de cada, em `docs/art/rt4/`) | Arte final da fatia (RT-4) e modelo das próximas torres | aceite da RT-4 | Torre A (bastião de pedra clara) + chefe A (cidadela) — ficha em `decisoes.md`; o jogo usa A/A provisórias |
| **D18** | **Nome "Claybreak" depois da checagem de marca** (há o jogo "Claybreak Range"; INPI não conferido) | Ícone, ficha da loja e domínio dependem do nome | RT-9 | Seguir como nome de trabalho; o usuário confere INPI/TMview/USPTO à mão; dois nomes reserva checados na RT-9 — ficha em `decisoes.md` — **checagem gratuita de "Clay Siege" em 2026-11-20: sem conflito no acessível; INPI/USPTO/TMview/WIPO a conferir à mão antes da RT-9** |
| **D19** | **Preços e curvas da loja** (4 upgrades, 3 elites, 6 skins; moedas por fase) | Ritmo da meta; base para a RT-6 calibrar os mundos | aceite da RT-5 | Aprovar a forma como ponto de partida; total e pagamento dos mundos acertados na RT-6; recalibrar no soft launch — ficha em `decisoes.md`; o jogo roda com a tabela [P] — **decidido em 2026-11-20: A** (tabela atual como ponto de partida) |
| **D20** | **Arte dos mundos 2, 3 e 4** (paleta, torre e chefe de cada um) — **decidido em 2026-11-20: A** | Cara do jogo na loja e no soft launch | aceite da RT-6 (não trava código) | Recomendações A (paleta B no mundo 3) como provisórias; trocar é uma linha — ficha em `decisoes.md` (RT-6); o jogo roda com as recomendações |
| **D21** | **Ferramenta gratuita de analytics** (Firebase, GameAnalytics, Unity Analytics ou nenhuma) — **decidido em 2026-11-20: A (Firebase)** | D4 exige a escolha antes de instalar; sem ela o soft launch não mede D1/D7 nem o funil | RT-9 (não trava a RT-7/RT-8) | Firebase Analytics na configuração mínima (sem ID de publicidade, coleta liberada pelo jogo) — ficha em `decisoes.md` (RT-7); **implantado na RT-8b** (2026-11-21, `rt8b-firebase.md`); empresa portuguesa → medir só com consentimento em todos os países; fora da Europa/Reino Unido sem medição até a **D23** |
| **D22** | **Aprovar o som e a vibração** (aceite da RT-8) — **decidido em 2026-11-21: A** | Fecha o aceite da RT-8; vídeo e imagens da loja (RT-9) usam o som do jogo | antes da RT-9 gravar vídeo/imagens (não trava código) | A: aprovar o som próprio como está (já no jogo e no OPPO) — ficha em `decisoes.md` (RT-8) |
| **D23** | **Medir fora da Europa: com que pedido de consentimento** (empresa portuguesa: RGPD para todos) — **decidido em 2026-11-21: B** (testes e soft launch na Europa; rever antes de sair da Europa) | Sem resposta, o jogo só mede onde a janela do Google aparece (Europa, Reino Unido, Suíça) | Antes do soft launch (RT-9/RT-10) | E (janela do Google para todos, se o AdMob permitir) e A (pergunta própria) como reserva — ficha em `decisoes.md` (RT-8b) |
| **D25** | **Visual "fofo" (crowd toon): para quem o jogo é declarado na Play** (13+ com marca "não destinado a crianças", público misto, ajustes sem olhos) | Conflita com a direção adulta do GDD; ficha da loja e regras de Famílias | RT-6t.4 em diante (qual forma vai para o jogo); RT-9 (loja). A RT-6t.2 já deixou as duas variantes prontas (com e sem olhos; padrão provisório na `ToonLab`: com olhos) | A: adotar como está, 13+, loja compensando — ficha em `direcao-visual-crowd.md` seção 5 — **decidido em 2026-11-22: A**; em 2026-11-25 (D36) o usuário escolheu ícone com o rosto do Bibopzi (A1), revendo só a regra "ícone sem rosto em destaque"; 13+ e "não destinado a crianças" seguem |
| **D26** | **Skins × 2 formas × cor do mundo** | Loja (D19), save, cor da multidão por paleta | RT-6t.6b (a 6t.6a segue sem ela) | A: formas livres; BARRO = cor do mundo; 8 skins com cores novas, mesmos preços — ficha em `direcao-visual-crowd.md` — **decidido em 2026-11-22: A** |
| **D27** | **Teto da multidão** (hoje 300; motor novo aguenta 1000) | Espetáculo × equilíbrio das 40 fases e peso do assalto no celular | RT-6t.4 (sem resposta: 300) | A: 1000 na corrida, até 300 em voo valendo mais — ficha em `direcao-visual-crowd.md` — **decidido em 2026-11-22: teto 300 no jogo, configurável no motor; portões não passam de 300** (revisão do usuário) |
| **D28** | **Arte do assalto no estilo novo** (torres, defesas, chefes, efeitos) | O protótipo não mostra o assalto | RT-6t.10 (sem resposta: A) | **decidido em 2026-11-22: A** (aplicada por padrão na RT-6t.10: sombreado toon + cores da paleta, sem remodelar, sem rostos; confirmada pelo usuário ao aprovar as capturas `docs/art/rt6t/chefes-*.png`) — ficha em `direcao-visual-crowd.md`; **revista em 2026-11-25 pela D36**: torres e chefes viram "fábrica de brinquedo" remodelada na série v3 (RT-6v3.5) |
| **D29** | **Nome "Clay Siege" sem massinha** | Ícone, loja e domínio; checagem de marca pendente | RT-9 | B: 3 nomes novos checados + "Clay Siege", escolha antes da RT-9 — ficha em `direcao-visual-crowd.md` — **decidido em 2026-11-22: Stampeep**; **trocado em 2026-12-02 para "Gigabolt" (D47, `decisoes.md`)** (substitui "Clay Siege" antes da RT-9; busca oficial de marca antes de qualquer gasto) |
| **D31** | **Forma da multidão como compra na loja** (leitura do pedido do usuário de 2026-11-23; substitui o item 1 da D26) | Loja, save v5, tela inicial | RT-6t.20 (as 6t.16–6t.19 seguem sem ela) | A: formas compradas na loja (bolinha grátis, pintinho e 3 novas pagas; quem usa o pintinho fica com ele), silhuetas distintas na câmera da corrida como aceite — ficha em `plano-telas-obstaculos-loja.md` seção 5 — **decidido em 2026-11-23: A** |
| **D32** | **Preços das formas** | Economia da loja (D19), tempo para comprar tudo | RT-6t.20 (sem resposta: A provisório) | A: 300 · 1.000 · 1.600 · 2.400 (loja ~55–56 min) — ficha em `plano-telas-obstaculos-loja.md` seção 5 — **decidido em 2026-11-23: A** |
| **D33** | **Proteger o nome "Stampeep": marca e domínio** (gasto; não bloqueia) | Marca e domínio do nome escolhido na D29 | antes da RT-9; **vale do SME Fund 2026 só até 04/12/2026** | C agora + pedir o vale já; marca PT (9 e 41) e UE só com opinião de agente — ficha abaixo, escrita na RT-6t.21 (2026-11-23) — **decidido em 2026-12-02: D, adiar tudo (foco em resultado)** |
| **D36** | **Imagem-alvo da direção visual v3** (telas-conceito A, B, C e a mistura M, feitas no Unity e medidas no OPPO), com o tema das torres (D17/D28) e o ícone (D25) | Sem alvo, a crítica das capturas não tem referência | RT-6v3.3 (trava 8 das 13 entregas do jogo na série) | Recomendação: M + torre fábrica nas cores de cada mundo + ícone 2 — ficha completa abaixo (RT-6v3.2, imagens em `docs/art/v3/alvo/`) — **decidido em 2026-11-25: personagem A, contraste da C, cenário da fábrica noturna, torres fábrica, ícone A1** (resposta do usuário com 6 diretrizes; `decisoes.md` e `direcao-visual-v3.md` seção 10) |
| **D37** | **Imagem e música geradas por IA (vidIQ)**: gasto de créditos e licença | Regra de Custo; licença do que entra no build | RT-6v3.2 (conceito) e RT-6v3.9 (música); não trava nada (sem resposta: C) | C agora (nada por IA); A depois de 15/12 com os termos lidos; música na RT-6v3.9 — ficha abaixo (2026-11-25) — **decidido em 2026-11-25: C** (usuário) — **revogada pelo usuário em 2026-12-02: IA liberada como base** (personagem, vilão, arte, história, voz/som) com as assinaturas que ele já tem; gasto além delas continua pedindo ok; regras, termos e diário em `docs/ia/uso-de-ia.md` |
| **D38** | **Momentos de anúncio premiado**: ampliar de 2 para mais momentos? | Receita vs. economia e medição limpa no soft launch | Pós RT-7; não trava nada | E (em etapas) — **decidido em 2026-11-29: C** (usuário: manter 2 momentos, intersticial desligado pela D6) |
| **D39** | **Skins da loja no universo do Bibopzi** (pinturas de vinil e acessórios no lugar das formas antigas) | Pedido do usuário de 2026-11-29: as formas e cores da loja "não conversam" com o personagem | Não trava nada (a RT-6v3.4c, refazer as formas antigas, fica em espera dela) | B (6 pinturas + 3 acessórios, em etapas) — ficha D39 abaixo, imagens em `docs/art/universo-bibopzi/` — **decidido em 2026-11-29: B** (usuário) |
| **D40** | **Destaque das skins e do líder** (câmera, merge da multidão, vitrine) | Pedido do usuário de 2026-11-29: as skins novas e o líder precisam aparecer na tela | Não trava nada (vem depois das pinturas e acessórios da D39) | A (vitrine + líder por patamar + merge só na vitória; merge na corrida e câmera mais perto ficam para depois) — ficha D40 abaixo, imagens em `docs/art/destaque-crowd/` — **decidido em 2026-11-29: A** (usuário), com ajuste: na vitória os robozinhos voam e se encaixam como peças de montar num Bibopzi gigante (a soma deles, visível), que com um brilho vira o gigante liso com a skin; nada de multidão correndo para um ponto nem líder inflando |
| **D41** | **Direção de arte "engraçado e alegre"** (música, movimento, cores, personagem, vontade de jogar mais uma) | O usuário jogou o APK da D40 e achou a arte macabra e cansativa depois da fase 1 | Não trava nada; vira a prioridade de conteúdo | A (5 entregas pequenas, aceite "jogaria a fase 2?" em cada uma) — ficha D41 abaixo — **decidido em 2026-11-30: A** (usuário); revoga a "direção adulta" do GDD 2 e atualiza o R8 |
| **D42** | **Caminho de produção da arte** (sair do "low cost"; padrão do estúdio reaproveitável entre jogos, modos e vídeos) | Crítica principal do usuário em 2026-12-02; trava a arte da D43 e da D44 | Antes de qualquer arte nova (trava D43/D44 no desenho) | Fatia-alvo feita em casa (A, 0 €, 2–3 entregas) + pedido de orçamento da folha de personagem a ilustradores (C pequena); A não vira padrão definitivo agora — ficha D42 abaixo, guia em `guia-de-estilo-estudio.md`, imagens em `docs/art/d42/` — **decidido em 2026-12-02: A** (usuário: tudo feito em casa, 0 €; C descartada — "não vamos contratar ilustrador", empresa sem renda; B não aprovada: nenhuma compra sem novo ok; D37 = C continuava nesta resposta; foi revogada pelo usuário no mesmo dia: IA liberada como base), com nova diretriz de personagem (menos fofo, todas as idades) que abre a D45 |
| **D43** | **Vilão robótico e vitória montando um robô gigante** (no lugar da "torre com olhos" e da pilha de bonecos) | Duas das três críticas do usuário em 2026-12-02 | Escolha pode sair já; desenho depois da D42 | A + X (Rei Sucata como alvo do assalto; o robô gigante dá o golpe final) — ficha D43 abaixo — **decidido em 2026-12-02: A + X** (usuário: "seguir recomendação do fable" — Rei Sucata como alvo, uma família de máquinas por mundo, ele mesmo no chefe; o robô gigante dá o golpe final, versão completa na 1ª vez e nos chefes, 1,5 s nas outras, sempre pulável) |
| **D44** | **Objetivo do jogo: por que o Bibopzi corre** (motivo e meta) | Terceira crítica do usuário em 2026-12-02 | Depois da D43 (vilão); desenho depois da D42 | A (resgate) agora; meta de verdade (fábrica/hangar) em ficha própria depois da D42 — ficha D44 abaixo — **decidido em 2026-12-02: A** (usuário: "seguir recomendação do fable" — resgate; a meta de verdade, fábrica ou hangar, vira ficha própria depois do padrão de arte) |
| **D45** | **Bibopzi redesenhado: robô com partes, menos fofo, para todas as idades** | Diretriz do usuário ao responder a D42 (2026-12-02): o "corpo único fofinho que fica pulando" foi erro de direção | Antes da parte de personagem da fatia-alvo da D42 (botões, painéis e cenário seguem sem ela) | B (robô atleta), com busca de semelhança e silhueta/cor próprias antes da fatia-alvo — ficha D45 abaixo, imagens em `docs/art/d45/` — **decidido em 2026-12-02: B** (usuário: "B, robô atleta"); condição da ficha vale: busca de semelhança e silhueta de cabeça + cor de vitrine próprias antes de entrar no jogo |

### Ficha D45 — Bibopzi redesenhado: robô com partes, menos fofo (sessão padrão-de-arte, 2026-12-02; **pendente**; trava só a parte de personagem da fatia-alvo da D42)

Nasce da resposta do usuário à D42 (2026-12-02, trazida pelo maestro): "o personagem em algum momento virou um corpo
único fofinho que fica pulando, isso foi um erro de direção minha, o quanto menos fofinho melhor [...] temos que voltar a
ter um que atenda a todos os públicos". Imagens próprias em `docs/art/d45/` (modelos feitos por script no Blender,
`Tools/blender/bibopzi_conceitos.py` + `Tools/art/d45_pranchas.py`; sem IA). Segunda opinião (fable) incorporada: os
conceitos B e C foram redesenhados depois dela (cor e rosto) para se afastarem de personagens conhecidos.

```text
DECISÃO D45 — Qual Bibopzi novo: robô com partes, menos fofo, para todas as idades
[DECIDIDA em 2026-12-02 pelo usuário: "B, robô atleta". A ficha fica como histórico.]

O que você está aprovando: o Bibopzi deixa de ser "corpo único fofinho que quica" e passa a
ser o robô do conceito <A, B ou C> abaixo — com tronco, braços e pernas que dobram, que
corre de verdade, com atitude e rosto expressivo sem cara de bebê. O escolhido passa por uma
busca de semelhança com personagens famosos, é lapidado e entra na "fatia-alvo" (a fase 1
refeita no padrão novo: menu, corrida, assalto e vitória), que você vê no celular antes de
o resto do jogo ser convertido. O nome Bibopzi continua.

Por que agora: você pediu o personagem reaberto ao responder a D42. Botões, painéis e
cenário da fatia-alvo andam sem esta resposta; o personagem, não.

Imagens (abrem no GitHub pelo celular):
https://github.com/pesconi/runner-vs-tower/tree/main/docs/art/d45
- conceitos.jpg — o Bibopzi de hoje (captura real) × os 3 conceitos: parado, correndo de
  frente e correndo de costas (a vista da corrida)
- corrida-300.jpg — MONTAGEM com 300 de cada um sobre a pista real. Não é captura do jogo:
  todos estão no mesmo quadro (sem movimento), em grade arrumada e só de costas.
São conceitos para escolher a direção, não o modelo final. A cor verde é só da prancha: as
pinturas da loja continuam trocando a cor.

Contexto que você precisa saber:
- Feitos em casa, sem IA e sem compra (fato): modelos montados por script e "fotografados"
  com contorno escuro e sombra em 2 tons — o caminho A que você aprovou na D42. A foto
  funciona; ainda NÃO rodou dentro do jogo nem no celular.
- IA agora liberada por você (2026-12-02, no lugar da D37): serve de BASE, não de peça
  final. Se quiser ver os três com traço de ilustração antes de escolher, há 3 textos
  prontos para colar no gerador de imagem da sua assinatura (ChatGPT), em
  docs/ia/pacote-01-bibopzi.md, com o nome e a pasta onde salvar. É opcional: dá para
  escolher já pelas pranchas. Em qualquer caso o boneco do jogo é modelado por nós a
  partir da folha escolhida, porque na União Europeia obra feita só por IA tende a não
  ter direito de autor (inferência de resumos jurídicos; textos oficiais não lidos).
  Esta sessão não conseguiu gerar: a ferramenta de imagem está barrada para ela.
- Desempenho com 300: não medimos (o celular de teste estava bloqueado). No jogo cada
  boneco vira uma figurinha dessas fotos, com a corrida em vários quadros. Os três conceitos
  custam parecido para desenhar; o que pode pesar é a sobreposição de 300 figurinhas com
  transparência e a memória das imagens (quadros × pinturas × chapéus). Medimos na
  fatia-alvo, antes de você aprovar o resto; se não couber, a ficha volta.
- O que muda no que já existe (fato): o Bibopzi atual em 3 níveis de detalhe, o líder e o
  provador (D39/D40) são refeitos para o corpo novo; as pinturas são troca de cor e valem;
  os chapéus são reencaixados; as expressões de rosto são redesenhadas. Isto desfaz o
  "personagem fofo" que entrou com a D41 (cenário de dia e música ficam).
- Na corrida a câmera fica atrás: o rosto não aparece em nenhum dos três. O rosto conta no
  menu, na abertura da fase, na vitória, na loja e na vitrine da loja do Google.
- "Atender a todos os públicos" aqui é APARÊNCIA (agradar criança, adolescente e jovem). O
  público declarado na loja do Google continua "13 anos ou mais, não destinado a crianças"
  (decisão D25). Declarar o jogo também para crianças é outra decisão: traz regras mais
  duras de anúncios e de dados de menores (risco R8). Se você quiser isso, peça a ficha.
- Semelhança com personagens famosos (risco R2 do projeto) é o maior risco aqui: robô de
  brinquedo é um tipo muito usado. A segunda opinião reconheceu, na primeira versão dos
  desenhos, parecença do B com o Astro Bot e o Mega Man e do C com o robô Gundam; os dois
  foram mudados (cor, rosto, crista), mas isso não substitui a busca antes de fechar.
- Ligação com o robô gigante da vitória (D43 = A + X, decidida hoje): um boneco com ombros,
  joelhos e cabeça separados faz o robô gigante parecer "ele mesmo em tamanho grande".

Opções:
A) Cápsula com pernas — o corpo de sempre (rosto no corpo, mola na cabeça), com joelhos,
   cotovelos, olhar decidido e placa no peito no lugar da barriga.
   + Continua reconhecível como o Bibopzi de hoje; é a menor mudança.
   - Riscos: continua um "ovo com carinha": cara brava num ovo ainda é fofo (chance: alta;
     impacto: alto, é o que você pediu para deixar). "Feijão com pernas" lembra os bonecos
     de Fall Guys e Stumble Guys e, de costas, o de Among Us (chance: média; impacto:
     alto). Robô gigante feito dele volta a parecer pilha.
   Custo: 0 € ; ~2 entregas dentro da fatia-alvo. Voltar atrás: sim.
B) Robô atleta — cabeça e tronco separados; rosto numa placa clara (olhos e sobrancelhas
   que mudam de expressão); ombros, mãos e tênis; a mola da cabeça fica como assinatura.
   + É o único que junta "robô com partes", corrida de verdade e rosto expressivo; serve a
     criança (brinquedo), adolescente e jovem (mascote), sem cara de bebê.
   + Cabeça chata recebe chapéus; ombros e joelhos amarelos repetem no robô gigante.
   - Riscos: é o mais "robozinho genérico" dos três; precisa de assinatura própria
     (silhueta da cabeça, mola, cor de vitrine) e da busca de semelhança ANTES da
     fatia-alvo (chance: alta; impacto: alto). "Atitude" hoje é só sobrancelha: pose e
     animação é que vão dar (chance: média; impacto: médio). De costas mostra pouco
     (chance: média; impacto: médio) — mochila ou número nas costas.
   Custo: 0 € ; ~2–3 entregas dentro da fatia-alvo. Voltar atrás: sim.
C) Mini mecha — boneco de ação: ombreiras, núcleo no peito, antebraços e canelas grossos,
   cabeça pequena com crista e visor estreito.
   + O mais "adolescente" e o que mais combina com montar um robô gigante; de longe é o
     que mais se distingue na multidão.
   - Riscos: visor estreito quase não mostra expressão: perde o humor (chance: alta;
     impacto: médio). Robô de ombreiras e visor é território dos robôs de anime (chance:
     alta; impacto: alto: risco de marca). Afasta-se das crianças menores.
   Custo: 0 € ; ~3 entregas dentro da fatia-alvo. Voltar atrás: sim.
Você pode misturar (ex.: "B com as ombreiras do C").
Adiar: viável; a fatia-alvo sai com o Bibopzi atual, que é o que você pediu para mudar.

Recomendação: B, com uma condição — antes de entrar na fatia-alvo ele passa pela busca de
semelhança e ganha silhueta de cabeça e cor de vitrine próprias. É o que melhor cumpre
"menos fofo, para todas as idades" e empresta as peças ao robô gigante.
Segunda opinião (fable): concorda com ressalva — "B é a melhor direção das três, mas a
ficha subestimava a semelhança de B com o Astro Bot e de C com o Gundam, e 'atender
crianças' é decisão de público, não só de desenho". Entraram: os dois desenhos mudados, a
busca de semelhança como condição, a linha do público declarado, e "não medimos" no lugar
da estimativa de desempenho.
Se você não responder: a fatia-alvo avança só em botões, painéis e cenário.

Responda: A, B ou C, ou letra + ajuste, ou "pacote 01 pronto" (se rodou os textos de IA e
quer escolher pelas folhas), ou "explica melhor".
```

### Fichas D42, D43 e D44 — padrão de arte do estúdio, vilão/robô gigante e objetivo do jogo (sessão padrão-de-arte, 2026-12-02; **D42 decidida em 2026-12-02: A**, com diretriz de personagem que abre a D45; **D43 decidida em 2026-12-02: A + X; D44 decidida em 2026-12-02: A**)

Pedido do usuário em 2026-12-02, depois de jogar a D41.5c: o jogo "ainda tem cara de jogo low cost"; o objetivo é um
motor que gere jogos relevantes, com a arte decidida uma vez e espelhada em outros jogos, modos e vídeos; "low poly
não vai conseguir atingir isso"; os vilões "são torres com olhos"; a vitória "parece uma torre de personagens e não a
construção de um megazord"; e "o objetivo do jogo tá fraco, por que ele tá correndo?". Guia de estilo (rascunho) em
`docs/guia-de-estilo-estudio.md`; imagens próprias em `docs/art/d42/` (feitas por código, `Tools/art/d42_d44_esbocos.py`,
sem IA; as 10 referências do usuário ficam fora do repositório e nada delas foi copiado). Uma segunda opinião
independente (fable) leu as três fichas e as imagens: **discordou das três recomendações do rascunho**; as fichas
abaixo já estão ajustadas (o que mudou está na linha "Segunda opinião" de cada uma).

```text
DECISÃO D42 — Como o estúdio vai produzir a arte para sair do "low cost"

O que você está aprovando: o estúdio Jungle Degree passa a buscar o padrão de arte pelo
caminho <A, B, C ou D> abaixo, seguindo o guia de estilo (contorno escuro, sombra em 2
tons, personagem cabeçudo com atitude, botões e painéis com volume, efeito em todo prêmio).
Em qualquer letra, primeiro fazemos UMA "fatia-alvo": menu + corrida + assalto ao vilão +
vitória da fase 1 no padrão novo. Você olha no celular e só então o resto do jogo é
convertido. O padrão aprovado vira peça do motor do estúdio (o "studiokit", o pacote de
código que os nossos jogos compartilham) para os próximos jogos.

Por que agora: é a sua crítica principal ao jogo de hoje e trava a arte das fichas D43
(vilão e robô gigante) e D44 (objetivo). Sem ela, toda arte nova nasce no padrão que você
reprovou. Não há prazo externo.

Imagens (abrem no GitHub pelo celular):
https://github.com/pesconi/runner-vs-tower/tree/main/docs/art/d42
- diagnostico.jpg — o jogo hoje, com os 12 pontos que deixam "low cost"
- estilo-regras.jpg — as regras do guia num personagem e num botão. É desenho por código do
  maestro: os BOTÕES estão perto das suas referências; o PERSONAGEM saiu "limpo mas
  genérico" (perdeu a sobrancelha e o sorriso do Bibopzi). É uma amostra honesta de até
  onde o desenho por código vai sem artista.

Contexto que você precisa saber:
- O que as suas 10 referências têm em comum (observação nossa): nada é forma "padrão do
  programa" (plano liso, cubo, cone); uma linguagem de luz repetida (contorno + 2 tons, ou
  luz suave com material); personagem com pose e expressão; fundo menos saturado que os
  bonecos; botões e painéis com volume e dourado; número e brilho em todo prêmio; e telas de
  coleção onde a arte fica grande. Duas delas (corrida de multidão) são 3D: o problema não
  é ser 3D, é a falta de acabamento e de mão de artista.
- O jogo hoje (capturas reais): o Bibopzi é o que temos mais perto do padrão. O que derruba:
  pista e chão lisos, árvores de cone, torres de caixas, contorno só no líder, botões de cor
  chapada, menu sem personagem e vitória sem "encaixe". Ou seja: o maior buraco é CENÁRIO,
  VILÃO e BOTÕES, não o personagem.
- Histórico que pesa (fato): em 2026-11-25 você já tinha dito "não quero esse visual low
  poly". A resposta foi a série "vinil premium" (D36), toda feita por scripts nossos, sem
  artista. É essa série que você acabou de achar "low cost". Esta seria a segunda tentativa
  feita só em casa.
- Quem produz a arte hoje: scripts nossos (Blender e Python). Você proibiu arte gerada por
  IA até reabrir o assunto (D37, 2026-11-25). Não há orçamento aprovado.
- O que já existe: o Bibopzi em 3 níveis de detalhe, pinturas e chapéus (D39), líder e
  provador (D40), 4 mundos de dia e chefes com rosto (D41), e a medição no celular de
  teste (OPPO) com 300 bonecos dentro do limite.
- Preços pesquisados em 2026-12-02 estão dentro de cada opção, em dólar, sem IVA e sem
  conversão. As contas de "entregas" são inferência nossa (1 entrega ≈ 1 sessão de
  trabalho com medição no celular).
- Apelo a crianças (risco já registrado, R8): quanto mais fofo e colorido, maior a chance
  de a loja do Google ler o jogo como infantil, o que traz regras mais duras de anúncio e de
  dados. Vale para todas as letras; a defesa é atitude de adolescente/adulto no personagem
  e na vitrine.

Opções:
A) Tudo feito em casa, em 2D onde dá — botões, painéis, ícones e efeitos desenhados por
   código (como no estilo-regras.jpg); os personagens viram "figurinhas": o Blender
   fotografa os modelos que já temos, já com contorno e sombra em 2 tons, e a figurinha é
   usada no jogo, no menu, na loja e em vídeo. Pista e cenário continuam 3D, ganhando
   contorno e textura simples.
   + Custo zero, respeita a D37, e as mesmas imagens servem a outros jogos e vídeos.
   + Os botões e painéis por código já chegam perto das referências.
   - Riscos: é a mesma receita (script sem artista) que já falhou uma vez; o personagem
     tende a sair "limpo mas genérico" (chance: alta; impacto: alto). Na corrida a câmera
     fica atrás: a figurinha mostra as costas e a "atitude" some onde mais se joga (chance:
     alta; impacto: médio). O cenário, que é o maior buraco, continua 3D caseiro (chance:
     alta; impacto: alto). A "foto do Blender" ainda não foi testada (o esboço é desenho à
     mão em código). 300 figurinhas transparentes sobrepostas podem pesar na placa de vídeo
     em vez de aliviar (chance: média; impacto: médio; medir no celular).
   Custo: 0 € ; fatia-alvo ~2–3 entregas; jogo inteiro ~7–9. Voltar atrás: sim, o 3D
   atual fica guardado.
B) 3D com acabamento + peças compradas prontas — tudo continua 3D; todo objeto ganha
   contorno, chanfro, textura e sombra de contato; e compramos na loja da Unity um kit de
   botões/painéis e um pacote de cenário para não desenhar tudo do zero.
   + Ataca direto o cenário e os botões; aproveita tudo que existe; linha das suas
     referências 9 e 10.
   - Riscos: peça comprada é usada por outros jogos (cara de "jogo de pacote") e não combina
     sozinha com o Bibopzi (chance: alta; impacto: médio). Arquivo comprado não pode ir
     para repositório público, e se a licença vale para vários jogos do estúdio não
     conseguimos confirmar: ler a licença de cada pacote antes de pagar (não verificado).
     Sem artista, o nível das refs. 9–10 é improvável (chance: alta; impacto: alto).
   Custo: kit de botões US$ 20–40, ou US$ 90 o pacote com 3 kits (assetstore.unity.com,
   Layer Lab "GUI Pro"); pacotes 3D de robôs/cenário US$ 5–15 cada (mesma loja); total
   provável US$ 50–150. ~8–10 entregas. Voltar atrás: o dinheiro não; o resto sim.
C) Um ilustrador humano define o padrão, nós replicamos — pagar uma vez por uma "folha de
   estilo": o Bibopzi, o vilão, 1 tela de menu, 1 de corrida e o jogo de botões. Os nossos
   scripts replicam o resto seguindo a folha. Dá para começar pequeno: só a folha do
   personagem e do vilão.
   + É o único caminho que traz olho de artista (pose, expressão, traço), que é o que as
     suas referências 1 a 8 têm e os nossos scripts não.
   + Desenho feito por pessoa, com contrato de cessão, é nosso por direito de autor: mais
     seguro para registrar marca e para um motor que vai repetir os personagens.
   - Riscos: pagar e não gostar (chance: média; impacto: médio) — começar pela folha
     pequena e ver o portfólio antes. Contrato de cessão mal feito (chance: baixa; impacto:
     alto) — exigir cessão total por escrito. Os scripts não conseguirem replicar o traço
     do artista no resto do jogo (chance: média; impacto: alto) — pedir a folha já em
     peças separadas e vetoriais (desenho que aumenta sem borrar).
   Custo (inferência nossa a partir de anúncios de US$ 25–35 por hora no upwork.com): folha
   pequena (personagem + vilão), 10–20 horas ≈ US$ 250–700; folha completa, 60–120 horas ≈
   US$ 1.500–4.200. Orçamento de verdade só pedindo a 2 ou 3 ilustradores. Mais ~6–8
   entregas nossas para aplicar. Voltar atrás: o dinheiro não.
D) Arte gerada por IA, limpa por nós (exige você revogar a D37) — gerar personagens,
   cenário e botões por IA e ajustar por script.
   + Maior salto de "encanto" por euro; rápido para testar estilos.
   - Riscos: na União Europeia, imagem feita só por IA tende a não ter direito de autor
     (resolução do Parlamento Europeu de março de 2026, segundo resumo do escritório Jones
     Day; texto oficial não lido por nós): outro estúdio poderia copiar o personagem
     (chance: média; impacto: alto para um motor de marca); nome e logotipo continuam
     registráveis. Manter o MESMO personagem em dezenas de imagens é o ponto fraco da IA
     (chance: alta; impacto: médio). Parte do público rejeita "arte de IA" (chance: média;
     impacto: médio). Não achamos regra da loja do Google que obrigue a declarar arte de IA
     em jogo (não verificado a fundo).
   Custo: Midjourney US$ 10–120 por mês, planos pagos com uso comercial (resumos de
   terceiros; termos oficiais não lidos), ou os créditos vidIQ que você já tem. ~6–8
   entregas. Voltar atrás: com custo.
Descartada sem virar opção: pixel art moderna. Boa pixel art é desenho ponto a ponto (por
script sai pior que A), joga fora o Bibopzi que você aprovou e "treme" numa corrida 3D com
perspectiva. Se você quiser mesmo assim, responda "pixel".
Adiar: viável; custo de adiar = vilão, robô e história nascem no padrão reprovado.

Recomendação: A só como FATIA-ALVO (2–3 entregas, 0 €), e em paralelo o maestro prepara o
pedido de orçamento da folha pequena da opção C para você enviar a 2 ou 3 ilustradores
(pedir orçamento não custa nada). A fatia mostra em dias até onde chegamos sozinhos —
botões e painéis já ficam no padrão — e você decide o gasto com o personagem com a fatia
e os orçamentos na mão. Não recomendamos adotar A como padrão definitivo do estúdio agora.
Segunda opinião (fable): discordou do rascunho, que recomendava A como caminho do estúdio:
"não ataca o cenário, mostra as costas na corrida e o esboço não prova o personagem; é a
segunda tentativa caseira". Concorda com a fatia-alvo a 0 € e pediu orçamento do ilustrador
já, o assalto dentro da fatia e a opção de peças compradas — os três pontos entraram.
Se você não responder: nada de arte nova é feito; o jogo fica como está.

Responda: A, B, C ou D, ou "recomendada" (fatia-alvo + pedido de orçamento), ou letra +
ajuste, ou "explica melhor".
```

```text
DECISÃO D43 — Vilão robótico no lugar da torre com olhos, e vitória montando um robô gigante
(duas respostas curtas: 1 o vilão, 2 a montagem)

O que você está aprovando: (1) o inimigo do Stampeep deixa de ser "torre com olhos" e passa
a ser o vilão robótico <A, B ou C>; (2) na vitória, a multidão deixa de se empilhar e MONTA
um robô gigante — pernas, tronco, braços, cabeça — com as peças encaixando e o líder (com a
pintura e o chapéu comprados) entrando na cabine, no formato <X ou Y>. Nome de trabalho do
robô: "Mega Bibopzi". A palavra "megazord" nunca aparece no jogo nem na loja (é marca dos
Power Rangers).

Por que agora: são duas das suas três críticas de 2026-12-02. A escolha pode sair já e
alimenta a D44 (história); o desenho final espera a D42 (como a arte é produzida), que
também decide se vilão e robô serão modelos 3D ou figurinhas 2D.

Imagens (https://github.com/pesconi/runner-vs-tower/tree/main/docs/art/d42):
- vilao-conceitos.jpg — os 3 vilões, com o Bibopzi ao lado em escala
- megazord-montagem.jpg — hoje (captura real) × a montagem em 5 quadros
São esboços por código do maestro (sem IA), com acabamento desigual entre si: julgue a
IDEIA de cada um, não o capricho do desenho.

Contexto que você precisa saber:
- Hoje (fato): cada fase termina num assalto a uma torre parada, com barra de vida e
  defesas; a 10ª fase de cada mundo é um chefe. Na D41 os chefes ganharam olhos e
  sobrancelhas, mas continuam sendo prédios. São 4 mundos × 10 fases = 40 alvos.
- O assalto precisa de um alvo alto e parado para a multidão atingir (fato do código). Um
  vilão que é uma MÁQUINA GRANDE mantém o assalto; um vilão pequeno que corre exigiria
  refazer essa parte do jogo (inferência).
- Vitória hoje (fato, D40): os sobreviventes voam e formam uma pilha com a forma do
  Bibopzi; depois aparece o líder. Roda dentro do limite no celular de teste com 300 peças.
- Semelhança com personagens famosos é risco de verdade para nós (risco R2 do projeto):
  vale para o vilão e para o robô gigante, que tem de ser original — feito de Bibopzis, sem
  as cores, os animais e as poses da série de TV.
- Os nomes "Rei Sucata", "Dr. Engrenagem" e "Mega Bibopzi" são de trabalho; o jogo é em
  inglês e os nomes finais passam por busca de marca antes da loja.
- Robô contra robô, sem sangue, não deve mudar a classificação etária (inferência); vilão
  com cara de bravo ajuda a afastar a leitura "jogo de bebê" (risco R8).
- Contas de entregas são inferência nossa; trocar 40 alvos é o grosso do trabalho.

1) O vilão:
A) Rei Sucata — robô de ferro-velho sobre esteiras, olho vermelho único, garra de guindaste
   e coroa de parafusos. O ALVO do assalto passa a ser ele ou uma máquina dele: nas fases
   comuns, máquinas menores (uma família por mundo); no chefe, ele mesmo, maior e com um
   acessório do mundo.
   + É o único em que você ataca o próprio vilão, com rosto e corpo: responde direto a
     "torre com olhos". Um vilão só, fácil de pôr no ícone, na loja e nos vídeos.
   + Mantém o assalto como é.
   - Riscos: 40 fases contra "o mesmo robô" cansarem (chance: média; impacto: médio) — uma
     família de máquinas por mundo. Parecer "robô genérico" (chance: média; impacto:
     médio) — a coroa e os remendos são a assinatura; passa pela busca de semelhança.
   Custo: 0 € ; ~4–5 entregas. Voltar atrás: com custo.
B) Dr. Engrenagem — um primo malvado do Bibopzi (mesma forma, escuro, monóculo vermelho)
   que PILOTA as máquinas de dentro de uma cúpula de vidro; a torre vira o robô dele.
   + Vilão do mesmo "povo" do herói; é a menor mudança no jogo (a torre continua).
   - Riscos: vilão em forma de ovo pilotando máquinas numa cúpula lembra demais o Dr.
     Eggman, do Sonic (chance: alta; impacto: alto: risco de marca). Como a torre
     continua, pode seguir parecendo "torre com olhos", agora com um piloto minúsculo que
     some na tela (chance: alta; impacto: médio).
   Custo: 0 € ; ~3–4 entregas. Voltar atrás: com custo.
C) Mega Sombrio — o inimigo é um robô gigante cinza feito de Bibopzis capturados; vencer
   solta os capturados.
   + Liga com a história de resgate (D44) e faz espelho com o seu robô gigante.
   - Riscos: 40 fases contra o mesmo gigante gastam a surpresa (chance: alta; impacto:
     médio). Bonecos tristes presos pesam no clima "alegre" da D41 (chance: média; impacto:
     médio). É o mais caro de desenhar.
   Custo: 0 € ; ~5–6 entregas. Voltar atrás: com custo.

2) A montagem da vitória (vale com qualquer vilão; ~2–3 entregas, 0 €):
Os grupos viram peças — 2 pernas, tronco com emblema, 2 braços, cabeça com cabine — e cada
encaixe tem clarão, tremor curto e som. As peças mostram as carinhas dos Bibopzis (não
viram metal liso). Exército maior = robô maior e mais enfeitado; com poucos sobreviventes
monta-se um robô pequeno (nunca fica "faltando peça").
X) O robô dá o golpe final — a barra de vida do alvo chega ao fim, a multidão monta o robô
   e é ELE que derruba o vilão com um soco; depois, o cartão de resultado.
   + A montagem vira o clímax da fase, não um enfeite depois dela.
   - Riscos: mexe no fim do assalto (chance: média; impacto: médio; mais 1 entrega). Ver a
     mesma cena toda fase cansa (chance: alta; impacto: médio) — versão completa só na
     primeira vez e nos chefes; nas outras, 1,5 segundo, e sempre dá para pular com um toque.
Y) O robô só comemora — a montagem acontece depois da queda do alvo, no lugar da pilha.
   + Mais barata e sem mexer no assalto.
   - Riscos: continua sendo enfeite (chance: média; impacto: médio); mesmo cuidado de
     encurtar e pular.
Adiar: viável; as "torres com olhos" e a pilha ficam.

Recomendação: A + X — o Rei Sucata é o único que troca de verdade "prédio com olhos" por
"vilão que eu enfrento", e o golpe final dá ao robô gigante uma função. O Mega Sombrio (C)
fica anotado como ideia para um chefe final, a decidir depois, sem custo agora.
Segunda opinião (fable): discordou do rascunho, que recomendava B: "mantém a torre, esconde
o vilão e lembra o Dr. Eggman"; recomendou A e pediu a opção do golpe final — a ficha foi
mudada para A + X. Avisou também que eram duas decisões numa ficha: ficaram como duas
respostas curtas.
Se você não responder: vilão e vitória ficam como estão; nada é desenhado antes da D42.

Responda: letra do vilão + letra da montagem (ex.: "A X"), ou com ajuste, ou "explica
melhor".
```

```text
DECISÃO D44 — Por que o Bibopzi corre: o motivo e a meta do jogo

O que você está aprovando: o Stampeep ganha a premissa <A, B ou C> abaixo — um motivo de
1–2 frases que explica a corrida, os portões, o assalto, a recompensa, os 4 mundos e os
chefes — contado na tela por imagens (abertura de 3 quadros que dá para pular, objetos nas
fases, tela de resultado e mapa), sem texto longo.

Por que agora: é a sua terceira crítica de 2026-12-02 ("o objetivo tá fraco, por que ele tá
correndo?"). Usa o vilão da D43; o desenho final espera a D42.

Imagem (https://github.com/pesconi/runner-vs-tower/tree/main/docs/art/d42):
- premissas.jpg — as premissas A, B e C em 3 quadros cada (esboço por código, sem IA)

Contexto que você precisa saber:
- Hoje (fato): o jogo não conta nada. O subtítulo é "Storm the tower" e o documento de
  desenho do jogo só descreve a mecânica. O jogador corre, passa por portões que somam,
  multiplicam ou tiram bonecos, derruba uma torre e ganha moedas e estrelas. Meta de longo
  prazo hoje: completar 4 mundos × 10 fases e comprar pinturas e chapéus.
- "Objetivo fraco" pode ser duas coisas diferentes (leitura nossa da sua frase): falta de
  MOTIVO (por que corro?) e falta de META (o que eu construo com o que ganho?). Suas
  referências 9 e 10 mostram uma base em que o jogador gasta o que ganhou. As opções A e B
  resolvem o motivo; só a C mexe na meta de verdade.
- O que já existe e carrega o motivo sem muito código (fato): faixas "NEW:" no começo da
  fase, baú no resultado, mapa de mundos, líder com a roupa comprada e chefes por mundo.
- Texto do jogo é só em inglês: quanto menos texto, menos tradução depois.
- A e B não mexem em preços nem moedas. A C mexe: a tabela de preços que você aprovou
  (D19) teria de ser refeita e medida.

Opções:
A) Resgate — "O vilão levou os Bibopzis da fábrica para dentro das máquinas dele. Cada
   máquina derrubada solta a turma."
   Corrida = juntar quem escapou; portões = portais da fábrica (os bons chamam reforço, os
   ruins são armadilhas do vilão que sugam bonecos); assalto = quebrar a prisão; recompensa
   = os presos pulam para fora e o contador "resgatados" sobe; mundos = bairros que o vilão
   tomou; chefes = a prisão grande de cada bairro; meta = o total de resgatados.
   + Motivo que se entende em 3 segundos e termina feliz em toda fase (combina com a D41).
   + Cabe quase todo no que já existe.
   - Riscos: uma história por cima pode não mudar a sensação de "objetivo fraco" se a meta
     continuar a mesma (chance: média; impacto: alto) — por isso a C fica como passo
     seguinte. Contador que só sobe é meta fraca depois de alguns dias (chance: média;
     impacto: médio). Presos parecerem tristes (chance: baixa; impacto: baixo) — fazem
     careta, não choram.
   Custo: 0 € ; ~3 entregas. Voltar atrás: sim, custo baixo.
B) Partes do Mega Bibopzi — "O vilão desmontou o Mega Bibopzi e deu uma parte a cada chefe.
   Recupere as 4 e monte o robô."
   Cada mundo = 1 parte (pernas, tronco, braços, cabeça), guardada pelo chefe; as 9 fases
   antes dele enchem uma barra até o chefe; no menu, o robô aparece crescendo num hangar
   (a garagem do robô). O robô que a multidão monta em cada vitória (D43) é o "ensaio":
   feito de bonecos, some no fim da fase; o do hangar é o de verdade.
   + Põe um objeto de desejo no menu e uma barra de progresso clara (ex.: 3/4).
   - Riscos: o robô fica pronto no mundo 4 e a meta acaba (chance: alta; impacto: médio).
     É meta só de olhar, não de gastar (chance: média; impacto: médio). "Ensaio" × "de
     verdade" pode confundir (chance: média; impacto: baixo). O hangar é tela nova.
   Custo: 0 € ; ~4 entregas. Voltar atrás: com custo.
C) Resgate + reconstruir a fábrica (meta de verdade) — a história da A, e as moedas passam
   a servir também para reconstruir a fábrica dos Bibopzis, ala por ala, numa tela própria
   (como a "base" das suas referências 9 e 10). Cada ala pronta dá uma vantagem pequena ou
   um enfeite.
   + É a única que responde "o que eu construo com o que ganho".
   - Riscos: mexe na economia aprovada (D19): preços e ritmo de moedas refeitos e medidos
     (chance: alta; impacto: alto). É a mais cara e chega antes de existir o padrão de arte
     (D42): a tela da fábrica nasceria no visual reprovado (chance: alta; impacto: médio).
   Custo: 0 € ; ~7–9 entregas. Voltar atrás: com custo alto (mexe no jogo salvo).
Adiar: viável; o jogo segue sem motivo, que é a crítica.

Recomendação: A agora (3 entregas, quase tudo com o que já existe). A meta de verdade
(fábrica da C, ou o hangar da B) vira ficha própria depois da D42, quando houver padrão de
arte para a tela nova e depois de você jogar o resgate e dizer se o "objetivo fraco" sumiu.
Segunda opinião (fable): discordou em parte do rascunho, que recomendava resgate + hangar
juntos em 5 entregas: "aprovar só o resgate agora; o hangar só com meta de verdade". Apontou
que "objetivo fraco" pode ser falta de meta e não de história — entrou no contexto e virou
a opção C — e duas incoerências (quantas peças; por que montar o robô se ele foi
desmontado), corrigidas na B. A opção "devolver a cor ao parque" saiu: fases cinzas iam
contra a D41 e ela não explicava portões nem robô.
Se você não responder: o jogo fica sem história; nada é escrito na tela.

Responda: A, B ou C, ou letra + ajuste, ou "explica melhor".
```

### Ficha D39 — Skins da loja no universo do Bibopzi (sessão universo-bibopzi, 2026-11-29; não bloqueia nenhuma entrega)

Imagens: `docs/art/universo-bibopzi/conceitos-pinturas.jpg`, `conceitos-acessorios.jpg`, `conceitos-familia.jpg` e
`conceitos-todos.jpg` (renders do Bibopzi do jogo no Blender; refazer: `Tools/art/bibopzi_skin_concepts.py` e
`Tools/art/bibopzi_skin_sheet.py`). Os renders de acessórios ainda mostram ASTRO, DJ e BUILDER, cortados na ficha.

```text
DECISÃO D39 — Skins da loja no universo do Bibopzi

O que você está aprovando: a loja passa a vender só variações do Bibopzi. A aba SKINS vira PINTURAS de vinil (corpo e
peças em 2 cores, barriga clara; a COR DO MUNDO continua grátis) e a aba SHAPES vira ACESSÓRIOS (o mesmo robô com uma
peça na cabeça), combináveis (1 pintura + 1 acessório). As formas antigas (BALL, CHICK, BUNNY, FROGGY, PENGUIN) saem da
loja. Entra em etapas: primeiro as 6 pinturas e 3 acessórios (CHEF BOP, HELI BOP, FIREBOP), medidos no celular; outros
acessórios depois, cada um com o seu teste. Nomes e preços são ponto de partida, trocáveis depois sem mexer em código.

Por que agora: você pediu ("as outras skins que temos hoje na loja não conversam com o personagem principal"). Sem a
escolha, nada novo é modelado; só a parte do líder (maior, com contorno, sem coroa) segue e já está pronta. Não trava
nenhuma entrega do plano.

Contexto que você precisa saber:
- Hoje (fato, código e telas atuais): SKINS = só a cor do exército (COR DO MUNDO grátis + 8 cores pagas, de CORAL 150 a
  BUBBLEGUM 2.500 moedas; decisões D19/D26). SHAPES = a forma das unidades (BIBOPZI e BALL grátis; CHICK 300, BUNNY 1.000,
  FROGGY 1.600, PENGUIN 2.400; D31/D32). As formas antigas são bichinhos simples de antes do Bibopzi e do visual de vinil:
  é isso que "não conversa".
- As imagens são renders do Bibopzi real do jogo (o modelo do líder, com o rosto do jogo) com pintura e peças de
  conceito. Não são a arte final: a escolhida é modelada nos três níveis do jogo (líder, multidão, reserva).
- Pinturas: hoje cada skin é UMA cor (só o corpo); pintar também as peças (mola, mãos, pés, engrenagem) pede marcar essas
  peças no modelo e guardar 2 cores por skin. É trabalho de código (1 entrega), mas não pesa no celular: continua sendo
  cor, sem desenho a mais (inferência nossa, confirmada no gate 3x = teste de desempenho no OPPO).
- Acessórios: a unidade da multidão tem 1.028 triângulos, o teto é 1.200 (fato, dados do modelo). O chapéu precisa caber
  nessa folga de ~170, por isso os chapéus SUBSTITUEM a mola (que é marca do personagem: a hélice do HELI BOP sai da cabeça
  no lugar dela). Cada acessório = 3 modelos (líder, multidão, reserva) + gate 3x.
- Cortados pela revisão: ASTRO (bolha transparente em 300 unidades pesa e some de longe), DJ (arco fino, quase invisível
  pela câmera de trás) e BUILDER (mesma silhueta do FIREBOP). Das cores, troquei GALAXY (escura, apagava o rosto à noite),
  CHROME (lia como cinza) e LAVA (confundia com o portão vermelho) por GRAPE, SORBET e BUBBLE POP.
- Perde-se o pulo próprio de cada bicho (o pintinho bica, o coelho pula alto); os acessórios pulam como o Bibopzi.
- Economia: as formas somavam 5.300 moedas; os 3 acessórios iniciais a 300 · 1.000 · 1.600 somam 2.900 e as 6 pinturas
  ficam com os preços das cores de hoje (150 · 300 · 500 · 800 · 1.200 · 1.600). O tempo para comprar tudo (D32: ~55–56
  min) cai um pouco; a tabela de economia é refeita na entrega.
- Jogadores: o jogo ainda está só em teste (sua frase de 2026-11-25), então tirar formas não afeta ninguém de fora; o save
  migra quem usava outra forma para o BIBOPZI e devolve as moedas gastas nela.
- Nada pago: Blender e scripts próprios; nada gerado por IA (D37 = C segue).

Opções:
A) Só pinturas — SKINS vira 6 pinturas (MINT CHIP, BLUEPRINT, GRAPE, SORBET, BANANA, BUBBLE POP) + COR DO MUNDO; SHAPES sai.
   + 1 entrega, zero risco de desempenho, o personagem sempre igual.
   - Riscos: a multidão só muda de cor, nada de silhueta nova (chance média; impacto médio na vontade de comprar).
   Custo: ~1 entrega. Dá para voltar atrás? sim, fácil.
B) Pinturas + 3 acessórios, em etapas (recomendada) — A, e SHAPES vira ACESSÓRIOS com CHEF BOP, HELI BOP e FIREBOP;
   mais acessórios depois, um por vez, se o celular aguentar.
   + Silhueta nova que se lê de longe, tudo do mesmo robô; risco de desempenho medido peça a peça.
   - Riscos: chapéu tira a mola de vista (chance alta; impacto baixo; a hélice e a crista ocupam o lugar dela); acessório
     não caber nos 1.200 triângulos (chance baixa; impacto médio; simplificar a peça na multidão).
   Custo: ~2–3 entregas. Dá para voltar atrás? sim, peça a peça.
C) Tudo de uma vez — B com os 6 acessórios e a família de corpos (BIBOLAO alto, BIBOLINHA redondo).
   + Mais variedade já.
   - Riscos: os 3 acessórios cortados têm os problemas acima; corpos novos diluem a cara do personagem (chance média;
     impacto alto) e multiplicam o trabalho (cada corpo refaz rosto, mola e encaixe de cada peça).
   Custo: ~5 entregas. Dá para voltar atrás? com custo.
D) Adiar — loja como está.
   + Nada a fazer agora. - O problema que você apontou continua. Custo: zero.

Recomendação: B — dá o "universo" sem perder o rosto do Bibopzi: as pinturas cobrem a vontade de cor e os acessórios
trocam a silhueta, entrando um por vez com o teste de desempenho. A família fica para depois do lançamento, se os dados
mostrarem que a loja de visual vende.
Segunda opinião (fable): concorda com ressalva — B responde ao pedido sem diluir o personagem, mas deve entrar em etapas
(pinturas + 3 acessórios), com o número de triângulos certo (1.028) e o custo de código e de economia declarados (feito
nesta versão da ficha; a revisão também pediu cortar ASTRO, DJ e BUILDER e trocar 3 cores, feito).
Se você não responder: a loja fica como está; o líder maior com contorno já vai no APK.

Responda: A, B, C ou D, ou a letra + ajuste (por exemplo "B, troque FIREBOP por ASTRO", "B com outros nomes"), ou
"explica melhor".
```

### Ficha D41.5c — Novidade a cada fase: quais novidades e quantas (sessão direção-de-arte, 2026-12-01; **decidido em 2026-12-02: C** — usuário: "C, recomendada")

```text
DECISÃO D41.5c — Novidade a cada fase: quais novidades e quantas

O que você está aprovando: o que cada uma das 40 fases traz de novo e quanta coisa nova
(código) entra para isso. É a parte C da D41.5 (A, baú; B, chefe engraçado: feitas).

Por que agora: você pediu A, depois B, depois C. A C é conteúdo para 40 fases, e "quais
novidades" é escolha de produto.

Contexto que você precisa saber (o que já existe, lido das fases):
- 5 armadilhas (tronco, serra, martelo, buraco, rolo), 4 defesas (muro, canhão, varredor,
  escudo), 2 a 3 torres por mundo e 1 chefe por mundo com regra própria.
- Hoje só 15 das 40 fases têm algo novo de verdade (mundo 1: fases 1, 2, 3, 5 e o chefe;
  mundo 2: 1, 2, 3 e o chefe; mundos 3 e 4: 1, 2 e o chefe). As fases 6 a 9 do mundo 1 e
  3/4 a 9 dos outros só embaralham, com números maiores. As armadilhas estreiam espalhadas
  (tronco e martelo no mundo 1, serra no 2, buraco no 3, rolo no 4).
- O aviso "o que vem aí" (D41.5a) só anuncia novidade real, então ele fica mudo nessas fases.

Opções:
A) Só reorganizar o que existe — espalhar melhor as estreias (uma por vez, com faixa
   "NOVO: O MARTELO!") para cobrir as fases vazias. Só há ~8 coisas novas para o mundo 1
   inteiro, então nem o mundo 1 fecha "uma por fase". ~15–18 estreias em 40. Custo: 1 entrega
   (dados + faixa). Risco: os mundos 2 a 4 continuam repetitivos.
B) Reviravoltas engraçadas — 8 regras curtas novas, uma por fase a cada 2 fases nos mundos
   2 a 4 (ex.: exército gigante e lento, exército miniatura e rápido, portões espelhados,
   vento que empurra de faixa, chuva de moedas, torre que pula de lugar, "tudo ×2 por 5 s",
   piso escorregadio). ~25 estreias em 40 fases. Custo: 3 entregas (cada regra é código e
   teste). Risco: médio (equilíbrio da economia; desempenho no OPPO, que entra no gate).
C) A + metade de B — estreias espalhadas (A) e 4 reviravoltas novas que tapam as fases
   vazias; pelo menos uma estreia já no meio do mundo 1 (fases 6–9), porque quem larga cedo
   nunca vê o mundo 2. ~22 estreias. Custo: 2 entregas. Risco: baixo/médio.
D) Nada por enquanto — primeiro jogue A e B e diga se ainda sente falta.

Recomendação: C — dá novidade em metade das fases pelo menor custo, ensina o mundo 1 com
calma e deixa B crescer depois se as 4 primeiras reviravoltas agradarem.
Segunda opinião (fable): concorda com ressalva — C é a certa; corrigiu os números desta ficha
(15 fases com novidade, não 12; o mundo 1 mostra só 2 das 5 armadilhas) e pediu que uma
reviravolta estreie no mundo 1, onde estão os jogadores que largam cedo. Já corrigido aqui.
Se você não responder: nada muda; o maestro espera.

Responda: A, B, C ou D (e, se quiser, quais reviravoltas da lista de B).
```

### Ficha D41.5 — "Quero jogar mais uma": o que puxa para a próxima fase (sessão direção-de-arte, 2026-12-01; **decidido em 2026-12-01: A, depois B, depois C** — usuário: "Quero a Letra A depois B depois C")

```text
DECISÃO D41.5 — "Quero jogar mais uma": o que puxa para a próxima fase

O que você está aprovando: qual "isca" entra primeiro no fim de cada fase, para dar vontade
de jogar a seguinte. Implementação depois da sua escolha, em entrega pequena, com teste no OPPO.

Por que agora: você disse que não jogaria mais que a 1ª fase. Música (mantida), movimento
(D41.1) e cenário de dia (D41.3) atacam o "desagradável"; esta ficha ataca o "não tem motivo
para seguir".

Contexto que você precisa saber:
- Hoje, no fim da fase: moedas, estrelas, botão "próxima"/"de novo", presente diário, dobrar
  moedas com anúncio. Cada mundo tem 10 fases e 1 chefe; a loja tem melhorias, elites, pinturas
  e chapéus. Não há nada que diga "o que vem a seguir" nem surpresa no caminho.
- Regras do estúdio: sem energia, sem espera forçada, sem servidor, nada pago para nós, nada de
  IA (D37 = C), anúncio só por escolha do jogador. Missões diárias e eventos estão fora do
  escopo até você reabrir (GDD 8).

Opções:
A) Baú + "o que vem aí" — o primeiro baú abre já na vitória da fase 1; depois, 3 bolinhas no
   cartão de resultado enchem e a cada 3 vitórias abre outro, com surpresa (moedas, um
   chapéu/pintura de graça por uma fase, ou uma elite emprestada). Embaixo, um aviso da próxima
   novidade REAL do jogo ("Daqui a 2 fases: o primeiro obstáculo!", "Fase 10: o chefe!"),
   tirada do que já existe (obstáculos, torres, chefe, elites), nunca prometendo o que não há.
   Custo: ~1 entrega (dados, cartão, um campo novo no save, um baú simples feito por código e
   sua animação de abrir). Risco: baixo; se o baú der moeda demais, a economia acelera (ajuste
   em dados). Limite: é um incentivo "de fora"; não conserta uma fase sem graça.
B) Chefe engraçado — cada chefe ganha rosto e reações (olha assustado, treme, cai de forma
   cômica), e a vitória contra ele dá um troféu na tela de mundos. Custo: ~2 entregas (arte e
   animação). Risco: médio (arte nova; pode ficar "fofo demais" para a Play, R8).
C) Novidade a cada fase — cada fase mostra um elemento novo (portão estranho, obstáculo
   engraçado, torre de formato diferente). Custo: alto (conteúdo para 40 fases). Risco: médio.
D) Nenhuma agora — primeiro jogue com o dia novo e diga se ainda falta motivo (a vontade de
   parar pode ter vindo só do visual "desagradável", e isso ainda não foi separado).

Recomendação: A primeiro — é a mais barata, mexe só no fim da fase (onde se decide "mais uma"),
não precisa de arte nova e combina surpresa com curiosidade. B pode vir depois, como segundo
passo, se o chefe parecer sem graça.
Segunda opinião (fable): concorda com ressalva — A é barata e no lugar certo, mas o aviso só
funciona se a próxima novidade for real, e o primeiro baú precisa vir na fase 1 (quem larga na
1 nunca veria o da 3); lembrou que o baú é arte nova (simples, por código) e que D é razoável
porque o "sem motivo" ainda não foi separado do visual. Tudo isso já entrou nesta versão.
Se você não responder: nada muda; o maestro espera você jogar o dia novo.

Responda: A, B, C ou D (ou "A e depois B").
```

### Ficha D41.3 — Personagem e cenário: qual "dia" o jogo ganha (sessão direção-de-arte, 2026-11-30; **decidido em 2026-11-30: A, parque de manhã** — usuário: "A, parque de manhã")

```text
DECISÃO D41.3 — Personagem e cenário: qual "dia" o jogo ganha

O que você está aprovando: o mundo 1 troca a noite azul-escura por um dos três "dias" abaixo
(céu, chão, pista, árvores, pedras, cores da torre e a cor do exército); os mundos 2 a 4 depois
ganham dias irmãos, cada um com seu clima. O Bibopzi continua o mesmo boneco; muda a cor dele
e a das "peças" (mãos, pés, mola), que hoje podem sair marrons e sujas.

Por que agora: é o passo 3 da virada para "engraçado e alegre" (D41 = A). A música ficou como
está (D41.2).

Contexto que você precisa saber:
- Imagem lado a lado: docs/art/d41/personagem-cenario.jpg (também no chat). Da esquerda para a
  direita: ATUAL, A, B, C. Em cima, a abertura com o líder; embaixo, a corrida 1 s depois. São
  capturas do jogo de verdade, só trocando as cores (nenhuma arte nova).
- Regras da Play (lidas hoje nas páginas oficiais de público-alvo e de Famílias): o que pesa é
  sobretudo o MARKETING da loja (ícone, capturas, vídeo, texto). Animação "infantil" ou
  personagens "jovens" nas imagens da loja podem fazer a Play recusar um app que não é para
  crianças; aí as saídas são tirar esses elementos ou virar app infantil (política de Famílias:
  só anúncios certificados, sem anúncio personalizado, sem ID de publicidade). Estilo de desenho
  sozinho não decide, mas conta. Cores fortes, tom bobo e personagem engraçado aparecem nas
  listas de "combina com 6–8 anos"; para 13–15 combinam humor e mecânica mais elaborados.
  A faixa 13–15 "pode contar como criança em alguns países".
- Consequência prática: o jogo pode ficar alegre por dentro; a vitrine da loja (RT-9) precisa ser
  pensada para adolescentes e adultos (humor, desafio, multidão enorme, nada de "bebê"). Isso já
  está no R8.

Opções:
A) Parque de manhã — céu azul, grama verde, pinheiros verdes, exército rosa com peças amarelas.
   O mais "Supercell/Nintendo": limpo, alegre, contraste forte. Risco Play: médio (igual a hoje).
B) Algodão-doce — céu rosa, chão menta, exército azul com peças brancas. O mais fofo; peças
   brancas somem um pouco no chão claro; é o que mais puxa para "infantil". Risco Play: maior.
C) Tarde dourada — céu laranja, grama limão, exército azul-piscina com peças laranja. Quente e
   animado, um pouco "verão". Risco Play: médio.
D) Nenhuma — diga o que faltou (outra cor de céu? outro exército?) e vem outra rodada; ou
   misture ("A com o exército de C").
   Volta atrás é barata (são só cores num arquivo); custo: 1 entrega pequena + teste no celular.

Recomendação: A — é o mais claro e legível na corrida, o que menos puxa para "bebê" (bom para a
Play) e o mais parecido com as suas referências (Supercell, Nintendo, Pixar). As árvores seguem
pinheiros; árvores redondas seriam arte nova e podem vir depois.
Segunda opinião: dispensada — escolha de gosto, só cores, sem custo nem risco novo além do R8 já
registrado.
Se você não responder: nada muda no jogo; o maestro prepara a ficha da D41.5 ("quero jogar mais
uma").

Responda: A, B, C ou D (ou uma mistura, por exemplo "A com o exército de C").
```

### Ficha D41.2 — Qual música alegre fica no jogo (sessão direção-de-arte, 2026-11-30; **decidido em 2026-11-30: manter a música atual** — usuário: "Deixe como está, prossiga pra próxima fase"; nenhuma das 3 opções entra)

```text
DECISÃO D41.2 — Qual música alegre fica no jogo

O que você está aprovando: a música da corrida e do assalto do mundo 1 passa a ser a opção escolhida (A, B ou C);
o mesmo estilo depois vai para o menu e para os mundos 2 a 4 (cada mundo com sua variação), e os sons que você
marcar como macabros são refeitos no mesmo espírito.

Por que agora: você achou a música atual macabra; é o passo 2 da virada de arte (D41).

Contexto que você precisa saber:
- Prováveis causas do "macabro" (inferência nossa; o assistente não ouve): a melodia do menu e a da corrida são
  dobradas por um sino com harmônicos "tortos" (o som de caixinha de música assombrada), numa sala com eco; o
  arpejo da corrida toca uma nota de tensão (sétima menor) por cima de acordes alegres; tudo é seno puro, sem
  timbre de instrumento quente; e cada fase abre com uma corda de brinquedo cujos tiques vão desacelerando.
- As 3 opções: só timbres "afinados" (sem o sino), tom maior, ritmo saltitante, pouco eco, um toque cômico em
  cada, e o mesmo motivo de 4 notas do jogo. Mesmo volume nas três, para nenhuma ganhar por ser mais alta.
- Tudo feito por nós, por código (nada pago, nada de IA, nada de terceiros: D37 = C). Arquivos e página de
  escuta em docs/audio/d41/ (também enviados no chat).

Opções:
A) Ukulele e assobio — 118 BPM com balanço, palmas. Leve e sorridente.
B) Fanfarra de desenho — 128 BPM, tuba "um-pá", marimba, apito de êmbolo no fim. Bobo e animado.
C) 8-bit fofo — 140 BPM, som de videogame antigo. Rápido e brincalhão.
D) Nenhuma — diga do que sentiu falta (mais calma? mais rápida? outro instrumento?) e vem outra rodada.
   Risco de todas: enjoar em fases longas (chance média; impacto médio) → cada mundo ganha variação; volta
   atrás é fácil (é só trocar o arquivo).

Diga também quais sons ATUAIS te incomodam: menu, corrida, chave de corda, vitória, chegada.

Recomendação: B — é a que mais casa com "engraçado/bobo" (tuba e apito de desenho animado) e com a
fanfarra da vitória; A é a segunda, mais suave. Mas é gosto: escolha ouvindo.
Segunda opinião: dispensada — escolha de gosto, sem custo nem risco de produto; um revisor também não ouve.
Se você não responder: nada muda no jogo; o maestro segue preparando a D41.3 (personagem + cenário) até a
parte que também pede sua escolha.

Responda: A, B, C ou D, e quais sons atuais incomodam.
```

### Ficha D41 — Virar a direção de arte para "engraçado e alegre" (sessão direção-de-arte, 2026-11-30; **decidido em 2026-11-30: A** pelo usuário; não bloqueia nenhuma entrega)

```text
DECISÃO D41 — Virar a direção de arte para "engraçado e alegre"

O que você está aprovando: o Stampeep troca a direção "adulta/escura" herdada do Wild Pack por uma direção
engraçada, boba e alegre, "para adolescentes e adultos, que criança também pode ver". Isso revoga a seção 2
do GDD ("direção adulta, paleta escura, sem bichinhos fofos, sem olhos enormes nem sorrisos") e a mitigação
do risco R8; os dois são reescritos junto com a decisão. A virada vem em 5 entregas pequenas, e cada uma
termina com você jogando no celular e respondendo "jogaria a fase 2? sim/não" antes da seguinte:
(1) movimento: dança calma, pulo mais baixo e lento, mãos/pés da montagem da vitória sem "bolinhas marrons";
(2) música: descobrir qual faixa soou macabra e trazer 3 versões alegres (timbre e instrumentos, não só tom
maior) para você escolher; (3) personagem + cenário juntos: 2–3 combinações (robô de verdade x bichinho, com
céu de dia) em capturas lado a lado, depois de checar as regras da Play; (4) se ainda parecer bola, mudar a
forma do andar no motor compartilhado; (5) só depois, o "quero jogar mais uma" (surpresas a cada poucas fases).

Por que agora: você jogou o APK da D40, achou a arte macabra e o jogo cansativo depois da fase 1; fazer mais
conteúdo nessa arte é trabalho jogado fora. Nada técnico está travado, mas é a prioridade.

Contexto que você precisa saber:
- GDD seção 2 hoje: 13+, "direção adulta, paleta escura/quente, sem bichinhos fofos" (adultização do Wild
  Pack) [fato: docs/gdd.md]. O Bibopzi (D39) já é fofo; o céu é azul-marinho e as árvores verde-petróleo
  (pista e torre já são claras) [fato: docs/art/d40/abertura.jpg]. Fofo em cenário escuro dá
  "brinquedo assombrado" [inferência nossa].
- Música: 100% gerada por código. O mundo 1 está em dó MAIOR, 124 BPM, com sino; os mundos 2 e 4 estão em
  menor, e o 4 usa onda quadrada a 140 BPM [fato: Tools/audio/stampeep_toy_audio.py]. Como você só jogou a
  fase 1, o "macabro" deve vir do timbre (sino/caixinha de música metálica) ou das faixas de menu/vitória,
  não do tom [inferência nossa + segunda opinião]. Ninguém ouviu e aprovou antes de entrar.
- Movimento: o pulo é um |seno| a ~2,5 quiques/s com achatamento de borracha, ou seja, uma bola. A dança da
  vitória gira 4 vezes por segundo e balança 8 (uma dança alegre fica em 1–2) e nem acompanha o pulo,
  porque a conta usa π (pi) onde não devia [fato: CrowdLeader.cs, Catalog.asset Frequency 8].
- Velocidade, altura e achatamento do pulo são dados do jogo (barato). Mudar a forma do andar é código do
  motor compartilhado (studiokit), que também roda no Wild Pack, então pede mais cuidado [fato].
- Na montagem da vitória, as mãos e os pés marrons de até 300 robozinhos voam soltos e parecem bolinhas de
  sujeira [fato: docs/art/d40/vitoria-montagem.jpg].
- Suas respostas: sensação engraçada/boba; todas as idades; robô ou bichinho "o que ficar bonito"; gosta de
  Supercell, Nintendo/Animal Crossing, Pixar e runners casuais. Usamos só princípios (cor clara e saturada,
  formas redondas, exagero cômico, música animada), nunca marca ou visual de ninguém.
- Play (risco R8): visual fofo + bichinho + cores claras é exatamente o que a Play considera "atrair
  crianças", mesmo com o app declarado 13+. Se ela reclassificar, entra a política de Famílias (só SDKs de
  anúncio certificados, sem ID de publicidade) e, sendo empresa portuguesa, consentimento de menores no
  RGPD. Isso mexe no AdMob e no Firebase já decididos (D4, D7, D21). Chance média; impacto ALTO.
  Mitigação: checar as regras antes do passo 3; humor e ficha da loja voltados a adolescentes/adultos;
  revisar ícone e ficha antes da loja.
- Custo em dinheiro: zero (tudo feito por nós, nada pago). Cada entrega passa o gate 3x no OPPO. Prazo:
  sem promessa; uma entrega de cada vez.

Opções:
A) Virada completa nos 5 passos acima, começando pelo movimento
   + ataca as 4 queixas; você julga cada passo jogando
   - Riscos: Play ver o app como infantil (chance média; impacto alto) → checagem antes do passo 3;
     refazer capturas da loja (chance alta; impacto baixo)
   Custo: ~5 entregas pequenas. Dá para voltar atrás? sim (cor e música são dados)
B) Só o conserto barato: passos 1 e 2 + céu de dia, sem mexer no personagem nem no "mais uma"
   + mais rápido
   - Riscos: o personagem continuar sem encantar (chance média; impacto médio)
   Custo: ~3 entregas. Dá para voltar atrás? sim
C) Usar material CC0 de terceiros (gratuito, uso livre) só para cenário e música, mantendo o Bibopzi nosso
   + pode soar e parecer mais profissional
   - Riscos: estilos misturados (chance média; impacto médio); achar material bom leva tempo
   Custo: zero em dinheiro. Dá para voltar atrás? sim
D) Adiar: seguir como está
   - Riscos: você já disse que não jogaria além da fase 1; o desânimo cresce (chance alta; impacto alto)

Recomendação: A. O movimento é barato e dá alívio imediato; música e cor dão o maior ganho de sensação por
hora de trabalho; o personagem você escolhe vendo, como pediu. C pode entrar dentro do passo 2 ou 3 se as
nossas opções não agradarem.
Segunda opinião (fable): concorda com A, com ajustes já incorporados: o mundo 1 já está em tom maior, então
o macabro deve ser timbre ou outra faixa; o risco Play é alto e a decisão revoga o GDD 2/R8; personagem e
cenário juntos; mudar a forma do andar é trabalho do kit; aceite por "jogaria a fase 2?".
Se você não responder: nenhuma arte nova é feita; a correção do crash da vitória segue.

Responda: A, ou A + ajuste, ou "explica melhor".
```

### Ficha D40 — Dar destaque às skins e ao líder (sessão destaque-crowd, 2026-11-29; não bloqueia nenhuma entrega)

Imagens em `docs/art/destaque-crowd/` (refazer: `python -X utf8 Tools/art/destaque_crowd.py`): `camera-perto.jpg`
(captura real × recorte 1,45x da mesma captura), `merge-montagem.jpg` (captura real × MONTAGEM de 3 Bibopzões) e
`vitrine-resultado.jpg` (tela de vitória real × MONTAGEM com o líder CHEF BOP acima do cartão). As montagens não são
capturas do jogo: mostram a ideia, não a arte final.

```text
DECISÃO D40 — Como dar destaque às skins e ao líder

O que você está aprovando: as skins e o líder ganham palco sem mudar a conta da corrida: (1) na corrida, o líder cresce
por patamar junto com o exército (hoje 1,9x; ~2,2x a partir de 25, ~2,6x a partir de 100); (2) na vitória, os
sobreviventes correm até o líder e se fundem num Bibopzão gigante vestido com a skin, que dança acima do cartão (o seu
"merge", mas só como festa no final); na derrota, o líder aparece sozinho com a cara triste; (3) na loja, um provador:
tocar numa pintura ou acessório mostra o Bibopzi girando com ela antes de comprar; (4) abertura curta (~1,5 s, pula no
primeiro toque) com a câmera perto do líder vestido, só na primeira fase de cada sessão e logo depois de trocar de skin.
O merge DURANTE a corrida ("a cada 25 viram um Bibopzão") e a câmera mais perto NÃO entram; ficam registrados como ideias
para testar depois do soft launch, se os dados pedirem. Entra em ~3 entregas, depois das pinturas e acessórios da D39.

Por que agora: você pediu ("como podemos dar mais destaque a eles"). As pinturas e acessórios da D39 estão sendo feitos
agora; sabendo onde vão aparecer grandes, o modelo do líder já é feito pensando nesses closes. Não trava nada.

Contexto que você precisa saber:
- Câmera hoje (fato, código): ela já é dinâmica. Fica atrás e acima do exército e se afasta conforme ele cresce (com 10
  unidades fica a ~84% da distância que fica com 300, ~22 m contra ~26 m). Em celular de pé (retrato) quem manda é outra
  regra: a pista inteira, de 8 m, com os dois portões, tem de caber na largura da tela, e essa folga já está no limite
  (abertura da lente no máximo). Por isso o Bibopzi sai pequeno mesmo com o exército pequeno.
- Câmera mais perto (imagem camera-perto.jpg; recorte da captura real, não a câmera nova): com 1,45x o Bibopzi fica
  maior, mas saem do quadro as bordas da pista e metade dos portões que estão chegando: o jogador deixa de ver as duas
  escolhas ao mesmo tempo. Só mexendo em ajuste há ~15% de folga (pouco visível); mais que isso é mudar o motor
  compartilhado (studiokit), que também muda o Wild Pack. E a graça do gênero é ver a massa crescer na pista inteira.
- Merge durante a corrida (montagem merge-montagem.jpg; cada Bibopzão tem o volume de 25, quase 3x a altura):
  · Hoje o número do exército É a contagem de corpos (fato, código). O merge obriga a separar as duas coisas: o número
    continua exato, mas o jogador não "vê" 87 em 3 Bibopzões + 12 pequenos; ele precisa ler o número.
  · Cada portão e obstáculo muda a composição: −8 com 75 obriga um Bibopzão a se desfazer em 25 e voltar a 17
    pequenos; ×2 junta tudo de novo. Em fase cheia isso é animação estourando o tempo todo, justamente quando o
    jogador precisa ler os números (inferência nossa).
  · Assalto à torre: hoje cada unidade voa e bate sozinha (1 de dano; o canhão acerta por raio). Um Bibopzão de 25
    morreria inteiro num tiro ou precisaria se desfazer no ar; isso mexe no equilíbrio das 40 fases e se confunde com os
    ELITES (Bruto, Corredor, Guardião), que já são "a unidade grande" do assalto (fato, RT-5).
  · Desempenho: o ganho existe (menos corpos a desenhar), mas não é necessário. No último teste de desempenho no OPPO
    (limite 11 ms da placa de vídeo), a corrida com 300 mediu 5,6–6,8 ms e o assalto pior 5,3–6,9 ms (fato,
    2026-11-29); o motor já desenha os 300 de uma vez.
  · N: com 10, 300 viram 30 Bibopzões e a massa some; com 100 quase nunca acontece; por níveis (10/25/100) é a versão
    mais cara e mais confusa. Se um dia entrar, 25 é o melhor N.
  · No gênero (pesquisa web, não verificamos jogando): "merge" é um subgênero próprio (Merge Shoot Run, Merge Rush
    Attack, Crowd Merge), onde juntar É a decisão do jogador; nos jogos de portão clássicos o prêmio é ver a multidão
    enorme. Merge na corrida seria mudar a regra do jogo, não só o visual.
  · Custo: ~4–5 entregas (separar número e corpos, 2 tamanhos na formação, juntar/separar, assalto, obstáculos, economia).
- Merge só na vitória: a fantasia do "ser maior que vale por todos" sem tocar em portões, obstáculos nem equilíbrio
  (a fase já acabou). É o momento mais visto do jogo e o melhor para mostrar a skin grande.
- Líder por patamar: o líder já é um modelo à parte, com mais detalhe, 1,9x e contorno (fato). Crescer por patamar não
  muda conta nem câmera; risco é tapar portões ou obstáculos à frente quando grande (por isso o teto ~2,6x).
- Vitrine (imagem vitrine-resultado.jpg): hoje nenhuma tela mostra o Bibopzi grande. A vitória mostra só o cartão; a loja
  mostra uma figura. Fora da corrida a câmera pode chegar perto à vontade. O líder tem 8 caras, entre elas vitória e
  derrota (fato), mas não tem esqueleto e só existe na corrida: vitória e loja precisam de um "apresentador" novo (o
  Bibopzi em 3D sobre a tela), com dança e giro simples. Na montagem o líder ficou sobre a torre; na arte final ele não
  tapa o cartão.
- Skin grátis por uma fase ("experimente o CHEF BOP nesta fase"): mostra a skin onde ela importa, mas é decisão de
  economia; com anúncio, contraria a D38 (só 2 momentos de anúncio). Fica fora desta ficha; pode entrar depois sem anúncio.
- Desempenho dos itens recomendados: vitória, derrota, loja e abertura desenham menos que a corrida; a corrida com 300 fica
  igual (o líder maior é 1 corpo). Teste de desempenho no OPPO (gate 3x) na entrega, como sempre.

Opções:
A) Vitrine + líder por patamar + merge na vitória (recomendada) — os itens 1 a 4 de cima.
   + O jogador vê a skin grande em toda vitória, derrota, na loja (onde decide comprar) e no começo da sessão; o líder
     cresce com o exército; o seu merge aparece como festa; corrida, conta e câmera não mudam.
   - Riscos: abertura cansar (chance baixa; impacto baixo; só 1x por sessão e pula no toque); líder grande tapar portão
     ou obstáculo (chance média; impacto médio; teto ~2,6x e a captura da corrida confere); o apresentador 3D custar mais
     que o previsto (chance média; impacto baixo no jogo, médio no prazo).
   Custo: ~3 entregas, nada pago. Dá para voltar atrás? sim, item a item.
B) A + merge na corrida com N=25 — tudo de A, e a cada 25 unidades na corrida vira 1 Bibopzão (que se desfaz ao perder).
   + Bibopzões grandes mostram pintura e acessório também na corrida; o vídeo da loja foge do comum do gênero.
   - Riscos: leitura da massa e dos portões piorar (chance alta; impacto alto); assalto e elites refeitos e as 40 fases
     reequilibradas (chance alta; impacto médio); animação estourando em fase cheia (chance média; impacto médio).
   Custo: ~7–8 entregas. Dá para voltar atrás? com custo (formação, assalto e economia).
C) Só câmera mais perto — ajustar o perfil da câmera da corrida (~15% mais perto, o que cabe sem mexer no motor).
   + 1 entrega curta.
   - Riscos: ganho pouco visível (chance alta; impacto baixo); portões cortados nos lados (chance média; impacto alto;
     o validador confere). Mais perto que isso exige mudar o motor compartilhado com o Wild Pack.
   Custo: ~1 entrega. Dá para voltar atrás? sim, fácil.
D) Adiar — fica como está (o líder já está 1,9x com contorno).
   + Nada a fazer; as pinturas da D39 entram mesmo assim. - As skins continuam pequenas na tela. Custo: zero.

Recomendação: A — dá palco às skins onde o jogador olha com calma e onde decide comprar, e realiza a sua ideia do merge
no único momento em que ela não atrapalha (a vitória). Merge na corrida troca a regra do jogo, custa mais que o dobro e o
ganho de desempenho não é necessário; câmera mais perto quase não tem folga em retrato. Se no soft launch as skins não
venderem, o merge na corrida volta como teste.
Segunda opinião (fable): concorda com A e com adiar o merge na corrida; apontou que a câmera mais perto quase não tem
folga (a pista em retrato já é o limite; mais perto exige mexer no motor) e sugeriu trocá-la pelo líder que cresce por
patamar, o merge só na vitória e a abertura só no começo da sessão e na troca de skin; tudo incorporado nesta versão.
Se você não responder: nada é feito; as pinturas e acessórios da D39 seguem com a apresentação de hoje.

Responda: A, B, C ou D, ou a letra + ajuste (por exemplo "A sem a abertura", "A + skin grátis por uma fase",
"B com N=10"), ou "explica melhor".
```

### Ficha D33 — Proteger o nome "Stampeep" (gasto pendente, escrita na RT-6t.21; não bloqueia nenhuma entrega)

```text
DECISÃO D33 — Pagar para proteger o nome "Stampeep"?

O que você está aprovando: a Jungle Degree gasta <valor da opção> para <comprar o domínio
stampeep.com> e/ou <pedir o registo da marca "STAMPEEP" em <Portugal / UE>, nas classes
<9 e 41>>. A IA não paga nem pede nada: o pedido e o pagamento são feitos por você nos sites
oficiais (ou por um agente de propriedade industrial que você contratar).

Por que agora: nada no jogo trava sem isto (o nome já está no jogo desde a RT-6t.21). Mas há
um prazo que vale dinheiro: o fundo da UE para pequenas empresas (SME Fund 2026) devolve até
75% das taxas de marca (teto citado: 700 € por empresa), e as candidaturas fecham em
04/12/2026. O vale tem de estar aprovado ANTES de pedir a marca, a aprovação leva tempo e,
segundo uma fonte, o vale tem de ser usado em 1 mês (prorrogável por mais 1). É reembolso:
paga-se a taxa inteira e recebe-se depois. Pedir o vale é grátis e não obriga a registar.

Contexto que você precisa saber:
- Busca oficial gratuita em 2026-11-23 (EUIPO = marcas da UE; INPI = marcas de Portugal):
  nenhuma marca "STAMPEEP" nem quase igual. Domínio stampeep.com livre.
- Ponto de atenção: existe a marca "STAMPEDE" registada para jogos (Sumo Group, britânica,
  classes 9 e 41, de ~2023) e outras "X STAMPEDE". Em inglês "stam-PEED" e "stam-PEEP" soam
  quase iguais. Leitura nossa + revisor: não é conflito que impeça usar o nome, mas o risco de
  o dono se opor a um registo (ou reclamar do uso) é MÉDIO. Não pesquisámos Reino Unido, EUA
  nem o nome nas lojas (Google Play, App Store). Não é parecer jurídico.
- Classes: 9 = jogos e software para baixar; 41 = entretenimento e jogos online;
  28 = brinquedos e jogos físicos (só para merchandising, dispensável agora).
- Taxas oficiais (sites oficiais, 2026-11-23):
  - Marca da UE (EUIPO, 27 países, inclui Portugal): 850 € com 1 classe, +50 € a 2ª, +150 €
    cada uma a partir da 3ª (pedido online). 9+41 = 900 €. Renova a cada 10 anos.
  - Marca de Portugal (INPI): 145,56 € com 1 classe, +36,90 € por classe a mais, +12,31 € na
    concessão (online). 9+41 = 194,77 €. Pedido feito em Portugal dá 6 meses de prioridade
    para estender à UE ou a outros países com a mesma data.
  - SME Fund 2026: até 75% de volta, teto de 700 € (fontes secundárias; confirmar no site).
    Com o vale: UE 9+41 ≈ 225 € líquidos; Portugal 9+41 ≈ 49 € líquidos.
  - Domínio .com: atacado 10,97 US$/ano desde 01/11/2026; registradores cobram em geral
    11–20 €/ano (estimativa).
  - Agente oficial de propriedade industrial (opinião sobre o risco STAMPEDE): custo não
    orçado; inferência nossa: algumas centenas de euros.
- Já decidido: D29 (2026-11-22) escolheu "Stampeep" e pediu busca oficial antes de gastar.

Opções:
A) Domínio + vale já + marca da UE (9 e 41) — com o vale aprovado, pede na EUIPO.
   + protege os 27 países de uma vez; o vale devolve até 675 €.
   - Riscos: oposição da Sumo (chance: média; impacto: alto — perde a taxa e talvez troque o
     nome) — mitigar ouvindo um agente antes; vale não sair (média; médio — paga cheio).
   Custo: ~15 € + 900 € (≈ 225 € com o vale). Volta atrás? domínio sim; a taxa não.
B) Domínio + vale já + marca de Portugal (9 e 41); estender à UE dentro dos 6 meses de
   prioridade, depois de ouvir um agente (e depois do soft launch, se houver tração).
   + barato e rápido; guarda a data para a UE.
   - Riscos: só Portugal fica protegido até estender (chance de cópia fora: baixa; impacto:
     médio); a Sumo também pode se opor em Portugal (baixa-média; médio — ~195 € perdidos).
   Custo: ~15 € + ~195 € (≈ 49 € com o vale). Volta atrás? domínio sim; a taxa não.
C) Só o domínio agora; marca depois do soft launch (RT-10), se o jogo mostrar tração.
   + gasta ~15 €; não paga marca de um jogo que pode não vingar.
   - Riscos: alguém registar STAMPEEP antes (baixa; alto); perde o vale de 2026; o risco
     STAMPEDE continua sobre o USO do nome, registado ou não (média; alto se publicado).
   Custo: ~11–20 €/ano. Volta atrás? sim.
D) Adiar tudo.
   - Riscos: perder o .com (baixa; médio — usar outro domínio); mesmo risco de uso do C.
   Custo: zero. Volta atrás? sim.
E) Rever o nome antes de gastar — pedir a opinião de um agente sobre STAMPEDE primeiro e,
   se ele achar o risco alto, voltar à D29 (o rename no jogo é uma constante + reconstruir).
   + evita pagar marca e loja num nome contestável. - Riscos: atrasa; pode perder o vale.
   Custo: a consulta. Volta atrás? sim.

Recomendação: B, com o domínio e o pedido do vale já (esta semana). É o caminho mais barato
que guarda a data e deixa a UE para depois da opinião de um agente, dentro dos 6 meses.
Segunda opinião (fable): concorda em comprar o domínio e pedir o vale já (grátis, não obriga
a registar); acha o risco STAMPEDE médio, não baixo, e começaria pela marca portuguesa
(9 e 41, ~195 €), indo para a UE só depois de ouvir um agente, dentro dos 6 meses de prioridade.
Se você não responder: nada é comprado nem pedido; o jogo segue com o nome; o vale de 2026
expira em 04/12; a RT-9 traz esta ficha de volta antes de publicar a página da loja.

Responda: A, B, C, D ou E, ou a letra + ajuste (ex.: "B só classe 9"), ou "explica melhor".
```

Fontes: EUIPO taxas https://www.euipo.europa.eu/en/trade-marks/before-applying/fees-payments · INPI taxas (Declaração
447/2024) https://justica.gov.pt/en-gb/Registos/Industrial-Property/Trademark/How-much-does-it-cost-to-submit-a-trademark-or-other-signs-application
· SME Fund 2026 https://intellectual-property-helpdesk.ec.europa.eu/news-events/news/applications-are-open-2026-sme-fund-2026-02-10_en,
https://inpi.justica.gov.pt/en-gb/SME-Fund/SME-Fund-2026-EU-Fund-for-the-Protection-of-IP-Rights,
https://ipoi.gov.ie/en/news-events/news-categories-/announcements/sme-fund-2026-continuing-support-for-smes-now-available.html
· .com https://investor.verisign.com/news-releases/news-release-details/verisign-reports-first-quarter-2026-results ·
RDAP https://rdap.verisign.com/com/v1/domain/stampeep.com (404 = livre). Busca completa em `decisoes.md` (2026-11-23).

### Fichas D36 e D37 (D36 completada na RT-6v3.2, 2026-11-25; D37 do planejamento da série; **D37 revogada pelo usuário em 2026-12-02**)

**D36 completa** (RT-6v3.2): telas feitas no Unity e medidas no OPPO; duas revisões independentes (fable) incorporadas —
uma das telas, outra da ficha. A D37 foi respondida (C) em 2026-11-25 e **revogada pelo usuário em 2026-12-02**: IA liberada como base, com as
assinaturas que ele já tem (regras em `docs/ia/uso-de-ia.md`; registro em `decisoes.md`). A ficha abaixo fica como histórico.

```text
DECISÃO D36 — Qual imagem-alvo o visual novo do Stampeep deve perseguir?
(três respostas curtas: 1 o visual, 2 as torres, 3 o ícone)

O que você está aprovando: o visual novo ("v3, brinquedo de vinil premium") persegue a
opção <A, B, C ou M> das telas-conceito como alvo de PERSONAGEM E LUZ; as torres e
chefes seguem o tema <do mundo / fábrica de brinquedo / decidir depois>; o ícone segue o
esboço <1, 2, 3 / decidir depois>. O alvo de pista e cenário fecha quando a primeira fatia
refeita (pista, portão, árvore) chegar no seu aceite agrupado "mundo" (depois da
RT-6v3.7). Toda área refeita é comparada com esse alvo antes de chegar a você.

Por que agora: sem ela param 8 das 13 entregas da série no jogo (da RT-6v3.3 em diante,
conta do plano de 2026-11-25; o som segue sem ela). Sem alvo, a revisão por IA não tem
contra o que comparar as capturas.

Imagens (repositório, pasta docs/art/v3/alvo/; abrem no GitHub pelo celular):
https://github.com/pesconi/runner-vs-tower/tree/main/docs/art/v3/alvo
- comparar-lider.png — o personagem de perto: ONDE A DIFERENÇA MAIS APARECE
- comparar-corrida.png, comparar-assalto.png, comparar-home.png — hoje | A | B | C | M
- torres.png — torre do mundo 4 com a luz nova × "fábrica de brinquedo"
- icones.png — o ícone de hoje e 3 esboços por opção

Contexto que você precisa saber:
- Fato (seu pedido, 2026-11-25): "não quero esse visual low poly"; você aprovou o Bibopzi e
  quer o padrão em tudo (inimigos, portais, piso, fundo, sons).
- Fato (RT-6v3.2): as telas foram feitas no próprio jogo, nos mesmos enquadramentos das
  capturas de hoje, com um shader de teste ("shader" = o programa que pinta a luz na tela):
  luz suave em vez das 3 faixas duras, sombra colorida, reflexo de plástico e luz de borda;
  e o Bibopzi arredondado (490 → 1.960 triângulos). O que AINDA NÃO mudou: modelos do
  cenário, árvores, inimigos, portões, obstáculos, pista e botões. Por isso corrida e
  assalto vistos de longe mudam pouco e ainda parecem "low poly" (os dois revisores
  disseram isso). A diferença real está no personagem de perto e na torre "fábrica".
- Fato (medido no OPPO, no laboratório de medição, 300 Bibopzis de 1.960 triângulos — mais
  pesados que a meta de 1.200). Número = tempo da placa de vídeo no quadro mais lento de
  cada 20 ("GPU p95"), pior janela estável; teto do jogo ("gate" = a régua de desempenho):
  11 ms. Vulkan / OpenGL ES (os dois modos de desenho do celular); "pós" = filtro de cor,
  escurecido nos cantos ("vinheta") e brilho por cima da imagem:
    hoje (shader atual):    4,1 / 7,6 ms
    A  sem pós 4,7 / 7,6*  com pós 5,6 / 7,1
    B  sem pós 4,6 / 7,9   com pós 7,6 / 8,5
    C  sem pós 4,5 / 8,3*  com pós 5,4 / 7,5
    M  sem pós 5,3 / 8,1*  com pós 5,6 / 7,7
  Todas as medidas cabem no teto com folga e o laboratório ficou em 60 quadros por segundo.
  *Picos isolados repetidos, como manda a regra: A teve uma janela de 18,4 ms; C sem pós
  em OpenGL ES deu 20 ms na 1ª rodada e 8,3 na repetição; M sem pós em OpenGL ES deu 20 ms
  numa rodada e 8,1 na seguinte — sempre com a tela firme a 60 quadros, então é leitura do
  medidor nesse modo, a investigar na RT-6v3.3 (inferência nossa). B com pós custa ~2 ms a
  mais que A com pós (reproduzido, sem explicação ainda; a M com pós não tem esse custo).
  Não medidos: a torre fábrica (13.920 triângulos, dentro da faixa de chefe de 8–15 mil) e
  o jogo inteiro — isso é o gate de cada entrega seguinte.
- Inferência nossa: o shader novo custa ~0,5 ms a mais que o de hoje; o pós, de 0,7 a 3 ms.
  O custo não decide entre as opções; o gosto decide.
- Torres e chefes: a D28 (2026-11-22) manteve os temas por mundo (pedra, pântano, fundição,
  gelo) sem refazer modelos. A v3 já prevê remodelar torres e chefes arredondados (entrega
  RT-6v3.5, no calendário de qualquer jeito); a "fábrica" muda o TEMA (troca a D28), não o
  volume de trabalho (inferência nossa). O esboço da fábrica (engrenagem, molas, parafusos,
  cúpula, chave de corda) já usa as cores do mundo; só há imagem no mundo 4 e não há chefe
  de outro mundo desenhado.
- Público (D25, 2026-11-22): jogo declarado 13+ e "não destinado a crianças", ícone sem
  rosto em destaque. Um mundo de brinquedo (molas, chave de corda) aumenta a leitura
  infantil — a própria direção v3 já anotou esse risco.
- Referência do gênero (só por link, nada copiado; downloads das páginas da Play em
  2026-11-25): Mob Control (Voodoo) e Count Masters e Join Clash 3D (Freeplay), todos
  com 100 milhões+. Formas lisas, poucas cores fortes, pista clara; nenhum usa "vinil" com
  reflexo no personagem.
  play.google.com/store/apps/details?id=com.vincentb.MobControl
  play.google.com/store/apps/details?id=freeplay.crowdrun.com
  play.google.com/store/apps/details?id=com.freeplay.runandfight

1 — O VISUAL (personagem e luz)
A) Vinil brilhante e saturado — reflexo e borda em tudo, cores fortes, brilho leve.
   + O personagem parece plástico de brinquedo caro; chama atenção na loja.
   - Riscos: cansa o olho e o cenário perde o "fosco" (média; médio — baixar a saturação);
     a barriga do Bibopzi estoura para branco (alta; baixo — reduzir o reflexo).
B) Pastel fosco, reflexo só no personagem.
   + O cenário recua e o personagem destaca.
   - Riscos: ficou com cara de névoa cinza, a menos "premium" das três (alta; médio); a
     multidão rosa-claro se mistura com a pista (alta; alto para a leitura do jogo); a mais
     cara com pós (7,6 / 8,5 ms, ainda dentro do teto).
C) Contraste alto, luz de fim de tarde (céu roxo e laranja).
   + Dramático; é a única em que a multidão separa bem da pista.
   - Riscos: chão cor de mostarda "suja", vinheta pesada, faixa de reflexo dura no rosto; é
     a luz de um mundo, não de todos (média; médio — usar só num mundo de pôr do sol).
M) Mistura (recomendada pelo revisor): personagem da A com reflexo menor (a barriga não
   estoura), cenário quase sem reflexo, um pouco mais de contraste, brilho só nos reflexos.
   + O melhor personagem das quatro; leve no celular (com pós 5,6 / 7,7 ms, como a A).
   - Riscos: nas telas de longe é praticamente a A com menos brilho — o "cenário fosco" e o
     contraste multidão × pista prometidos ainda não aparecem, porque dependem da pista e
     do cenário novos (alta; médio — o alvo de cenário fecha na primeira fatia refeita).
D) Nenhuma ainda: outra rodada com o que você disser.
   - Riscos: ~1 semana a mais (metade da folga de ~2 semanas até meados de abril; conta da
     direção v3, seção 8) e a nova rodada continua sem cenário refeito, então a dúvida
     "parece premium?" pode voltar (média; médio).
Custo de A, B, C ou M: nenhum em dinheiro. Volta atrás? sim, antes da RT-6v3.3; depois,
cada área feita no alvo antigo teria de ser revista.

2 — TORRES E CHEFES
Mundo) Tema de cada mundo (pedra, pântano, fundição, gelo), remodelado arredondado na
   RT-6v3.5. + Mantém a D28 e a variedade entre mundos; menos infantil. - Risco: hoje
   (só com a luz nova) ainda parece o modelo antigo; o "premium" depende inteiro da
   remodelagem (média; médio).
Fábrica) Torres e chefes de brinquedo feitos das peças do Bibopzi, nas cores de cada mundo.
   + A única peça que já tem cara de v3; combina com o personagem (o mundo dele).
   - Riscos: troca a D28; molas e chave de corda puxam para o infantil (D25) (média; alto
     para a ficha da Play); os 4 mundos podem ficar parecidos demais (média; médio — formas
     diferentes por mundo).
Depois) Decidir com a primeira torre remodelada na mão (RT-6v3.5). Sem atraso: a RT-6v3.5
   vem 7 entregas depois desta.

3 — ÍCONE
1) Rosto do Bibopzi em destaque. - Contraria a D25 (ícone sem rosto). 
2) Multidão de costas indo para a torre. + Sem rosto; mostra o jogo. - Fraco em tamanho
   pequeno (torre solta, multidão cortada); só vale com a torre fábrica.
3) Um Bibopzi de costas diante da torre. - Vira um "ovo rosa" pequeno demais; só vale com a
   fábrica.
Depois) Decidir na RT-6v3.10 (telas e ícone), com o cenário pronto. Sem atraso.

Recomendação: 1 = M, 2 = Fábrica, 3 = 2 (ajustado: torre maior, menos unidades e maiores,
testado a 48 pixels). M porque o personagem em vinil é o que mais mostrou "premium" e o
reflexo menor resolve a barriga; vale como alvo de personagem e luz, e o alvo de pista e
cenário fecha na primeira fatia refeita. Fábrica porque é a única peça já no padrão e
combina com o personagem; o risco infantil (D25) é controlado com cores escuras de ameaça e
sem rosto, mas é real. Ícone 2 porque respeita a D25. Se você não quer mexer na D28 agora,
"2 = Depois" e "3 = Depois" não atrasam nada.
Antes de virar alvo, a RT-6v3.3 corrige o que os revisores apontaram: nada de brilho no
chão, botões fora do filtro de cor, faixa de reflexo dura da C, números dos portões
ilegíveis (problema de hoje, não da direção); mãos, barriga e engrenagem do Bibopzi ainda
facetadas (RT-6v3.4a).
Segunda opinião (fable, duas revisões independentes): a das telas recomendou a mistura, não
a A pura (a escolha "óbvia"), a fábrica com as cores de cada mundo e o ícone 2, e alertou
que de longe tudo ainda parece low poly porque os modelos não mudaram. A da ficha concorda
com M + fábrica + ícone 2, com ressalva: "nas telas a M é praticamente a A com menos brilho
— o cenário fosco e o contraste multidão × pista prometidos ainda não aparecem, então ela
deve valer como alvo de personagem, luz e torre, e o alvo de pista e cenário só fecha
depois da primeira fatia refeita. A fábrica ... custa refazer torres e chefes (muda a D28)
e puxa para o infantil (D25)". A ficha foi ajustada a isso.
Se você não responder: a série para na RT-6v3.2; o som (RT-6v3.9) segue.

Responda em uma linha, ex.: "M, fábrica, 2" ou "M, depois, depois" ou "C, mundo, 2" — ou
"explica melhor".
```

```text
DECISÃO D37 — Usar imagem e música geradas por IA (vidIQ) no Stampeep?

O que você está aprovando: <C / A / B>. Com C, nada é gerado por IA nem gasto: o som é
sintetizado por código (como hoje) ou CC0, e a arte sai do motor. Com A ou B, a IA pode gastar
até <teto> créditos por mês do seu plano do vidIQ, só depois de ler os termos de uso e trazer o
resumo, e nada gerado entra no jogo sem a licença registada.

Por que agora: a regra de Custo do projeto manda perguntar antes de qualquer gasto, e a série
RT-6v3 poderia usar o gerador na RT-6v3.2 (conceito) e na RT-6v3.9 (música). Não trava nada:
o caminho sem IA está planejado.

Contexto que você precisa saber:
- Fato (consulta só de leitura em 2026-11-25): 1 imagem custa 22 créditos (nos 4 modelos de
  imagem listados); sua conta tem 18 de 150 créditos neste ciclo, que renova em 15/12/2026.
  Hoje não dá para gerar nem 1 imagem; a RT-6v3.2 cai por volta de 8–12/12, antes da renovação.
- Fato: 3 imagens = 66 créditos = 44% do ciclo mensal, que você também usa no vidIQ normal.
- Não verificado: os termos de uso do conteúdo gerado (uso num jogo com anúncios, atribuição,
  restrições do modelo por trás) e o preço da música. Enviar a folha do Bibopzi como referência
  entregaria um personagem inédito a um terceiro: não fazemos isso sem os termos lidos.
- Inferência nossa: o gerador é feito para miniaturas de YouTube; a utilidade para conceito de
  jogo é incerta. A imagem-alvo sai do motor de qualquer forma (D36).
- Fato: o som atual é síntese própria (D22 A) e o validador recusa áudio sem registo.

Opções:
C) Nenhuma IA generativa agora; tudo por código ou CC0.
   + Zero gasto e zero risco de licença; não atrasa nada. - Riscos: música menos rica
   (média; médio — reabrir na RT-6v3.9). Custo: zero. Volta atrás? sim.
A) Conceito depois de 15/12: até 3 imagens (66 créditos), só como inspiração, com os termos
   lidos antes, sem enviar a folha do personagem; nada no build.
   + Pode ajudar a imagem-alvo. - Riscos: baixos; consome 44% do ciclo. Custo: créditos do
   plano que você já paga. Volta atrás? sim.
B) A + música por mundo gerada na RT-6v3.9, se os termos permitirem uso comercial sem
   atribuição problemática; comparada com música CC0 ou um pacote de licença clara (que seria
   gasto pago, com ficha própria).
   + Música possivelmente melhor que a síntese. - Riscos: termos ambíguos ou mudarem (média;
   alto — trocar a música depois de publicado); créditos insuficientes (alta; baixo). Custo:
   créditos, preço a confirmar. Volta atrás? sim antes de publicar.

Recomendação: C agora. Reabrir A depois de 15/12 só se a RT-6v3.2 sentir falta de inspiração,
e decidir a música (B ou C) na RT-6v3.9, com preço e termos lidos.
Segunda opinião (fable): concorda com C agora (com 18 créditos e a imagem a 22, nada sai antes
de 15/12 sem comprar crédito ou atrasar a D36; os termos não foram lidos). A depois de 15/12
com termos lidos, teto de créditos e sem enviar a folha do personagem; música só na RT-6v3.9,
comparada com CC0 ou pacote de licença clara; o modelo não ouve, a escuta é sua.
Se você não responder: vale C.

Responda: C, A, B, ou "explica melhor".
```

### Fichas D7, D9 e D10 (escritas na RT-9a, 2026-11-24; bloqueiam a RT-9b, não a RT-9a)

As três são do usuário (conta, países, idiomas: produto e coisas difíceis de desfazer). A RT-9a terminou tudo o resto
sem elas: a ficha da loja está em inglês, as declarações valem para qualquer resposta, e o passo a passo da RT-9b diz
onde cada resposta entra.

```text
DECISÃO D7 — Em que conta publicar o Stampeep (Google Play e AdMob)?

O que você está aprovando: o Stampeep é publicado na mesma conta de programador Google Play
de organização da JUNGLE DEGREE, LDA (a do Wild Pack) e os anúncios usam a mesma conta
AdMob da empresa (a "business", não a pessoal), com um app AdMob e uma unidade de anúncio
premiado próprios do Stampeep.

Por que agora: é o primeiro passo da RT-9b (criar o app no Console). Sem esta resposta não
há onde criar o app nem de onde tirar os códigos de anúncio reais do jogo.

Contexto que você precisa saber:
- A conta Play de organização JUNGLE DEGREE, LDA já existe, está totalmente verificada e já
  publicou o Wild Pack em teste interno (2026-11-21). Fato (SISTEMA.md do Wild Pack, P1).
- A regra do teste fechado (12 pessoas durante 14 dias antes da produção) é escrita só para
  contas pessoais criadas depois de 13/11/2023 (fato: ajuda oficial da Play, lida em
  2026-11-24). Que ela não vale para a conta de organização é dedução nossa: a página não
  fala de organizações; confirmar no Console ao pedir produção.
- Na loja aparecem, para conta de organização: nome legal, D-U-N-S (número da empresa na
  Dun & Bradstreet), morada, e-mail e telefone do programador. Fato (ajuda da Play).
- Uma conta nova custaria a taxa única da Play (25 US$, memória não verificada) e outra
  verificação de identidade; uma segunda conta de organização exigiria outra empresa (outro
  D-U-N-S). O que a conta atual tem de valor é a verificação feita, não histórico de loja:
  o Wild Pack só chegou ao teste interno. Inferência nossa.
- Risco de conta única: se um app levar uma violação grave de política, o Google pode
  suspender a conta inteira, com os dois jogos; e as regras da Play preveem encerrar
  também contas relacionadas ao mesmo dono (memória, não verificado hoje) — separar não
  isola de verdade. Chance para nós: baixa (sem SDK estranho, declarações com evidência).
- AdMob partilhado: tráfego inválido (amigos ou testadores a tocar em anúncios reais) pode
  limitar ou suspender a conta AdMob inteira, com os dois jogos. É mais provável que uma
  violação da Play. Inferência do revisor, plausível.
- O app AdMob do Wild Pack ficou "Requer revisão / Veiculação limitada" até ser ligado à
  loja (fato, SISTEMA.md do Wild Pack); o do Stampeep deve passar pelo mesmo: anúncios
  reais podem não aparecer no teste interno.
- AdMob: a conta business (pub-4219609499469762) já tem o Wild Pack. Um app AdMob por jogo
  separa relatórios e revisão. Os códigos do AdMob são públicos (ficam dentro do app).
- Decisões já tomadas que isto afeta: D3 (segundo app aprovado), D6 (só premiado na v1,
  intersticial desligado), D21/D23 (Firebase, consentimento).

Opções:
A) Mesma conta Play de organização + mesma conta AdMob business, app e unidade próprios.
   + zero custo, conta já verificada, sem espera; tudo no mesmo login.
   - Riscos: suspensão de conta derruba os dois jogos (chance: baixa; impacto: alto) —
     mitigar com declarações honestas e nunca publicar sem o passo a passo; tráfego
     inválido no AdMob atinge os dois (chance: baixa-média; impacto: alto) — nunca tocar
     em anúncios reais próprios, testar com o OPPO registado como aparelho de teste; a
     IA confere que os IDs começam pela conta business (pub-4219609499469762), erro que já
     aconteceu no Wild Pack.
   Custo: zero. Dá para voltar atrás? Mudar de conta depois exige transferir o app
   (processo do Google, possível mas burocrático).
B) Conta Play pessoal nova só para o Stampeep; AdMob igual a A.
   + isola o risco de suspensão.
   - Riscos: conta pessoal nova cai na regra dos 12 testadores por 14 dias (chance: certa;
     impacto: médio — +2 semanas e 12 pessoas); a loja mostraria o seu nome pessoal, não
     a empresa (inferência nossa); o Google pode ligar as contas pelo mesmo dono de
     qualquer forma.
   Custo: taxa da conta + dias de verificação. Dá para voltar atrás? com custo.
C) Mesma conta Play (A), mas conta AdMob separada.
   + separa a receita.
   - Riscos: outra conta AdMob para a mesma empresa pode ser recusada ou ligada pelo Google
     (chance: média; impacto: médio); mais pagamentos e impostos a gerir.
   Custo: tempo. Dá para voltar atrás? sim.

Recomendação: A — é o que a tabela de decisões já recomendava desde a RT-0; a conta
verificada é um ativo, e o isolamento de B custa semanas sem tirar o risco de fato.
Segunda opinião (fable): concorda com A: a conta verificada já existe e separar não isola
de fato, porque o Google encerra contas relacionadas; pediu para juntar o risco de tráfego
inválido no AdMob partilhado e confirmar no Console se há exigência de teste fechado
(feito acima).
Se você não responder: a RT-9b não começa; nada mais trava (o jogo continua como está).

Responda: A, B ou C, ou a letra + ajuste, ou "explica melhor".
```

```text
DECISÃO D9 — Em quais países europeus fazer o soft launch

O que você está aprovando: o Stampeep fica disponível na Google Play, no soft launch
(primeira publicação aberta, para medir antes do lançamento), só em: Portugal, Irlanda,
Países Baixos, Suécia, Dinamarca, Noruega e Finlândia. Os outros países ficam fechados
até a RT-11.

Por que agora: o Play Console pede os países ao preparar a produção (RT-9b/RT-10). O teste
interno não precisa disto; a publicação aberta precisa.

Contexto que você precisa saber:
- Você já orientou (2026-11-21, D23 = B): testes e soft launch só na Europa; rever antes de
  sair dela. Fato (decisoes.md). Motivo técnico: o pedido de consentimento do Google (UMP)
  só aparece no Espaço Económico Europeu (EEE), Reino Unido e Suíça; fora disso o jogo não
  mede nada e o anúncio não pergunta antes (decisão técnica T-RT9a-3).
- O jogo está só em inglês (menus e textos). Fato (código). Países onde muita gente lê
  inglês dão um teste mais justo. Inferência nossa (sem estudo citado).
- Soft launch = publicar para poucos países, medir D1 e D7 (% de jogadores que voltam 1 e 7
  dias depois de instalar; metas D1 ≥ 35%, D7 ≥ 12%) e ajustar antes do lançamento.
- Sem dinheiro para anúncios de instalação (D8 pendente; recomendação: sem gasto), as
  instalações vêm só da loja e de divulgação gratuita: devem ser poucas dezenas a
  centenas. Inferência nossa. Com isso, em QUALQUER opção abaixo, D1 ≥ 35% e D7 ≥ 12%
  provavelmente não serão medidos com confiança (o Firebase ainda esconde números muito
  pequenos; registrado na D21). Os países pesam menos que a divulgação; vale decidir a
  D8 (orçamento) junto com esta.
- A política de privacidade está em inglês e português; nos nórdicos e Países Baixos fica
  em inglês, coerente com o jogo em inglês.
- Antes de abrir a produção, a Play revê o público-alvo (pode levar 7 dias ou mais). Fato
  (ajuda da Play).
- O preço do anúncio (CPM) e o custo por instalação variam muito por país (Adjust,
  2026-04-15, citado na RT-0); os nórdicos e a Irlanda costumam pagar mais por anúncio que
  Portugal. Inferência a partir dessa fonte.
- Portugal é o país da empresa (rede de contactos para pedir instalações). Reino Unido e
  Alemanha/França ficam de fora para não "gastar" os maiores mercados europeus antes do
  jogo estar ajustado. Inferência nossa (prática comum de soft launch).

Opções:
A) Portugal + Irlanda + Países Baixos + Suécia + Dinamarca + Noruega + Finlândia (7).
   + muito inglês, mercados ricos e pequenos; Portugal para a sua rede de contactos.
   - Riscos: poucas instalações orgânicas (chance: alta; impacto: médio — números
     fracos) — mitigar com divulgação gratuita em Portugal; amostra puxada por conhecidos
     (chance: alta; impacto: médio); conhecidos a tocar em anúncios = tráfego inválido
     (ver D7; pedir que não toquem em anúncios por cortesia).
   Custo: zero. Dá para voltar atrás? sim, países mudam a qualquer momento.
B) Só Portugal.
   + o mais simples; você controla quem instala.
   - Riscos: amostra ainda menor e enviesada para conhecidos (chance: alta; impacto: médio).
   Custo: zero. Dá para voltar atrás? sim.
C) Todo o EEE + Reino Unido + Suíça (~32 países).
   + mais instalações orgânicas.
   - Riscos: queima a primeira impressão nos mercados grandes (Reino Unido, Alemanha,
     França) com um jogo ainda por ajustar (chance: média; impacto: médio); jogadores que
     não leem inglês (impacto: baixo).
   Custo: zero. Dá para voltar atrás? sim, mas avaliações e primeira impressão ficam.
D) Adiar — escolher depois do teste interno.
   - Riscos: nenhum até a RT-10; só atrasa a preparação da produção.
E) Os mesmos países de A, mas em "teste aberto" em vez de produção.
   + a ficha aparece como acesso antecipado; as opiniões dos jogadores vão só para você,
     não ficam públicas (memória, não verificado hoje): tira o risco de primeira impressão.
   - Riscos: menos visibilidade na loja que a produção (chance: alta; impacto: baixo com
     poucas instalações de qualquer forma); passar depois à produção é mais um passo.
   Custo: zero. Dá para voltar atrás? sim.

Recomendação: A — mantém a Europa (D23), joga em inglês onde se lê inglês e guarda os
mercados grandes para o lançamento. E (os mesmos países em teste aberto) é a variante a
escolher se você preferir que nenhuma avaliação pública fique antes do lançamento.
Segunda opinião (fable): concorda com A, com ressalva: sem verba (D8) as instalações serão
poucas em qualquer opção e o D1/D7 será ruído, então os países importam menos que a
divulgação; sugeriu a opção E (teste aberto, sem avaliações públicas), incluída acima.
Se você não responder: a RT-9b faz o teste interno (não precisa de países) e para antes de
preparar a produção.

Responda: A, B, C, D ou E, ou a letra + ajuste (ex.: "A sem a Noruega"), ou "explica melhor".
```

```text
DECISÃO D10 — Em que idiomas fica a página da loja

O que você está aprovando: a página do Stampeep na Google Play fica só em inglês (en-US)
no teste interno e no soft launch; traduções da página entram quando o próprio jogo for
traduzido.

Por que agora: o Play Console pede o idioma padrão ao criar o app (primeiro passo da
RT-9b). O texto em inglês já está pronto e conferido nos limites da Play.

Contexto que você precisa saber:
- O jogo está só em inglês (menus, botões, textos). Fato (código). A política de
  privacidade está em inglês e português de Portugal.
- O Wild Pack usa inglês (en-US) e português do Brasil (decisão P6). Fato. A tabela de
  decisões recomendava "os mesmos do Wild Pack". Mas o Stampeep começa pela Europa (D23),
  onde o português é o de Portugal, e o jogo não está traduzido.
- Uma página em português de um jogo só em inglês pode decepcionar quem instala e gerar
  avaliações negativas. Inferência nossa.
- Sem tradução, a Play mostra a página em inglês em todos os países (comportamento padrão;
  a Play pode oferecer uma tradução automática ao leitor — memória, não verificado).
- Em Portugal, sem página em português, o jogo aparece menos em pesquisas em português.
  Impacto baixo: as instalações portuguesas devem vir pelo link que você partilhar.
  Inferência nossa.
- A IA traduz a página sem custo quando você pedir (é só texto); o idioma padrão escolhido
  ao criar o app não é fácil de trocar depois (memória não verificada; trocar o padrão é
  possível no Console, mas mexe em todas as traduções).

Opções:
A) Só inglês (en-US) por agora; traduzir a página junto com o jogo.
   + coerente com o jogo; nada a manter em dois idiomas.
   - Riscos: em Portugal a página fica em inglês (chance: certa; impacto: baixo).
   Custo: zero. Dá para voltar atrás? sim, adicionar idiomas é fácil.
B) Inglês (padrão) + português de Portugal (pt-PT) na página, avisando "jogo em inglês".
   + página na língua do país da empresa.
   - Riscos: expectativa de jogo traduzido, atenuada pelo aviso (chance: baixa-média;
     impacto: baixo); cada mudança futura da página tem de ser feita nos dois idiomas
     (chance: certa; impacto: baixo).
   Custo: zero (a IA traduz). Dá para voltar atrás? sim.
C) Inglês + pt-PT + pt-BR (como o Wild Pack).
   + pronto para o Brasil no lançamento.
   - Riscos: o Brasil não está no soft launch (D23/D9) — trabalho sem uso agora (chance:
     certa; impacto: baixo).
   Custo: zero. Dá para voltar atrás? sim.

D) Traduzir o próprio jogo para português de Portugal (um runner tem poucos textos) e a
   página junto — depois do soft launch.
   + coerente e ganha Portugal. - Riscos: mais escopo (chance: certa; impacto: médio:
   textos, fonte e testes das telas). Custo: tempo de uma entrega. Volta atrás? sim.

Recomendação: A — o jogo é inglês; a página em inglês é coerente, reversível e o inglês
como padrão serve para qualquer caminho futuro (B, C ou D só acrescentam).
Segunda opinião (fable): concorda com A (baixo risco, reversível); acha o argumento contra
B mais fraco do que a primeira versão desta ficha dizia (B avisa "jogo em inglês"), e B
vira a escolha certa se Portugal for a principal fonte de instalações por pesquisa;
sugeriu a opção D (traduzir o jogo depois), incluída.
Se você não responder: a RT-9b cria o app com inglês (en-US) como padrão, que serve para
qualquer opção (B e C só acrescentam traduções).

Responda: A, B, C ou D, ou "explica melhor".
```

### Dúvidas abertas registradas pela sessão (sem resposta)

1. Existe alguma restrição jurídica sobre o nome "Wild Pack" que atinja o
   segundo jogo (mesma marca guarda-chuva)? Não verificado.
2. O estúdio quer que o segundo jogo mantenha o **mesmo universo** do Wild Pack
   (mesmos personagens) ou um universo próprio? Afeta arte e ASO.
3. A regra de teste fechado da Play para contas novas e as exigências de IARC
   para "combate de bonecos" não foram pesquisadas nesta sessão (sem chamadas
   pagas e fora do escopo; precisam ser conferidas no Play Console).
4. O OPPO CPH2791 é o único aparelho; um segundo aparelho de entrada mudaria o
   risco R3, mas o usuário já decidiu não ter (2026-11-16).
5. Existe alguma meta de receita do estúdio que defina o "bom o bastante"?
   Sem número, o plano não consegue declarar sucesso comercial.
