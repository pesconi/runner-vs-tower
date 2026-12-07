# Registro de decisões

Formato: data — id — título — opção — quem decidiu. O texto aprovado vai inteiro.
Decisões técnicas tomadas pelo maestro/sessões ficam marcadas "técnica".

## 2026-11-19 — K1 — Como nasce o studiokit — **A** — usuário

**Texto aprovado:** o studiokit nasce de dentro do Wild Pack (repo MultiplierRunner):
(1) congelar a versão de teste interno atual com uma tag git; (2) organizar o código do
Wild Pack em blocos separados motor × jogo (asmdefs e namespaces), sem mudar comportamento,
conferindo com os validadores existentes e um teste de compatibilidade de save; (3) mover
os blocos de motor para o repositório `studiokit` (github.com/pesconi/studiokit), com os
`.meta` preservados; (4) o Wild Pack passa a usar o kit e o Runner vs Tower nasce em cima
dele.

**Ajustes vindos da segunda opinião (Fable), incorporados:**
- Não dividir o `GameManager` (1.660 linhas) agora: ele fica como módulo de jogo do Wild
  Pack. Os pontos de extensão do motor ("regras da partida": inimigo persistente, portão
  que dispara ação, condição de vitória, HUD e save por jogo) só são nomeados depois que
  existir o segundo jogo (Runner vs Tower), a partir da comparação entre os dois.
- Kit v0 = só o que já é comum (pool, multidão, visual, UI clay, áudio, anúncios,
  medição). Portões, percurso e fluxo de jogo ficam no jogo até o segundo uso.
- Distribuição por caminho local (`file:../studiokit`) enquanto a API muda; versão por tag
  git só quando o Wild Pack migrar.
- O kit tem um projeto de teste mínimo próprio para que mudanças sejam verificáveis sem
  abrir os jogos.

**Efeitos:** substitui a decisão D11 (resolvida como A). A entrega RT-1 deste plano passa a
ser executada pelo plano de entregas do repositório `studiokit`. Ordem do estúdio definida
pelo usuário: studiokit antes das demais decisões do Runner vs Tower.

## 2026-11-19 — Contexto do estúdio — usuário

Jungle Degree é uma empresa de duas pessoas, sem prazo definido. As datas do roadmap são
inspiração, não compromisso.

## 2026-11-20 — D3 — Autorizar o segundo app — **A** — usuário

**Texto aprovado:** o estúdio desenvolve e pretende publicar o Runner vs Tower como segundo
app. A regra do SISTEMA.md do Wild Pack ("publicar vários apps quase idênticos" fora do
escopo até decisão contrária) passa a significar: não fazer clones do mesmo jogo. Antes do
soft launch conferimos a política da Play e a identidade do app.

**Nota:** a política de Spam da Play lista como violação "criar vários apps com
funcionalidade, conteúdo e experiência muito parecidos"; o efeito na conta única é inferência
nossa. Se as duas lojas usam a mesma conta é a D7 (pendente).

## 2026-11-20 — D2 — Gancho do jogo — **D (adiar)** — usuário

**Texto aprovado:** a escolha do gancho espera a varredura de loja do RT-0 (1–2 h, gratuita).
A ficha D2 volta ao usuário com o resultado. Direção provisória (não decidida): Opção A com
traço da B nos chefes e protótipo com B alternável.

## 2026-11-20 — D16 — Critério de parada do protótipo — **A** — usuário

**Texto aprovado:** o Runner vs Tower para e voltamos à pesquisa de jogos se o protótipo
falhar no portão RT-3 (menos de 3 de 5 testadores pedem "de novo" sem incentivo). Antes de
parar, reduzimos limites por dados para tentar passar no gate 3× do OPPO; se o jogo agradar
mas o gancho não, testamos a Opção B uma vez (+1 semana). Critérios pós-lançamento
(retenção, receita) ficam para outra decisão antes do RT-9. Sem teto de esforço por ora.

## 2026-11-20 — D2 — Gancho do jogo (reapresentada após a varredura) — **A** — usuário

**Texto aprovado:** o protótipo (RT-2) será construído com a Opção A: o jogador corre uma
fase de verdade que define a quantidade e a composição do exército, e depois o exército é
lançado contra uma torre com vida e defesas. A promessa de venda é a torre, não a corrida.
Um traço da Opção B (a torre mexe nos portões) só nos chefes, e o protótipo deixa a B
alternável para teste.

**Base:** `docs/varredura.md` (2026-11-20): "corra e depois ataque" é padrão do gênero; não
foi achado jogo que una corrida real e assalto a torre com defesas. Limite: só texto de
fichas, sem capturas. Substitui a linha "D2 — adiar" acima; o portão RT-3 (D16) continua
sendo o teste de que o gancho é sentido como diferente.

## 2026-11-20 — D14 — Plataforma da primeira versão — **A** — usuário

**Texto aprovado:** a primeira versão do Runner vs Tower sai só para Android (Google Play).
iOS fica fora até uma decisão nova, depois de ver o resultado do Android.

## 2026-11-20 — D15 — Prioridade entre Wild Pack e Runner vs Tower — **B** — usuário

**Texto aprovado (opção B, a recomendação era A):** os dois jogos andam no mesmo ritmo; o
Wild Pack não passa automaticamente à frente quando precisar de atualização. Sem prazo fixo
para o novo jogo.

**Risco registrado:** um incidente no Wild Pack (bug, política da Play, anúncios) pode ficar
esperando enquanto o novo jogo avança (chance baixa, impacto alto: a conta da Play é a mesma).
**Como mitigar sem mudar a decisão:** o maestro avisa o usuário na hora em que um incidente
do Wild Pack aparecer, e a prioridade naquele caso volta a ser decisão dele.

## 2026-11-20 — D1 — Nome do jogo — **nome de trabalho "Claybreak"** — usuário

**Texto aprovado:** o nome de trabalho do jogo passa a ser **Claybreak** (antes: "Runner vs
Tower"). É provisório: a checagem oficial de marca (bases de marcas) e a varredura de
colisão na Play ainda precisam ser feitas antes de gastar com arte, ícone ou domínio
(RT-4 e RT-9).

**Base:** `docs/varredura.md` (busca web de 2026-11-20, não oficial): nenhum app com o nome
exato; existem o jogo de navegador *Claybreak Range* e o histórico *Clay Jam* (colisão
baixa a média).

**Não alterado nesta decisão:** o nome do repositório (`runner-vs-tower`), da pasta, o
application ID provisório (`com.jungledegree.runnervstower`) e o nome de exibição. Renomear
fica para quando o nome for confirmado pela checagem de marca; o application ID, em
especial, não deve mudar depois da primeira publicação.

## 2026-11-20 — D4 — Medição de jogadores (analytics) — **A** — usuário

**Texto aprovado:** o Claybreak terá, a partir da RT-7, medição mínima e consentida: só D1 e
D7 (quem volta 1 e 7 dias depois de instalar), aceite do anúncio recompensado e início/fim
de fase (onde o jogador começa e desiste). Ferramenta gratuita, escolhida numa ficha própria
antes da RT-7; nada é instalado antes disso.

**Ajustes da segunda opinião (Fable), incorporados:** funil de fases (início/fim) incluído
para o ajuste de dificuldade da RT-10; definir um número mínimo de instalações antes de ler
D1/D7 (com poucas dezenas, o número é ruído); o Claybreak terá política de privacidade e Data
safety próprias, declarando tudo o que o SDK coleta (a do Wild Pack diz "sem analytics").
Play Console não dá D1/D7 de "voltou a jogar" (memória, não verificado).

## 2026-11-20 — D5 — Recompensas de retorno — **B** — usuário

**Texto aprovado:** só no Claybreak (a regra do Wild Pack continua valendo lá), reabrir o
escopo para uma **recompensa diária** simples, local, sem servidor e sem punição por faltar.
Missões diárias só se o D7 do soft launch ficar abaixo da meta (12%). Eventos temporários só
depois do lançamento.

**Riscos registrados:** sem notificação push (regra do GDD), a recompensa diária tem efeito
menor; relógio local pode ser burlado (impacto baixo, jogo sem ranking); valores dependem da
economia da RT-5.

## 2026-11-20 — D6 — Monetização da v1 — **B** — usuário

**Texto aprovado:** a v1 terá anúncio recompensado (opcional, ganho explicado antes) e
anúncio intersticial entre fases com limite. O intersticial fica **pronto mas desligado** na
primeira turma do soft launch, até haver uma medida limpa de retenção; os limites (mínimo de
fases e intervalo) são definidos depois do RT-3, com o eCPM real do Wild Pack. **Sem compra
dentro do app** na v1 (nem "remover anúncios"); reavaliar com dados do soft launch.

**Por quê:** compra no app exige Play Billing, perfil de comerciante, dados fiscais,
testadores de licença, restauração de compra sem backend e suporte a reembolsos — peso
contínuo para duas pessoas. O intersticial ligado cedo pode derrubar o D1/D7 que o soft
launch quer medir (segunda opinião do Fable).

**Risco registrado:** avaliações reclamando de anúncio quando o intersticial for ligado sem
opção paga de remoção (chance média, impacto baixo; limites conservadores).

## 2026-11-20 — T-RT2-1 — Variante de lançamento do protótipo — **L1 "soltar em ondas"** — técnica (sessão RT-2)

L1 (arrastar escolhe a faixa, segurar solta um fluxo contínuo) em vez de L2 (avalanche de um
toque). Motivo: a fileira de portões do assalto e a muralha só viram decisão se o jogador pode
trocar de faixa enquanto lança; L1 também é o caso mais caro da entrada. L2 cabe depois como
variante se o RT-3 pedir. Detalhes em `docs/rt2-prototipo.md` seção 2.

## 2026-11-20 — T-RT2-2 — Portões do Claybreak escritos no jogo, não levados ao kit — técnica (sessão RT-2)

Os portões e o percurso do Wild Pack ficaram fora do kit (K1) presos ao `GameManager` dele.
Levá-los ao kit agora exigiria desmontar o fluxo do Wild Pack e passar pelo aceite dele, grande
e arriscado para um protótipo de uma semana; a regra aqui é outra (o portão também age sobre um
fluxo de unidades no assalto). Código pequeno no jogo (`GateMath`, `RunGateCourse`); a comparação
para a pauta do kit está em `docs/rt2-prototipo.md` seção 4.

## 2026-11-20 — T-RT2-3 — Sons placeholder sintetizados — técnica (sessão RT-2)

O kit 0.1.0 só tem o motor de som; os clipes são conteúdo do Wild Pack e não podem ser copiados.
O construtor do protótipo gera WAVs simples por código (sem fonte de terceiros, sem licença a
controlar). Trocados por áudio de verdade na RT-8.

## 2026-11-20 — T-RT2-4 — ID de app de exemplo do AdMob no protótipo — técnica (sessão RT-2)

O SDK de anúncios de que o kit depende exige um ID de app no manifesto Android. O protótipo não
mostra anúncio; usa o ID público de exemplo do Google (`ca-app-pub-3940256099942544~3347511713`),
que não pertence ao estúdio. IDs reais só na RT-7 (decisão D6).

## 2026-11-20 — T-RT2-5 — Medição do gate no protótipo — técnica (sessão RT-2)

APK de medição = release com `RELEASE_MEASUREMENT`; nível próprio (`DeviceGateLevel`) que começa
sozinho e mantém 300 unidades em voo e o canhão no limite de 12 pedras pelo tempo da medição;
script `Tools/rt2-gate.sh` sobre as ferramentas do kit. Falhou → baixar limites por dado
(unidades em voo, depois pedras), nunca o gate.

## 2026-11-20 — T-RT2-6 — "Multidão" mínima do gatilho de parada do R3 — técnica, a confirmar no RT-3

150 unidades em voo (metade do pool). Se o gate 3× só passar abaixo disso, o gatilho de parada do
R3 (`riscos-e-decisoes.md`) dispara e o RT-3 decide.

## 2026-11-20 — D13 / RT-3 — Portão de teste com 5 testadores — **dispensado** — usuário

Pergunta: o RT-3 (5 testadores de fora, portão "3 de 5 pedem de novo") é preciso para publicar?
Resposta dada: não é exigência da Google Play; era um portão interno para evitar investir ~17 semanas
num jogo que não agrada. Opções apresentadas: leve (5 pessoas do círculo, 1 fim de semana —
recomendada), mínimo (só o casal decide), juntar com o teste fechado da Play.
**Decisão do usuário:** seguir sem os testes. Ele jogou o protótipo, gostou, venceu na 2ª tentativa
e quer terminar o projeto de qualquer forma ("é um projeto legal que quero terminar").
Consequências: RT-3 dispensada; D13 deixa de existir; o critério de parada de D16 (que era só o
portão RT-3) fica sem gatilho antes do lançamento — os critérios pós-lançamento continuam para
antes do RT-9. Risco aceito: o jogo só foi validado pelo próprio estúdio; a primeira opinião de fora
virá no teste fechado da Play (se a conta exigir) ou no soft launch (RT-10). T-RT2-6 (multidão mínima
de 150) fica como limite técnico, sem portão: o gate 3× já passou com 299 em voo.

## 2026-11-20 — RT-4 — Aceite da fatia sem os testadores da RT-3 — ajuste de plano (sessão RT-4)

Com a RT-3 dispensada (D13), o aceite da RT-4 "segundo teste informal com os mesmos 5 + 2 novos" não
tem mais a quem se referir. Troca registrada no plano: **o usuário e a Flávia jogam a fatia no OPPO e
respondem "voltaria amanhã?"** (sem critério numérico).

## 2026-11-20 — T-RT4-1 — Fatia vertical numa cena só, conteúdo como código — técnica (sessão RT-4)

O mundo inteiro (7 fases, 3 corpos de torre, defesas, menu, HUD, resultado) vive numa cena só, com
tudo pré-alocado; trocar de fase reposiciona objetos, nunca cria (regra 2.2.1). As fases são escritas
em `Assets/Claybreak/Editor/WorldContent.cs` e o construtor regrava os assets a cada build: ajuste de
balanço vira mudança de código revisável, e um ajuste feito à mão no Inspector não se perde em silêncio.
Módulo renomeado de `Prototype/` para `Content/` (cena `Claybreak.unity`), com os `.meta` preservados.

## 2026-11-20 — T-RT4-2 — Menu, HUD e resultado escritos no jogo com as peças de UI do kit — técnica (sessão RT-4)

O kit (até UI.4) tem as peças de interface (`ClayUi`: pílula, sombra, brilho, aperto, área de toque,
ícones desenhados), mas não tem telas: `MainMenuView`/`GameResultView` ficaram no Wild Pack e falam de
moedas, nível e URL dele; levá-las ao kit exigiria desmontar o fluxo do Wild Pack com o aceite dele.
As telas deste jogo (`ClaybreakScreens`, `ClaybreakHud`) usam só as peças do kit. Candidatos ao kit
quando houver segundo uso: "tela inicial com cartões" e "resultado com estrelas".

## 2026-11-20 — T-RT4-3 — Sons próprios do jogo fora dos papéis do kit — técnica (sessão RT-4)

O motor de som do kit tem papéis fixos (`GameSound`). Queda da torre, tiro do canhão, andar caindo,
muralha, varredor, caixote e chefe são tocados por `ClaybreakSfx` (vozes pré-alocadas), respeitando o
mudo e a vibração do kit. Pauta do kit: uma tabela de "sons extras" no `ThemeAudio` eliminaria a classe.

## 2026-11-20 — T-RT4-4 — Unidade especial "Bruto", upgrade e save — técnica (sessão RT-4)

- Unidade especial (GDD 6 "Pesada"): o **Bruto**. Destrava ao vencer a fase 3; aparece em caixotes na
  corrida (gancho A: a corrida decide a composição); sai a cada 3º lançamento; maior, mais escuro, 4× de
  dano na torre e na muralha, aguenta 1 golpe (canhão ou varredor). Clones dos portões ×N são comuns.
- Upgrade (GDD 6): **exército inicial**, 6 degraus (+5 a +46 unidades), pago com moedas das fases.
- Save: JSON versionado (`SaveData` v1) no PlayerPrefs, leitura tolerante (save danificado ou de versão
  futura começa do zero, sem travar); valores fora da faixa são limitados. Preferências de som e
  vibração continuam nas chaves do kit.
- Depois do chefe o mundo recomeça com torres e muralhas 25% mais fortes por volta.
- Estrelas por sobreviventes (≥ 50% = 3, ≥ 20% = 2, senão 1); moedas = prêmio da fase + sobreviventes +
  bônus por estrela; derrota paga 1/8 do prêmio.

## 2026-11-20 — T-RT4-5 — Nível do gate com a torre mais pesada — técnica (sessão RT-4)

O nível de medição usa o corpo do chefe (o mais pesado), as três defesas ligadas (muralha, canhão com
12 pedras, varredor) e 300 unidades em voo recicladas. O validador reprova se faltar alguma condição.

## Fichas D17 e D18 (respondidas em 2026-11-20; texto original mantido)

### DECISÃO D17 — Direção de arte da torre e do chefe

O que você está aprovando: a aparência final da torre comum (fases 1, 2, 4 e 6) e do chefe (fase 7)
do primeiro mundo, entre as opções desenhadas; a escolhida vira a arte final da fatia e o modelo das
próximas torres.

Por que agora: a RT-4 pede arte final de pelo menos 1 torre e 1 chefe, e o plano exige a sua aprovação
da direção. Nada mais está travado: o jogo já roda com a opção recomendada (A e A) como provisória;
trocar é mudar duas linhas e reconstruir a cena.

Contexto que você precisa saber:
- Imagens: `docs/art/rt4/torre-opcoes.png` e `docs/art/rt4/chefe-opcoes.png` (letras A, B, C da
  esquerda para a direita); a torre A e o chefe A como aparecem no assalto (distância real de jogo)
  em `docs/art/rt4/jogo-assalto-torre.png` e `docs/art/rt4/jogo-assalto-chefe.png`; o menu em
  `docs/art/rt4/jogo-menu.png`. Cópias em `C:\temp\rt4\art\`.
- Todas são feitas de formas simples (blocos, cilindros, esferas) montadas por código — meio gratuito e
  próprio, sem ferramenta, asset ou geração de imagem paga (fato: é como a cena é construída).
- Cada torre tem 4 andares empilhados; cada andar que cai some de cima para baixo durante o assalto (é
  o que mostra o progresso). O canhão fica na frente.
- Direção do GDD (fato, seção 9 e seção 2): adulta, paleta escura e quente, torres com atitude
  (fortaleza, forja, fábrica, ruína), nada de castelo de brinquedo, sem rosto nem olhos.
- A forja (opção B da torre) já é a segunda torre do mundo (fases 3 e 5), seja qual for a escolha.

Opções (torre):
A) Bastião de pedra — fortaleza quadrada de pedra clara, ameias, estandartes vermelhos, tochas e um
   braseiro no topo (sem bandeira, depois da segunda opinião).
   + Lê bem de longe; contrasta com a forja das fases 3 e 5 e com a pista marrom.
   - Riscos: pode parecer "castelo genérico" (chance média; impacto baixo) — dá para dar atitude com
     detalhes depois (espetos, rachaduras). Volta atrás? sim, fácil.
B) Forja de ferro — tambores pretos com frestas brilhando, chaminé.
   + A mais "adulta" e marcante.
   - Riscos: torre comum e segunda torre ficariam iguais (chance alta; impacto médio: o mundo perde
     variedade) — exigiria desenhar outra segunda torre. Volta atrás? sim.
C) Ruína de barro — tambores de terracota tortos, rachaduras, musgo.
   + Casa com o tema massinha.
   - Riscos: a inclinação lê como "já quebrada" antes de levar dano (chance média; impacto médio na
     leitura do progresso). Volta atrás? sim.

Opções (chefe):
A) Cidadela gêmea — duas torres redondas laterais, coroa de espetos, portão com grade incandescente.
   + Silhueta claramente maior e diferente das torres comuns.
   - Riscos: parecida com o bastião A (chance média; impacto baixo) — a coroa e as torres laterais
     separam. Volta atrás? sim.
B) Colosso-forja — fornalha gigante com núcleo brilhando atrás de uma grade e duas chaminés.
   + Muito imponente.
   - Riscos: o brilho laranja compete com o aviso do canhão e com os portões (chance média; impacto
     médio na leitura). Volta atrás? sim.
C) Totem de barro — anéis de barro empilhados com chifres de osso.
   + O mais estranho e memorável.
   - Riscos: os chifres leem como pedaços soltos (chance média; impacto baixo); fica próximo da ruína C.
     Volta atrás? sim.
D) Adiar — segue com A e A provisórias até você jogar a fatia. Custo: a RT-4 fica com "arte final"
   pendente de aprovação.

Recomendação: torre A + chefe A — a dupla com melhor leitura nas 3 faixas e a poucos pixels, e o mundo
fica com três silhuetas distintas (bastião, forja, cidadela).
Segunda opinião (fable): concorda com o chefe A; discordou da torre A como estava (marrom sobre
cenário marrom, a de menor contraste, e com a bandeira lembrando "castelo de brinquedo") e pediu
captura na distância de jogo. Incorporado: pedra clara, bandeira trocada por braseiro, captura
`jogo-assalto-torre.png`. Sugeriu também, como alternativa, a ruína C "endireitada" (contrasta e casa
com o barro) — se preferir, responda "torre C reta".
Se você não responder: o jogo segue com A e A como provisórias; nada mais espera por isso.

Responda: "torre A, chefe A" (ou outra combinação), ou "explica melhor".

**Resposta do usuário (2026-11-20): torre A, chefe A** — a recomendação. As provisórias viram a arte
final da fatia. Conferir no aparelho que a pedra da torre A ficou clara (a imagem de comparação
`torre-opcoes.png` ainda mostra a versão marrom).

### DECISÃO D18 — O nome "Claybreak": seguir, trocar ou checar à mão

O que você está aprovando: o que fazer com o nome de trabalho "Claybreak" depois da checagem gratuita
de marca de 2026-11-20.

Por que agora: o plano pede a checagem antes de arte final e ícone. Não trava a RT-4: as telas do jogo
não mostram o nome (o menu diz "STORM THE TOWER"); só o nome do app instalado no celular ainda é
"Claybreak", para testes internos. Precisa sair antes do ícone e da ficha da loja (RT-9).

Contexto que você precisa saber (pesquisa gratuita de 2026-11-20):
- Lojas: existe um jogo de navegador **"Claybreak Range"** (tiro ao prato, da Gudossi, listado para PC,
  Android e iOS, lançado em jun/2026; fato: playgama.com/game/claybreak-range) e **"Claybreaker - VR
  Clay Shooting"** no Steam (Ammonite Design; fato: store.steampowered.com/app/657450). Gênero
  diferente do nosso. Na Google Play não apareceu app chamado "Claybreak".
- Marcas: nas bases que abriram, nenhuma marca "CLAYBREAK" nas classes 9 (software e jogos) e 41
  (entretenimento). Há "CLAYBREAKER" nos EUA na classe 1 (produto químico de perfuração), sem relação.
  USPTO, EUIPO/TMview e WIPO não carregaram sem navegador (resultado parcial).
- **O INPI (Brasil) não abriu** para a busca automática. Para conferir à mão (5 minutos, grátis):
  busca.inpi.gov.br/pePI → "Continuar" → Marca → Pesquisa básica → CLAYBREAK com pesquisa "Radical" →
  olhar as classes 9 e 41; repetir com "CLAY BREAK".
- A varredura anterior (D1) também citou o histórico *Clay Jam* (nome parecido, colisão baixa a média).
- Atenção (corrigido pela segunda opinião): "Claybreak Range" **também é jogo** listado para Android,
  portanto nas mesmas classes 9 e 41 que as nossas; só o gênero é outro. Lançado em jun/2026, o dono
  pode registrar a marca antes de nós (não verificado se já registrou).
- Inferência nossa: risco jurídico baixo a médio; a busca na loja vai misturar os resultados.

Opções:
A) Seguir com "Claybreak" como nome de trabalho; você faz à mão a busca do INPI (passo acima) e, se
   quiser, também a do TMview (tmdn.org/tmview) e a do USPTO (tmsearch.uspto.gov), grátis, com
   CLAYBREAK; a sessão da RT-9 leva dois nomes reserva já checados; nome final antes da RT-9.
   + Nada muda agora; o jogo continua sem o nome na arte.
   - Riscos: se o INPI tiver registro, troca-se depois (chance baixa; impacto baixo agora, porque ícone
     e ficha ainda não existem). Volta atrás? sim, fácil.
B) Trocar já o nome de trabalho (ideias não checadas: "Clay Siege", "Mudstorm", "Clayforce") e fazer
   nova checagem.
   + Evita a mistura de busca com "Claybreak Range".
   - Riscos: a nova checagem pode achar outro conflito (chance média); gasta uma sessão. Volta atrás? sim.
C) Fixar "Claybreak" como nome final agora.
   - Riscos: mistura de busca na loja (chance alta; impacto médio no tráfego orgânico) e INPI não
     checado. Volta atrás? com custo depois da publicação.

Recomendação: A — nada da fatia depende do nome, e a decisão final fica melhor perto da ficha da loja,
com o INPI conferido por você.
Segunda opinião (fable): concorda com A, desde que o risco seja dito como "mesma classe" (corrigido
acima) e a checagem manual inclua TMview e USPTO (incluído na opção A).
Se você não responder: segue A (o nome não aparece na arte do jogo).

Responda: A, B (com o nome que preferir), C, ou "explica melhor".

**Resposta do usuário (2026-11-20): B — trocar o nome de trabalho para "Clay Siege".** Próximo passo:
checagem gratuita de marca e lojas para "Clay Siege" (mesmo roteiro da D1/D18, INPI à mão se não
abrir) e troca do nome do app instalado; nome final continua confirmado antes da RT-9.

## 2026-11-20 — D18 (continuação) — Checagem gratuita de "Clay Siege" — sessão RT-4

Busca de 2026-11-20 por "Clay Siege", "ClaySiege", "Siege of Clay" e "Clay Sieges":
- **Lojas:** Google Play, App Store (busca pública da Apple), Steam e itch.io (tag "clay") abriram e
  **nenhum app ou jogo tem esse nome**. Os mais próximos são jogos só com "Siege" (Siege Arena da Voodoo,
  City Siege, Hero Squad: Battle Siege) e jogos de massinha com outros nomes (Clay Guys, Clay Jam Classic,
  Clay Soldiers, No Man's Clay).
- **Marcas:** no espelho Trademarkia dos EUA não há CLAY SIEGE; "SIEGE" sozinho é palavra muito usada,
  com marca viva na classe 41 (Georgia Game Developers Association) e outra nas classes 9/36 — o "Clay"
  é o que torna o nome distinto (inferência nossa). **USPTO, EUIPO/TMview, WIPO e INPI não abriram** para
  busca automática.
- **Web:** nenhuma empresa ou marca com esses nomes.
- **Resultado:** sem conflito no que foi acessível; **não é nome liberado**. Antes da RT-9, conferir à
  mão (grátis, no navegador) INPI (busca.inpi.gov.br/pePI → Marca → Pesquisa básica → "CLAY SIEGE",
  pesquisa "Radical", classes 9 e 41), TMview (tmdn.org/tmview) e USPTO (tmsearch.uspto.gov).
- **Feito:** o nome exibido do app passou a "Clay Siege" e o menu mostra "CLAY SIEGE" com a chamada
  "STORM THE TOWER".

## 2026-11-20 — T-RT4-6 — Troca de nome só no que aparece — técnica (sessão RT-4)

Com o nome de trabalho "Clay Siege" (D18), muda só o nome exibido (`PlayerSettings.productName`, que vira
o rótulo do app no Android) e o título do menu. O application ID `com.jungledegree.runnervstower`, os
namespaces e assemblies `Claybreak`, a pasta `Assets/Claybreak`, a chave do save (`Claybreak.Save`) e o
repositório ficam como estão: trocar o ID quebraria a instalação por cima e o save do aparelho, e os
nomes internos não aparecem para o jogador. Renomear o ID, se for preciso, só uma vez e antes da
primeira publicação (RT-9).

## 2026-11-20 — D17 (continuação) — Arte final aplicada — sessão RT-4

Torre A (bastião de pedra clara, braseiro no topo) e chefe A (cidadela) passam de provisórios a arte
final da fatia (`TowerArt.ChosenTower`/`ChosenBoss`). As imagens de comparação de `docs/art/rt4/` foram
regeradas: a versão anterior saiu sem a luz do sol (só luz ambiente) e mostrava a torre A marrom escura;
o jogo já usava a pedra clara.

## 2026-11-20 — T-RT5-1 — Meta como catálogo de dados — técnica (sessão RT-5)

Tudo o que a meta oferece fica num asset só, `ClaybreakCatalog` (escrito por `WorldContent.WriteCatalog`):
mundos em ordem com a trava de estrelas, 4 trilhas de upgrade (exército, dano, portão, lançamento), 3
elites (Bruto, Corredor, Guardião) com loadout de 2 vagas, 6 skins. O mundo (`ClaybreakWorld`) ficou só
com id, fases e regra da volta; o upgrade e o Bruto saíram dele. As regras ficam em `Progression`
(pura, testada). O construtor monta uma linha de loja por item e uma linha por mundo a partir do
catálogo: mundo, item ou preço novo é dado + reconstruir, nunca código. O kit `studiokit` não tem save
nem economia; tudo fica no jogo (se o Wild Pack precisar do mesmo, vira pauta do kit).

## 2026-11-20 — T-RT5-2 — Save versão 2 por ids estáveis, migração do v1 — técnica (sessão RT-5)

- O save guarda só ids e contagens (`world1`, `army`, `brute`, ...), nunca índices: conteúdo novo não
  quebra save; id removido some na normalização. Os ids do save v1 ficam no catálogo para sempre (o
  validador reprova se saírem).
- Save v1 da fatia migra para v2 mantendo moedas, estrelas, volta, degrau do exército e o Bruto (que
  continua equipado, como era na fatia). O JSON original fica uma vez em `Claybreak.Save.backup.v1`.
- Leitura tolerante e limitada: JSON acima de 64 KB recusado, listas cortadas em 256, números limitados,
  save danificado ou de versão futura começa do zero sem travar (entrada externa, `decisao.md` seção 5).
- **Validador de save** (`SaveValidator`) roda no validador do jogo sobre saves de exemplo de cada versão
  (`Assets/Claybreak/Editor/SaveFixtures`) e nos testes; o save normalizado tem de passar e sobreviver a
  gravar e ler de novo.

## 2026-11-20 — T-RT5-3 — Elites, upgrades e skins no jogo — técnica (sessão RT-5)

- Elites por vaga do loadout: cada tipo tem tamanho, cor, dano, armadura e velocidade próprios; os
  caixotes da corrida alternam entre os tipos equipados; sai um elite a cada 3 lançamentos (dado).
- Dano: multiplicador com sobra acumulada (um +15% é exato num fluxo de golpes inteiros). Portão: soma
  em todo portão "+" da corrida (o rótulo mostra o valor final). Lançamento: multiplica unidades/segundo.
- Skin: cor da massinha do líder, da multidão e de toda a reserva, aplicada no menu (nada criado em
  jogo). A cor do respingo continua a do tema: o kit não permite trocá-la em tempo de jogo (pauta do kit).
- Guardião só na loja (a segunda opinião mostrou que, grátis na fase 6, o preço de 900 virava armadilha).
- O nível do gate roda o **loadout máximo** (todos os upgrades no topo, 2 elites, skin mais cara) e mantém
  o dano fixo da fatia na torre, para a torre sem fim durar a medição inteira.

## 2026-11-20 — T-RT5-4 — Tabela de economia gerada — técnica (sessão RT-5)

`EconomyReport` joga um jogador simulado com as regras reais e escreve `docs/rt5-economia.md` (passo
`economy` do `Tools/rt4-check.sh`). É a base de tempo da ficha D19 e a ferramenta para recalibrar com os
dados do soft launch: trocar as premissas pelas medidas e rodar de novo.

## 2026-11-20 — T-RT6-1 — Fases como dado gerado por perfil — técnica (sessão RT-6)

Toda fase é um `LevelSpec` (dado puro) escrito no asset da fase pelo conteúdo. As fases novas saem de um
`WorldRecipe` por mundo (o "ChallengeDifficultyProfile"-like do GDD 6) pelo `LevelGenerator`, determinístico
(mesma semente, mesmas fases em qualquer máquina). A vida da torre é uma fração do potencial da fase vezes o
dano esperado do mundo, então um layout mais difícil vem com torre mais fraca e vice-versa; fases feitas à
mão (as 7 da fatia) entram por índice e as geradas sobem entre elas. Gerador e perfil ficam no jogo, não no
kit: o kit não tem conceito de torre nem de fase de assalto (se o Wild Pack quiser fases por perfil, vira
pauta do kit).

## 2026-11-20 — T-RT6-2 — Visual por mundo pré-alocado na cena única — técnica (sessão RT-6)

Cada mundo tem um `WorldLook` (estilo de cenário e paleta) no próprio asset do mundo. O construtor monta um
conjunto de cenário por mundo e um material de pista por mundo; `WorldScenery` mostra um conjunto e aplica
céu, luz ambiente e sol ao preparar a fase. Continua uma cena só, nada criado em jogo (2.2.1); o custo é
memória de malhas estáticas inativas (pequena: primitivas). Torres: um corpo por `TowerKind`, como na RT-4;
`TowerArt.StyleFor` diz o estilo de cada tipo (uma linha por tipo; trocar a arte aprovada é trocar a linha).

## 2026-11-20 — T-RT6-3 — Escudo e regras de chefe como dado — técnica (sessão RT-6)

Escudo (4ª defesa do GDD 4.3): gerador numa faixa, cúpula na frente da torre, fração de bloqueio por fase; o
dano bloqueado usa a mesma sobra acumulada do upgrade de dano (metade bloqueada é exatamente metade). Chefe
= fase com `BossRule` (antes, o tipo de torre "Boss" e um booleano); quatro regras escritas no jogo, uma por
mundo. O nível de gate de cada mundo roda a regra e o escudo do mundo, com o escudo de pé o tempo todo (a
cúpula transparente é a parte mais cara para a GPU).

## 2026-11-20 — T-RT6-4 — Voltas ajustadas ao poder do jogador; save v3 — técnica (sessão RT-6)

Correção pedida na ficha D19: nas voltas, a vida das torres também cresce com (poder ÷ dano esperado do
mundo)^0,7, nunca abaixo de 1; a primeira passada nunca muda. O expoente fica no asset do mundo [P]. Save
versão 3 por causa do mundo 1 com 10 fases (estrelas do chefe mudam de lugar); v1 e v2 migram, e os saves de
exemplo e os testes cobrem as três versões.

## 2026-11-20 — T-RT6-5 — Pagamento dos mundos e total da loja (D19 A) — técnica (sessão RT-6)

Simulação (`docs/rt6-economia.md`, mesmas premissas da RT-5): cada mundo paga mais que o anterior (prêmios
40–200 no mundo 1, 110–350 no 2, 170–500 no 3, 240–700 no 4). Sem mudança, a primeira passada dos 4 mundos
(~13,2 mil moedas) pagaria quase a loja inteira da RT-5 (13.380), e a loja acabaria junto com o conteúdo
(risco apontado na D19). Os preços aprovados ficam iguais; entram 3 skins nas cores dos mundos novos
(MIRE, do pântano, 1.500; CINDER, da fundição, 2.000; FROST, do gelo, 2.500): loja de 19.380, a primeira passada paga ~68% dela e
o resto sai em ~10 min de voltas do mundo 4 (loja inteira em ~53 min simulados, 63 fases). O dano esperado
de cada mundo (1,0 / 1,3 / 1,5 / 1,75) acompanha os upgrades que a simulação já comprou ao chegar nele.
Recalibrar no soft launch com dados reais.

## 2026-11-20 — Gate 3× uma vez por entrega — usuário

Resposta do usuário ("Sim, uma vez só", via maestro): a medição de desempenho no OPPO (gate 3×) roda **uma
vez por entrega**, no fim, no mundo/nível mais pesado, e não mais por mundo; repete só se sair do limite.
Vale para as próximas entregas e para o aceite da RT-6. Na RT-6 a decisão chegou depois das medições por
mundo; o caso mais pesado foi o mundo 4 (CPU p95 até 9,1 ms, GPU 4,4 ms, quadro p95 16 ms, 197 MB), que
vale como a rodada final. O app de medição é fechado no celular ao terminar.

## 2026-11-20 — T-RT7-1 — Consentimento único e IDs de anúncio como dado, no kit — técnica (sessão RT-7)

O serviço de premiado do kit fazia sozinho o fluxo UMP e trazia a unidade de produção do Wild Pack fixa no
código: num segundo jogo, um build de release mostraria a unidade de outro app. Agora o kit tem
`MobileAdsGate` (UMP → `MobileAds.Initialize` uma vez por app, só com `CanRequestAds`), `AdUnitSettings`
(asset com as unidades de produção do jogo; vazio = unidades de teste do Google) e `InterstitialAdService`
+ `InterstitialPacing` (limites como dado, testados em EditMode). O premiado passou a usar o portão comum e
lê o `AdUnitSettings` quando atribuído; sem ele, mantém a unidade antiga (o Wild Pack não muda de cena nem de
comportamento). Pendência para o Wild Pack/kit: dar ao Wild Pack o seu `AdUnitSettings` e tirar a constante
do kit.

## 2026-11-20 — T-RT7-2 — Medição atrás de uma porta, sem SDK — técnica (sessão RT-7)

D4 diz "nada é instalado antes" da escolha da ferramenta. O kit ganhou `PlayerMetrics` (lista fechada de 4
eventos: `game_session` com dias desde a instalação, `level_start`, `level_end`, `rewarded_ad` com
oferecido/aceito/ganho; valores curtos, sem nenhum ID) e `IMetricsSink`. O release instala `NullMetricsSink`
e não permite coleta; builds de desenvolvimento escrevem só no log do aparelho. Escolhida a ferramenta (D21),
entra um adaptador e a coleta passa a seguir o consentimento.

## 2026-11-20 — T-RT7-3 — Premiado, continuar, intersticial e presente diário no jogo — técnica (sessão RT-7)

Usos do GDD 7.2 implementados: **dobrar as moedas** no resultado (uma vez por resultado) e **continuar uma
vez por fase** quando o exército cai no assalto (volta metade do exército que chegou à linha; oferta com "NO
THANKS" claro; só com pelo menos 10 unidades na linha). Os dois só aparecem com anúncio carregado e o ganho
escrito no botão. "Girar a recompensa do chefe" e "reforço no início" ficaram de fora (o GDD os marca como
propostas; dois usos bastam para medir o aceite). Intersticial: só depois de vitória, ao tocar NEXT, nunca
logo depois de um premiado escolhido; limites [P] 3 fases e 3 min antes do primeiro e entre dois; **desligado**
por `MonetizationContent.InterstitialOn` (D6). Presente diário (D5): um por dia do calendário local, ciclo
50-75-100-125-150-200-300 moedas [P] que só anda quando se pega (faltar não zera). Save continua na versão 3
(campos novos aditivos: `firstDay`, `dailyLastDay`, `dailyClaims`; ausentes leem 0 = "nunca").

## 2026-11-20 — T-RT7-4 — Estatística de hardware do Unity desligada — técnica (sessão RT-7)

`ProjectConfiguration` grava `submitAnalytics = 0` (Player setting de estatística de hardware enviada ao
Unity), para que o único SDK de rede do build seja o de anúncios que a política declara. Serviços Unity já
estavam desligados (`UnityConnectSettings`).

## Ficha D20 (RT-6, respondida em 2026-11-20: A)

### DECISÃO D20 — Arte dos mundos 2, 3 e 4 (paleta, torre e chefe)

O que você está aprovando: a aparência dos três mundos novos do lançamento, com a paleta, a torre e o chefe
marcados como recomendados abaixo (feitos por código, com formas simples, como a arte da fatia), como
**provisória até o soft launch** (lançamento de teste); trocar qualquer item por outra opção desta ficha é
trocar uma linha e reconstruir.

Por que agora: o plano pede a sua aprovação da arte dos mundos na RT-6 (conteúdo). Não trava nada: o jogo
já roda com as recomendações. Trocar é barato até o soft launch; depois, mudar a cara de um mundo que os
jogadores já viram pesa mais.

Contexto que você precisa saber:
- Os 4 mundos de 10 fases (D12 = A) estão prontos e jogáveis; o mundo 1 é o da fatia (arte aprovada na D17:
  bastião de pedra e cidadela, chão marrom e braseiros laranja). Cada mundo novo tem cenário próprio, uma
  torre nova, um chefe novo com regra própria, e reaproveita a torre do mundo anterior em 2 das 9 fases
  comuns (fato: conteúdo da RT-6).
- Tudo é feito por código, com caixas, cilindros e esferas de cor lisa, sem ferramenta ou asset pago
  (fato). O GDD (seção 9) pede paleta noturna e quente, adulta, torres com atitude (fortaleza, forja,
  fábrica, ruína) e massinha arredondada; as torres daqui são de formas duras, como as da fatia; "sem
  rostos" é regra das decisões D17/RT-4 (fato).
- As folhas de opções (`docs/art/rt6/`, A à esquerda) usam uma câmera parecida com a do jogo, mas um pouco
  mais afastada (a torre aparece menor que no jogo); as capturas do jogo de verdade, com a torre nova de
  cada mundo e o chefe, estão em `docs/art/telas/jogo-mundoN-fase.png` e `-chefe.png` (fato).
- As recomendações passaram no teste de desempenho do OPPO (gate 3×) com o chefe de cada mundo: quadro de
  16 ms (60 por segundo, 3× de folga), memória ~200 MB. As opções B não foram medidas no aparelho; são as
  mesmas peças, e uma troca seria medida de novo (fato/inferência nossa).
- Limites conhecidos (segunda opinião, conferido): a neblina de cada mundo tinge os portões (no mundo 4 o
  vermelho fica rosado e o azul fica perto da pista azul e dos cristais); quase todas as torres são pilhas de
  andares que afinam para cima; as capturas não mostram o exército nem números nos portões. A legibilidade
  com o exército correndo só se confere jogando.
- Regras de chefe (já no jogo, não fazem parte desta decisão): mundo 2 — o escudo volta a cada andar
  derrubado; mundo 3 — canhão e varredor aceleram a cada andar; mundo 4 — o melhor portão multiplicador vira
  divisor a cada andar.

MUNDO 2 — pântano (introduz o escudo: um gerador numa faixa que, de pé, faz a torre ignorar parte do dano)
- Paleta: **A (recomendada)** noite verde-azulada com lanternas verdes · B lodo âmbar com lampiões laranja.
- Torre: **A** forte de madeira escura sobre palafitas, paliçada e lanternas · B ruína de barro inclinada com
  musgo (era a opção C da D17; lê melhor no escuro, mas parece mais "brinquedo").
- Chefe: **A** campanário de pedra meio afundado, arcos acesos e um sino · B totem de anéis de barro com
  chifres (opção C da D17).
- Atenção: o mundo 2 A é o mais escuro; a torre de madeira escura é o item que pior se destaca do fundo.

MUNDO 3 — fundição
- Paleta: A fuligem e brasa (preto avermelhado, metal laranja) · **B (recomendada)** fumaça amarelada com
  lâmpadas brancas. Mudou para B por causa da segunda opinião: a A repetia o marrom com laranja do mundo 1.
- Torre: **A** moinho de tijolo com telhado em serra, duas chaminés, andares de janelas acesas · B gasômetro.
- Chefe: **A** martelo-pilão (duas colunas e uma travessa; a única silhueta que não é pilha) · B colosso da
  forja (quase a forja do mundo 1).

MUNDO 4 — picos gelados
- Paleta: **A (recomendada)** noite azul de neve com luz de gelo · B picos de cinza (preto-violeta, brilho
  magenta). Quase empate: a B separa melhor os portões e é mais "quente" como o GDD pede; a A é a que mais
  difere dos outros três mundos.
- Torre: **A** agulha de basalto e gelo, andares em losango, cristal no topo · B bastião de osso.
- Chefe: **A** agulha coroada (coroa de lascas e dois obeliscos) · B bastião de osso maior com chifres. Os
  dois chefes são a torre do mundo com extras: parecidos demais com ela (fraqueza conhecida).

Opções:
A) Aprovar as recomendações como provisórias até o soft launch (como o jogo está agora).
   + Nenhum trabalho a mais; cada mundo novo tem cor dominante e cenário próprios.
   - Riscos: formas simples podem parecer pobres perto de concorrentes com arte feita à mão (chance média;
     impacto médio na instalação) — mitigação: a loja (RT-8) e o soft launch medem, e a arte troca sem mexer
     no jogo. Mundo 2 escuro e portões tingidos no mundo 4 (chance média; impacto baixo) — conferir jogando.
     Chefe do mundo 4 parecido com a torre (chance alta de alguém notar; impacto baixo).
   Custo: nenhum. Dá para voltar atrás? sim, fácil.
B) Aprovar com trocas: diga quais itens vão para a outra opção (ex.: "mundo 4 paleta B").
   + Você escolhe item a item. Custo: minutos + um gate no aparelho para o mundo trocado. Volta atrás? sim.
   - Riscos: combinação não vista junta (chance baixa; impacto baixo) — refaço as capturas.
C) A com ajustes (sugestão da segunda opinião): clarear o mundo 2, deixar os portões sem a tinta da neblina
   em todos os mundos, refazer o chefe do mundo 4 com silhueta própria.
   + Corrige as fraquezas conhecidas antes de alguém de fora ver.
   - Riscos: uma sessão de trabalho e novo gate (chance alta de custar a sessão; impacto baixo, sem prazo).
D) Adiar até jogar os 4 mundos no celular.
   + Decide vendo como o jogador vê. Sem risco para o código (o jogo segue com as recomendações).

Recomendação: A, e jogar no celular antes de responder — trocar depois é uma linha, e o que realmente
importa (se a arte segura a instalação) só a loja e o soft launch medem. Se, jogando, o mundo 2 ou os
portões do mundo 4 incomodarem, responda C.
Segunda opinião (fable): concorda com A só como provisória e com ajustes; apontou que a paleta A do mundo 3
repetia o mundo 1 (trocada para B), que as capturas do jogo mostravam a torre reaproveitada em vez da nova
(refeitas), que as opções B não foram medidas no aparelho, a tinta dos portões no mundo 4, o mundo 2 escuro
e o chefe do mundo 4 parecido demais com a torre; sugeriu a opção C (incluída).
Se você não responder: o jogo segue com as recomendações como provisórias; nada mais espera por isso.

Responda: A, B + itens, C, D, ou "explica melhor".

**Resposta do usuário (2026-11-20): A** — "Segue como está, opção A". As recomendações (mundo 2: paleta A,
forte de palafitas, campanário; mundo 3: paleta B, moinho, martelo-pilão; mundo 4: paleta A, agulha,
agulha coroada) são a arte dos mundos 2–4 até o soft launch. Os ajustes da opção C ficam anotados para
rever se, jogando, o mundo 2 parecer escuro ou os portões do mundo 4 lerem mal.

## Fichas D19 e D12 (RT-5, aguardando resposta)

### DECISÃO D19 — Preços e curvas da loja (upgrades, elites, skins)

O que você está aprovando: a forma da loja que está no jogo agora (os efeitos e preços abaixo, subindo
~1,5× por degrau) como ponto de partida da v1, sabendo que o total da loja e o quanto cada mundo novo
paga serão acertados juntos na RT-6 (conteúdo) e recalibrados com dados reais no soft launch (lançamento
de teste).

Por que agora: a RT-5 pede a sua aprovação dos preços e curvas. Nada está travado: o jogo já roda com
estes valores marcados como provisórios [P]; mudar é editar números numa tabela e reconstruir, sem
quebrar saves (o save guarda só o degrau comprado). Mas a RT-6 vai calibrar a dificuldade dos mundos
supondo um nível de upgrade, então mexer muito nos preços depois desloca a dificuldade.

Contexto que você precisa saber:
- Moeda única, só ganha jogando (fato). Sem compra com dinheiro real na v1 (D6). A D6 permite anúncio
  recompensado na v1 (RT-7), e o GDD prevê "dobrar a moeda da fase" por anúncio e a recompensa diária
  (D5): os dois vão acelerar esta curva quando entrarem.
- Vitória paga: prêmio da fase (40 a 200) + 1 moeda por sobrevivente + ¼ do prêmio por estrela. Derrota
  paga ⅛ do prêmio. Depois do chefe o mundo recomeça 25% mais forte e paga 25% a mais por volta (fato:
  regras do jogo).
- Loja no jogo agora, 4 upgrades de 6 degraus (efeito total — preço do degrau):
  - EXÉRCITO (unidades a mais no início): +5 — 60 · +10 — 120 · +16 — 200 · +24 — 320 · +34 — 480 · +46 — 700
    (é o upgrade da fatia, sem mudança: quem já comprou mantém).
  - DANO (na torre e na muralha): +15% — 80 · +30% — 150 · +45% — 250 · +60% — 400 · +80% — 600 · +100% — 900
  - PORTÃO (somado a todo portão "+" da corrida): +1 — 100 · +2 — 180 · +3 — 300 · +5 — 450 · +7 — 650 · +10 — 950
  - LANÇAMENTO (unidades por segundo): +10% — 70 · +20% — 130 · +30% — 220 · +45% — 350 · +60% — 520 · +80% — 750
- Elites (unidades especiais; 2 equipadas; vêm em caixotes na corrida e saem a cada 3 lançamentos):
  BRUTO (bate 4×, aguenta 1 tiro) grátis ao vencer a fase 3; CORREDOR (bate 2×, 60% mais rápido) 600;
  GUARDIÃO (bate 2×, aguenta 3 tiros, mais lento) 900.
- Skins (cor da massinha do exército, feitas por código): BARRO grátis, BRASA 150, MUSGO 300, ARDÓSIA 500,
  OSSO 800, TINTA 1200. Loja inteira: 13.380 moedas.
- Tempo estimado (inferência nossa: jogador simulado com as regras reais, 80% de vitórias, ~55 s por
  vitória, compra sempre o mais barato; sem dado real, D4; tabela em `docs/rt5-economia.md`):
  - ~240 moedas por minuto; uma compra a cada 1–3 min no começo;
  - 1º degrau de cada upgrade: 1,5 a 4,3 min de jogo; 3º: 8 a 14 min; 5º: 23 a 30 min; último: 34 a 43 min;
  - Corredor ~45 min, Guardião ~48 min, loja inteira ~57 min (67 fases, 9 voltas do mundo 1);
  - a primeira passada do mundo 1 paga ~1.075 moedas (8% da loja).
  - A simulação não sabe se o tempo real será maior ou menor: ela ignora que os upgrades aumentam
    sobreviventes e estrelas (mais moedas) e que as voltas mais fortes fazem perder mais (menos moedas).
- No topo, dano +100% com lançamento +80% multiplicam o ataque por ~3,6, contra +25% de vida por volta:
  o mundo 1 fica fácil nas voltas altas (inferência nossa).

Opções:
A) Aprovar a forma desta tabela como ponto de partida; o total da loja e o pagamento dos mundos novos são
   acertados juntos na RT-6, e tudo recalibrado no soft launch.
   + Progresso visível já nos primeiros minutos, bom para o teste de vocês dois.
   + Não amarra o total antes de existirem os outros mundos.
   - Riscos: a loja pode acabar cedo e o jogador ficar sem meta (chance média; impacto médio na volta no
     7º dia) — mitigação: a RT-6 ajusta os pagamentos e traz itens novos; o soft launch mede.
     O topo dos upgrades deixa o mundo 1 fácil (chance média; impacto baixo) — ajustar na RT-6.
   Custo: nenhum. Dá para voltar atrás? sim, fácil (números numa tabela).
B) Preços ×2 (mesmos efeitos) — loja inteira em ~88 min (simulado).
   + Meta mais longa.
   - Riscos: começo mais lento (1º upgrade em ~3 min) e mais repetição do mundo 1 (chance média; impacto
     médio na diversão do teste). Volta atrás? sim, fácil.
C) Preços ×3 — loja inteira em ~112 min (simulado).
   + Meta longa, mais perto de jogos do gênero com centenas de níveis.
   - Riscos: com poucas dezenas de fases vira repetição (chance alta; impacto alto na volta no dia
     seguinte). Volta atrás? sim.
D) Adiar — a tabela fica provisória até o soft launch. Custo: a RT-6 calibra os mundos sobre uma curva
   sem aprovação.

Recomendação: A — sem dado de mercado, o melhor ponto de partida é uma curva com compra visível nos
primeiros minutos e barata de mudar; o total só faz sentido fixar quando os outros mundos existirem
(RT-6), e o soft launch existe para calibrar com dados.
Segunda opinião (fable): concorda com A como provisória. Apontou erros da primeira versão desta ficha,
já corrigidos: a D6 permite anúncio na v1; os tempos de B e C não escalam ×2 e ×3 (agora simulados); a
loja não "termina junto com o conteúdo" (a primeira passada paga só 8%); o Guardião a 900 era armadilha
porque saía grátis na fase 6 (agora é só da loja); e mexer em preço depois desloca a dificuldade.
Se você não responder: o jogo segue com esta tabela como provisória; nada mais espera por isso.

Responda: A, B, C ou D, ou "A com <ajuste>", ou "explica melhor".

**Resposta do usuário (2026-11-20): A** — a tabela atual é o ponto de partida da v1; total da loja e
pagamento dos mundos novos acertados na RT-6; recalibração no soft launch.

### DECISÃO D12 — Quanto conteúdo no lançamento (mundos e fases)

O que você está aprovando: a quantidade de mundos e de fases da versão de lançamento, que define o
tamanho da entrega RT-6 (conteúdo).

Por que agora: o plano pede esta decisão antes do fim da RT-5, porque ela define a RT-6. Não trava o
código: a tela de mundos já serve a qualquer número (cada mundo é um bloco de dados; a lista se monta
sozinha; abrir um mundo pede vencer o chefe do anterior e, se quisermos, um mínimo de estrelas). Trava o
tamanho e o prazo da RT-6.

Contexto que você precisa saber:
- Hoje existe 1 mundo de 7 fases (6 comuns + chefe); a primeira passada leva ~6–8 min (estimativa da
  fatia e da simulação; não medido); depois do chefe o mundo recomeça 25% mais forte, sem fim. Você jogou
  e respondeu "voltaria amanhã" (fato: aceite da RT-4).
- Uma fase nova custa pouco (um bloco de dados de ~15 linhas). O caro é cada **mundo**: paleta e
  cenário, 1–2 torres novas, um chefe com regra própria, talvez a 4ª defesa (o "escudo" do GDD), arte para
  você aprovar e o teste de desempenho (gate 3×) no OPPO de cada mundo (fato: aceite da RT-6). Cada mundo
  aceita de 5 a 10 fases (limite atual da tela, ajustável).
- O plano estima a RT-6 em 2,5 semanas (3 com folga) [I], sem dizer quantos mundos; ela inclui também
  "geração de fases por dados" e "ajuste de dificuldade por perfil".
- A pesquisa cita ~30–50 fases por dados como ordem de grandeza (inferência dela). Jogos híbridos que
  buscam D30 ≥ 5% (5% dos jogadores voltando no 30º dia) têm ~500 níveis e eventos (fato, Azur,
  2026-04-28) — fora do alcance do lançamento.
- Metas do soft launch: D1 ≥ 35% e D7 ≥ 12% (% que volta 1 e 7 dias depois de instalar). Qualquer opção
  abaixo (25 a 50 min de conteúdo) é jogada no 1º ou 2º dia: o 7º dia vai depender mais da volta mais
  forte, da loja e da recompensa diária (D5, RT-7) do que de 30 ou 48 fases (inferência nossa).
- A loja (D19) custa ~57 min de jogo no ritmo do mundo 1; os mundos novos vão pagar mais (RT-6).
- Estúdio de 2 pessoas, sem prazo.

Opções:
A) 4 mundos de 10 fases (40 fases): o mundo 1 ganha 3 fases e entram 3 mundos novos, cada um com paleta,
   1 torre nova e chefe novo; o escudo entra no mundo 2.
   + Dentro da faixa 30–50 com o menor número de mundos (o caro é o mundo, não a fase).
   + RT-6 com 3 mundos de arte e 3 gates no aparelho.
   - Riscos: 3 mundos podem não caber nas 2,5–3 semanas do plano (chance média; impacto médio no prazo,
     que não existe) — mitigação: entregar mundo a mundo. Pouca variedade visual com 10 fases por mundo
     (chance média; impacto baixo) — 2 torres por mundo.
   Custo: tempo da RT-6. Dá para voltar atrás? sim (mais mundos depois é dado + arte).
B) 6 mundos de 8 fases (48 fases).
   + Mais variedade visual.
   - Riscos: RT-6 com 5 mundos de arte e 5 gates, ~2× a opção A (chance alta; impacto médio: o soft
     launch atrasa). Volta atrás? sim.
C) 3 mundos de 10 fases (30 fases) no lançamento e o 4º mundo durante o soft launch.
   + Chega antes ao soft launch, que é quem mede de verdade; o 4º mundo vira a primeira novidade.
   - Riscos: no limite de baixo da faixa (chance média; impacto baixo, pelo motivo do contexto acima).
     Volta atrás? sim.
D) Adiar até jogarem a loja nova — custo: a RT-6 começa só pelo mundo 2 (que entra em qualquer opção).

Recomendação: A — 40 fases no meio da faixa com o menor custo de arte e de gate por fase; se a RT-6
apertar, cai naturalmente para C (o 4º mundo entra no soft launch) sem retrabalho.
Segunda opinião (fable): concorda com A, preferindo 10 fases por mundo (incorporado: a primeira versão
tinha ~9). Apontou que a primeira versão comparava mal o conteúdo com a loja e atribuía ao número de
fases um efeito no 7º dia sem base (corrigido no contexto), e sugeriu a opção C (3 mundos + 1 no soft
launch), incluída.
Se você não responder: a RT-6 começa pelo mundo 2 (que entra em qualquer opção) e para antes do 3º.

Responda: A, B, C ou D, ou "A com <ajuste>", ou "explica melhor".

**Resposta do usuário (2026-11-20): A** — 4 mundos de 10 fases (40 fases): o mundo 1 ganha 3 fases e
entram 3 mundos novos (paleta, 1 torre nova e chefe novo cada; escudo no mundo 2). Se a RT-6 apertar,
cai para C (4º mundo no soft launch) sem retrabalho.

## Ficha D21 (RT-7, respondida em 2026-11-20: A)

### DECISÃO D21 — Qual ferramenta gratuita mede os jogadores (analytics)

O que você está aprovando: o Clay Siege passa a usar o **Firebase Analytics** (do Google) para medir só o que
a D4 aprovou (quem volta 1 e 7 dias depois de instalar, início e fim de cada fase, e quantos aceitam o anúncio
premiado), na configuração mínima: **sem o ID de publicidade, com a coleta desligada até o jogo liberar**, e
com a política de privacidade e a seção "Segurança dos dados" da Play atualizadas antes do lançamento. Você
cria o projeto gratuito no Firebase (conta Google) quando a sessão pedir; a sessão instala o SDK (o kit de
programação da ferramenta), liga o adaptador e mede o peso no celular.

Por que agora: a D4 mandou escolher a ferramenta numa ficha própria e "nada é instalado antes disso". Não
trava nada hoje: a RT-7 já deixou os eventos prontos atrás de uma porta que não manda nada para fora do
aparelho. Trava a medição do soft launch (lançamento de teste, RT-10): sem ferramenta, as metas D1 ≥ 35% e
D7 ≥ 12% (D1/D7 = % de jogadores que voltam 1 / 7 dias depois de instalar) ficam sem número. Precisa sair
antes da RT-9 (preparação da loja), porque a política e o formulário da Play mudam com ela.

Contexto que você precisa saber:
- O jogo já tem os 4 eventos prontos e testados (fato, RT-7): sessão de jogo com "dias desde a instalação",
  início de fase, fim de fase (venceu/perdeu e segundos) e anúncio premiado (oferecido, aceito, ganho). Nenhum
  leva nome, e-mail ou ID do jogador.
- Hoje o único SDK que fala com a rede é o de anúncios do Google (AdMob), com o UMP (a janela de
  consentimento do Google). A política e o rascunho de Data safety da RT-7 dizem "sem analytics" (fato).
- **A janela UMP só aparece onde a lei europeia/britânica exige** (fato: documentação do Google). No Brasil e
  na maioria dos países ninguém vê pergunta nenhuma. Então "medir com consentimento" precisa de uma regra para
  fora da Europa: a recomendação é medir lá com aviso na política e a base legal de "interesse legítimo" da
  LGPD, dados mínimos e sem ID de publicidade, e na Europa/Reino Unido só com o "sim" da janela (inferência
  nossa; não é parecer jurídico).
- A Data safety é preenchida por **tipo de dado**, não por empresa: qualquer ferramenta acrescenta "atividade
  no app" (finalidade: análise) e um ID de instalação (fato: documentação de cada uma).
- Com poucas dezenas de instalações o D1/D7 é ruído; os relatórios do Firebase também escondem números muito
  pequenos e chegam com 1–2 dias de atraso (fato).

O que cada opção coleta e pesa:
- **Firebase Analytics (Google):** gratuito. Cria um ID da instalação do app, deduz localização aproximada pelo
  IP e registra sozinho primeiro uso e sessões; coleta o ID de publicidade **se não for desligado** (fato:
  página de Data safety do Firebase). Retenção por coorte (D1/D7) pronta. Conversa com o UMP pelo "modo de
  consentimento" do Google (fato; exige UMP recente e ajuste no painel do AdMob; não conferido no plugin Unity).
  O SDK do Firebase para Unity é o mais pesado das opções (inferência nossa: alguns MB; a medir no gate).
- **GameAnalytics:** gratuito, feito para jogos, painéis de funil e retenção prontos. Cria um ID aleatório
  próprio; o ID de publicidade pode ser desligado (fato: documentação dela). Uma empresa a mais na política.
  Consentimento ligado à mão no código. SDK leve (inferência nossa).
- **Unity Analytics:** gratuito até 50 mil jogadores ativos por mês, somando todos os jogos da conta (fato:
  tabela de preços do Unity). Coleta só os eventos que o jogo manda mais um ID de instalação; o consentimento é
  todo nosso, por uma API própria (fato). Uma empresa a mais na política.
- **Nenhum SDK, só Play Console:** zero peso, nada novo na política. Mas o relatório de retenção D1/D7 do Play
  Console é para jogos com **Play Games Services** (login de jogos do Google), que não temos; sem ele só existe
  "quem ainda tem o app instalado", que não é "voltou a jogar" (fato, conferido pela segunda opinião). Não dá o
  funil de fases nem o aceite do premiado.

Opções:
A) Firebase Analytics, configuração mínima (sem ID de publicidade, sem sinais do Google, coleta liberada pelo
   jogo).
   + D1/D7 e funil prontos sem servidor; mesmo fornecedor e mesma janela de consentimento dos anúncios.
   - Riscos: APK maior (chance alta; impacto baixo, medido no gate); o gerenciador de dependências do Firebase
     brigar com o do AdMob (chance média; impacto baixo, resolvido na sessão); configurar errado e coletar antes
     da hora (chance baixa; impacto médio) — mitigação: coleta desligada no manifesto e teste; Google concentra
     anúncios e dados (impacto baixo, jogo sem conta).
   Custo: grátis; ~1 sessão + você cria o projeto Firebase. Dá para voltar atrás? sim (tirar o SDK; a política
   volta ao texto atual).
B) GameAnalytics.
   + Painéis de jogo prontos; SDK leve.
   - Riscos: mais uma empresa na política (certo; impacto baixo); consentimento fora do UMP, ligado à mão (chance
     média de erro; impacto médio) — o kit só manda evento quando o jogo libera.
   Custo: grátis; ~1 sessão + conta GameAnalytics. Volta atrás? sim.
C) Unity Analytics.
   + Integrado ao Unity; só coleta o que o jogo manda.
   - Riscos: limite de 50 mil ativos por mês somando os jogos (chance baixa no soft launch; impacto médio se o
     Wild Pack crescer); consentimento por API própria (chance média de erro; impacto médio).
   Custo: grátis até o limite; ~1 sessão + projeto na nuvem Unity. Volta atrás? sim.
D) Nenhum SDK: só Play Console e AdMob.
   + Nada novo na política, na Data safety nem no APK.
   - Riscos: sem D1/D7 real, sem funil e sem aceite do premiado (certo; impacto alto: as metas do soft launch e o
     ajuste de dificuldade da RT-10 ficam sem número).
   Custo: zero. Volta atrás? sim.
E) Adiar até a RT-9.
   + Nada muda agora (o jogo já não manda nada).
   - Custo de adiar: política e Data safety da RT-9 podem ter de ser refeitas; o soft launch pode começar sem
     medição.

Recomendação: A — é a única que dá D1/D7 e funil sem servidor usando a mesma janela de consentimento dos
anúncios; na configuração mínima acrescenta à Data safety só "atividade no app" e o ID de instalação. O peso no
APK é medido no gate antes de ligar.
Segunda opinião (fable): concorda com A, com três ajustes (incorporados): ligar o Firebase sem ID de
publicidade e com a coleta desligada até o jogo liberar; renomear o evento de sessão (o nome `session_start` é
reservado do Firebase e seria descartado — já trocado para `game_session`); e definir o que vale no Brasil,
onde a janela UMP não aparece. Corrigiu a opção D: o D1/D7 do Play Console exige Play Games Services.
Se você não responder: nada é instalado; o jogo segue sem mandar nenhum evento para fora (como hoje) e a RT-8
continua normalmente.

Responda: A, B, C, D ou E, ou "A com <ajuste>", ou "explica melhor".

**Resposta do usuário (2026-11-20): A — Firebase Analytics** na configuração mínima (sem ID de
publicidade, sem sinais do Google, coleta desligada até o jogo liberar; fora da Europa/Reino Unido com aviso
na política e dados mínimos). Próximo passo: uma sessão instala o SDK, liga o adaptador, atualiza política e
Data safety e mede o peso no gate; o usuário cria o projeto gratuito no Firebase quando a sessão pedir. Deve
sair antes da RT-9.

## 2026-11-20 — T-RT8-1 — Sons extras e área segura no kit, vibração sem alocação — técnica (sessão RT-8)

Pauta 5.1 da RT-4: o kit ganhou a tabela de **sons extras** no `ThemeAudio` (`ThemeExtraSound`: id, clipe,
volume, variação de tom, intervalo mínimo e vibração própria opcional), tocada por `GameAudio.PlayExtra(índice)`
com as mesmas vozes pré-alocadas, o mesmo botão de som e as mesmas pausas dos papéis fixos. O jogo procura cada
id uma vez (`ClaybreakSfx` virou só o mapa "som do jogo → índice") e o componente próprio de vozes saiu.
`GameHaptics` passou a vibrar por JNI cru com referências e argumentos em cache (zero alocação por vibração; antes
cada vibração alocava objetos de ponte Java, o que alimentava o coletor de lixo durante a corrida) e ganhou
`Pulse`. Novo `SafeAreaFitter` (UI do kit) encaixa HUD e conteúdo dos menus na área segura do celular, com o véu
escuro ainda cobrindo a tela toda. O teste de "pool sem alocação" do kit ficou estável: o Editor às vezes aloca
nos próprios avisos de hierarquia quando um objeto liga/desliga; o caminho do pool é determinístico, então o teste
aceita a primeira de até 5 tentativas limpas. Pacote 0.3.0 (entrega K.8 do `studiokit`).

## 2026-11-20 — T-RT8-2 — Áudio próprio por síntese, fonte Roboto e build de release — técnica (sessão RT-8)

Sem áudio CC0 na máquina e sem autorização para baixar arquivos, o áudio definitivo é **obra própria**: um
sintetizador em Python versionado (`Tools/audio/clay_siege_audio.py`, sementes fixas) grava os 20 efeitos e as 2
músicas; licenças em `docs/audio-licenses.md` e o validador recusa clipe fora da lista. Os baques têm um "corpo
médio" (300–800 Hz) porque o alto-falante do celular quase não toca abaixo de ~250 Hz. Vibração revisada: só nos
momentos grandes (portões, caixote, muro/escudo, andar, queda da torre, chefe, derrota, recompensa) e nunca na
perda de unidade (vem em rajadas de até 300) nem na pedra do canhão (cai a cada 1,6–3 s). Fonte: Roboto Black (Apache 2.0, cópia sem modificação que já vem
num pacote da Unity; licença ao lado do arquivo). Release: `ClaybreakBuild` gera AAB (`-claybreakAab`) e APK como
player de release; sem chave, assina com a chave de debug do Unity; a chave de upload real só entra por variáveis
de ambiente apontando para fora do repositório, e as configurações do projeto voltam ao que eram depois do build.
Link da política de privacidade como dado (`MonetizationContent.PrivacyPolicyUrl`, vazio até a RT-9 publicar a
página; o validador recusa build de produção sem ele).

## Ficha D22 (RT-8, respondida em 2026-11-21: A)

### DECISÃO D22 — Aprovar o som e a vibração do jogo

O que você está aprovando: o som definitivo do Clay Siege é o que está no celular agora — 20 efeitos e 2 músicas
**feitos por nós** (criados por um programa do próprio projeto, sem nenhum som de terceiros, então sem licença a
pagar ou creditar) — e a vibração só nos momentos grandes; isso vale até o soft launch (lançamento de teste),
e qualquer som pode ser trocado depois com o mesmo programa.

Por que agora: é o aceite da RT-8 ("ouvir e aprovar o som"). Não trava código: o jogo já usa a recomendação.
Trava só o fechamento da RT-8; precisa sair antes da RT-9 (preparação da loja), porque o vídeo e as imagens da
loja usam o jogo como ele está.

Contexto que você precisa saber:
- O que trocou (fato, esta sessão): saíram os bipes provisórios da RT-2/RT-4. Entraram sons com cara de argila
  e de cerco: baque surdo quando um soldado bate na torre, estrondo do canhão, **assobio de queda 0,6 s antes da
  pedra cair** (o aviso de projétil que o plano pedia), impacto da pedra, estalo quando uma unidade se desfaz,
  desmoronamento de cada andar, **queda da torre** com escombros, muro quebrando, zunido do varredor, trompas
  graves do **chefe**, arpejo nos portões bons e "bwomp" nos ruins, fanfarra de vitória e trombone de derrota.
  Músicas: menu calmo (marimba, 96 batidas por minuto, 20 s em laço) e corrida em marcha (tambores, 128 bpm,
  15 s em laço, também no assalto).
- Por que "feitos por nós" e não CC0 (CC0 = domínio público, uso livre): a regra da RT-8 é só CC0 ou próprio,
  nada pago. Não havia som CC0 no computador e baixar arquivos da internet exige o seu ok; o som próprio cumpre a
  regra sem depender disso (fato). Qualidade: é síntese (sons gerados por conta, não gravados); soa mais
  "desenho animado" que um banco de sons gravados (inferência nossa; só ouvindo para julgar).
- Vibração (fato, esta sessão): antes vibrava a cada unidade perdida (até 300 por ataque). Agora vibra leve no
  portão bom, mais forte no ruim, toque no caixote, no muro ou escudo quebrando, em cada andar, longa na queda
  da torre, no chefe, na derrota e na recompensa. A pedra do canhão não vibra (cairia a cada 1,6–3 s e o ataque
  vibraria sem parar; ajuste da segunda opinião). Ligar a vibração nos ajustes dá um toque de teste.
- Os botões SOUND, MUSIC e VIBRATION saíram da tela inicial e foram para a nova tela **SETTINGS** (botão no
  canto superior esquerdo), junto com o link da política de privacidade (fato).
- Desempenho (gate 3× = teste no OPPO que exige folga de 3 vezes no tempo de cada quadro): **aprovado** em 2026-11-21 no build de release, com som,
  música e vibração ligados, no caso mais pesado (chefe do mundo 4, 299 soldados em voo, 12 pedras no ar):
  quadro p95 16 ms, nenhum quadro acima de 50 ms, CPU 4,8 ms e GPU 4,3 ms no pior trecho (limite 11 ms),
  zero coletas de lixo, memória 228 MB (limite 450 MB).
- Termos: "linha de tiro" = onde a corrida acaba e o exército começa a ser lançado contra a torre;
  "varredor" = a barra que varre a pista no assalto; "regra de chefe" = o efeito especial que o chefe liga a
  cada andar perdido (ex.: canhão mais rápido).

O que ouvir em cada tela (volume de mídia ligado, uns 5 minutos):
1. Tela inicial: música do menu; toque nos botões; SETTINGS → ligar/desligar som, música e vibração; BACK.
2. Corrida (fase 1): música de marcha; portão bom (arpejo + vibração leve), portão ruim ("bwomp" + vibração),
   caixote (sino + toque).
3. Linha de tiro: trompa com tambor.
4. Assalto: baques na torre, canhão, assobio antes da pedra cair e o impacto, estalos das unidades, muro e
   varredor (nas fases que têm essas defesas), andar caindo.
5. Fim: queda da torre (estrondo + vibração longa) junto com a fanfarra — os dois começam no mesmo instante; a
   música para e a tela de resultado fica em silêncio depois. Ou derrota (trombone + vibração).
6. Chefe (fase 10 de um mundo): trompas graves + tambores na entrada e a cada andar com regra de chefe.
7. Loja: som de moeda ao comprar; presente diário/anúncio premiado: brilho de recompensa.

Opções:
A) Aprovar como está.
   + Fecha a RT-8; sem custo; sem licença de terceiros; tudo reproduzível e ajustável.
   - Riscos: som sintetizado soar simples demais para alguns jogadores (chance média; impacto baixo — o soft
     launch mede retenção, não som); músicas curtas (15–20 s) cansarem em sessões longas (chance média; impacto
     baixo); sons grandes que se sobrepõem (queda + fanfarra; no chefe, trompa da linha de tiro + trompas do
     chefe) (certo; impacto baixo); ajustado para o alto-falante do celular, não testado em fone (chance baixa;
     impacto baixo). Tudo se ajusta depois sem mexer no código do jogo.
   Custo: zero. Dá para voltar atrás? sim, fácil.
B) Aprovar com ajustes: dizer quais sons ou vibrações mudar (ex.: "assobio mais baixo", "sem vibração no
   portão bom", "música mais longa", "fanfarra só depois da queda").
   + Mesmo caminho, só afinando.
   - Riscos: mais uma rodada curta de sessão (chance alta; impacto baixo).
   Custo: ~meia sessão. Volta atrás? sim.
C) Trocar por sons CC0 gravados (ex.: pacotes de áudio da Kenney, domínio público), mantendo a música própria
   ou trocando também.
   + Sons gravados, mais "reais".
   - Riscos: você precisa autorizar o download de cada pacote (nome, origem e tamanho na hora); casar 20 papéis
     com pacotes genéricos pode deixar lacunas, como o assobio e a queda da torre (chance média; impacto baixo);
     APK alguns MB maior (inferência nossa).
   Custo: grátis; ~1 sessão. Volta atrás? sim.
D) Adiar a escuta até o soft launch.
   + Nada a fazer agora.
   - Custo de adiar: vídeo e imagens da loja (RT-9) saem com um som que você não ouviu.

Recomendação: A — o som cobre todos os momentos que o plano pediu, cumpre a regra de licença sem depender de
download e é fácil de ajustar; se algo incomodar ao ouvir, B resolve em meia sessão.
Segunda opinião (fable): concorda com A. Pediu (incorporado): tirar a vibração de cada pedra, avisar da
sobreposição queda + fanfarra e do silêncio no resultado, dar o resultado do gate e explicar os termos.
Se você não responder: o jogo segue com este som (já instalado no OPPO); a RT-8 fica concluída com o aceite
"ouvir e aprovar o som" pendente, e a RT-9 espera a sua resposta antes de gravar vídeo e imagens da loja.

Responda: A, B + o que mudar, C, D, ou "explica melhor".

**Resposta do usuário (2026-11-21): A — aprovar como está.** O som próprio e a vibração da RT-8 são os
definitivos até o soft launch; o aceite "ouvir e aprovar o som" da RT-8 está fechado.

## 2026-11-21 — T-RT8b-1 — Firebase Analytics mínimo pelo SDK Android nativo — técnica (sessão RT-8b)

Implantação da D21 = A. O SDK Unity do Firebase não está no OpenUPM nem no registro da Unity, traz bibliotecas C++
por arquitetura e outro gerenciador de dependências; a medição só precisa de `logEvent`, `setConsent` e
`setAnalyticsCollectionEnabled`. Então: módulo `Assets/Plugins/Android/FirebaseAnalytics.androidlib` com uma única
dependência fixa (`firebase-analytics` 24.0.0) e as 9 flags mínimas `false` no manifesto (coleta, ID de publicidade,
ID do Android, sinais e consentimentos de anúncio, telas automáticas); adaptador `FirebaseAnalyticsSink` e regra
`MeasurementConsent` no kit (K.9, pacote 0.4.0, T22 do kit), sem nomear o jogo nem levar o SDK ao Wild Pack.
Consentimento: na Europa/Reino Unido (`IABTCF_gdprApplies=1`) só com propósitos TCF 1 e 8 e o Google (755) aceitos;
fora, liberado com aviso na política; sem resposta TCF, só depois de uma atualização UMP bem-sucedida sem opções de
privacidade exigidas. A regra é lida ao fim de cada fluxo UMP (também depois do formulário PRIVACY, que pode retirar
o consentimento). O `google-services.json` fica em `..\_privado\runner-vs-tower\` (fora de todos os repositórios;
variável `CLAYBREAK_GOOGLE_SERVICES_JSON` para outro caminho) e vira recurso Android no build (`ClaybreakFirebase`);
o build recusa o arquivo dentro de um repositório e o `.gitignore` o recusa. A permissão `AD_ID` continua no APK por
causa do AdMob (RT-7); o Firebase não lê o ID de publicidade. Peso: APK +1,1 MB, AAB +1,0 MB.

## 2026-11-21 — FATO — A Jungle Degree é uma empresa portuguesa (informado pelo usuário)

O usuário mora em Portugal e a empresa é **portuguesa**, não brasileira. Consequências para todas as entregas:
- o **RGPD** vale para todo o tratamento de dados da empresa, em qualquer país (art. 3.º, n.º 1), mais a regra
  ePrivacy (Lei n.º 41/2004) para gravar/ler no aparelho; a autoridade é a **CNPD**;
- textos legais (política de privacidade, Data safety, termos) citam a empresa portuguesa, o RGPD, a CNPD e os
  direitos do titular; o português dos textos para o público é o de Portugal;
- a checagem de marca da RT-9 passa a incluir **EUIPO** e **INPI Portugal** (INPI.pt), além do TMview (e o INPI do
  Brasil só se o Brasil for mercado);
- o soft launch, a conta do Play Console e o AdMob ficam com os dados da empresa portuguesa;
- a conta do Google Analytics do projeto Firebase "Clay Siege" foi criada com local Portugal.

## 2026-11-21 — T-RT8b-2 — Medição só com consentimento explícito em todos os países — técnica (sessão RT-8b)

Com o fato acima, a regra da D21 "fora da Europa/Reino Unido, medir com aviso e interesse legítimo (LGPD)" deixou de
ser a mais segura. Regra nova, a mais segura: medir só com consentimento explícito, em qualquer país. Na Europa e no
Reino Unido, o "sim" no UMP (propósito TCF 1, 8 ou 9, Google 755); nos demais países, só com um consentimento
próprio do jogo, que ainda não existe (`ClaybreakMetrics.GameConsentGiven = false`), então lá nada é medido. Isso
mede **menos** do que a D21 aprovou: a forma de medir fora da Europa vai ao usuário na ficha **D23**. Política
reescrita (pt-PT, responsável português, consentimento como base, direitos, CNPD, transferências) e Data safety
ajustada ("opcional"). `MobileAdsGate.ConsentInformationUpdated` saiu do kit (ficou sem uso).

## Ficha D23 (RT-8b, respondida em 2026-11-21: B)

### DECISÃO D23 — Medir jogadores fora da Europa: com que pedido de consentimento?

O que você está aprovando: a forma de pedir o "sim" dos jogadores **fora da Europa** para a medição mínima (Firebase,
sem nome nem ID de publicidade): **primeiro você confere no AdMob se a janela de consentimento do Google pode
aparecer em todos os países (opção E); se puder, ela vale para todos; se não puder, o jogo mostra uma pergunta
própria curta na primeira abertura fora da Europa (opção A)**. Só quem disser "sim" é medido.

Por que agora: a Jungle Degree é portuguesa, então o RGPD (a lei europeia de proteção de dados) vale para todos os
jogadores, em qualquer país, e a regra aprovada na D21 ("fora da Europa, medir com aviso na política") deixou de ser
a mais segura. Para não arriscar, a RT-8b já deixou o jogo **sem medir nada fora da Europa** até esta resposta. Não
trava a RT-9; trava os números do soft launch (lançamento de teste) se ele for feito fora da Europa.

Contexto que você precisa saber:
- Fato (você, 2026-11-21): empresa portuguesa; pelo art. 3.º, n.º 1, do RGPD, o regulamento vale para todo o
  tratamento dela, onde quer que o jogador esteja. A autoridade é a CNPD.
- Fato (documentação do Google): a janela de consentimento do Google (UMP) aparece por padrão só no Espaço
  Econômico Europeu, Reino Unido e Suíça (e há outra mensagem, de "não vender dados", para alguns estados dos EUA).
  No Brasil e na maior parte do mundo ninguém vê pergunta nenhuma.
- Memória não verificada (segunda opinião): no AdMob, em Privacidade e mensagens, a mensagem europeia teria uma opção
  de alcance "todos os países". Se existir, a mesma janela aparece para todo mundo e o jogo mede com o "sim" sem
  código novo. Você confere em 5 minutos: apps.admob.com > Privacidade e mensagens > Regulamentos europeus > a
  mensagem do app > países/alcance.
- Fato (código, RT-8b): hoje o jogo mede só quem disse "sim" na janela do Google; fora dela não mede. Os eventos são
  os 4 da D4 (sessão, início e fim de fase, premiado), sem nome nem ID de publicidade.
- Inferência nossa: o RGPD aceita "interesse legítimo" para estatísticas, mas a medição grava e lê um identificador
  no aparelho, o que na Europa exige consentimento (regra ePrivacy); se isso vale para aparelhos fora da Europa é
  discutível. Pedir o "sim" é a leitura mais segura. Não é parecer jurídico.
- Inferência nossa: uma pergunta de consentimento tem boa parte de "sim", mas não 100%; o D1/D7 (% de jogadores que
  voltam 1 / 7 dias depois de instalar) passa a ser medido só em quem aceitou, o que pode enviesar um pouco.
- Ligado a isto (segunda opinião): os **anúncios** fora da Europa também seguem o RGPD pela mesma razão. Pedir "sim"
  para estatística anônima e mostrar anúncios com ID de publicidade sem perguntar é difícil de defender. A opção E
  resolveria as duas coisas de uma vez; a A resolve só a medição (os anúncios ficam para a RT-9).
- Os países do soft launch ainda não foram escolhidos (RT-9/RT-10).

Opções:
E) Janela do Google para todos os países (se o AdMob permitir).
   + Uma janela só, para medição e anúncios, em todo o mundo; nenhum código novo; mesma regra para todos.
   - Riscos: a janela do Google é mais pesada que um sim/não (chance alta; impacto médio: mais gente recusa a medição
     e os anúncios personalizados, menos receita por anúncio no mundo todo); a opção pode não existir (não verificado).
   Custo: 5 minutos seus no AdMob + um teste no celular. Volta atrás? sim, fácil.
A) Pergunta própria no jogo fora da Europa ("Podemos medir como você joga, sem nome nem ID de publicidade, para
   melhorar o jogo? Sim / Não", "Não" tão fácil quanto "Sim", nada pré-marcado; interruptor em SETTINGS; o jogo guarda
   a data e a versão do texto aceito, como o RGPD pede para provar o consentimento).
   + Mede fora da Europa com consentimento claro; não mexe nos anúncios.
   - Riscos: mais uma tela na primeira abertura (chance alta; impacto baixo); parte diz "não" e o D1/D7 fica com menos
     gente (chance alta; impacto médio); se a RT-9 concluir que os anúncios também precisam de "sim" no mundo todo,
     esta tela vira retrabalho ou segunda pergunta (chance média; impacto baixo); nos estados dos EUA com mensagem
     própria do Google, a pergunta aparece junto dela (chance alta; impacto baixo).
   Custo: grátis; ~meia sessão (tela, save, testes) + o texto passa pela sua revisão. Volta atrás? sim, fácil.
B) Medir só na Europa (como está agora).
   + Nada a fazer.
   - Riscos: se o soft launch for fora da Europa, D1/D7 e funil ficam sem número (chance média; impacto alto na RT-10).
   Custo: zero. Volta atrás? sim.
C) Voltar ao que a D21 aprovou: fora da Europa medir sem perguntar, com aviso na política (interesse legítimo).
   + Mais dados, nenhuma tela a mais.
   - Riscos: empresa europeia medindo sem consentimento um identificador no aparelho pode ser questionada pela CNPD ou
     por um jogador (chance baixa; impacto alto: multa e apagar dados).
   Custo: zero (trocar uma linha). Volta atrás? sim.
D) Adiar até escolher os países do soft launch (RT-9).
   + Decide sabendo onde será o teste; se for na Europa, B basta.
   - Custo de adiar: se o teste for fora da Europa, E ou A vira trabalho em cima da hora.

Recomendação: **E, e A se E não existir ou a janela pesar demais** — conferir o AdMob custa 5 minutos e, se der,
resolve medição e anúncios com uma janela só; a pergunta própria (A) é o plano de reserva seguro. C não é recomendada
para uma empresa sujeita ao RGPD.
Segunda opinião (fable): achou a A segura, mas apontou a opção que faltava (janela do Google em "todos os países", de
memória, a confirmar no console) e a ligação com os anúncios; recomendou conferir isso antes e decidir medição e
anúncios juntos, com A como reserva. Incorporado (opção E, Suíça, prova do consentimento na A).
Se você não responder: o jogo continua medindo só onde a janela do Google aparece (opção B); nada mais espera por isto.

Responda: E, A, B, C ou D, ou "E, e se não der A", ou "explica melhor".

**Resposta do usuário (2026-11-21): B** — "Testes serão feitos na Europa, não se preocupe." O soft launch e os
testes serão na Europa; o jogo segue medindo só com o "sim" da janela do Google (EEE, Reino Unido, Suíça) e não
mede fora dela. Isto também orienta a D9 (países do soft launch: Europa). Rever esta ficha (E ou A), junto com
os anúncios fora da Europa, antes de publicar o jogo fora da Europa.

## 2026-11-21 — Direção visual "crowd toon" — pedido do usuário (plano proposto, aguardando aprovação)

- Fato: o usuário aprovou como padrão visual dos jogos o protótipo three.js "Crowd runner toon" (agora em
  `docs/reference/crowd-proto.html`) e deu a especificação (toon de 3 faixas, multidão instanciada de 1000+ a 60
  fps, formas Bolinha e Pintinho, animação procedural, formação girassol, 3 paletas, cenário reciclado, portões com
  Baloo 2). Substitui a direção v2 (D24, RT-6v.1), descartada e revertida em `fc1620e`.
- Pediu planejamento antes de implementar: plano em `docs/direcao-visual-crowd.md`, entregas RT-6t.1–6t.12 em
  `plano-de-entregas.md`, todas "proposta, aguardando aprovação do usuário".
- Fichas abertas pelo planejamento (texto completo na seção 5 de `direcao-visual-crowd.md`; segunda opinião
  fable incorporada): **D25** público/"fofura" (trava a 6t.2), **D27** teto da multidão (sem resposta: 300),
  **D26** skins × formas × paletas (trava a 6t.6), **D28** arte do assalto (sem resposta: A), **D29** nome "Clay
  Siege" sem massinha (trava a RT-9).

## 2026-11-21 — T-RT6t-1..9 — Decisões técnicas do plano crowd toon — técnica (sessão de planejamento)

- T-RT6t-1: motor escrito com namespaces/asmdefs do kit (`JungleDegree.StudioKit.Toon`, `.Swarm`), incubado em
  `Assets/StudioKitIncubator/` até a integração no jogo provar a API, e levado ao studiokit numa entrega só
  (RT-6t.12 = K.11, aceitação do Wild Pack uma vez); `RunnerCrowd`/`RunnerPool`/massinha do kit não mudam.
- T-RT6t-2: simulação e animação na CPU com Jobs + Burst; desenho indireto com buffer estruturado (1 + 1 chamadas);
  animação no vertex shader é o plano B medido.
- T-RT6t-3: shader HLSL próprio (`StudioKit/ToonLit`), não Shader Graph.
- T-RT6t-4: a primeira entrega é um portão de desempenho no teto do orçamento (500 tri, 1000 vivos, sombras, MSAA).
- T-RT6t-5: a corrida do jogo recebe a multidão nova cedo (6t.4).
- T-RT6t-6: Baloo 2 (SIL OFL 1.1) substitui a Roboto Black; TextMeshPro só onde há contorno.
- T-RT6t-7: caminho de reserva para OpenGL ES (`RenderMeshInstanced` em blocos) antes do soft launch (6t.11).
- T-RT6t-8: numeração RT-6t.x aqui e K.11 no studiokit (K.10 foi a direção revertida).
- T-RT6t-9: série sequencial (regra global de uma sessão por repositório); pares sem conflito de arquivos só com
  autorização do usuário.
- Também decidido pelo planejamento, provisório e trocável: 4ª paleta "Aurora" para o mundo 4 (o pedido tem 3
  paletas, o jogo tem 4 mundos; D12 = A).

## 2026-11-21 — Plano da direção visual "crowd toon" (RT-6t.1 a RT-6t.12) — **aprovado** — usuário

- O usuário aprovou em 2026-11-21 o plano `docs/direcao-visual-crowd.md` inteiro: entregas RT-6t.1 a RT-6t.12
  (seção 4), mapeamento técnico (seção 1), orçamento e plano B (seção 1.2) e as decisões técnicas T-RT6t-1..9
  (seção 6). As seções RT-6t.* de `plano-de-entregas.md` passam a "aprovada em 2026-11-21"; a série começa pela
  RT-6t.1 (portão de desempenho no OPPO).
- **D25, D27 e D26 continuam pendentes** (sem resposta do usuário): valem os padrões "se você não responder" das
  fichas — D25: a RT-6t.2 faz as duas variantes e para antes de escolher; D27: teto de 300 em tudo (o motor é feito
  para 1000 e a troca é dado); D26: trava a RT-6t.6. D28 (sem resposta: A) e D29 (trava a RT-9) seguem como estão.

## 2026-11-21 — T-RT6t1-1..9 — Portão técnico da multidão toon — técnica (sessão RT-6t.1)

- **T-RT6t1-1 — Desenho por `Graphics.RenderMeshPrimitives`, não `RenderMeshIndirect`.** A contagem viva já está na
  CPU (a simulação é Burst na CPU, T-RT6t-2), então um buffer de argumentos não ganha nada; continua **1 chamada**
  para os corpos e **1** para as sombras-bolha, as duas lendo o mesmo `GraphicsBuffer` estruturado. O formato da
  instância (`ToonInstance`, 64 bytes: transformação 3×4 + tinta, `w` livre para o dono) mora no assembly
  `Toon` (com o espelho `ToonInstanceData.hlsl`), para o cenário instanciado (6t.8) usar o mesmo caminho.
- **T-RT6t1-2 — Rampa gerada na carga a partir do `ToonLook`** (textura R8 linear, filtro point, clamp, uma
  texel por faixa) em vez de um asset de textura: um dado só (os níveis no `ToonLook`), nada para dessincronizar.
  `ToonLookApplier` escreve rampa, céu/chão do ambiente e intensidades como valores globais de shader.
- **T-RT6t1-3 — O URP asset do jogo não muda de sombras nesta entrega.** O jogo atual ainda usa a luz com sombra
  (`MainLightShadowsSupported = 1`); desligar no asset mudaria o visual do jogo antes da 6t.4. A `ToonLab` usa uma
  luz direcional sem sombra, e o URP pula o passo de sombras. MSAA e HDR são medidos por extras de lançamento
  (`--ei msaa`, `--ez hdr`) que mudam o asset em memória só no player; o padrão do jogo (MSAA e HDR) é decidido
  pelo resultado do gate e aplicado na 6t.4, quando a corrida usar o visual novo.
- **T-RT6t1-4 — Regra 2.2.1 também na incubadora e no laboratório.** O validador do jogo passa a varrer
  `Assets/Claybreak/Lab/Runtime` e `Assets/StudioKitIncubator/{Toon,Swarm}`; uma linha marcada `// load-time:`
  (criação/liberação na carga ou descarga do dono, nunca em jogo) é aceita, e fica visível na revisão. O validador
  de isolamento do kit cobre a incubadora (`folder Assets/StudioKitIncubator` na lista de termos do jogo).
- **T-RT6t1-5 — Cena `ToonLab` só no APK de medição.** `--ez toonlab true` desativa a cena do jogo antes do `Start`
  e carrega a `ToonLab` (gerada por `ToonLabBuilder`, chamado pelo construtor de cena). A lista de cenas do jogo
  continua só com `Claybreak.unity`.
- **T-RT6t1-6 — Pacotes.** `com.unity.burst` 2.0.0 e `com.unity.collections` 6.6.0 (as versões embutidas que o
  `packages-lock` já resolvia) passam a ser dependências diretas; `Unity.Mathematics` é módulo do motor no Unity
  6.6 (sem pacote). Shaders com `#pragma target 4.5` (buffer estruturado no vertex shader: Vulkan e GLES 3.1+); a
  reserva sem buffer é a 6t.11.
- **T-RT6t1-7 — Câmera da `ToonLab` em retrato.** A fórmula do protótipo (distância `1 + √n/22`, atrás da multidão,
  olhando 5 m à frente; espelhada para a frente +Z do Unity) com o campo de visão vertical aberto até a formação
  inteira caber na largura do retrato (50°–100°). O ajuste definitivo da câmera a 9:16 é da 6t.3.
- **T-RT6t1-8 — Sem dispositivo gráfico, a multidão simula sem desenhar.** Os testes PlayMode do `rt4-check` rodam
  com `-nographics` (dispositivo `Null`); ali o `SwarmRenderer` registra uma linha e só simula, em vez de acusar
  erro. Num aparelho real sem buffer estruturado no vertex shader continua sendo erro (a reserva é a 6t.11). O
  desenho é provado pelo mesmo teste rodado com GPU (`-runTests -testFilter ToonLabSceneTests` sem `-nographics`).
- **T-RT6t1-9 — Resultado do gate e padrão de antisserrilhado.** O gate passou com folga em todas as combinações
  (pior caso 1000 com MSAA 4× e HDR: GPU p95 5,5 ms de 11; `rt6t-crowd-toon.md`), então o visual novo pode usar
  **MSAA 4×** (item 22 do plano: "se couber no gate"); a 6t.4 liga no URP asset junto com a troca da multidão e
  regenera o gate na corrida. HDR não muda o custo no OPPO e fica como está. O validador do jogo passa a recusar
  shader com erro de compilação nos materiais da `ToonLab` (a primeira rodada no aparelho mediu o shader de erro
  magenta sem nenhum aviso em tempo de jogo).

## 2026-11-21 — T-RT6t3-1..8 (e 6b) — Formação, arraste e câmera da multidão toon — técnica (sessão RT-6t.3)

- **T-RT6t3-1 — Formação como tabela + job de seguimento antes do job de animação.** `SunflowerFormation` (kit,
  `Swarm`) guarda as fórmulas puras (offset, raio, fator de seguimento `1 − e^(−k·dt)`, ritmo por unidade, vaga com
  clamp na pista); a `SwarmSimulation` calcula a tabela de offsets da capacidade inteira **na carga** e, por quadro,
  move o centro (`cx += (alvo − cx)·(1 − e^(−8dt))`, na thread principal, como o protótipo) e encadeia dois jobs
  Burst paralelos: `SwarmFollowJob` (cada unidade segue `clamp(cx + offset)` no X com seu ritmo e o offset no Z) →
  `SwarmAnimateJob` (quique/squash). Zero trigonometria por quadro na formação, nada alocado em jogo.
- **T-RT6t3-2 — Posição da unidade = (x do mundo, z relativo ao centro).** O protótipo deixa a multidão parada no Z e
  move o mundo; aqui o centro tem `CenterZ` (vem do `transform` do `SwarmRenderer`), então a 6t.4 pode andar a
  multidão para a frente sem tocar nos arrays. A pista é `laneHalfWidth` centrada no X do `SwarmRenderer`
  (0 = sem pista); na 6t.4 o valor vem do nível.
- **T-RT6t3-3 — Ritmo por unidade escrito como no protótipo, com o espalhamento como dado.** `(1 − s/2) + s·((7i mod
  10)/10)` com `s = 0,4` dá exatamente `0,8 + 0,4·((7i mod 10)/10)` do protótipo. Correção de registro: a faixa real é
  0,8–1,16 (o plano dizia 0,8–1,2).
- **T-RT6t3-4 — Arraste no kit como fórmula pura, leitura do dedo no jogo.** `SwarmSteering` (kit) tem o alvo do
  arraste (`alvo no toque + Δx/largura da tela·16`, preso em `±(meia pista − 0,5)`) e o passo das setas (±1,5), com
  os números em `SwarmDragSettings`; quem lê o Input System é a `ToonLab` (na 6t.4, a corrida). O assembly `Swarm`
  não passa a depender do Input System. Toque que começa dentro do painel de teste não arrasta.
- **T-RT6t3-5 — Câmera: `SwarmCameraRig` + perfil `SwarmCameraProfile` (ScriptableObject) + fórmulas puras em
  `SwarmCameraMath`.** Distância `d → 1 + √n/22` suavizada `1 − e^(−2dt)`, posição `(lane + (cx − lane)·0,35,
  3,2 + 4,2d, z − (5,5 + 5,5d))`, alvo `(…, 0, z + 5)` — o protótipo espelhado para a frente +Z —, tremor de 0,35 s com
  `±(resto·0,6)/2` em X e Y (sorteio por `Unity.Mathematics.Random`, sem alocação) e o mesmo limite de passo de
  0,05 s do protótipo. Todos os números no perfil; o jogo terá um perfil por momento (corrida, assalto). O perfil da
  `ToonLab` é `Assets/Claybreak/Lab/SwarmCameraLab.asset` (criado uma vez pelo construtor e depois deixado como dado).
- **T-RT6t3-6 — Enquadramento de retrato: a pista inteira cabe, a câmera continua se afastando com a contagem e não
  "respira" no arraste.** Em tela larga nada muda (FOV 50, pose do protótipo). Em retrato (`SwarmCameraMath.FitLane`,
  aspecto real da tela): a pista + 0,7 m de margem por lado (trilhos, postes) precisa caber na largura na linha da
  multidão. O ajuste é resolvido **uma vez, para a multidão mínima (d = 1) com o centro na borda da pista** (pior
  caso): primeiro abre o FOV vertical até `MaxVerticalFov` = 65°; se não bastar, recua ao longo da linha de visão
  (mesmo ângulo, sem grande-angular). Esse recuo vira uma **distância extra fixa** somada à pose do protótipo, e o
  afastamento `1 + √n/22` continua por cima. Três tentativas descartadas, medidas na captura: (a) ajustar com o centro
  real da multidão — a câmera recuava até 5,6 m a cada arraste para a borda no OPPO; (b) ajustar a cada contagem — o
  ajuste engolia o afastamento (a câmera ficava a ~29 m com 10 e com 1000 unidades, contra o aceite "câmera se
  afastando"); (c) só abrir o FOV — ~81° em 9:16 (olho-de-peixe). 65° e a margem são dados do perfil (50 = só recuo;
  100 = só FOV).
- **T-RT6t3-6b — A neblina da `ToonLab` se afasta junto com o enquadramento.** Caber a pista em retrato põe a câmera
  1,4–1,9× mais longe que o protótipo (que foi feito deitado); com a neblina do protótipo (22–75 m) a multidão ficava
  dentro dela e desbotava. O rig expõe `FramingScale` (distância atual ÷ distância do protótipo na mesma contagem; 1 em
  tela larga) e a `ToonLab` multiplica início e fim da neblina por ele (opção `scaleFogWithFraming`); o plano de
  corte da câmera passa a 250 m e a pista do laboratório começa 60 m atrás. **Para a 6t.6:** o aplicador de paleta
  deve fazer o mesmo (neblina da paleta × `FramingScale` da câmera ativa), em vez de a `ToonLab` mexer no
  `RenderSettings`.
- **T-RT6t3-7 — Diminuir a contagem tira o anel de fora na hora.** Nascimento elástico e morte balística são da 6t.5;
  aqui a unidade nova aparece direto na sua vaga e a removida some (como o `SetCount` do protótipo sem o `dying`).
- **T-RT6t3-8 — Sem gate novo no OPPO; captura no Editor com GPU.** O aceite da 6t.3 pede testes e captura 9:16, não
  gate. O custo novo por quadro é um job Burst de ~1000 `float2` (bem abaixo da folga medida na 6t.1: CPU p95 1,9 ms de
  11). O painel de teste fica escondido nas execuções de medição (`--ez toonlab true`), então a medição da `ToonLab`
  continua sem a interface de teste; só o enquadramento mudou (câmera mais longe em retrato, multidão menor na tela, o
  que não aumenta o custo de GPU medido na 6t.1). A captura é um teste PlayMode que só roda com GPU e com `-toonLabCaptureDir` (renderiza a
  câmera do laboratório numa textura do tamanho do retrato); a próxima medição no aparelho é a da 6t.4, na corrida.

## 2026-11-21 — T-RT6t2-1..7 — As duas formas da multidão toon — técnica (sessão RT-6t.2)

- **T-RT6t2-1 — Receitas = `unitGeo()` do protótipo espelhado, com menos segmentos.** `UnitShapeRecipes` (Editor do
  jogo) monta as formas com o `LowPolyMeshBuilder` da incubadora seguindo posição, raio e escala de cada peça do
  protótipo; o ponto (x, y, z) do three.js vira (x, y, −z) e a rotação em X troca de sinal (frente +Z do Unity). O cone
  do three.js é centrado na altura e o do construtor tem a base em y = 0: a receita desloca meia altura ao longo do eixo
  girado (bico e rabinho). Orçamento (200–500): corpo 16×11 (o protótipo usa 18×14 na Bolinha e 16×12 no Pintinho,
  ambos acima de 500 com o resto), esferinhas 6×4 (o protótipo usa 8×6). **Bolinha 484 tri (412 sem olhos), Pintinho
  492 (420 sem olhos).** O "Feijão" do protótipo não entra (a direção pede só Bolinha e Pintinho).
- **T-RT6t2-2 — Variante sem olhos = a mesma receita sem as duas esferas dos olhos.** Nada mais muda (D25 opção C fala
  em "sem olhos ou olhos bem pequenos"; tirar é o caso que a ficha pediu pronto). As quatro malhas ficam em
  `Assets/Claybreak/Content/Generated/Units/` (`Bolinha`, `BolinhaNoEyes`, `Pintinho`, `PintinhoNoEyes`), geradas por
  `UnitShapeAssets` dentro do construtor da `ToonLab` (e portanto do construtor de cena), com GUID estável. A Bolinha
  provisória da 6t.1 (`Lab/Generated/BolinhaProvisional.asset`) foi apagada: a final a substitui (mesmo corpo, haste
  agora com tampas como no protótipo, 474 → 484).
- **T-RT6t2-3 — Máscara de tinta:** corpo e rabinho do Pintinho com alfa 255 (recebem a cor da paleta/skin); olhos
  #2b2233, folhas #5cc98a, bico e topete #ff9f43 com alfa 0 (cor fixa), como as cores fixas do protótipo.
- **T-RT6t2-4 — Regra do validador por forma (`UnitShapeRules`, compartilhada com os testes).** Para cada uma das
  quatro malhas: 1 submalha, 200–500 triângulos, índices 16 bits; todo vértice com alfa 255 ou 0 e as duas classes
  presentes; ponto mais baixo em y = 0; olhos só nas variantes com olhos e na frente (+Z); o detalhe da frente (olhos na
  Bolinha, bico no Pintinho) avançando para +Z além de 0,9 R — uma receita que esquecer o espelho three.js → Unity falha.
  Os testes EditMode provam que a regra pega olhos faltando/sobrando, a forma virada e o orçamento estourado, e conferem
  as posições do bico, topete, rabinho, olhos e folhas contra os números do protótipo.
- **T-RT6t2-5 — Seletor na `ToonLab` sem realocar nada.** `SwarmRenderer.SetUnitMesh` (incubadora, genérico) só troca a
  malha desenhada (o buffer de instâncias não depende dela). A `ToonLab` guarda as formas como dado (rótulo + malha com e
  sem olhos) e o painel ganhou uma segunda linha: **Bolinha, Pintinho, Com olhos, Sem olhos** (grade 4×2; os botões
  continuam filhos diretos do `TestPanel`). Padrão provisório: **Bolinha com olhos** (D25 aberta). No APK de medição:
  `--ei shape 0|1 --ez eyes true|false`; a linha `[ToonLab]` do log registra a forma.
- **T-RT6t2-6 — Capturas lado a lado reproduzíveis.** `Tools/rt6t/shape-captures.sh`: (1) teste PlayMode
  `UnitShapeCaptureTests` (só com GPU e `-shapeCaptureDir`) renderiza cada forma de perto (frente 3/4, lado, costas
  3/4, FOV 30, uma unidade parada sobre a cor da neblina) e como multidão de 100 em 9:16 com a câmera do laboratório,
  gravando a pose da câmera; (2) Chrome sem tela renderiza `Tools/rt6t/proto-shapes.html` — o código de forma, a rampa
  e as luzes do protótipo (three.js 0.160 da CDN), com um parâmetro a mais para tirar os olhos — das mesmas poses
  espelhadas; (3) `compose_shapes.py` monta `docs/art/rt6t/formas-closeup.png` e `formas-multidao.png`. Na multidão do
  protótipo as unidades ficam paradas na vaga (a página não anima); no Unity estão pulando.
- **T-RT6t2-7 — Sem gate no OPPO.** O aceite diz "sem gate (dentro do teto da 6t.1)": a 6t.1 passou com 474 tri por
  unidade; as formas finais têm no máximo 492 (+4%), com a mesma única chamada por multidão, e a GPU do caso mais pesado
  usou 5,5 ms de 11.

## 2026-11-21 — T-RT6t4-1..11 — A multidão instanciada na corrida — técnica (sessão RT-6t.4)

- **T-RT6t4-1 — `RunCrowd` (jogo) dirige o `SwarmRenderer` (incubadora).** O exército da corrida é o `Swarm`: nenhum
  objeto por unidade, nenhum líder. A contagem do `Swarm` **é o exército** (antes era exército + líder): `SetArmy`,
  `Army`, `MaximumArmy` (= capacidade), evento `ArmyChanged` (HUD). O **centro da formação** faz o papel do líder: é a
  posição que cruza portões e caixotes (`RunGateCourse.Track`, mesmo lado da pista pelo X) e que escolhe a faixa no
  assalto. O `RunCrowd` avança o objeto do `Swarm` em Z pela velocidade da corrida (`ClaybreakLevel.RunSpeed`, a mesma de
  antes), lê o arraste e roda antes do `Swarm` no quadro (`DefaultExecutionOrder(-50)`), sem alocar nada.
  `PlayerController`, `RunnerCrowd`, `CameraFollow` e o colisor da pista saíram da cena (o validador recusa a volta).
- **T-RT6t4-2 — Regras e save sem mudança.** `GateMath.Apply(portão, exército, teto)` igual; caixotes somam
  especiais até o teto; exército 0 num portão perde a fase; continuar devolve `ContinueArmy` (até o teto); estrelas e
  moedas pelo mesmo `armyAtLine`/`armyLeft`. O teto do exército continua 300 (antes: 300 seguidores do pool; agora:
  capacidade do `Swarm`, **D27 sem resposta = 300**, `ClaybreakSceneBuilder.CrowdCapacity`). Save v3 intocado: a cor da
  skin equipada vira a **tinta** do `Swarm` (`RunCrowd.Wear`), o save só guarda o id como antes.
- **T-RT6t4-3 — Forma por dado (D25 aberta).** `ClaybreakTheme.crowdShape` (malha) aponta para uma das formas geradas;
  o construtor só preenche quando está vazio (**Bolinha com olhos**, provisória) e depois respeita o asset. Trocar para
  a Bolinha sem olhos ou para o Pintinho = trocar essa referência no `ClaybreakTheme.asset` (o fluxo aplica
  `SwarmRenderer.SetUnitMesh` na partida; o construtor também põe a mesma malha no `Swarm` da cena). O validador exige
  que seja uma das quatro formas e a mesma do `Swarm`.
- **T-RT6t4-4 — O assalto fica como está (6t.7).** As unidades em voo continuam vindo do `RunnerPool` do kit (300
  objetos), lançadas **da posição da unidade do anel de fora** da multidão parada na linha de tiro
  (`RunCrowd.TryTakeOuterUnit`), na ordem de remoção do `Swarm`. O kit "aterra" as unidades do pool contra um
  `CharacterController` do tamanho do antigo líder; sem líder, a cena tem um `UnitGrounding` com esse controlador
  **desligado** (só dá o tamanho; nenhuma física). Some junto com o pool na 6t.7. A escala das unidades do assalto
  continua 0,5.
- **T-RT6t4-5 — Assets da multidão compartilhados.** O material da multidão, o da sombra-bolha e o disco da sombra
  foram **movidos** (`git mv`, GUID mantido) de `Lab/Generated` para `Content/Generated/Units/` (`CrowdToon.mat`,
  `CrowdShadow.mat`, `BlobShadowDisc.asset`), ao lado das formas: a `ToonLab` e a corrida usam os mesmos. O jogo tem os
  seus dados próprios, criados uma vez com os valores do protótipo e depois deixados para ajuste à mão:
  `Content/Data/SwarmCameraRun.asset` (perfil do rig) e `Content/Data/CrowdToonLook.asset` (rampa/ambiente, aplicado
  pelo `ToonLookApplier` no sol). O cenário e as torres seguem no Simple Lit (6t.8/6t.10); a neblina do jogo continua a
  de cada mundo (sem o ajuste de neblina da `ToonLab`).
- **T-RT6t4-6 — Arraste.** Fórmula do protótipo (`alvo no toque + Δx/largura · M`, presa a meia pista − 0,5 m) com
  M = 16 × 4/6 ≈ 10,7 m por largura de tela, a mesma sensação do protótipo (16 m numa pista de 6 m de meia largura)
  na pista de 8 m do jogo. Arrasta na corrida e no assalto; não arrasta no menu, no resultado nem na oferta de
  continuar (antes o líder ainda andava de lado atrás da tela de continuar).
- **T-RT6t4-7 — Portão ruim = remoção simples + tremor.** O anel de fora some na hora e a câmera treme 0,35 s
  (`SwarmCameraRig.Shake`); sem respingo de massinha na corrida. A morte balística é da 6t.5. O tropeço do líder deixou
  de existir (não há líder).
- **T-RT6t4-8 — Gate da corrida.** `--ez stress true --ez run true --ei world N` (e `ClaybreakFlow.EditorUsesDeviceGateRun`
  nos testes) roda **a corrida** do nível de gate do mundo N: o exército no teto (300) correndo na pista com o cenário
  do mundo, a torre e as defesas à frente, voltando ao começo 10 m antes da torre, sem nunca entrar no assalto (o nível
  de gate não tem portões de corrida — o validador agora exige isso — então a contagem não muda). `Tools/rt2-gate.sh
  <rótulo> 60 20 <apk> run:N`. Critério igual ao da `ToonLab` (quadro p95 ≤ 16,7 ms a 60 fps, CPU e GPU p95 ≤ 11 ms,
  < 5% acima de 50 ms, PSS ≤ 450 MB), no mundo 4 (o mais pesado nos gates anteriores). O gate do assalto continua o
  mesmo (`world N`).
- **T-RT6t4-9 — Validação separada:** `ClaybreakLevel/World/Catalog.TryValidate(tetoDaMultidão, capacidadeDeVoo)`:
  `startCount` ≤ teto da multidão (antes ≤ pool + 1), `maximumUnitsInFlight` ≤ pool. O validador do jogo confere o
  `Swarm` da cena (capacidade = teto, pista centrada com meia largura 4 m, forma do tema, materiais da multidão, rig com o
  perfil da corrida, `ToonLookApplier` com o look do jogo) e que só o pool e o `UnitGrounding` desligado têm colisores.
- **T-RT6t4-10 — MSAA e HDR do jogo sem mudança (MSAA desligado, HDR ligado).** A T-RT6t1-3 deixou a escolha para cá: o
  gate da 6t.1 mostrou que nenhuma das quatro combinações chega perto do teto e que HDR não custa nada no OPPO; MSAA 4×
  custa ~1 ms de GPU com 1000. Sem motivo de desempenho para mudar, fica como está; a decisão visual de serrilhado volta
  com as paletas e o cenário (6t.6/6t.8), olhando capturas do jogo inteiro.
- **T-RT6t4-11 (2026-11-22) — A sonda de medição é do jogo.** O `--ei fps N` (destrava o fps, `FrameRateGovernor`
  controlado de fora) e a sonda `DevFrameTimingProbe` (linhas `[DevTiming]`) eram ligados pelo `RunnerCrowd` do kit;
  sem ele, o `ClaybreakFlow.ApplyMeasurementExtras` faz o mesmo (só desenvolvimento/medição Android; `// load-time:`).
  Achado na primeira rodada do gate, que saiu sem CPU/GPU.

## 2026-11-22 — T-RT6t5-1..9 — Animações procedurais da multidão toon — técnica (sessão RT-6t.5)

- **T-RT6t5-1 — Fórmulas puras, testadas contra o protótipo traduzido ao pé da letra.** `SwarmAnimation` (inclinação
  `clamp(−vx·0,06, ±0,5)`, nascimento elástico `1 − 2^(−10a)·cos(3,3πa)` com `a = idade/0,45`, sombra `(1 − 0,35h)·s`,
  composição `T·Rx(inclinação à frente)·Rz(inclinação lateral)·S`) e `SwarmDying` (lançamento, passo balístico, escala,
  giro, alcance) são estáticas e Burst. Os testes EditMode reescrevem as expressões do `crowd-proto.html` (three.js) e
  comparam valor a valor e quadro a quadro; a matriz é conferida contra `Matrix4x4.TRS` com o Euler do three espelhado.
  Convenção: a frente aqui é +Z (no protótipo −Z), então a inclinação à frente e o giro em X trocam de sinal; os offsets
  do girassol não foram espelhados na 6t.3, e o empurrão da morte usa o offset da vaga, como o protótipo.
- **T-RT6t5-2 — Morte idêntica ao protótipo, inclusive no que ele tem de "por quadro".** Passo de Euler (gravidade 22
  primeiro, depois o movimento; altura nunca abaixo do chão), escala `max(0, 1 − idade/1,1)`, expira quando `idade ≥ 1,1`
  antes do passo, giro `(r·t, 0, 0,7·r·t)` pelo relógio (não pela idade), sorteios na mesma ordem (lado, cima, frente,
  giro). Ficar igual ao protótipo aprovado vale mais que independência da taxa de quadros (a 60 fps a diferença some).
- **T-RT6t5-3 — Anel de capacidade fixa.** `SwarmSimulation` tem um `NativeArray<SwarmDyingUnit>` alocado na carga
  (`SwarmRenderer.dyingCapacity`, 512 por padrão); entram em ordem de vaga (como o `push` do protótipo), cheio = sai o
  mais antigo (o `splice` dele); como todos vivem 1,1 s, os vencidos estão sempre na cabeça. Um `IJob` Burst encadeado
  depois da animação escreve os morrendo logo após os vivos no mesmo buffer: **1 chamada para vivos + morrendo**,
  sombras só para os vivos (como o protótipo). Nada de `Instantiate`/`Destroy`.
- **T-RT6t5-4 — Quem morre voa junto com a multidão.** A posição dos morrendo é guardada relativa ao centro (Z), como no
  protótipo, em que o mundo é que anda; sem isso, na corrida eles ficariam para trás a 8–11 m/s.
- **T-RT6t5-5 — A sombra lê a escala pronta.** `tint.w` da instância passou de "quique" para "escala da sombra" (já com o
  nascimento); o `StudioKit/BlobShadowInstanced` perdeu o `_LiftShrink` (o encolhimento virou dado em
  `SwarmAnimationSettings.ShadowShrink`). Morrendo = 0 (sem sombra).
- **T-RT6t5-6 — Remoção explícita.** `SwarmRemoval.Vanish` (recomeço, unidade tirada para o assalto) e `Die` (portão
  ruim; na `ToonLab`, baixar a contagem, como o "Recomeçar" do protótipo). Remove sempre o anel de fora (maior índice do
  girassol). Nascimentos sempre com o "pop" (início, caixote, continuar), como o protótipo. `ResetRun`/`RestartRun`
  limpam o anel (`ClearDying`). A cor de quem morre é a da hora da morte.
- **T-RT6t5-7 — Gate "1000 vivos + 512 morrendo" na `ToonLab`.** A corrida tem teto 300 (D27), então o caso pedido roda no
  laboratório: modo de rotação (`--ei dying D`, `Tools/rt2-gate.sh ... toonlab:1000:4:1:512`) que joga o anel de fora
  e o faz nascer de novo a 1,15·D/1,1 s por segundo, mantendo 1000 vivos (com nascimentos animados) e o anel cheio. O
  log `[DevFps]` ganhou `dying=D`. MSAA 4× e HDR ligado (o caso mais pesado da 6t.1).
- **T-RT6t5-8 — `SwarmRenderer.DrawBodies`.** Desligado desenha só as sombras: ferramenta para a captura do chão sob a
  multidão (R-T7c), sem afetar o jogo.
- **T-RT6t5-9 — Bounds da multidão crescem com os morrendo** pelo alcance balístico (`SwarmDying.Reach`), para o
  descarte por câmera nunca cortar quem voa.
- **T-RT6t5-10 — Correções da revisão independente (subagente fable, só leitura; nenhum bug sério).** (a) O desenho usa
  as contagens **escritas pelo último quadro** (`DrawCount`, `WrittenCount`), não as atuais: contagem mudada depois do
  agendamento (painel, rotação da `ToonLab`, testes) aparece no quadro seguinte, sem instância velha por um quadro.
  (b) Os limites de desenho cobrem a caixa de onde cada morrendo saiu (não só o raio da formação nova): de 1000 para 10,
  quem estava no anel de fora (até ~10 m) continua dentro. (c) Recomeço sem "pop": `ResetCount`/`SwarmSimulation.Reset`
  põem a multidão inteira na hora (`ResetRun`/`RestartRun` da corrida e o laço do gate). (d) A rotação da `ToonLab` joga
  unidades que ainda não apareceram (renascem e morrem antes do atraso do pop); a carga medida é a mesma (N + D
  instâncias), só o visual da rotação difere — aceito, é modo de medição. (e) O teste do nascimento confere o valor do
  protótipo pelo tempo de nascimento de cada unidade (`BirthTime`).

## 2026-11-22 — Divisão da RT-6t.6 em 6t.6a e 6t.6b — técnica (maestro, escopo)

A RT-6t.6 juntava duas partes de natureza diferente: paletas, céu e neblina (só dado e desenho, sem decisão aberta) e
formas e skins no menu com save v4 (depende da **D26**, e da **D25** para a variante de forma, ainda sem resposta).
Para a série não parar esperando o usuário, o maestro dividiu: **RT-6t.6a** = `ToonPalette` com cores de torre/defesa,
aplicador, céu degradê, neblina, as 4 paletas, `WorldLook` → paleta, a regra "skin padrão (BARRO) = cor do mundo" sem
mudar save nem loja, aviso de contraste no validador e capturas dos 4 mundos; **RT-6t.6b** = seletor de forma no menu,
save v4 com o campo "forma" e migração v3 → v4, skins conforme a D26, revisão de segurança do save. A 6t.7 e a 6t.8 só
precisam das paletas (tinta da multidão e cores do cenário) e passam a depender da 6t.6a; a 6t.6b não trava nenhuma
outra entrega e entra quando a D26 for respondida. Plano, tabela da direção visual e linha da D26 atualizados.

## 2026-11-22 — T-RT6t6a-1..9 — Paletas, céu e neblina — técnica (sessão RT-6t.6a)

- **T-RT6t6a-1 — "BARRO = cor do mundo" agora não antecipa a D26.** As três opções da ficha (A, B e C) fazem a skin
  padrão usar a cor da paleta do mundo; o que a D26 decide (formas no menu, cores e nomes das outras 8 skins, save v4)
  ficou para a 6t.6b. Regra em `Progression.CrowdColorIn(mundo)`: skin padrão (a primeira do catálogo, grátis; id
  desconhecido cai nela) → `paleta.Crowd`; qualquer outra skin → a cor dela em todos os mundos. O save guarda o mesmo id
  de skin; a loja não mudou (o quadradinho do BARRO ainda mostra a cor de argila — a 6t.6b troca junto com as skins). A
  mesma cor vai para a corrida (tinta do `Swarm`), para os bonecos do assalto e para os especiais; os bonecos do pool só
  são repintados quando a cor muda (menu e início de nível, nunca em jogo).
- **T-RT6t6a-2 — `ToonPalette` no kit (incubadora), conteúdo no jogo.** O ScriptableObject tem céu topo/base, neblina
  + início/fim, chão, pista, faixa, multidão, folhagem 2 tons, tronco, pedra, destaque e tinta de UI e torre clara/escura,
  detalhe de torre e defesa (para a 6t.10); todas opacas, validadas. Não nomeia jogo nem tema: as cores de torre se chamam `structureLight/Dark/Detail` no kit ("tower" é termo
  proibido do isolamento; o conteúdo do jogo as preenche como cores de torre). As 4 paletas são código
  do jogo (`Editor/PaletteContent.cs`), regravadas a cada construção da cena como o resto do conteúdo; o validador
  confere asset a asset os valores exatos e um teste EditMode guarda a tabela aprovada (seções 1.1 e 5.1 da direção).
  "Trocar a Aurora é editar um arquivo" continua valendo: é esse arquivo.
- **T-RT6t6a-3 — Cores de torre/defesa provisórias [P].** O usuário não deu esses valores; escolhidos a partir de cada
  paleta (claro/escuro do céu e da pedra, detalhe = destaque de UI). Ainda não aparecem na tela; a 6t.10 calibra por
  captura.
- **T-RT6t6a-4 — O horizonte tem uma fonte só.** `WorldLook.sky` saiu: a cor de neblina e o céu vêm da paleta
  (`WorldLook.palette`). Sol e ambiente continuam no `WorldLook` porque a arte antiga (cenário e torres em Simple Lit)
  ainda os lê até a 6t.8/6t.10. As fichas de opções da RT-6 (`docs/art/rt6`) e da RT-4 (`docs/art/rt4`) ficam como registro das
  decisões D17/D20 (a captura as regrava com a paleta nova; não entram no commit, como nas entregas anteriores).
- **T-RT6t6a-5 — Céu como skybox em espaço de tela.** Shader `StudioKit/SkyGradientScreen`: y de tela calculado do
  clip-space por pixel (com `_ProjectionParams.x`, que desfaz a inversão ao desenhar em textura), mistura em sRGB como o
  gradiente de canvas do protótipo e conversão para linear no fim; cores como globais brutas (`SetGlobalVector`, sem a
  conversão de `SetGlobalColor`). Sem neblina no céu (como o fundo do three). 1 desenho de tela cheia, sem textura. A
  câmera do jogo limpa para o skybox.
- **T-RT6t6a-6 — Aplicador.** `ToonPaletteApplier` (componente na raiz do cenário) escreve as globais do céu, o skybox e a
  neblina linear do `RenderSettings`; o `WorldScenery` chama `Apply` na troca de mundo/nível. Um `ApplyGlobally` estático
  serve às capturas de modo de edição. Só as globais que algum shader lê hoje (céu); pista, faixa etc. entram como
  globais quando a 6t.8 tiver os shaders.
- **T-RT6t6a-7 — Sombra fora da paleta.** O item 17 citava "sombra" entre os campos, mas a seção 1.1 diz que a sombra
  (#2b2233 a 0,18) não varia por paleta: continua no material da sombra-bolha. Campo sem uso não entrou.
- **T-RT6t6a-8 — Aviso de contraste (não reprova).** `ToonContrast` (kit): razão WCAG e ΔE CIE76 em CIELAB. O validador
  avisa quando a multidão fica a ΔE < 20 da pista, do chão ou das cores de portão da direção (#5ad1a0 / #ff6b81, que a
  6t.9 põe nos portões), e quando a tinta de UI sobre o destaque fica abaixo de 3:1 (texto grande). Com os valores do
  usuário saem 2 avisos, registrados em `rt6t-crowd-toon.md`, sem mudar cor (valores exatos aprovados).
- **T-RT6t6a-10 — Correções da revisão independente (subagente fable, só leitura).** (a) Bloqueio real: o kit citava
  "tower" (termo proibido do isolamento) — renomeado para "structure"; o passo `isolation` passou. (b) `Validate` não
  aloca mais (campo a campo). (c) As capturas de modo de edição reaplicam a paleta depois de abrir cada cena nova (o
  Unity descarrega a paleta carregada antes, e as globais do céu ficavam da foto anterior). Aceitos sem mudança:
  testes de captura que vazam textura só se falharem no meio (mesmo padrão das outras capturas). Observação de
  desenho, para a 6t.10: com a neblina 22–75 a torre distante fica lavada na cor da neblina, na corrida e no assalto
  (no Pastel quase some contra o céu) — a 6t.10 decide entre neblina por perfil de câmera, `fogEnd` maior por paleta
  ou cores de estrutura mais escuras.
- **T-RT6t6a-9 — Neblina 22–75 já vale para tudo; sem gate.** A neblina do protótipo cobre também o cenário antigo:
  silhuetas distantes somem até a 6t.8 trocar o cenário. Sem gate no OPPO: o aceite não pede, e o custo novo é 1 desenho
  de céu de tela cheia no lugar da limpeza em cor sólida (a 6t.12 faz o gate final de tudo).

## 2026-11-22 — T-RT6t8-1..11 — Cenário instanciado e pista listrada — técnica (sessão RT-6t.8)

- **T-RT6t8-1 — Cores do cenário por "slot", uma malha para os 4 mundos.** Variante nova do `StudioKit/ToonLit`
  (palavra-chave local `STUDIOKIT_TOON_SLOTS`): o RGB da cor de vértice deixa de ser cor e vira peso de três cores
  (`_ToonSlot0..2`, lineares). Árvore = tronco (R), folhagem escura (G), folhagem clara (B); pedra = pedra (R), folhagem
  clara (G, o "musgo" do protótipo); chão + trilhos = chão (R), faixa (G). O `WorldScenery.Apply` escreve as cores da
  paleta em blocos de propriedade (nada de material por mundo; trocar de mundo = poucas escritas). Descartado: assar a
  paleta em 8 malhas por mundo (troca de paleta exigiria reconstruir a cena).
- **T-RT6t8-2 — Reciclagem sem estado (`PropScatter`).** Cada objeto tem uma fase fixa ao longo da janela; a posição é
  função da âncora (câmera): a volta em que ele cai na janela sorteia lado, distância, escala (0,7–1,5) e giro por hash
  de (semente, camada, índice, volta). Igual à reciclagem do protótipo ("volta para o fundo em outro lugar"), mas
  determinística e válida também quando a câmera volta ao início (recomeço, gate que repete a corrida). Recalcula só nos
  quadros em que a câmera andou; sem alocação por quadro; testada sem GPU (`PropScatterTests`).
- **T-RT6t8-3 — Janela de 90 m em vez de 125.** 4 m atrás da câmera e 86 à frente: a neblina termina a 75 m, o resto do
  protótipo era invisível. Densidade igual à do protótipo: 90 árvores e 40 pedras em 125 m → 65 e 29 em 90 m.
- **T-RT6t8-4 — Densidade por mundo [P].** `WorldLook.trees/rocks` (substitui o `SceneryStyle`): Pastel 65/29 (a do
  protótipo), Pôr do sol 52/36, Doce 78/22, Aurora 44/44. A cena pré-aloca a maior de cada tipo; o validador confere.
- **T-RT6t8-5 — Faixa dos objetos 3,5 m depois da borda da pista** (o protótipo usa 2,5 m numa pista de 12 m; a nossa tem
  8 m e as torres chegam a 5,7 m do centro): de 7,5 m a 29,5 m do centro; a árvore mais larga (raio 1,5) fica a 6 m.
- **T-RT6t8-6 — Pista `StudioKit/StripedTrack` sem luz, como o protótipo** (lá é `MeshBasicMaterial`): listras pelo Z do
  mundo (`frac(z/4) < 0,5`, 2 m de cada cor, igual à textura repetida do protótipo), borda suavizada por `fwidth` (sem
  cintilar ao longe), neblina linear. Como a multidão anda para a frente, as listras "rolam" sozinhas, sem offset por
  quadro. A pista continua com 8 m e topo em y = 0 (portões e assalto leem os limites dela).
- **T-RT6t8-7 — Orçamento de desenho.** Cenário lateral = 3 chamadas: chão + 2 trilhos numa malha estática (1),
  árvores (1), pedras (1). A pista é 1 a mais (chão de jogo, não lateral). O validador reprova acima de 3 e se o cenário
  tiver qualquer outro `Renderer`.
- **T-RT6t8-8 — Retirado o cenário da RT-6.** `WorldSceneryArt`, `SceneryStyle`, as cores antigas do `WorldLook`
  (ground/field/prop/propDark/accent), os materiais `Materials/world1..4`, `Ground`/`Field` do `ArtPalette` e as
  silhuetas distantes (a neblina 22–75 já as apagava). Sol e ambiente continuam no `WorldLook` (a luz principal do
  toon). As `LookOptions` da RT-6 ficam como registro da D20 (agora só diferem em sol/ambiente).
- **T-RT6t8-9 — Pedra do protótipo com icosaedro subdividido.** `LowPolyMeshBuilder.AddIcosahedron(…, detail)` divide
  cada aresta em detail + 1 (como `IcosahedronGeometry(r, detail)` do three); a pedra usa detail 1 (160 triângulos);
  a árvore tem 50.
- **T-RT6t8-10 — Capturas de modo de edição desenham o cenário.** Sem `LateUpdate` no modo de edição, o
  `ArtDirectionCapture` chama `InstancedProps.Render(câmera)` antes de cada render manual e `Release` depois.
- **T-RT6t8-11 — Revisão independente (subagente fable, só leitura): nada sério no caminho de jogo.** Aplicados: o
  validador agora exige que a neblina de cada paleta termine antes do fundo da janela dos objetos (senão eles
  "apareceriam" do nada); teste novo do `InstancedProps` (limite da capacidade, uma chamada por camada mostrada,
  posição = função pura) e teste de giro/escala no lugar de um teste que não podia falhar; conversão de cor para o
  shader num lugar só (`ToonShaderIds.ShaderColor`); malha de chão das capturas marcada `DontSave`; `Release` das
  capturas em `finally`. Aceitos: pista e chão guardam a cor em bloco de propriedade (não salvo na cena; o fluxo aplica
  o mundo antes de qualquer tela); a pista só tem passo de forward, como o `ToonLit` (sem pré-passo de profundidade no
  URP do projeto).

## 2026-11-22 — D25 — Visual "fofo" (crowd toon) e público na Play — **A** — usuário

Aprovado: adotar o visual do protótipo como está (bolinhas e pintinhos com olhos, cores pastel) e continuar
declarando na Play o público de 13 anos para cima (13–15, 16–17, 18+), sem faixas infantis; responder "sim" se a Play
perguntar se a ficha pode atrair crianças sem querer, para receber a marca "Não é destinado a crianças"; compensar na
loja (ícone e capturas mostrando o desafio, sem rostos em destaque no ícone, textos sem palavras infantis). A regra do
GDD "sem bichinhos fofos / nada de olhos" deixa de valer para a multidão; continua valendo para o ícone, torres e
chefes (sem rosto). A variante "sem olhos" da RT-6t.2 fica como reserva. Na RT-9, conferir na Central de Ajuda da
Play como a pergunta é feita hoje (regras citadas de memória na ficha). Ficha: `direcao-visual-crowd.md` seção 5.

## 2026-11-22 — D26 — Skins × 2 formas × cor do mundo — **A** — usuário

Aprovado: (1) Bolinha e Pintinho livres para o jogador escolher no menu, sem custo, escolha gravada no save;
(2) a skin grátis padrão BARRO passa a ser "cor do mundo" (a multidão usa a cor da paleta de cada mundo); (3) as
outras 8 skins continuam sendo uma cor que vale em todos os mundos, mesmos preços e mesma ordem (D19), com cores e
nomes novos no estilo, conferidos contra as 4 paletas e as cores dos portões; (4) elites com tamanho e cor próprios.
Destrava a RT-6t.6b. Ficha: `direcao-visual-crowd.md` seção 5.

## 2026-11-22 — T-RT6t6b-1..9 — Formas e skins no menu, save v4 — técnica (sessão RT-6t.6b)

- **T-RT6t6b-1 — As formas são dado do catálogo (`ClaybreakCatalog.Shapes`, `CrowdShapeOption` id/título/malha), não do
  tema.** O catálogo já é "tudo o que o meta oferece" (skins com cor); o save guarda o id e é normalizado contra ele, como
  skins e elites. O `ClaybreakTheme.crowdShape` saiu (uma fonte só). O catálogo valida: pelo menos 1 forma, ids únicos no
  padrão de save, malha com 1 submalha. O validador exige que toda forma oferecida seja uma das geradas **com olhos**
  (D25 A); as sem olhos continuam geradas como reserva.
- **T-RT6t6b-2 — Ids `ball` e `chick`, títulos BALL e CHICK [P].** A interface do jogo é em inglês (PLAY, SHOP); os nomes
  são dado (`WorldContent.Shapes`), trocar é uma linha. `ball` é o padrão e a forma que todo save antigo já mostrava.
- **T-RT6t6b-3 — Save v4 = v3 + `shape`.** `SaveMigration.AddShape` dá `ball` (`ShapeBeforeV4`, constante do formato) a
  saves v1, v2 e v3; v4 lê direto. Id desconhecido, vazio ou nulo cai na primeira forma do catálogo na normalização; o
  `SaveValidator` reprova forma fora do catálogo. O backup do JSON original por versão (`Claybreak.Save.backup.v3`) já
  existia e vale para a migração nova. Fixture nova `v4-chick-bubblegum.json`; os `v1`–`v3` não foram tocados.
- **T-RT6t6b-4 — Seletor = um botão na tela inicial ("SHAPE: BALL"), sob a linha de elites**, que passa para a próxima
  forma do catálogo (escala para N formas sem mudar a tela). Grátis (D26 A), grava o save na hora e troca a malha da
  multidão que espera atrás do menu (troca de referência, nada criado). Fora do menu e no nível de gate não faz nada.
- **T-RT6t6b-5 — A corrida usa a forma do save** (`progression.Shape.mesh` no `Configure` e a cada troca). A cena começa
  com a forma padrão; o validador confere isso. O assalto continua com os bonecos antigos até a 6t.7.
- **T-RT6t6b-6 — O gate veste a forma de mais triângulos** (`Progression.MaximumLoadout`, pela contagem de índices: hoje o
  Pintinho, 492 contra 484), junto com a skin mais cara — o pior caso da corrida.
- **T-RT6t6b-7 — Skins (D26 A): mesmos ids, ordem e preços; cores e nomes novos.** Ids são formato de save e ficam
  (`ember`, `moss`… — nunca renomear id publicado). CORAL #ff8a5c 150, MANGO #ffc94a 300, SKY #6fa8ff 500, LILAC #b98cf0
  800, INDIGO #3d3a7c 1200, LAGOON #2fb3c4 1500, BERRY #e0569b 2000, BUBBLEGUM #ff9ed2 2500 (total 19.380 igual). Escolhidas
  por ΔE CIE76 ≥ 20 contra pista, faixa e chão das 4 paletas, contra os 2 portões de referência e entre si (menor: 22,5,
  INDIGO × chão do Pôr do sol; entre skins 26,0). A grátis (`clay`) passa a se chamar WORLD COLOR, mostra na loja a cor do
  mundo atual e diz "Each world's own color".
- **T-RT6t6b-8 — Aviso de contraste das skins no validador** (`ClaybreakValidation.Warnings`): cada skin paga contra pista,
  faixa e chão de cada mundo, os 2 portões e as outras skins; só avisa (como a 6t.6a). Com as cores escolhidas: nenhum aviso
  de skin.
- **T-RT6t6b-9 — Ordem da construção:** `ToonLabBuilder.Build` (gera as malhas das formas) passou para antes de
  `WorldContent.Write`, que agora aponta o catálogo para elas.
- **T-RT6t6b-10 — Revisão de segurança do save (subagente fable, só leitura): nada sério.** Save hostil não derruba o
  jogo, não corrompe estado nem dá item pago (o `shape` é limitado pelo teto de 64 KB, nulo vira vazio, desconhecido vira o
  padrão; formas são grátis); todos os caminhos v1–v4 terminam válidos; nada de `Instantiate`/`Destroy` no código de jogo.
  Aplicados: o validador reprova catálogo sem a forma `ball` (para onde migram os saves antigos); o botão some com uma
  forma só; teste do gate com a forma mais pesada em primeiro (pega "a última" por engano); comentário antigo corrigido.
  Aceitos: (a) o salto para v4 faz um APK anterior recusar o save novo (comportamento antigo, sem jogadores reais e a
  entrega pede v4); (b) cada toque no botão grava o save na hora (como loja e mundos); (c) capturas usam `AssetDatabase`
  sem `#if UNITY_EDITOR`, igual às capturas existentes (só rodam no Editor).

## 2026-11-22 — T-RT6t7-1..10 — Multidão instanciada no assalto — técnica (sessão RT-6t.7)

- **T-RT6t7-1 — `LooseSwarmRenderer` (incubadora, `Swarm`): unidades soltas, cada uma posta pelo dono.** As unidades em voo
  não seguem formação, então não cabem no `Swarm` (girassol); o renderizador novo guarda posição, velocidade lateral,
  tamanho, tinta e fase por unidade em `NativeArray` fixos, anima com o mesmo pulo/agachamento/inclinação do `Swarm`
  (um job Burst) e desenha com a mesma malha, o mesmo `ToonLit` e a mesma sombra-bolha: **1 chamada para os corpos (vivos +
  morrendo) e 1 para as sombras**. Remoção = a última unidade ocupa o índice livre, igual ao `AssaultField`, que mantém
  seus arrays de regra (x, z, faixa, armadura, tipo, velocidade) com o índice i = unidade i do renderizador.
- **T-RT6t7-2 — Anel de morte extraído (`SwarmDyingRing`)** do `SwarmSimulation` (comportamento igual; testes da 6t.5
  verdes) e usado pelos dois renderizadores. `SwarmDyingUnit.Size` (1 = malha) e `SwarmDying.Launch` com direção qualquer e
  tamanho, para unidades fora de formação; uma morte pode nascer acima do chão (bloco da torre).
- **T-RT6t7-3 — Regras sem mudança.** Mesma ordem portão → varredor → muro → escudo → torre, mesmos danos, frações,
  armadura, clones, reciclagem do nível de gate, `PeakInFlight`/`TowerHits` (conferido pelo revisor contra o `HEAD`).
  Só o visual mudou: quem cai no portão ÷ (0 saem), no varredor, no muro, no escudo e no canhão (jogado para longe do
  impacto) **morre pelo anel**; quem chega à torre some (a torre reage). O respingo de massinha do kit
  (`RunnerDeathEffects`) saiu do jogo: o andar da torre que cai joga 6 bonecos da cor da multidão por bloco, da altura do
  bloco. O tema ainda guarda `roster`/`deathEffect` (limpeza na 6t.12).
- **T-RT6t7-4 — Nível de gate:** a unidade reciclada deixa uma cópia morrendo no lugar, para o gate medir também as mortes
  (antes ele pagava o respingo).
- **T-RT6t7-5 — Elites por instância:** tamanho = `UnitType.scale` sobre a malha da multidão (Bruto 1,45, Corredor 0,9,
  Guardião 1,25) e cor do tipo; os comuns e os clones vestem a cor da skin no lançamento. O boneco em voo tem o tamanho
  do boneco da corrida (antes, o boneco de massinha era 0,5 do líder).
- **T-RT6t7-6 — Câmera do assalto = `SwarmCameraShot` (dado) que o `SwarmCameraRig` segura** (`HoldShot`/`ReleaseShot`):
  `Content/Data/SwarmCameraAssault.asset` (0, 17, −11) e `SwarmCameraAssaultBoss.asset` (0, 20, −14), foco 55% até a torre,
  60°, transição suave de 0,8 s no tempo real — o enquadramento do antigo `AssaultCamera`, que foi removido. Um tremor
  da corrida não passa para o plano do assalto.
- **T-RT6t7-7 — A forma escolhida no menu vale no assalto** (`ClaybreakFlow.UseShape` troca a malha da corrida e das
  unidades em voo; o gate usa a mais pesada).
- **T-RT6t7-8 — Pool do kit fora da cena:** saíram o `RunnerPool` com 300 `RunnerUnit`, o `UnitGrounding` e o
  `Generated/RunnerUnit.prefab`. `PoolSize` virou `FlightCapacity` = 300 (**D27 sem resposta: 300**, fases e economia
  iguais) e o anel do assalto tem 512. O validador reprova qualquer collider, `RunnerPool`/`RunnerUnit` na cena, e confere
  capacidades, malha padrão, materiais, sombra e os dois planos de câmera.
- **T-RT6t7-9 — Caixa de desenho por fase:** da linha de tiro − 8 m até a torre + 3 m, largura da pista + 2 m, 3 m de
  altura, crescida pelo alcance dos que morrem.
- **T-RT6t7-10 — Revisão independente (subagente fable, só leitura): nada sério.** Aplicados: transição da câmera em
  tempo real (não no passo limitado), tremor zerado ao entrar no plano, proteção contra renderizador desligado no meio
  (limpa o campo em vez de dessincronizar), morte do bloco da torre na altura do bloco, um assert que não podia falhar.

## 2026-11-22 — T-RT6t9-1..11 — Portões, Baloo 2 e feedback — técnica (sessão RT-6t.9)

- **T-RT6t9-1 — Fonte: Baloo 2 ExtraBold estática, derivada da variável oficial.** O `github.com/google/fonts`
  (`ofl/baloo2`) só tem `Baloo2[wght].ttf` (400–800). O Unity e o TextMeshPro leem a instância padrão (400) de uma fonte
  variável, e o visual pede 800; `Tools/fonts/baloo2-extrabold.py` confere os hashes da origem (commit fixado) e fixa o
  peso em 800 com o `instancer` do fontTools, de forma reprodutível (mesmo hash a cada rodada). É uma "versão modificada"
  permitida pela OFL 1.1; sem "Reserved Font Name", o nome continua. Só um peso no jogo (a UI antiga também era um peso só,
  Roboto Black). Licença e hashes em `audio-licenses.md` seção 2; a Roboto saiu.
- **T-RT6t9-2 — TextMeshPro com atlas estático.** `GameFonts` (Editor) gera `Baloo2-ExtraBold SDF.asset` (SDFAA, 64 pt,
  margem 8, atlas 1024², 124 caracteres: ASCII, `− × ÷ · …` e acentos do português) e o põe em modo **estático**: nada é
  rasterizado em jogo e a build não limpa o atlas. Só é refeito se faltar ou se faltar caractere. Os "TMP Essential
  Resources" foram importados do próprio pacote `com.unity.ugui` (sem download).
- **T-RT6t9-3 — Contorno por material (quatro presets no mesmo atlas):** portão bom (contorno #1f7a55), portão ruim
  (#a52a3a), número flutuante (contorno branco) e contador (#3b2f4a); shader `TextMeshPro/Mobile/Distance Field` com
  `OUTLINE_ON`. Trocar o lado do portão troca só `fontSharedMaterial` (sem instanciar material).
- **T-RT6t9-4 — Sinais verdadeiros.** `GateSpec.Label` passou de `x2`/`-30` para `×2`/`−30` (U+00D7, U+2212; `÷` já era).
  `GateSpec.WriteLabel(char[])` escreve o rótulo sem alocar e alimenta `TMP_Text.SetCharArray` nos portões da corrida, nos
  caixotes, na fileira do assalto e no número flutuante.
- **T-RT6t9-5 — Portões da corrida como o protótipo:** dois painéis com metade da pista menos 0,25 m (2,3 m de altura,
  #5ad1a0 / #ff6b81 a 0,45, Unlit transparente sem escrita de profundidade), rótulo de 0,85 m de "em" a 1,3 m, três postes
  brancos (r 0,14 m, 2,6 m) no `StudioKit/ToonLit` (malha de cilindro com cor de vértice branca e alfa 0 = sem tinta);
  saíram a verga e os postes de pedra. Fileira do assalto: mesmos materiais e postes brancos entre as faixas (saiu a
  barra de pedra). Pool de portões igual (5 pares, 4 caixotes, 3 faixas).
- **T-RT6t9-6 — Número flutuante:** `FloatingNumbers` (jogo) com 4 `TextMeshProUGUI` pré-alocados no HUD, usados em
  rodízio (o mais antigo é reaproveitado); curva do `@keyframes up` do protótipo (0%: escala 0,4 e transparente; 20%:
  sobe 20 px, escala 1,25; 100%: sobe 110 px, escala 1, some), cada trecho com saída suavizada, 1 px do protótipo =
  2,4 unidades do canvas (1920 de altura). Verde #2fbf86 / vermelho #ff4d6d. Só nos portões da corrida (a fileira do
  assalto age unidade a unidade).
- **T-RT6t9-7 — Pop do contador:** o contador da multidão virou `TextMeshProUGUI` (contorno) e sobe a 1,18 em 0,15 s e
  volta em 0,15 s (a transição do `.count.pop`). Um pop em andamento não reinicia (no assalto o número muda a cada
  poucos quadros). O `HudPulse` do kit não foi usado: ele não conhece TMP e o tween é de 10 linhas.
- **T-RT6t9-8 — Shake no portão ruim já estava ligado** desde a 6t.4/6t.5 (`ClaybreakFlow.OnGateCrossed` →
  `RunCrowd.Shake` → `SwarmCameraRig`); nada mudou.
- **T-RT6t9-9 — Fonte das telas:** `ClaybreakSceneBuilder.FontPath` aponta para a Baloo 2: toda `UI.Text` e os rótulos de
  vida (`TextMesh` das torres, muro e escudo) usam a TTF dinâmica, sem migrar telas para TMP (item 19b do plano).
- **T-RT6t9-10 — Testes:** EditMode — rótulos com os sinais verdadeiros e escrita sem alocação, curva do número e do pop,
  hashes da fonte e da licença, atlas estático com todos os glifos, presets com contorno no mesmo atlas. PlayMode — rótulos
  da corrida e do assalto em Baloo 2 com o preset do lado, número flutuante ao cruzar o portão (cor, texto, some em 1 s),
  pop do contador, nenhum objeto criado em jogo; captura com GPU `GateFeedbackTests` (`-gateCaptureDir`).
- **T-RT6t9-11 — Revisão independente (subagente fable, só leitura): nada sério.** Aplicados: o pop do contador é zerado
  ao esconder/mostrar o HUD (não fica congelado entre fases), o HUD confere as peças do número flutuante, operando
  negativo não escreve lixo no rótulo, o número some pelo `CanvasRenderer` (sem refazer a malha do TMP a cada quadro), a
  rampa das capturas de edição é liberada, e saíram duas sobras de código.

## 2026-11-22 — D28 sem resposta: vale A — produto (sessão RT-6t.10)

- **D28 — Arte do assalto no estilo novo: A aplicada por padrão** (ficha em `direcao-visual-crowd.md`, "Se você não
  responder: a 6t.10 aplica A"). Torres, chefes, canhão, muralha, escudo, varredor, projéteis, caixotes e efeitos ganham o
  sombreado de 3 faixas e as cores de torre/defesa de cada paleta, sem remodelar e sem rostos. Reversível; a aprovação
  visual do usuário fica como aceite pendente (capturas `docs/art/rt6t/chefes-oppo.png` e `chefes-perto.png`). Se ele
  responder B ou C depois, vira entrega própria.

## 2026-11-22 — T-RT6t10-1..8 — Arte do assalto no estilo toon — técnica (sessão RT-6t.10)

- **T-RT6t10-1 — Cores de estrutura como globais do `ToonLit`, não material por mundo.** As torres são reaproveitadas
  entre mundos (a Forja nos mundos 1 e 2, a torre do mundo 2 no 3, a do 3 no 4) e as defesas são as mesmas nos quatro:
  a cor tem de seguir a paleta do mundo ativo. O `StudioKit/ToonLit` ganhou `_StructureWeights` (por material: quanto
  de estrutura clara, escura, detalhe e defesa entra na tinta; o que falta até 1 fica branco) e quatro globais
  (`_StudioKitStructureLight/Dark/Detail`, `_StudioKitDefense`, lineares) que o `ToonPaletteApplier` escreve junto com o
  céu e a neblina. Trocar de mundo = 4 escritas globais; nada criado, nenhum bloco de propriedade (continua compatível
  com o SRP Batcher). Descartados: 4 conjuntos de materiais por mundo trocados em cada renderizador (listas, trocas a cada
  nível) e `MaterialPropertyBlock` por renderizador (tira do SRP Batcher). Com pesos 0, emissão 0 e neblina 1 o shader
  dá exatamente o resultado anterior: multidão, cenário e postes não mudam. Global nunca escrita (alfa 0, modo de edição
  antes de qualquer paleta) é lida como branco, não preto.
- **T-RT6t10-2 — Os papéis antigos viram misturas da paleta (sem remodelar).** `ArtPalette` mantém os nomes (Stone,
  Iron, Wood, Banner, Brick, Frost, Basalt...) para os construtores das torres não mudarem uma linha de forma; cada um
  vira uma mistura: pedra = clara/escura, ferro = defesa, estandarte = detalhe, madeira = escura + defesa, caixote =
  detalhe + escura etc. (tabela no código). Os temas dos mundos ficam nas formas, como a ficha diz.
- **T-RT6t10-3 — Efeitos: o mesmo shader com emissão.** Chamas, janelas acesas, brasas, lanternas e gelo passam de URP
  Unlit para `ToonLit` com `_ToonEmission` 1 e a cor de detalhe clareada (rosa no Pastel, coral no Pôr do sol, azul no
  Doce, laranja na Aurora). Sinais de jogo ficam fixos: barra de vida (vermelha), núcleo e cúpula do escudo (ciano), faixa
  de perigo, painéis dos portões. A sombra do projétil passa ao tom de sombra da direção (#2b2233) a 0,4 (mais forte que
  a da multidão, 0,18: ela avisa onde a pedra cai).
- **T-RT6t10-4 — Neblina das estruturas a 0,35.** A observação da 6t.6a (torre lavada na cor da neblina 22–75) se
  resolve com `_ToonFogAmount` por material: as estruturas levam 35% da neblina, o cenário e a pista seguem com 100%.
  Descartados: `fogEnd` maior por paleta (mexe na atmosfera da corrida aprovada) e neblina por perfil de câmera (mais
  peças para o mesmo efeito).
- **T-RT6t10-5 — Cores de torre do Pastel escurecidas [P].** Na primeira captura a torre do mundo 1 (#f6e9f2 / #c4a7c9)
  quase sumia contra o céu rosa; passou a #f1d2e1 / #ab86b8. As outras três paletas ficaram como a 6t.6a propôs. Todas
  continuam provisórias (o usuário não deu esses valores).
- **T-RT6t10-6 — Primitivas com cor de vértice.** O `ToonLit` lê a cor de vértice, e as primitivas do Unity não têm (um
  fluxo ausente não é garantidamente branco em toda API gráfica). `ToonPrimitives` gera cópias de cubo, cilindro e esfera
  com branco (alfa 1 = leva a tinta) em `Content/Generated`; o `Prim` usa a cópia quando o material é toon. Ao trocar o
  shader de um material antigo, o asset é sobrescrito por um material novo do mesmo shader (mesmo id), sem as
  propriedades do Simple Lit.
- **T-RT6t10-7 — Guardas.** Validador: todo renderizador opaco da torre, canhão, muralha, varredor, escudo, portões/caixotes
  e linha de tiro usa `ToonLit` com malha de cor de vértice (todas as posições de material). EditMode `AssaultArtTests`:
  os materiais do assalto commitados são toon, pesos em 0..1 com soma até 1, nenhum Simple Lit na pasta, primitivas
  brancas. PlayMode de captura `BossCaptureTests` (`-bossCaptureDir`, só com GPU): os 4 chefes no nível de gate de cada
  mundo, na câmera do jogo e de perto.
- **T-RT6t10-8 — Revisão independente (subagente fable, só leitura): nada sério.** Aplicados: o teste lê os assets
  commitados em vez de reconstruí-los, a troca de shader limpa as propriedades antigas, global não escrita vira branco,
  o validador cobre a linha de tiro e todas as posições de material e roda mesmo com peça faltando, a barra de vida
  voltou à cor exata de antes, a captura limpa câmera e texturas mesmo se falhar no meio.

## 2026-11-22 — RT-6t.10 — Aceite visual da arte do assalto — aprovado — usuário

- O usuário olhou as capturas dos 4 chefes da RT-6t.10 (`docs/art/rt6t/chefes-perto.png` e `chefes-oppo.png`) e
  respondeu "Aprovo". O aceite visual pendente da RT-6t.10 está resolvido; a entrega fica concluída sem pendência.
- **D28 = A confirmada** por essa aprovação: a arte do assalto fica com o sombreado toon de 3 faixas e as cores de
  torre/defesa da paleta de cada mundo, sem remodelar e sem rostos (antes valia A só por falta de resposta).

## 2026-11-22 — T-RT6t11-1..7 — Reserva de desenho para OpenGL ES — técnica (sessão RT-6t.11)

- **T-RT6t11-1 — Uma peça de desenho para as duas rotas (`ToonInstanceDraw`), usada pelos três desenhistas.** A reserva
  não fica só no `SwarmRenderer`: o assalto (`LooseSwarmRenderer`) e o cenário (`InstancedProps`) também liam buffer
  estruturado no vertex shader e quebrariam no mesmo aparelho. Os três guardam os mesmos `ToonInstance` e entregam à peça,
  que sobe para o buffer ou converte para blocos. Descartado: um segundo caminho dentro de cada desenhista (três cópias da
  mesma lógica).
- **T-RT6t11-2 — Escolha por palavra-chave global, sem material extra.** A rota liga/desliga `STUDIOKIT_TOON_BUFFER`
  (global) uma vez; os materiais instanciados continuam os mesmos assets. Descartados: um segundo material por desenhista
  (assets e fiação a mais no construtor de cena) e criar material em jogo (`Destroy` na saída fere a regra 2.2.1). Custo:
  o `ToonLit` e a sombra dobram de variantes; build sem mudança perceptível.
- **T-RT6t11-3 — Critério da escolha:** `supportsInstancing`, `maxComputeBufferInputsVertex > 0` e
  `graphicsShaderLevel >= 45`; lido uma vez. As variantes do buffer pedem `target 4.5` só com a palavra-chave
  (`#pragma target 4.5 STUDIOKIT_TOON_BUFFER`); as de blocos ficam em `target 3.5`, então rodam até em OpenGL ES 3.0.
- **T-RT6t11-4 — Blocos de 256 (`forcemaxcount:256`).** 256 matrizes = 16 KB, o menor bloco uniforme garantido pelo
  GLES 3; cabe porque `assumeuniformscaling nolightprobe nolightmap nolodfade` tiram o resto do bloco (a normal é
  calculada pela nossa conta, que aceita escala não uniforme). Cada bloco recebe uma fatia da matriz (`GetSubArray`, sem
  cópia) e as tintas no seu `MaterialPropertyBlock` (arrays de 256 fixos desde a carga).
- **T-RT6t11-5 — Sombras pelas mesmas matrizes, não por um segundo array.** O plano previa um array de matrizes de sombra
  calculado no mesmo job. Como a tinta por instância (com a escala da sombra em `w`) já vai por bloco, a sombra lê x, z e a
  escala da mesma instância, com a mesma conta da rota de buffer; o job único escreve matrizes e tintas para corpos e
  sombras. Menos memória e uma fonte só; a captura confirma o desenho igual.
- **T-RT6t11-6 — Rota forçável e troca em jogo.** `ToonInstanceRouting.Forced` (testes, APK de medição com
  `--ez chunks true`) troca a palavra-chave na hora e os desenhistas refazem a peça no quadro seguinte (única alocação
  fora da carga, e só quando alguém força). É o que permite a captura comparar as duas rotas no mesmo quadro congelado.
- **T-RT6t11-7 — Guardas e revisão.** Validador: materiais instanciados com instancing ligado. EditMode
  `ToonInstanceDrawTests`; PlayMode de captura `DrawRouteCaptureTests` (`-routeCaptureDir`, só com GPU, falha se mais de
  0,2% dos pixels diferirem). Revisor independente (subagente fable, só leitura): nada bloqueante; aplicados o comentário
  da margem zero do bloco e o job sem paralelismo para menos de 256 instâncias. Não aplicados: `multi_compile_vertex`
  (economia de variantes pequena, risco de mudar a seleção de variantes sem ganho medido) e passar `startInstance` em
  vez da fatia (a fatia deixa explícito que o array de tintas do bloco começa em 0).

## 2026-11-22 — T-RT6t12-1..6 — Motor no kit e fechamento da série — técnica (sessão RT-6t.12)

- **T-RT6t12-1 — Layout no pacote igual ao do plano, testes num assembly só.** `Runtime/Toon`, `Runtime/Swarm`,
  shaders em `Shared/Shaders` (o `BlobShadowInstanced` passa a incluir `ToonInstanceData.hlsl` da mesma pasta) e os
  testes no `JungleDegree.StudioKit.Tests` que já existia (ganhou as referências `Toon`, `Swarm`, `Unity.Burst`,
  `Unity.Collections`). Todos os `.meta` movidos junto (GUIDs iguais); só deixaram de existir o asmdef de testes da
  incubadora e os `.meta` das pastas vazias (`StudioKitIncubator`, `Swarm/Shaders`, `Tests`), que nada referencia.
- **T-RT6t12-2 — Dependências com as versões que os dois jogos já resolviam.** `com.unity.burst` 2.0.0 e
  `com.unity.collections` 6.6.0 no `package.json` (o URP 17.6 já as trazia nos dois jogos); `Unity.Mathematics` vem
  com elas. O `packages-lock.json` dos jogos só ganha as duas linhas na entrada do kit.
- **T-RT6t12-3 — O validador do jogo segue cobrindo o código do kit que ele desenha.** A regra 2.2.1 (nada de
  criar/destruir objetos nem física em tempo de jogo) continua sobre `Packages/com.jungledegree.studiokit/Runtime/Toon`
  e `/Swarm` (`Path.GetFullPath` resolve o caminho do pacote); a pasta da incubadora saiu da lista de isolamento (os
  asmdefs `JungleDegree.StudioKit.*` são achados pelo próprio validador do kit, agora dentro do pacote).
- **T-RT6t12-4 — Caminho antigo de massinha fora do jogo.** O tema (`ClaybreakTheme`) perdeu `roster` (corpo
  `ClayRunnerFrames` do kit) e `deathEffect` (respingo `RunnerSplat`): eram só validados, nada em jogo os usava desde a
  6t.4/6t.7. Os asmdefs do jogo deixaram de referenciar `JungleDegree.StudioKit.Characters`. O `Crowd` fica (o jogo
  usa a sonda `DevFrameTimingProbe`), e o validador continua recusando `RunnerPool`/`RunnerUnit`/`RunnerCrowd`/
  `PlayerController`/`CameraFollow` na cena. Varredura de órfãos por GUID em `Assets/Claybreak`, `Assets/Settings` e
  `Assets/Editor`: nenhum asset sem referência; `Terracotta.mat` só é citado por código porque é a cor dos estilos de
  torre alternativos (`ClayRuin`/`ClayTotem`, estilos que o `WorldContent` ainda pode escolher), e fica.
- **T-RT6t12-5 — Prova visual da multidão pelas capturas PlayMode.** A multidão só existe jogando (simulação e desenho
  em `Update`/`LateUpdate`); imitar isso no modo de edição exigiria API nova no kit só para ferramenta. As telas de
  `docs/art/telas` (modo de edição) seguem como prova de layout, HUD, torres e cenário; a multidão, os portões, o
  assalto e as rotas são provados pelas capturas PlayMode regravadas nesta entrega (`docs/art/rt6t`).
- **T-RT6t12-6 — Gate final nos dois casos mais pesados do nível de gate.** O nível de gate já cobre corrida (`run:4`,
  multidão no teto com o cenário do mundo 4) e assalto (`4`, torre do chefe, canhão, varredor, muro, escudo, 300 em voo);
  o gate final mede os dois em Vulkan, com o pacote 0.5.0. A rota de reserva GLES foi aprovada na 6t.11 e não mudou.

## 2026-11-22 — RT-6t.13 — Neblina quase zero e líder da multidão — usuário

O usuário jogou no OPPO e pediu dois ajustes (registrados pela sessão RT-6t.13):

- **Neblina:** "muito intensa"; remover ou deixar próximo de zero. Só o suficiente para o horizonte não cortar seco.
- **Líder da multidão — aprovado "como proposto":** um boneco da mesma forma escolhida no menu (Bolinha/Pintinho),
  ~1,6× maior, sempre na ponta da frente da multidão, com um destaque fixo (coroinha ou anel na cor de UI da paleta do
  mundo). É ele que o dedo controla; a multidão segue atrás (a formação girassol fica atrás do líder, não em volta). O
  portão que o líder atravessa é o que vale (substitui a regra do centro invisível); ao passar, o portão escolhido acende e
  o outro apaga. O líder não conta no número da multidão e não morre nos portões ruins; multidão em zero encerra a fase
  como antes.

## 2026-11-22 — T-RT6t13-1..7 — Neblina mínima e líder da multidão — técnica (sessão RT-6t.13)

- **T-RT6t13-1 — Neblina de 110 a 150 m nos 4 mundos (dado, `PaletteContent`).** Tudo o que o jogador olha (multidão,
  portões, torre a menos de ~110 m) fica sem neblina; ela só fecha o chão longe e termina antes do plano de corte da
  câmera (170 m, agora a constante `ClaybreakSceneBuilder.CameraFarClip`), então o horizonte não corta seco. As cores de
  neblina das paletas ficaram como estavam.
- **T-RT6t13-2 — Nova proteção contra árvore "aparecendo do nada": a janela do cenário passa do que a câmera vê limpo.**
  A regra da 6t.8 (neblina termina antes do fundo da janela de 90 m) deixou de valer. Escolhida a opção sem mudar o kit:
  janela de reciclagem de 180 m (`SceneryArt.PropWindowLength`), com a quantidade de árvores e pedras de cada mundo
  dobrada (mesma densidade). Descartadas: fade de escala/alpha na entrada (exige mudar `PropScatter` no studiokit, que
  outra sessão estava editando — K.13 — e mexeria no Wild Pack) e baixar o plano de corte (encurta o horizonte, que é o
  que a neblina menor quer mostrar). Custo: até 156 árvores + 88 pedras instanciadas em vez de 78 + 44, mesmas 2 chamadas
  de desenho; medido no gate.
- **T-RT6t13-3 — O validador pergunta o que importa: de alguma câmera do jogo dá para ver uma árvore surgir fora da
  neblina?** `PropWrapGuard` (editor, puro) calcula a menor profundidade de visão de um ponto onde uma árvore reaparece que
  ainda cai dentro do campo de visão — câmera da corrida em vários tamanhos de multidão (até o teto), à esquerda/centro/
  direita, ajustada ao retrato como o jogo faz (21:9, 19,5:9 e 16:9), e os dois enquadramentos do assalto nas distâncias
  de torre dos níveis — e o validador exige neblina completa antes dela e antes do plano de corte. Com 180 m o ponto mais
  perto visível fica a ~156 m (neblina termina em 150); a janela antiga de 90 m daria ~80 m (o teste EditMode prova que ela
  falharia com a neblina nova).
- **T-RT6t13-4 — Líder desenhado no mesmo pipeline instanciado, no jogo, sem mudar o kit.** `CrowdLeader` usa duas
  `ToonInstanceDraw` de 1 instância (corpo com a sombra em bolha; coroa) com o material da multidão e um material da
  coroa (`ToonLit` instanciado, emissão 0,5). Pula, achata e inclina com as mesmas fórmulas públicas do kit
  (`SwarmMotion`, `SwarmAnimation`); veste a forma e a cor da multidão; a coroa é um anel com 5 pontas
  (`LeaderArt`, ~200 triângulos) na cor `UiAccent` da paleta do mundo, com joias brancas. Sem GameObject por unidade, sem
  renderer próprio, nada criado em jogo (buffers alocados no `OnEnable`). +3 chamadas de desenho.
- **T-RT6t13-5 — A formação segue atrás do líder.** O `RunCrowd` passou a guardar a posição do líder (é ela que corre na
  velocidade da fase); o centro da formação girassol fica atrás dele pela profundidade do disco
  (`DepthStretch × raio(n)`) mais 0,9 m, suavizado quando a multidão cresce ou encolhe. O dedo continua mexendo o centro do
  enxame (o líder anda no X dele); a câmera continua seguindo a formação. `RunCrowd.Position` passou a ser o líder (portões,
  caixotes, linha de lançamento, faixa do assalto); `FormationCenter` dá o centro.
- **T-RT6t13-6 — Portões, caixotes e linha de lançamento pela posição do líder; feedback de acender/apagar.** A dupla de
  portões não some mais ao ser cruzada: o lado escolhido troca para um painel quase opaco da sua cor (`GateGoodLit`/
  `GateBadLit`) e o outro para um cinza apagado (`GateOff`) com o número a 30%; o resto da multidão atravessa o portão que o
  líder escolheu. Caixotes seguem a mesma lógica (o líder pega pelo lado em que está) — mais coerente com "o líder decide"
  e sem custo. A fase entra no assalto quando o líder chega à linha (antes, o centro).
- **T-RT6t13-7 — No assalto o líder fica parado na linha de lançamento comandando.** Ele não é lançado (as unidades saem
  do anel de fora como antes) e continua andando de lado com o dedo, marcando a faixa escolhida; nenhuma regra de dano
  mudou. Se a multidão zera, a fase acaba como antes (o líder não conta).
- **T-RT6t13-8 — Revisão independente (subagente fable, só leitura): nada bloqueante.** Aplicados: o teste do líder compara
  com a posição da corrida (o desenho do líder é do quadro anterior quando a corrotina retoma); a formação recua 3× mais
  rápido do que avança (depois de um portão de multiplicar o anel novo não passa à frente do líder); o construtor de cena
  copia para o líder os ajustes de pulo e animação do enxame (não desalinham se forem afinados).

## 2026-11-22 — RT-6t.13 (ajuste) — Sem neblina nenhuma — usuário

- **Decisão do usuário (jogou a build da 6t.13 no OPPO):** "Mano, tira essa neblina, ta muito ruim, fica parecendo que tem
  uma névoa me atrapalhando a ver o jogo." Neblina zero nos 4 mundos, na corrida e no assalto; as cores das paletas
  continuam as aprovadas.
- **T-RT6t13-9 — A neblina sai pelo jogo, não pelo kit.** O `ToonPaletteApplier` do kit sempre liga a neblina linear da
  paleta; o `WorldScenery` (jogo) a desliga logo depois de aplicar cada mundo (`RenderSettings.fog = false`) e o construtor
  grava a cena sem neblina. Todo shader com neblina (toon, pista listrada, sombras) roda a variante sem neblina — só fica
  mais barato. O kit não muda (sem aceite do Wild Pack); a cor e a faixa de neblina continuam no dado da paleta porque o
  kit as exige, mas nada as desenha.
- **T-RT6t13-10 — Caça a outras fontes de "véu":** sem pós-processamento (a câmera não tem dados adicionais do URP:
  sem bloom, vinheta, gradação ou tonemapping; gradação do URP em LDR); o céu é um gradiente em tela desenhado atrás de
  tudo (não mistura com o chão); camadas translúcidas são só os painéis dos portões (feedback aprovado na 6t.13);
  nenhuma cor de paleta foi clareada ou dessaturada. A única fonte de véu era a neblina.
- **T-RT6t13-11 — Sem neblina para esconder, as árvores entram pelo plano de corte.** A janela de reciclagem passa de 180
  para 200 m (árvores e pedras de cada mundo × 200/90 das de referência, mesma densidade) e o validador troca a regra:
  o ponto mais perto onde uma árvore reaparece à vista de qualquer câmera do jogo tem de ficar além do plano de corte
  (170 m). Medido: 172,5 m. O teste EditMode prova que a janela antiga (90 m) faria árvores surgirem na tela.

## 2026-11-22 — Decisões D27 e D29 (usuário, via /maestro decidir)

- **2026-11-22 — D27 Teto da multidão — A — usuário.** Texto aprovado: na corrida, a multidão pode chegar a 1000
  bonecos; no ataque à torre continuam saindo no máximo 300 em voo, e quando a multidão passa de 300 cada boneco lançado
  vale mais (1000 na corrida = 300 lançados valendo ~3,3 cada; o contador mostra o total). Vida das torres, portões e as
  40 fases são recalculados para manter dificuldade e tempo de fase (D19). Vira **uma entrega nova antes da RT-9**, que
  inclui: medir o gate 3× da corrida do mundo 4 com 1000 dentro do jogo; câmera e líder conferidos até 1000; valores dos
  portões multiplicadores; arredondamento do valor fracionado no contador, moedas e estrelas (`armyLeft`) e elites.
  Segunda opinião (fable): concorda; apontou a opção B (600, valendo 2) como alternativa mais segura.
- **2026-11-22 — D29 Nome "Clay Siege" sem massinha — B — usuário.** Texto aprovado: antes da RT-9, gerar 3 nomes novos
  no estilo do visual de bolinhas e checar todos, junto com "Clay Siege", nas bases de marca gratuitas EUIPO, INPI
  Portugal e TMview (classes 9 e 41) e por colisão de nome no Google Play e na App Store; o usuário escolhe entre os
  aprovados e pode incluir nomes seus. Até lá, "Clay Siege" segue como nome de trabalho. A troca mexe em `productName`,
  título do menu, ícone, política de privacidade e domínio; o id do pacote `com.jungledegree.runnervstower`, o save e os
  nomes internos (`Claybreak`) não mudam; os sons "de argila" (D22) continuam. Correção: a checagem de marca é EUIPO +
  INPI Portugal + TMview (empresa portuguesa), não INPI Brasil/USPTO como em notas antigas.
- **2026-11-22 — D27 revista pelo usuário: teto 300 no jogo, teto configurável no motor.** Substitui o "A" acima.
  Palavras do usuário: "300 já ta ficando com um zoom out absurdo pra dar pra ver tudo, se formos exibir 1000 teremos
  que rever o layout do jogo completo, sendo assim, 300 ta ótimo, reajuste para aceitar um valor X de bonecos no motor,
  e esse valor para o jogo específico é 300. Arrumar as contas dos portais pra não passar disso." Texto aprovado: o
  motor da multidão aceita um teto configurável por jogo (dado, não código); neste jogo o teto é 300 na corrida e no
  ataque; as contas dos portões são ajustadas para o exército nunca passar de 300. Sem valor fracionado por boneco e
  sem entrega de reequilíbrio para 1000.
- **2026-11-22 — D29 revista pelo usuário: "Clay Siege" sai.** Substitui o "B" acima. Palavras do usuário: "D29 tem
  que remover o nome Clay siege e pesquisar nomes que tem mais a ver com a proposta." Texto aprovado: "Clay Siege" deixa
  de ser candidato; pesquisar nomes ligados à proposta do jogo (multidão fofa de bolinhas/pintinhos que cresce em
  portões de conta e invade/derruba a torre inimiga), checados nas bases EUIPO, INPI Portugal e TMview (classes 9 e 41)
  e por colisão no Google Play e na App Store; o usuário escolhe. O nome escolhido substitui "Clay Siege" no jogo
  (`productName`, título do menu, ícone, política de privacidade, domínio) antes da RT-9; id do pacote, save e nomes
  internos não mudam.
- **2026-11-22 — D29 nome escolhido: Stampeep — usuário.** Texto aprovado: "Stampeep" (stampede + peep) vira o nome de
  trabalho do jogo e substitui "Clay Siege" no jogo (`productName`, título do menu, ícone, política de privacidade,
  domínio) antes da RT-9; id do pacote `com.jungledegree.runnervstower`, save e nomes internos não mudam. Triagem
  gratuita feita em 2026-11-22 pelo maestro: TMview sem marca ativa "STAMPEEP"; sem jogo homônimo encontrado na web
  (Play/App Store por busca); `stampeep.com` livre na consulta RDAP da Verisign. Risco anotado: "PEEPS" tem registos
  ativos em classe 9 (EUIPO 2026, DPMA 2024) — inferência nossa: risco de confusão baixo por ser palavra nova e
  produto diferente; não é parecer jurídico. Antes de registar marca ou comprar domínio (gasto), busca oficial no
  EUIPO e INPI Portugal, com ficha própria de gasto. Finalistas descartados: Peep Siege, Topple Squad, Peepstorm.

## 2026-11-22 — T-RT6t14-1..6 — Limite da multidão configurável (300) e portões honestos — técnica (sessão RT-6t.14)

Entrega da D27 revista ("aceitar um valor X de bonecos no motor; para este jogo, 300; arrumar as contas dos portais").

- **T-RT6t14-1 — Uma fonte de verdade, no jogo.** `Claybreak.ArmyLimit.Units = 300` é o único lugar com o número. Dele
  saem: a capacidade do enxame da corrida e do renderizador das unidades em voo (o construtor grava como dado na cena;
  o fluxo lê `crowd.MaximumArmy` e `field.FlightCapacity` da cena), `LevelSpec.DefaultUnitsInFlight`, o padrão do asset
  de fase, o parâmetro do gerador e a validação. É uma constante do jogo, não um asset, porque o gerador e o construtor
  precisam dela em tempo de edição; em jogo o valor já é dado da cena. Outro jogo no mesmo motor define o seu.
- **T-RT6t14-2 — O kit não muda.** O motor da multidão do `studiokit` já recebe a capacidade como dado
  (`SwarmRenderer.capacity`, padrão 2048; `LooseSwarmRenderer.capacity`) e nunca fixa 300. O gerador de fases passou a
  receber o limite como parâmetro (`GenerateWorld(recipe, armyCap, ...)`, `Generate`, `BestArmy`, `PotentialHits`); a
  constante `LevelGenerator.ArmyCap` saiu. Nenhuma mudança no `../studiokit` (sem aceite do Wild Pack).
- **T-RT6t14-3 — Gerar portões que não passam do limite, em vez de cortar e mostrar.** Escolhido por ser o mais limpo:
  nenhum rótulo mostra número que não acontece, sem UI nova. Regra: em qualquer caminho (esquerda ou direita em cada par,
  todas as caixas antes do par pegas), nenhum portão da corrida promete mais que o limite (`GateMath.HighestPromise`; as
  4 operações nunca diminuem com o exército, então basta o maior exército que chega a cada par). O gerador encaixa só o
  portão que passaria (`LevelGenerator.FitToLimit`): ×N desce até o maior multiplicador que cabe, depois vira "+ sobra"
  (múltiplo de 5); sem sobra vira perda pequena (o par vira "menor mal"); dois lados iguais viram "+ metade da sobra" ou
  ÷2. Portões que cabem não mudam. A variante de layout de cada fase é escolhida como antes (no rascunho sem encaixe), então
  defesas, torres e caixas ficam iguais; só os portões que passavam e a vida mudam.
- **T-RT6t14-4 — Dificuldade e tempo (D19).** A vida da torre continua sendo a mesma fração do potencial honesto (a rampa
  e o chefe no topo valem como antes): onde o portão encolheu, a vida caiu na mesma proporção (ex.: chefe do mundo 4
  1130 → 1070, mundo 2 800 → 660). Fases à mão do mundo 1: a 5 trocou "+30 | ×2" por "−20 | +130" (vida 440 → 420) e o
  chefe "+30 | ×2" por "÷2 | +75" (600 → 530), mesma fração. A simulação de economia dá os mesmos tempos (53 min para
  comprar a loja; mundos 10,9 / 21,3 / 32,2 / 42,5 min). Tabela com a coluna "Maior promessa" em `rt6-economia.md`.
- **T-RT6t14-5 — Validação.** `ClaybreakLevel.TryValidate(crowdCap, ...)` recusa fase cujo portão prometa acima do
  limite (validador, catálogo carregado no jogo e testes). Testes EditMode novos (`ArmyLimitTests`): limite = 300 em todos
  os pontos; nenhum portão das 40 fases passa de 300 (conferido também por força bruta em todos os caminhos); o gerador
  respeita limites 40/100/300/1000; o encaixe; a recusa no validador.
- **T-RT6t14-6 — Resíduo aceito e gate.** Upgrades (exército inicial até +46, +10 nos portões de "+"), caixas sem loadout
  e "continuar" podem levar a multidão ao teto num portão que, sem eles, caberia; nesse caso o corte em 300 continua como
  rede de segurança (`GateMath.Apply`) e o rótulo não muda. Mostrar "MÁX" no portão nesse caso seria UI nova (fonte,
  capturas): fica como melhoria possível, não decidida. Gate 3× no OPPO não roda: só dados e contas mudaram; o caminho de
  render e o peso da cena são os mesmos (capacidades continuam 300).

## 2026-11-23 — T-RT6t15-1..5 — Multidão mais rápida na corrida (+30%) — técnica (sessão RT-6t.15)

Pedido do usuário em 2026-11-23, depois de jogar a RT-6t.14 no OPPO: "A crowd está lenta, aumentar cerca de 30% de
velocidade, ou fazer uma aceleração durante a fase." Escolha do maestro, dentro do pedido: +30% constante em todos os
mundos; aceleração só se o constante deixasse a reação aos portões ruim ou o começo arrastado.

- **T-RT6t15-1 — +30% constante, sem aceleração.** É a opção mais simples e previsível (o jogador aprende um ritmo só) e a
  verificação abaixo mostrou janela de reação folgada até no mundo 4 e nos chefes; o começo não fica arrastado (a fase 1
  agora corre a 6,5 m/s, mais rápido que o chefe do mundo 1 de antes). A aceleração (+20% → +40%) fica descartada por
  enquanto: mudaria a física da corrida no meio da fase sem ganho medido.
- **T-RT6t15-2 — Fonte única: `Claybreak.RunPace` (fator 1,3).** As receitas dos mundos e as fases à mão do mundo 1
  continuam dizendo o ritmo do percurso (5 → 7,5 m/s, a rampa de dificuldade); o conteúdo aplica o fator uma vez, ao
  gravar as fases (`WorldContent.Specs` → `RunPace.Apply`, em cópias, para nunca aplicar duas vezes), arredondado a 0,25
  m/s. Os assets de fase guardam a velocidade real (6,5 → 9,75 m/s), então corrida, economia e validador leem o mesmo
  número. Movimento lateral, câmera e líder seguem a multidão e não têm velocidade própria; o assalto não usa a velocidade
  da corrida e não mudou. A fase do gate de aparelho continua em 12 m/s fixos (acima da fase mais rápida, então o
  reaproveitamento do cenário medido continua sendo o pior caso).
- **T-RT6t15-3 — Janela de reação medida e guardada pelo validador.** `ReactionWindow` (editor, puro) usa a fórmula real
  da câmera da corrida (todos os tamanhos de multidão até 300, multidão nas bordas e no meio, telas 21:9, 19,5:9 e 16:9)
  e considera o número do portão legível quando a altura das maiúsculas passa de 1% da altura da tela (~23 px no OPPO,
  como texto de 12 sp). Resultado: legível 34,5 m à frente. Pior fase (mundo 4, 9,75 m/s): 3,54 s entre ficar legível e
  chegar (antes 4,6 s) e 1,85 s entre pares (antes 2,4 s). Limites: leitura ≥ 3 s, entre pares ≥ 1,6 s; o validador e o
  teste `RunPaceTests` recusam fase abaixo deles. Câmera e espaçamento dos portões não precisaram mudar.
- **T-RT6t15-4 — Economia (D19) com tempo de corrida real.** A simulação somava 55 s por vitória e 35 s por derrota,
  fixos. Agora a corrida é pista ÷ velocidade de cada fase, mais 39 s (vitória) ou 19 s (derrota) de assalto e
  resultado, o resto dos números antigos (corrida média de ~16 s). Com o fator 1,0 o modelo novo dá os mesmos 53 min de
  antes. Com +30%: corrida média 15,2 → 11,7 s (−23%); loja inteira 53 → 49 min; fim do mundo 4 42,2 → 39,2 min; 371 →
  399 moedas por minuto. Preços e moedas por fase não mudaram.
- **T-RT6t15-5 — Gate 3× não roda.** O peso da cena é o mesmo (mesmas capacidades, mesmo cenário) e o gate da corrida já
  mede a 12 m/s, acima da fase mais rápida nova (9,75).
- **2026-11-23 — RT-6t.15 aceita pelo usuário.** Jogou no OPPO a corrida 30% mais rápida (`RunPace.Factor` = 1,3) e
  respondeu "Ficou boa". Sem aceleração durante a fase.

## 2026-11-23 — Pedido do usuário após jogar no OPPO: telas, obstáculos, forma na loja, mostrador — plano (sessão de planejamento)

Palavras do usuário e plano completo em `plano-telas-obstaculos-loja.md` (seções 0 e 4). Entregas planejadas RT-6t.16 a
RT-6t.20 e K.14 (studiokit); fichas D31 (leitura do pedido "formato como compra") e D32 (preços das formas) aguardando
resposta. Aceite pendente: usuário aprovar o plano e as fichas.

## 2026-11-23 — T-6t16-1..8 — Diagnóstico e escolhas técnicas do plano — técnica (sessão de planejamento)

- **T-6t16-1 — Canvas casa pela largura.** Causa da loja cortada: Canvas 1080×1920 casando pela altura; num 20:9 a largura
  útil é ~864 e as linhas da loja têm 930 fixas (abas ~970). Correção: `matchWidthOrHeight = 0` e âncoras que esticam.
- **T-6t16-2 — Tronco de espinhos parado é bug desde a RT-4a.** `SweeperDefense.Running` nunca recebe `true`; o fluxo liga
  `AssaultField.Running`, que não repassa. Correção no `AssaultField` (propriedade que repassa ao braço), com teste.
- **T-6t16-3 — "Mostrador de progresso" = pontos de fase da home** (espaçamento fixo de 92, fileira de ~880 de borda a
  borda). Vira cápsula compacta ≤ 60% da largura; a 6t.16 confere também o HUD em 4 proporções.
- **T-6t16-4 — Obstáculos da corrida nascem no jogo**, como as defesas do assalto; viram entrega K só se outro jogo pedir.
- **T-6t16-5 — Obstáculos sem colisor:** teste de área contra as posições da multidão, morte balística existente, 1 chamada
  de desenho por tipo, pré-alocados por fase, janela de reação no validador.
- **T-6t16-6 — Curva sem ficha:** o tempo de fase não muda; a vida das torres é recalculada sobre o exército esperado de
  quem desvia. Vira ficha só se o tempo da loja mudar mais de 10%.
- **T-6t16-7 — Brilho branco sai do kit na K.14 (0.8.0)**, depois de a 6t.16 tirar a chamada do jogo. Impacto: o Wild Pack
  só chama `AddGloss` atrás de `DecorativeHighlights`, desligado nos 3 temas (nada muda na tela dele, só código morto sai);
  o incremental só no `TestProject` (botão de exemplo).
- **T-6t16-8 — Capturas do diagnóstico:** OPPO desconectado; usadas as do editor (`docs/art/rt6t16/atual-*.png`) e uma
  simulação da faixa visível em 20:9 (`simulado-20x9-*.png`). A 6t.16 cria capturas reais em 16:9, 19,5:9, 20:9 e 21:9.

## 2026-11-23 — Plano RT-6t.16–6t.20 + K.14 aprovado; D31 e D32 (usuário)

- **Plano aprovado** (`plano-telas-obstaculos-loja.md`, commit 2b99031): "Aprovo, D31 A, D32 A".
- **2026-11-23 — D31 Forma da multidão como compra na loja — A — usuário.** Texto aprovado: as formas passam a ser
  compradas na loja numa aba SHAPES; a bolinha continua grátis; o pintinho e 3 formas novas (coelhinho, sapinho,
  pinguim) são pagos; quem já usa o pintinho fica com ele sem pagar; o botão "SHAPE" sai da tela inicial; cada forma
  tem de ser reconhecível de longe na multidão de 300 durante a corrida (silhueta e quique próprios), critério de
  aceite. Substitui o item 1 da D26.
- **2026-11-23 — D32 Preços das formas — A — usuário.** PINTINHO 300 · COELHINHO 1.000 · SAPINHO 1.600 · PINGUIM 2.400
  (total 5.300); preços de melhorias, elites e cores iguais (D19); a RT-6t.20 registra o tempo real da loja.

## 2026-11-23 — T-RT6t16-1..7 — Correções rápidas (RT-6t.16) — técnica (sessão da entrega)

- **T-RT6t16-1 — O braço liga pelo `AssaultField.Running`.** A propriedade deixou de ser automática: ligar ou desligar o
  campo liga ou desliga o `SweeperDefense` (aplica a T-6t16-2). O `ResetField` não desliga mais o braço à parte. Nenhum
  caminho do fluxo (início do assalto, continuar) precisa lembrar do braço. Prova: `SweeperMotionTests` (o braço anda
  mais de 2,5 m, o braço desenhado fica onde a morte é, a faixa de morte sai do lugar antigo e parar o campo para o braço).
- **T-RT6t16-2 — Canvas pela largura sem refazer o layout.** `CanvasMatch = 0` (fonte única no builder; o validador
  recusa outro valor). Toda tela retrato passa a ter 1080 unidades de largura e só cresce na altura (1920 a 2520): em
  16:9 o layout fica igual ao de antes; nas telas mais altas o meio abre espaço. Só esticam com âncoras o que podia
  cortar: linhas das listas (largura da lista, descrição entre a borda e a amostra de cor), abas da loja (partes iguais,
  margens de 6%) e SHOP/WORLDS (metades da largura). Consequência: no OPPO a interface fica ~20% menor que antes (escala
  1,0 em vez de 1,26); o visual novo e os tamanhos finais são da RT-6t.17.
- **T-RT6t16-3 — Mostrador em inglês: "LEVEL x/10".** O plano escreveu "FASE x/10", mas toda a interface do jogo é em
  inglês (PLAY, SHOP; T-RT6t6b-2): o rótulo segue a interface. Cápsula com 60% da largura segura (`LevelMeterShare`),
  pontos de 24 ancorados em frações da fileira; o `ClaybreakScreens` reparte os pontos pela quantidade de fases do mundo
  (`LevelMeterLine` faz o rótulo). O ícone de coroa no ponto do chefe fica para a RT-6t.17 (visual); o chefe segue em
  vermelho e maior.
- **T-RT6t16-4 — O jogo não chama mais `ClayUi.AddGloss`.** O validador recusa qualquer `ClayGloss` na cena. O kit não
  mudou; a remoção da função é a K.14, liberada a partir deste commit em `main`.
- **T-RT6t16-5 — Ferramenta de captura e teste de corte = `ScreenFitTests` (PlayMode).** O canvas é desenhado pela
  câmera do jogo numa textura de cada proporção (1080×1920, 2340, 2400, 2520), então o `CanvasScaler` mede como o
  celular mediria. Em 10 telas (home, ajustes, 3 abas da loja, mundos, vitória, derrota, continuar, HUD) todo botão
  ativo tem de estar dentro da tela; botão de lista, dentro das laterais da lista (a máscara corta o resto). Sem GPU só
  confere; com `-screenFitCaptureDir <pasta>` (sem `-nographics`) grava `telas-<tela>.png` com as 4 proporções lado a
  lado. Limite: no editor a área segura é a tela inteira; recorte de câmera real só no aparelho.
- **T-RT6t16-6 — Captura do braço com a câmera do assalto do jogo** (`-sweeperCaptureDir`): chefe, defesas e braço como
  o jogador vê, em dois instantes com o braço a mais de 3 m de distância (`chefe-braco-dois-instantes.png`).
- **T-RT6t16-7 — Gate 3× dispensado.** Em jogo, a cena só ganhou o movimento do braço (um objeto que já era desenhado
  passa a mudar de posição; mesmas chamadas de desenho); o resto é tela de menu. Decisão prevista no aceite do plano.

## 2026-11-23 — T-RT6t17-1..8 — Telas novas no estilo toon pastel (RT-6t.17) — técnica (sessão da entrega)

- **T-RT6t17-1 — Cores dos menus numa fonte só (`UiColors`, runtime).** Laranja do protótipo (#ff9f43) na ação principal
  (PLAY, NEXT, comprar), coral (#f26a5a) em títulos e aba escolhida, menta (SHOP, possuído, anúncio), céu (WORLDS,
  som/música/vibração), lilás (SETTINGS, abas, forma, privacidade), dourado no selo do presente, creme (#fff4ea) com borda
  rosa (#f4b4c8) nos cartões e nos botões de voltar/cancelar, tinta (#3b2f4a) no texto sobre cartão e no contorno. As
  cores das paletas foram avivadas o bastante para o texto branco com contorno ser legível. O véu sobre o nível passou de
  preto 55-82% para tinta 28% (home) e 50% (demais telas).
- **T-RT6t17-2 — Todo rótulo de menu é TextMeshPro no atlas estático Baloo 2.** Dois presets novos sobre o mesmo atlas:
  `Baloo2 Ui` (branco com contorno tinta, sobre botão e véu) e `Baloo2 Ink` (sem contorno, cor tinta, sobre cartão). Os
  rótulos encolhem para caber (auto-size até 55%) e nunca passam do botão. O atlas ganhou "¢" e "▶" (rebake automático).
  O HUD da corrida segue como estava (fora do escopo; só o contador já era TMP).
- **T-RT6t17-3 — Estrela e moeda como sprites inline (`GameIcons`, `UiIcons`).** A Baloo 2 não tem "★" (U+2605): com
  `UI.Text` ela vinha de uma fonte do sistema, com TMP estático viraria um quadrado. O `GameFonts` desenha uma folha com
  estrela e moeda e monta um sprite asset do TMP (tags `<sprite name="star">`/`"coin">`); os preços e moedas usam a moeda.
- **T-RT6t17-4 — Hierarquia da home:** ajustes e moedas no alto; nome; cartão claro com mundo/fase e estrelas; mostrador
  de fase; embaixo (alcance do polegar) PLAY grande, SHOP e WORLDS lado a lado, e dois selos pequenos sobre o PLAY
  (forma, até a 6t.20; presente diário, inclinado, só quando devido). A linha de elites e bônus saiu da home e virou um
  cartão sobre a lista da loja.
- **T-RT6t17-5 — Coroa no ponto do chefe** (pendente da 6t.16): sprite gerado (`Generated/Crown.png`); o
  `ClaybreakScreens` troca o sprite do último ponto do mundo pela coroa (a cor continua dizendo vencido, próximo ou à
  frente). O `ScreenFitTests` confere que só o último ponto é coroa.
- **T-RT6t17-6 — Loja:** linhas de 230 (passo 250) para a descrição de 3-4 linhas não encolher; botão de compra com
  ícone de moeda; indisponível em cinza claro com o preço legível (o `Button` não esmaece mais ao desligar: a tela pinta
  o estado); comprado/vestido/equipado em menta; o degradê no pé da lista aparece só quando as linhas passam da altura
  da lista. O slab dos botões acompanha a cor que a tela aplica (`ClayUi.SlabColor`).
- **T-RT6t17-7 — `ScreenFitTests` também confere texto:** nenhum caractere de rótulo TMP ativo fora do atlas (pega
  glifo faltando, como a "★") e nenhuma legenda maior que o próprio botão, nas 10 telas e 4 proporções.
- **T-RT6t17-8 — Pausa não existe no jogo** (o plano a listou entre as telas): nada a restilizar; criar uma tela de pausa
  seria escopo novo. O caminho dos botões (`/Ui/Screens/<Tela>/Safe/...`) não mudou, então os testes que apertam por
  caminho seguem iguais (só dois passaram a ler `TMP_Text`).
- **T-RT6t17-9 — Build com o kit commitado quando o `studiokit` está quebrado por outra sessão.** Na hora dos APKs, o
  kit tinha `Runtime/Levels` não commitado com erro de compilação (sessão K em andamento). Sem tocar no repositório do
  kit: clone do último commit (`465881b`) em `C:\temp\kit-head`, manifest apontado para ele só durante os passos `apk aab`
  e devolvido em seguida (`git checkout -- Packages/`). Os APKs contêm o kit que está em `main` do `studiokit`.

## 2026-11-23 — T-RT6t18-1..9 — Obstáculos na corrida: motor e 5 tipos (RT-6t.18) — técnica (sessão da entrega)

- **T-RT6t18-1 — Obstáculos são dado de fase e matemática pura.** `ObstaclePlacement` (tipo, z, lado, ciclo, fase) na lista
  `obstacles` do `ClaybreakLevel`/`LevelSpec`; `ObstacleMotion` calcula, sem cena, onde cada tipo está num instante, se
  mata naquele instante e se um boneco em (x, z) está dentro da área que mata, e o trecho da pista que ele alcança (`Reach`).
  O percurso (`RunObstacleCourse`), o validador e os testes usam as mesmas funções. Tamanhos para a pista de 8 m.
- **T-RT6t18-2 — Morte pela posição, com a morte balística do kit, sem mexer no kit.** O percurso testa a posição de cada
  boneco perto de um obstáculo mortal e joga um boneco na morte balística exatamente de onde o atingido estava
  (`LooseSwarmRenderer.Throw`, um "arremessador" sem bonecos vivos, 1 chamada só enquanto há bonecos voando); o exército
  perde o mesmo número. O `SwarmRenderer` do kit só sabe tirar o anel de fora, então quem some da formação é um boneco
  da borda, e o atingido fica no lugar dele. Cada vaga da formação é atingida no máximo uma vez por obstáculo; teto de 6
  mortes por quadro para a rajada ser legível. **Necessidade registrada para o kit** (entrega K futura, não feita aqui
  porque outra sessão escreve no `studiokit`): `SwarmRenderer/SwarmSimulation.KillAt(índice)` que remove a própria
  unidade atingida (troca com a última, morte balística dela), para a formação perder o boneco certo.
- **T-RT6t18-3 — Uma chamada por tipo, nas duas rotas.** Um `ToonInstanceDraw` por tipo (material `ObstacleToon`, ToonLit
  instanciado, instancing ligado), no máximo 6 instâncias (um bloco de 256 na rota de blocos): 1 chamada por tipo em
  buffer e em GLES. O trilho da serra é um buraco esticado e vai na chamada dos buracos. Malhas toon geradas no editor
  (`ObstacleArt`): corpo branco com alfa 1 tingido pela cor de defesa da paleta do mundo; espinhos, lâmina, ferro,
  madeira e o poço com cor própria.
- **T-RT6t18-4 — Movimentos:** tronco = pêndulo de 6,95 m pendurado a 7,6 m (mata só quando baixo, cobre a pista toda ao
  longo do ciclo); serra = vai e volta de borda a borda (cosseno), girando; martelo = metade da pista, sobe suave, espera
  em cima, bate acelerando e fica no chão; buraco = parado, 3,6 m × 2,4 m, sempre deixa mais da metade da pista livre;
  rolo = rola 10 m em direção à multidão numa faixa, sobe da pista no começo e afunda no fim (sem aparecer do nada).
- **T-RT6t18-5 — Regras do dado e janela de reação.** O `ClaybreakLevel` recusa mais de 6 obstáculos, trecho mortal a
  menos de 4 m da largada ou da linha de tiro e ciclo fora de 1,2–12 s. O `ReactionWindow` ganhou a janela dos obstáculos:
  visto pelo menos 3 s antes de a multidão chegar (da largada, ou da distância legível) e nunca a menos de 1,6 s de um par
  de portões; o validador recusa a fase e loga a pior.
- **T-RT6t18-6 — Pré-alocação.** Tudo é alocado ao carregar a cena (arrays de instâncias, draws, marcas das vagas do
  tamanho da multidão); cada fase só reposiciona. Nenhum `Instantiate`/`new GameObject` em jogo (teste PlayMode conta os
  objetos).
- **T-RT6t18-7 — Fase de laboratório jogável no APK instalado.** `Data/ObstacleLab.asset` (fora dos mundos): um par de
  portões e os 5 tipos em sequência, ritmo de mundo 2 (8,5 m/s), torre fácil. O jogo a abre, em qualquer build, só quando
  iniciado com `--ez obstacleLab true` (adb); no modo laboratório a fase repete sozinha, sem salvar, sem métricas e sem
  anúncio de continuar. Ler um extra de intent em release é inofensivo (nada é gravado nem enviado) e permite ao usuário
  jogar o laboratório no próprio jogo instalado, com o save intacto.
- **T-RT6t18-8 — Gate com o máximo de obstáculos.** A fase de medição de cada mundo leva 6 obstáculos (os 5 tipos, duas
  serras) antes da linha de tiro; no gate a multidão fica em 300 (os obstáculos matam e arremessam, o exército não cai) e
  as marcas são limpas a cada volta da corrida medida. As 40 fases seguem sem obstáculo (distribuição e economia são da
  RT-6t.19).
- **T-RT6t18-9 — Perda na tela:** as mortes de obstáculo somam num único "−n" vermelho (o mesmo número flutuante dos
  portões) a cada 0,3 s, com o som de portão ruim; sem tremor de câmera (seria contínuo dentro de um buraco).

## 2026-11-23 — T-RT6t19-1..6 — Obstáculos nas 40 fases e economia (RT-6t.19) — técnica (sessão da entrega)

- **T-RT6t19-1 — A curva é dado da receita do mundo.** `WorldRecipe` ganhou os tipos do mundo (o novo por último), a fase
  em que o novo aparece sozinho e lento (ciclo ×1,3), a primeira fase com obstáculos, a contagem do começo ao fim, a
  combinação do chefe e a lentidão do começo ao fim. `LevelGenerator.Obstacles` monta a lista de cada fase (tipos em
  rodízio para fases vizinhas diferirem; lado e fase do ciclo pela semente, num gerador separado do dos portões). Mundo
  novo = receita nova, sem código. As fases à mão do mundo 1 declaram os seus (`WorldContent.Beat`).
- **T-RT6t19-2 — Uma regra de encaixe para as fases geradas e à mão.** `LevelGenerator.PlaceObstacles`: cada obstáculo
  fica depois de um par de portões, a 1,65 s dele na velocidade real da fase (a janela pede 1,6 s; a sobra cobre o
  arredondamento de meio metro), os seguidos a 0,8 s um do outro; o próximo par (ou a linha de tiro, 4 m adiante) só anda
  se o grupo precisar, e tudo depois anda junto; a caixa do mesmo vão fica antes do grupo. Com portões a cada 20 m não cabe
  obstáculo entre pares sem abrir a pista: por isso o encaixe abre só o necessário.
- **T-RT6t19-3 — O tempo da fase é guardado na geração.** `FitObstacles` mede a pista da fase com e sem os obstáculos;
  se o tempo (corrida + 39 s do assalto, `LevelGenerator.SecondsAfterRun`, a mesma premissa da economia) mudaria mais de
  4,8%, os obstáculos tomam o lugar de um par de portões (mínimo 3) e, se ainda não couber, os últimos saem. A escolha é
  feita antes de sortear os portões, então não mexe no sorteio deles. Teste: as 40 fases contra o tempo da RT-6t.15.
- **T-RT6t19-4 — Perda esperada pelas regras do jogo, não por tabela.** `ObstacleLoss` passa a formação girassol real
  (mesmo espaçamento e alongamento do kit, presa à pista) pelo movimento e pela área mortal reais de cada tipo, a 30
  quadros por segundo, com até 120 bonecos amostrados, e tira a média sobre o momento de chegada. Dois jogadores [I]: o
  que desvia (melhor lugar, mas só com precisão de ±0,5 m e ±0,3 s) e o que corre reto pelo meio. Deixa de fora o teto
  de 6 mortes por quadro (erra para mais perda, torre um pouco mais fraca). Resultados em cache; o gerador inteiro
  continua em poucos segundos.
- **T-RT6t19-5 — Vida sobre o exército de quem desvia.** O gerador calcula a vida sobre `ExpectedHits` (exército do
  melhor caminho com as perdas aplicadas onde cada obstáculo está × melhor portão da fileira); as fases à mão do mundo 1
  são reescaladas por `RetuneForLosses` (vida, muralha e escudo pela parte do exército que sobra). A escolha da variante
  de layout passa a ver a vida já com as perdas (mudou algumas variantes de fases geradas; os números estão na tabela).
- **T-RT6t19-6 — Buraco perto do meio.** Na pista de 8 m a multidão espremida contra uma borda passa ao lado de um buraco
  encostado na outra: o gerador põe o buraco a até 50% do meio e o rolo a 30–80%; ainda assim os dois quase não custam a
  quem desvia. Registrado para o olhar do usuário (aceite da entrega) em vez de mudar o movimento aceito na RT-6t.18.

## 2026-11-23 — T-RT6t20-1..7 — Formas compradas na loja (RT-6t.20) — técnica (sessão da entrega)

- **T-RT6t20-1 — Forma é item do catálogo com preço, quique e figura.** `CrowdShapeOption` ganhou `price` (D32 A),
  `motion` (o quique da forma, `SwarmMotionSettings` do kit), `crownSeat` (altura da coroa do líder; o coelho a leva na
  cabeça, não na ponta das orelhas) e as duas camadas da figura da loja. A primeira forma é grátis (o catálogo recusa
  outra coisa). Forma nova = linha em `WorldContent.Shapes` + receita em `UnitShapeRecipes`, sem código de loja.
- **T-RT6t20-2 — Silhueta medida, não só olhada.** Critério do usuário (D31 A): reconhecível de longe. Na câmera da
  corrida sobra quase só o contorno, então o teste `EveryPairOfShapesHasADifferentOutline` exige que cada par de formas
  difira em ≥ 15% na altura, na largura ou na proporção. Com isso o PINTINHO, que tinha o tamanho da BOLINHA (o próprio
  plano apontava que quase não se distinguiam), virou um ovo mais alto e estreito com a crista maior (mesmos 492
  triângulos); BOLINHA ficou como estava. Coelho (orelhas, 488), sapo (achatado e largo com olhos saltados, 488) e
  pinguim (oval alto com barriga branca, 476). Nenhuma passa de 492: o gate 3× não se aplica.
- **T-RT6t20-3 — Quique por forma sem mexer no kit.** O renderizador do kit lê o `motion` serializado a cada quadro, mas
  não tem setter. Em vez de esperar uma entrega K (o kit é de outra sessão agora), `SwarmMotionBridge` troca só esse
  campo com `JsonUtility.FromJsonOverwrite` (API pública do Unity), na troca de forma do menu, nunca por quadro. O teste
  `TheHopBridgeReachesBothKitRenderers` falha se o kit renomear o campo. Necessidade registrada para o kit: um
  `SetMotion(SwarmMotionSettings)` em `SwarmRenderer` e `LooseSwarmRenderer`; quando existir, a ponte vira uma chamada.
- **T-RT6t20-4 — Figura da loja desenhada no editor por software.** `ShapeFigures` rasteriza a malha (três quartos,
  três faixas de luz, contorno) em duas camadas de 256 px: o corpo em cinza, que a loja pinta com a cor do exército no
  mundo mostrado, e os detalhes por cima (olhos, bico, barriga, contorno). Roda no batchmode sem GPU (a cena é
  reconstruída com `-nographics`) e dá os mesmos bytes a cada vez (só grava se mudou). Custo no jogo: duas imagens.
- **T-RT6t20-5 — Save v5 = v4 + `ownedShapes`.** Migração v1–v4 → v5: possui a BOLINHA e a forma vestida só se ela
  estava à venda no v4 (`SaveMigration.ShapesBeforeV5` = ball, chick); um v4 editado à mão com "penguin" ou com
  `ownedShapes` não ganha nada (o v4 não tinha essa lista; ela é substituída). Normalização: ids desconhecidos e
  repetidos saem, a grátis é sempre possuída, forma vestida sem posse volta para a grátis. O validador do save reprova
  forma vestida não possuída e falta da grátis. Backup do JSON v4 pela chave `Claybreak.Save.backup.v4` (mecanismo da
  RT-5). Fixtures: `v4-ball`, `v4-chick-bubblegum`, `v4-no-shape`, `v4-hand-edited-shapes`, `v5-bunny`.
- **T-RT6t20-6 — Comprar = vestir na hora.** Como as cores: a compra cobra, veste e a multidão atrás do menu, o líder e o
  assalto trocam de forma e de quique; uma forma possuída se veste de graça. O botão SHAPE saiu da tela inicial; a loja
  tem 4 abas (margens de 4%).
- **T-RT6t20-7 — Economia.** O jogador simulado compra as formas por último, na ordem do catálogo (depois das cores);
  o total da loja inclui as formas (+5.300). Resultado: loja inteira 24.680 moedas em 58 min de jogo simulado (antes
  19.380 em 50 min; a ficha D32 estimava 55–56 min por interpolação); preços ×0,75 → 51 min, ×1,5 → 70 min. O simulador
  passou a só parar quando as formas também estão compradas. Números em `rt6-economia.md`.
- **T-RT6t20-8 — Revisão de segurança do save (revisor só leitura, modelo fable, como na 6t.6b).** Sem achado grave.
  Corrigidos os três baixos e a nota: (1) um save v2/v3 forjado com `"shape":"chick"` ganharia o pintinho de graça; agora
  as versões 1–3 sempre migram com a BOLINHA (nunca tiveram forma); (2) save ilegível (corrompido ou de versão mais nova
  depois de um downgrade) era sobrescrito sem cópia, falha antiga; agora o JSON original fica uma vez em
  `Claybreak.Save.backup.unreadable`; (3) o catálogo recusa forma vendida com preço ≤ 0 (só a primeira é grátis); (4) a
  normalização tolera lista nula. Testes novos para (1) e (2). Áreas sem problema: v4 nunca traz `ownedShapes` confiável,
  ids com maiúscula ou espaço caem para a BOLINHA, moedas presas a 0..99.999.999, compra dupla e vestir sem posse
  recusados, normalização e validador coerentes, migração idempotente com backup v4.

## 2026-11-23 — Busca oficial de marca "STAMPEEP" (D29) — sessão RT-6t.21

Busca gratuita feita pela sessão no navegador, em 2026-11-23, nas bases oficiais. Nada foi pedido, pago ou registado.

- **EUIPO eSearch plus** (marcas da UE e internacionais com efeito na UE), busca básica por palavra:
  - **STAMPEEP: 0 marcas** — https://euipo.europa.eu/eSearch/#basic/1+1+1+1/100+100+100+100/STAMPEEP
  - **STAMPEDE: 33 marcas**, todas compostas ou em setores de jogo de azar, salvo a palavra sozinha. Vivas nas classes 9, 28
    ou 41 (9 = software e jogos para baixar; 28 = brinquedos e jogos; 41 = entretenimento e jogos online):
    `018941527 STAMPEDE` (9, 41, Sumo Group, registada), `018941410 STAMPEDE RACING ROYALE` (9, 41, Sumo Group),
    `018959455 STAMPEDE FURY` (9, 41, VGW), `014766323`/`018178524 SAVANNA STAMPEDE` (9, 28, 41), `018429341 MIGHTY
    STAMPEDE` (Novomatic), `019432019 STAMPEDE BREAKOUT` (Novomatic, pedido publicado), `017877827 JUMBO STAMPEDE`,
    `018753044 ELEPHANT STAMPEDE`, `018857461 STAMPEDE RUSH`, `018793247 FIRE STAMPEDE`, `018785064 SUPER STAMPEDE DOUBLE
    UP`, `019406102 STAMPEDE FRENZY` (pedido), `016689663 THUNDER STAMPEDE`, e 5 da Aristocrat (BUFFALO ULTIMATE / MEGA /
    SERENGETI / DRAGON HORSE MEGA STAMPEDE). Caducadas: `012286043 STAMPEDE RUN` (Zynga), `012270591 ZOMBIE STAMPEDE`
    (Bandai Namco), `012878146 AMAZING GARDEN STAMPEDE!` (King), `003773512 STAMPEDE` (9, 41). —
    https://euipo.europa.eu/eSearch/#basic/1+1+1+1/100+100+100+100/STAMPEDE
  - **STAMPY: 3** — `018932382 STAMPY` (28, Simba Toys, registada), `019245676 Stampy` (35), `013684139 STAMPYT` (caducada).
    — https://euipo.europa.eu/eSearch/#basic/1+1+1+1/100+100+100+100/STAMPY
  - **PEEPS: 19 / PEEP: 84.** Vivas em 9, 28 ou 41: `019341866 PEEPS` (9, 38, 42, 45, ChelleStudio), `016791295 PEEPSHOP`
    (9, 25, 28), `018120029 FORPEEPS PAYMENTS` (9, 36), `019164335 PILLOW PEEPS` e 3 pedidos ZURU PILLOW PEEPS (28),
    `W01919933 HEEP PEEP` (9, 16, 25, 28, 30, 41), `017941118 LIL PEEP` (9, 16, 25, 41), `018072318 PEEPZ` (9) e
    `019017156 PEEPZ` (9, 35, 38, 41, 42), `019331015 POCKET PEEPLETS` (28, Square Enix), `019367850 PEEPO` (28),
    `010519858 LI'L PEEPERS` (28), `017968089 PEEPCASINO` (41), `W01896123 peeple` (9, 41, oposição pendente). —
    https://euipo.europa.eu/eSearch/#basic/1+1+1+1/100+100+100+100/PEEPS e .../PEEP
- **INPI Portugal**, pesquisa fonética de marcas (semelhança de nome), https://servicosonline.inpi.pt/pesquisas/main/marcas.jsp?lang=PT
  → "Pesquisa fonética (para Marcas)":
  - **STAMPEEP: 41 processos, nenhum acima de 57%**; os mais próximos são STAMP (57%, 3 nacionais e a UE 11477651),
    FP STAMP (46%), STOMPE, STATMAP, STAMPEN, SETIMEP, ASMPP, STAMPI (43%). Nenhum STAMPEEP nem STAMPEDE no topo.
  - STAMPEDE: o mais próximo é STAMSPEED (63%, caducada); KORANDO STAMPEDE (54%, caducada), JACKPOT STAMPEDE (54%, recusada).
  - PEEPS: `504899 PEEPS` nacional (100%, **caducada** por falta de pagamento); PEEPS GANG (55%, registo concedido).
  - STAMPY: `779500 STAMPI` (100% fonético, pedido com oposição possível), STAMY (caducada).
- **Domínio:** `stampeep.com` continua livre (RDAP da Verisign respondeu 404 em 2026-11-23).

**Leitura (inferência nossa, não é parecer jurídico):** não há marca igual nem quase igual a STAMPEEP nas duas bases, e
não há conflito que trave o nome. O ponto de atenção é **STAMPEDE**: há marcas vivas da palavra em jogos (classes 9 e 41;
a `018941527 STAMPEDE` da Sumo Group é a mais próxima). STAMPEEP partilha as 6 primeiras letras. A favor: a palavra
"stampede" é comum e já convive com mais de 15 marcas no mesmo setor (isso a torna fraca como marca), o final "-PEEP"
muda o som e o sentido, e o INPI dá semelhança baixa (STAMPEDE nem aparece no topo para STAMPEEP). PEEPS só tem registos
vivos em outros produtos ou compostos. **Segunda opinião (revisor fable, só leitura):** concorda que é "risco a
anotar", não conflito real, mas o risco é **médio**, não baixo: em inglês "stam-PEED" e "stam-PEEP" diferem só na
última consoante, os produtos são os mesmos, a convivência de outras marcas pesa pouco na EUIPO (quase todas são
compostas, "X STAMPEDE") e a marca da Sumo parece recente (sem exigência de prova de uso); a busca fonética do INPI segue
a fonética portuguesa e é indício fraco. Não pesquisados: Reino Unido (a Sumo é britânica e a marca da UE não cobre o
Reino Unido), EUA e o nome nas lojas (Google Play, App Store). Tudo isso entra na ficha de gasto D33
(`riscos-e-decisoes.md`), com a opinião de um agente oficial de propriedade industrial antes de pagar marca da UE. A
RT-6t.21 não para: o nome é decisão do usuário (D29), não há marca igual, e nada é gasto.

## 2026-11-23 — T-RT6t21-1..5 — Rename para Stampeep (RT-6t.21) — técnica (sessão da entrega)

- **T-RT6t21-1 — Nome numa fonte só.** `ProjectConfiguration.GameName = "Stampeep"`: dele saem o `productName` (nome no
  ícone do celular), o título da home e a linha de créditos (em maiúsculas). Trocar o nome de novo = mudar uma constante e
  reconstruir a cena. Os nomes internos (`Claybreak`, a chave do save `Claybreak.Save`, o id
  `com.jungledegree.runnervstower`, as pastas, o script `Tools/audio/clay_siege_audio.py`) não mudam (T-RT4-6).
- **T-RT6t21-2 — Subtítulo mantido: "STORM THE TOWER".** Stampeep = stampede (estouro de manada) + peep (piar): a manada
  de bichinhos invadindo a torre é exatamente o que o subtítulo diz. Ele explica o jogo em 3 palavras e não depende do
  "clay" antigo. Alternativas pensadas e descartadas: "PEEP THE TOWER" (trocadilho que não se lê em português),
  "STAMPEDE THE TOWER" (repete o nome e encosta na marca STAMPEDE).
- **T-RT6t21-3 — O validador recusa nome velho.** `ClaybreakValidation.CheckGameName`: o `productName` tem de ser o
  `GameName` e a cena não pode ter "Clay Siege" em texto nenhum. Os caracteres de "STAMPEEP" já estão no atlas estático
  (`GameFonts.Characters` = ASCII imprimível + acentos): nada a refazer no atlas.
- **T-RT6t21-4 — Ícone não muda.** O jogo não tem ícone próprio (`m_BuildTargetIcons: []`, o APK usa o ícone padrão do
  Unity), então não há texto nem identidade "Clay Siege" a trocar. O ícone 512 da loja é escopo da RT-9 (ficha da loja) e
  nasce já como Stampeep. Captura do ícone atual (tirado do APK) em `docs/art/rt6t21/`.
- **T-RT6t21-5 — Isolamento.** `StudioKitIsolationTerms.txt` ganhou `stampeep` e `clay ?siege`: o kit não pode citar o
  nome do jogo, nem o novo nem o antigo (o kit não tem nenhum dos dois hoje). A lista do `TestProject` do studiokit deveria
  receber os mesmos termos (o próprio arquivo pede), mas esta entrega não mexe no kit: fica para a próxima entrega K.
- **Documentos públicos:** `politica-de-privacidade.md` (título e as duas frases de abertura, PT e EN) e
  `audio-licenses.md` passam a Stampeep. Registros históricos (decisões, seções RT-4 a RT-8b, `rt8b-firebase.md`, que
  descreve o projeto Firebase já criado como "Clay Siege") não se reescrevem. O nome do projeto e do app no console do
  Firebase é interno e não aparece ao jogador; trocá-lo fica a critério do usuário na RT-9.

## 2026-11-24 — T-RT9a-1..8 — Material da loja e declarações (RT-9a) — técnica (sessão da entrega)

- **T-RT9a-1 — Capturas da loja tiradas de fases reais, não do nível de medição.** O nível de medição (`DEVICE GATE`)
  mostra o rótulo "DEVICE GATE", portões ×1 e 0 moedas: não serve à loja. `StoreCaptureTests` carrega um save de meio
  de jogo (mundos anteriores com estrelas, parte das melhorias e as elites compradas), aperta PLAY e joga a fase como
  um jogador: na corrida escolhe o portão que deixa o exército maior (`GateMath.Apply`), no assalto um dedo simulado
  (Input System, `IgnoreFocus` só durante o teste) segura o meio da tela. Quadros 1080×1920 com o HUD do jogo; quadros
  largos e quadrados sem HUD para o destaque e o ícone. A escolha dos quadros e o gráfico ficam em
  `Tools/store/make_store_art.py` (nomes estáveis: repete numa nova captura). Nada de mock-up nem texto por cima das
  capturas; o destaque leva o nome do jogo na fonte do próprio título (Baloo 2), sobre um quadro do mundo 3.
- **T-RT9a-2 — Endereço da política: `https://jungledegree.com/stampeep/privacy/`.** Mesmo padrão do Wild Pack
  (`/wild-pack/privacy/`), já em `MonetizationContent.PrivacyPolicyUrl` (o botão de SETTINGS abre a página quando ela for
  publicada; até lá dá "página não encontrada" só no teste interno). O HTML é gerado do Markdown revisto
  (`Tools/store/make_privacy_html.py`, uma fonte só, sem scripts nem fontes externas); `--check` falha enquanto sobrar
  campo `<...>`. Os dados da empresa não foram inventados: 5 campos (PT) + 5 (EN) para o usuário.
- **T-RT9a-3 — Consentimento dos anúncios fora da Europa (nota da RT-8b): mensagem RGPD do AdMob "Em todo o lado" e
  distribuição só no EEE/Reino Unido/Suíça enquanto valer a D23 = B; sem mudança de código.** Base: a empresa é
  portuguesa e aplica o RGPD a todo o tratamento que faz (art. 3.º, n.º 1); o acesso ao ID de publicidade no aparelho
  pede consentimento (ePrivacy art. 5.º, n.º 3). O UMP só mostra o formulário onde a mensagem estiver segmentada; a
  ajuda do AdMob (answer/10113207, lida em 2026-11-24) oferece a segmentação **"Everywhere"**. Com ela, nenhum anúncio é
  pedido em país nenhum antes da resposta (o `MobileAdsGate` já espera o UMP), sem tocar no kit. Alternativas
  descartadas: pedir anúncios não personalizados fora da Europa (`npa=1`) exigiria mudar o `MobileAdsGate` do kit
  (entrega K) e não resolve o acesso ao ID; pergunta própria do jogo (D23 opção A) é mais código e mais uma tela. A
  política foi ajustada (fora destas regiões a janela não aparece; por agora só distribuímos no EEE, Reino Unido e
  Suíça). **A conferir antes de sair da Europa (RT-11):** com a segmentação "Everywhere", se o UMP grava
  `IABTCF_gdprApplies=1` fora do EEE (geografia de depuração do UMP no OPPO); se gravar, o Firebase passa a medir com o
  mesmo "sim" (D23 opção E) sem código novo; se não, volta à D23.
- **T-RT9a-4 — Ícone do celular = ícone da loja.** O APK usava o ícone padrão do Unity (logótipo de terceiros, T-RT6t21-4).
  `ProjectConfiguration.ApplyLauncherIcon` põe `Content/Icon/AppIcon.png` (1024, um quadro do jogo: a multidão rosa com
  o líder coroado e o portão ×2) nas duas camadas do ícone adaptativo (o Unity 6 só aceita o tipo adaptativo; legado e
  redondo saem dele). O mesmo quadro, em 512, é o ícone da loja. Trocar o ícone = trocar o recorte no script e gerar de
  novo. Aprovação visual do usuário junto com a ficha (RT-9b).
- **T-RT9a-5 — Ficha só em inglês até a D10; texto conferido por script.** `Tools/store/check_listing.py` mede os limites
  (30/80/4000) e recusa palavras da política de metadados ("best", "#1", "free", "new"…) e da direção adulta ("kids",
  "cute", "family"…), além de emoji. Cada frase da descrição tem a fonte no código (notas do arquivo).
- **T-RT9a-6 — AAB assinado pelo usuário, sem segredo no repositório.** O fluxo existente (`ClaybreakBuild` + variáveis
  `CLAYBREAK_*`, RT-8) já assina com a chave de upload sem gravar nada no `ProjectSettings`. Para o usuário,
  `Tools/store/build-signed-aab.ps1` pede as senhas sem mostrar, passa-as só ao processo do Unity, apaga-as no fim e
  imprime o certificado (recusa chave dentro do repositório; avisa se saiu com a chave de debug). Chave de upload
  própria do Stampeep (não reutilizar a do Wild Pack: separar o estrago se uma vazar).
- **T-RT9a-7 — Requisitos técnicos da Play conferidos no artefacto.** targetSdk 36 (exigido desde 31/08/2026), só
  arm64, e todas as bibliotecas nativas com alinhamento de 16 KB (`Tools/store/check_16kb.py`; exigido para
  atualizações a partir de 01/02/2027). Nada a mudar.
- **T-RT9a-8 — Categoria "Ação"; declarações em `docs/store/declaracoes.md`.** Segurança dos dados com 4 tipos
  (localização aproximada, interações com o app, diagnóstico, IDs do dispositivo), todos recolhidos e partilhados por
  causa do AdMob; o rascunho `data-safety.md` fica como histórico do levantamento.

## 2026-11-24 — D7 = A, D9 = A, D10 = A — usuário

- **D7 = A — conta.** O Stampeep é publicado na mesma conta de programador Google Play de organização da Jungle
  Degree (a do Wild Pack) e usa a mesma conta AdMob business da empresa, com app AdMob e unidade de anúncio premiado
  próprios do Stampeep.
- **D9 = A — países do soft launch.** Portugal, Irlanda, Países Baixos, Suécia, Dinamarca, Noruega e Finlândia, em
  produção; os outros países ficam fechados até a RT-11.
- **D10 = A — idiomas da página.** Só inglês (en-US) no teste interno e no soft launch; traduções da página entram
  quando o próprio jogo for traduzido.
- Resposta do usuário: "D7 A, D9 A, D10 A". Fichas completas em `riscos-e-decisoes.md` (escritas na RT-9a).
  Destravam a RT-9b (usuário no Play Console, guiado por `docs/store/passo-a-passo-console.md`). Ainda pendente do
  usuário para a política: denominação, NIPC, morada e e-mail da empresa.

## 2026-11-24 — D34 = B — ID permanente do app: `com.jungledegree.stampeep` — usuário

- Pergunta feita ao criar o app no Play Console (RT-9b, passo 3): manter `com.jungledegree.runnervstower` (A) ou
  trocar para `com.jungledegree.stampeep` (B) antes do primeiro envio, quando o ID fica fixo para sempre e aparece no
  link da loja. Resposta do usuário: "B".
- Consequências aceitas: no OPPO o jogo novo instala como outro app (o progresso de teste não passa); o Firebase
  precisa de um app Android novo com o ID novo e um `google-services.json` novo (fora do repositório, em `_privado`),
  senão o jogo não mede nada; a restrição da chave de API do Firebase usa o ID novo. Nada muda para jogadores (ainda
  não há nenhum). Namespaces, pasta `Assets/Claybreak` e a chave do save continuam como estão (T-RT4-6).

## 2026-11-24 — T-RT9b1-1..4 — Troca do application ID (RT-9b.1) — técnica (sessão da entrega)

- **T-RT9b1-1 — Fonte única do ID.** `ProjectConfiguration.ApplicationId` é a única cópia; as ferramentas de aparelho
  (`rt2-gate`, `rt6t-toonlab-gate`, `rt8b-firebase-check`) leem dela por `Tools/app-id.sh` em vez de ter o pacote
  escrito. Registros históricos (decisões e entregas antigas) continuam com o ID antigo.
- **T-RT9b1-2 — O ID antigo é recusado.** `ProjectConfiguration.RetiredApplicationId` guarda o ID provisório só para
  isso: o validador (`ClaybreakValidation.CheckApplicationId`) falha se o build Android não usar o ID novo ou se o
  antigo aparecer em `ProjectSettings`, `Assets/Plugins/Android` ou `Tools`; o teste EditMode
  `FirebaseSetupTests.TheApplicationIdIsTheStoreOne` roda a mesma conferência. A lista de isolamento do kit já recusa
  `stampeep` (e continua recusando o ID antigo).
- **T-RT9b1-3 — Firebase de outro pacote não quebra o build.** O parser do kit lança erro quando o
  `google-services.json` não tem app para o pacote; o jogo agora confere antes (`ClaybreakFirebase.HasAndroidApp`) e,
  sem app para o pacote do build, tira a configuração e segue com um aviso (`[ClaybreakFirebase] WARNING ...`): o APK
  sai sem medir nada. Arquivo malformado continua quebrando o build, e um build assinado com a chave de upload (o que
  vai para a Play) sem o arquivo certo também quebra (revisão de segurança). O `rt8b-firebase-check.sh` agora para antes de
  instalar se o arquivo não for do pacote ou se o APK não tiver `google_app_id`. O kit não mudou.
- **T-RT9b1-4 — Passo novo para o usuário.** `docs/store/passo-a-passo-console.md` ganhou o passo 4b (app Android
  `com.jungledegree.stampeep` no projeto Firebase que já existe, `google-services.json` novo no mesmo lugar em
  `_privado`, depois validar com a IA) e o passo 10 passou a restringir a chave de API ao pacote novo com as duas SHA-1.

## 2026-11-24 — D35 = A — IDs do AdMob do Stampeep fora do repositório — usuário

- O app AdMob e a unidade premiada do Stampeep foram criados pelo usuário na conta business (RT-9b, passo 4). A regra
  do `CLAUDE.md` ("No secrets in the repo (… AdMob/Play IDs of real accounts)") conflitava com o passo 4.5 do roteiro
  ("põe… e commita"); a sessão RT-9b.1 recusou commitar os IDs e levou a decisão ao usuário.
- Opções: A) IDs fora do repositório, em `C:\projects\games\_privado\runner-vs-tower\admob-ids.json`, lidos no build
  (como o `google-services.json`); B) mudar a regra e tratar os IDs como públicos no repositório. Resposta do usuário:
  "Opcao A".
- O arquivo foi criado pelo maestro em `_privado` (fora de qualquer repositório) com `androidAppId` e
  `rewardedAdUnitId`. O build de release lê dali; sem o arquivo, falha com aviso claro (release) ou usa os IDs de
  teste do Google (desenvolvimento). Nenhum ID real entra no repositório nem nos documentos.

## 2026-11-24 — T-RT9b1-5 — IDs do AdMob lidos de fora do repositório no build (RT-9b.1, D35) — técnica (sessão da entrega)

- **T-RT9b1-5 — IDs do AdMob fora do repositório (D35 = A).** O build do jogo (APK e AAB) lê
  `..\_privado\runner-vs-tower\admob-ids.json` (ou `CLAYBREAK_ADMOB_IDS`), confere o formato (app com `~`, unidade com
  `/`, mesma conta `pub-`, nunca os IDs de teste do Google) e falha com aviso claro sem o arquivo
  (`ClaybreakAdMob`). Os IDs entram no `GoogleMobileAdsSettings` e no `AdUnits.asset` só durante o build e voltam
  depois (também quando o build falha); os assets commitados guardam o app de exemplo do Google e nenhuma unidade, e o
  validador recusa qualquer outro valor neles. O APK de medição, o Editor e os testes ficam com os IDs de teste. O
  `.gitignore` recusa `admob-ids.json`. Intersticial sem unidade e desligado (D6). O OPPO segue como aparelho de
  teste pela lista do kit (`MobileAdsGate`). Revisão de segurança independente: a restauração volta sempre aos valores commitados fixos
  (nunca aos "anteriores"), cada restauração roda mesmo se a outra falhar, e o build recusa começar se os assets já
  estiverem com outros valores (build anterior interrompido). Sem hook de git: a rede é o validador.

## 2026-11-25 — Bibopzi (direção "Feijão") substitui a BOLINHA como forma padrão da multidão — usuário

- Contexto: no repositório `personagem`, o usuário escolheu para o Bibopzi (bebê robô do estúdio) a direção visual
  "Feijão" (D3 do personagem, `C:\projects\personagem\conceito\2026-11-25_rumo-e-visual.md`; desenho de referência
  `personagem/ia/2026-11/2026-11-25_bibopzi_direcoes-2d.svg`, coluna A) e perguntou se ele entra no Stampeep.
- Resposta do usuário (2026-11-25): **"O jogo ta apenas em teste, pode substituir a padrão"** — o Bibopzi vira a unidade
  padrão da multidão (antes a BOLINHA/BALL); as outras formas continuam na loja.
- Risco anotado no personagem: semelhança com Fall Guys/Among Us/Baymax (feijão com pés), maior numa multidão de jogo.
  Mitigação: os marcos (topete de mola, engrenagem, barriga creme, mãos soltas) ficam na malha e são conferidos por teste.

## 2026-11-25 — T-RT6t22-1..5 — Bibopzi como forma padrão (RT-6t.22) — técnica (sessão da entrega)

- **T-RT6t22-1 — Receita BIBOPZI no `UnitShapeRecipes`, 490 triângulos (458 sem olhos).** O construtor do kit não tem
  torno: o corpo é uma esfera 10×9 dobrada depois em feijão (perfil superelíptico, base larga 0,36 m, cabeça 0,30 m,
  altura 0,59 m, profundidade 82%), com normais da própria superfície; os detalhes são assentados na superfície
  calculada (discos para olhos, losangos, sobrancelhas e parafuso; elipsoide afundado para a barriga). Engrenagem laranja
  na têmpora direita DELE (+X) virada para fora como orelha, porque a câmera da corrida vê a multidão de costas; topete
  de mola em zigue-zague com bola; mãos esféricas soltas com folga do corpo; pés achatados que saem à frente (são o
  marcador de frente do validador). Corpo com máscara 255 (cor do mundo/skin); creme #FFF1DC, laranja #FF8A3D, olhos,
  sobrancelhas e parafuso com máscara 0. Nada passa dos 492 do PINTINHO: o gate 3× não se aplica. Sem boca (o orçamento
  não cabe; o rosto lê pelos olhos). Teste `BibopziHasItsLandmarks` confere engrenagem em +X, mola acima da cabeça,
  barriga creme na frente abaixo dos olhos, mãos soltas e base mais larga que a cabeça.
- **T-RT6t22-2 — Catálogo: BIBOPZI primeiro, grátis; BALL continua grátis na loja.** A primeira forma é a padrão (nova
  regra do validador: `SaveMigration.DefaultShape` = `bibopzi`). Preço 0 passa a significar "grátis e possuída por todos"
  (antes só a primeira podia ser 0); preço negativo continua recusado. Assim a BOLINHA, que todo jogador já tinha, segue
  na loja sem inventar preço (decisão de dinheiro fica com o usuário); a loja inteira continua 5.300 moedas em formas.
  Quique próprio (8 Hz, altura 0,24: "robozinho saltitante"). Coroa do líder no topo da cabeça.
- **T-RT6t22-3 — Save v6.** v6 = v5 com a forma padrão nova. Migração v1–v5 → v6 (`SaveMigration.DefaultToBibopzi`):
  quem vestia a BOLINHA (a padrão, que ninguém precisou escolher) ou nenhuma forma passa a vestir o BIBOPZI; quem comprou
  ou manteve outra (PINTINHO, COELHINHO...) continua com ela; todos possuem o BIBOPZI e continuam possuindo a BOLINHA
  (voltar é grátis). Num v6 a BOLINHA é escolha como outra qualquer e nunca é trocada de novo. Backup do JSON v5 pela
  chave `Claybreak.Save.backup.v5` (mecanismo da RT-5). Normalização refeita na ordem do catálogo (tira ids desconhecidos
  e repetidos, inclui todas as grátis). Fixtures novas `v5-ball` (vira BIBOPZI) e `v6-ball-picked` (mantém a BOLINHA).
  Limitação aceita: um v5 que tinha voltado de propósito para a BOLINHA também passa ao BIBOPZI (o v5 não distingue).
- **T-RT6t22-4 — Capturas com GPU** (`BibopziCaptureTests`, `-bibopziCaptureDir`): perto (frente, 3/4, 3/4 de costas) com
  o shader toon do jogo e a corrida com 300; comparação com o desenho de referência montada por
  `Tools/art/bibopzi_compare.py`.
- **T-RT6t22-5 — Fora desta entrega (pendência do usuário):** ícone, capturas da loja e ficha da Play não mudam aqui.

## 2026-11-25 — Aceite da RT-6t.22 (Bibopzi como forma padrão) — usuário

- Depois de ver as capturas (`docs/art/rt6t22/`) e o jogo instalado no OPPO (save migrado v5 → v6, Bibopzi vestido),
  o usuário escreveu (repassado pela sessão do personagem): **"eu aprovo o personagem, mas não quero esse visual low
  poly, jogos com mecanicas já feitas exigem um nível de polimento grafico melhor para cativar o usuário"**.
- Leitura: a RT-6t.22 está aceita (o Bibopzi fica como forma padrão, com o save v6). O visual low poly do jogo inteiro
  (multidão, inimigos, portões, piso, cenário, efeitos e som) passa a ser trocado por uma direção nova, "v3, acabamento
  premium": plano em `direcao-visual-v3.md` e série RT-6v3.x no plano de entregas ("Sim, escreve o plano", 2026-11-25).

## 2026-11-25 — D37 = C — Nada de imagem nem música gerada por IA (vidIQ) agora — usuário

- Ficha em `riscos-e-decisoes.md` (fichas D36 e D37). Resposta do usuário (repassada pela sessão do personagem):
  **"C, nada de IA agora"**.
- Efeito: nenhum crédito do vidIQ é gasto; a série RT-6v3 segue sem IA generativa de imagem e música. Som por síntese
  própria ou CC0 registrado em `audio-licenses.md`; arte saindo do motor (a imagem-alvo da D36 continua no Unity).
  Pode ser reaberta (opção A depois de 15/12 ou música na RT-6v3.9) só com nova ficha.

## 2026-11-25 — RT-6v3.1: guia de estilo como dado e validador (decisões técnicas do maestro)

Entrega sem efeito na tela: o jogo não mudou (todas as classes `legado`). Decididas pela sessão da entrega, com o padrão
de qualidade do maestro (limpo, escalável, seguro); nenhuma é de produto, dinheiro ou irreversível.

- **T-RT6v3.1-1 — Onde mora o guia.** `StyleGuide` (ScriptableObject, assembly `Claybreak.Runtime`, tipos do jogo; nada no
  `studiokit`) em `Assets/Claybreak/Content/Style/StyleGuide.asset`. O conteúdo é **código** (`StyleGuideContent`, editor), como
  `PaletteContent`/`WorldContent`: o asset é regravado a cada build da cena e por `-executeMethod
  Claybreak.Editor.StyleGuideContent.WriteAndQuit`; mudar o guia é uma edição revisada desse arquivo. O estado de migração
  (`legado`/`v3`) também é conteúdo (a classe vira v3 editando `Classes()`), nunca lido do asset: uma fonte só.
  Nenhum tipo genérico foi para o kit (o motor não precisou: seção 2.1 do plano diz "só se o motor precisar").
- **T-RT6v3.1-2 — Paletas.** Os papéis de cor são os 17 de `ToonPalette.ColorNames` por mundo, lidos de `PaletteContent` (não
  copiados) mais as duas cores de portão (iguais em todos os mundos). Os 3 níveis (base/sombra/destaque) valem a base
  enquanto o papel é `legado` (hoje a rampa toon faz o sombreado); a entrega que migrar a classe dá valores aos níveis. A
  régua v3 mede o ΔE CIE76 (≤ 3) da cor real contra o nível mais próximo, **antes do pós** (a paleta do asset, não a tela).
- **T-RT6v3.1-3 — Validador em fatos e regras.** `StyleFacts` junta o que o jogo tem (materiais e shader real, malhas por
  classe — assets gerados e objetos da cena —, cores de paleta, WAV lidos do arquivo, capacidade dos pools de efeito) e
  `StyleGuideValidation.Run(guia, fatos)` aplica as regras, para que os testes alimentem fatos que o jogo não tem.
  **Sempre ligadas:** todas as classes no guia; todo material/efeito/clipe com entrada e nenhuma entrada órfã; clipe na lista
  de `audio-licenses.md`; material de perfil `legado` com o shader do perfil; malha ou objeto dentro do teto da classe
  (enquanto `legado`; ao virar `v3` o teto antigo cede ao orçamento v3); malha de asset sem classe reprova; papéis de paleta
  completos. **Só nas classes `v3`:** perfil não-legado que aceite o shader; faixa de triângulos, chamadas e aresta viva
  (ângulo entre faces vizinhas, vértices soldados por posição) da classe; cor dentro do ΔE; pool de efeito dentro do limite;
  pico do clipe no alvo. Ligado ao `ClaybreakValidation.Run`.
- **T-RT6v3.1-4 — Tetos legados medidos.** Os tetos são o jogo de hoje com ~20% de folga (um retoque não reprova, uma
  regressão sim); `StyleGuideTests` loga as medidas. O canhão é um pool: cada pedra e cada sombra de pouso é medida como um
  objeto. As metas v3 são as do plano (4.1); aresta máxima 60° [P: ajustável na primeira classe que migrar]. Música pico
  alvo -3 dBFS, efeitos -1 dBFS (o gerador), tolerância 1,5 dB.
- **T-RT6v3.1-5 — Efeitos e sons como enums.** `StyleEffect` (Runtime) lista os seis efeitos de hoje; efeito novo = valor novo,
  e o validador reprova até haver entrada. Sons: uma entrada por clipe de `ClaybreakAudio.ClipNames()`.
- **T-RT6v3.1-6 — Checklist gerado.** `StyleChecklist` escreve `docs/art/v3/checklist.md` do guia (classes, paletas por mundo e
  luz, perfis e materiais por classe, efeitos, sons); um teste reprova se o arquivo estiver velho. Regravado pelo build da
  cena.
- **T-RT6v3.1-7 — Câmeras fixas.** `StyleCaptureRig` (PlayMode, GPU): 6 enquadramentos — corrida com 300 (mundo 1), assalto
  com 300 em voo (mundo 4, nível de gate), líder de perto (3 ângulos, Bibopzi com o shader do jogo), torre de perto (chefe do
  mundo 4), telas (home nas 4 proporções) e ícone 512 (o ícone é um asset, não câmera). Determinismo: simulação a 30 quadros
  fixos (`Time.captureFramerate`), esperas contadas em quadros e semente do gerador no início de cada enquadramento. Comando:
  `-runTests -testPlatform PlayMode -testFilter Claybreak.Tests.StyleCaptureTests -styleCaptureDir <pasta>` (sem
  `-nographics`).
- **T-RT6v3.1-8 — Comparação de pixels.** `Tools/art/compare_captures.py <A> <B>`: pixel "diferente" = algum canal a mais de 8
  (ruído de MSAA/GPU); passa com até 1% de pixels diferentes (duas rodadas iguais do rig deram 0,60% e 0,68% na corrida e no assalto, por causa da multidão e dos destroços; as estáticas dão 0). Capturas "antes" em `docs/art/v3/antes/`.

## 2026-11-25 — RT-6v3.2: imagem-alvo medida (decisões técnicas da sessão da entrega)

Laboratório, sem efeito no jogo: a cena do jogo, os materiais e o `studiokit` não mudaram. A escolha entre as direções é
do usuário (D36); estas são as decisões técnicas para produzir e medir as opções.

- **T-RT6v3.2-1 — Shader de laboratório irmão, local ao jogo.** `Claybreak/VinylLab` (`Assets/Claybreak/Lab/Shaders`) tem as
  mesmas propriedades, palavras-chave (`STUDIOKIT_TOON_INSTANCES`, `_SLOTS`, `_BUFFER`) e dados de instância (inclui o
  `ToonInstanceData.hlsl` do kit) que o `StudioKit/ToonLit`: um material ToonLit trocado para ele continua funcionando nas
  duas rotas. Luz: rampa suave (smoothstep de N·L + meia-Lambert), sombra tingida (não cinza), brilho especular suave
  (Blinn-Phong por smoothstep), luz de borda colorida e o ambiente de 2 tons do kit; brilho e borda escalados por
  `lerp(_VinylSceneGloss, 1, _VinylHero)` e, no cenário, zerados nas faces que olham para cima (chão e pista ofuscavam em
  ângulo rasante na primeira rodada). O shader que vai para o jogo é o da K.v3a, com os números escolhidos.
- **T-RT6v3.2-2 — Direções como dado.** `VinylDirection.All` (A, B, C) guarda luz do shader, sol, céu/neblina e pós de cada
  opção; é a fonte única das telas no editor e do ensaio no celular (`--ei vinyl N`). Os perfis de pós são assets gerados
  dela (`Lab/Generated/VinylPost{A,B,C}.asset`, pelo `VinylLabBuilder` dentro do `ToonLabBuilder`), para que o player de
  medição carregue as variantes do pós (o URP retira as não usadas). O material `VinylCrowd.mat` (instanciado) carrega o
  shader e suas variantes de instancing para o player.
- **T-RT6v3.2-3 — Pós sem tonemapping no laboratório.** O tonemapping Neutral do guia acinzentou a pista e o céu quase brancos
  (a paleta é de valores de tela); o laboratório usa tonemapping desligado, cor/contraste/saturação, vinheta e bloom com
  limiar 1,1 (só o brilho e a borda passam de 1 em HDR). Fica como achado para o guia (2.1) na RT-6v3.3.
- **T-RT6v3.2-4 — Bibopzi suavizado por algoritmo.** `VinylMeshSmoothing`: normais suavizadas entre faces com menos de 50°
  e uma subdivisão PN-triangles (pontos novos no retalho cúbico das normais; ponto médio reto nas arestas duras, sem
  rachar): 490 → 1.960 triângulos. Acima da faixa v3 de 800–1.200: o ensaio mede um caso **mais pesado** que o orçamento
  (conservador). O modelo final vem da RT-6v3.4a.
- **T-RT6v3.2-5 — Telas com as câmeras fixas.** `VinylConceptTests` reusa o `StyleCaptureRig` por dois ganchos opcionais
  (`Dress` antes de cada foto e `AlternateTower` para refazer o assalto e a torre com outra torre), mesmo enquadramento das
  capturas "antes". Materiais ToonLit trocados só em memória e devolvidos antes de cada carga de cena (o jogo recusa partir
  com o chão fora do ToonLit). O editor grava `_VinylHero` nos `.mat` ao sair: depois das capturas, `git checkout --
  Assets/Claybreak/Content`. Torres do mundo: só normais suavizadas (< 45°), sem remodelar (RT-6v3.5). O pós colore também a
  UI nas telas (canvas em `ScreenSpaceCamera` só na captura; no jogo a UI é overlay e não passa pelo pós).
- **T-RT6v3.2-6 — Torre "fábrica de brinquedo" procedural.** `ToyFactoryTowerSketch`: tambor com borda de engrenagem,
  tambor parafusado, engrenagem frontal, duas molas, cúpula e chave de corda, por torno e hélice com normais suaves; cores
  pelos pesos de estrutura da paleta do mundo (como as torres de hoje); 13.920 triângulos (faixa do chefe v3: 8–15 mil).
  Mora no assembly de testes (só as capturas a constroem): o validador recusa criar objetos em código de runtime (2.2.1).
- **T-RT6v3.2-7 — Ensaio no OPPO.** `TOONLAB_VINYL="0 1 2 3" Tools/rt6t-toonlab-gate.sh <apk> 300 0 v3`: 300 unidades na
  ToonLab, MSAA/HDR do projeto, cada visual (0 = ToonLit com o Bibopzi suavizado, 1–3 = A–C) com pós desligado e ligado,
  nas rotas Vulkan (buffer) e GLES (blocos de 256), mais uma captura de tela do aparelho por visual.
- **T-RT6v3.2-8 — Mistura M com imagem própria.** O revisor (fable) recomendou misturar as direções; para a ficha não pedir
  escolha às cegas, a mistura virou a quarta entrada de `VinylDirection.All` (M: vinil da A no personagem, cenário fosco da
  B, contraste +14, brilho menor, bloom acima de 1,3), com as mesmas telas e o mesmo ensaio (`--ei vinyl 4`).

## 2026-11-25 — D36 respondida — imagem-alvo da direção visual v3 — usuário

- Ficha em `riscos-e-decisoes.md` (D36), imagens em `docs/art/v3/alvo/` (RT-6v3.2). O usuário não escolheu uma letra
  pura; respondeu com o que fica de cada opção e 6 diretrizes. Texto dele (2026-11-25), resumido fielmente:
  - **Personagem:** a A (vinil brilhante) é a melhor; a B piora ("mais lavado").
  - **Jogabilidade:** a C é a única em que a multidão salta da pista, mas o chão amarelado ficou sujo: **usar a lógica de
    contraste da C, não as cores**.
  - **Cenário:** as telas noturnas da fábrica (fundo azul escuro, torre branca, brilho ciano) são "de longe as mais atuais".
  - **Ícone:** A1, rosto em fundo saturado, corte mais fechado e olhos maiores; o ícone atual (print do jogo) é o mais fraco.
  - Diretrizes: (1) contraste de valor — multidão é a coisa mais saturada da tela, pista neutra bem mais clara ou mais escura
    que ela, inimigo em cor complementar (rosa contra azul/teal); (2) luz — principal quente, ambiente frio, contorno e sombra
    de contato (mancha redonda sob cada boneco), sugerindo shader matcap; (3) formas — normais suaves e cantos arredondados
    em tudo, pinheiros trocados por formas arredondadas de brinquedo; (4) personagem — olhos maiores legíveis a 40 px e uma
    **chave de corda girando nas costas** (a multidão é vista de costas); (5) animação procedural — estica/achata no pulo,
    antena balançando como mola, bonecos estourando em peças e confete, micro-pausa no impacto, tremida de câmera, números
    pulando nos portões; (6) profundidade — névoa colorida em vez de branca, céu em degradê, bloom leve e vinheta.
- Registro (leitura do maestro, a confirmar nos aceites agrupados): **1 = A** (vinil brilhante no personagem; o estouro da
  barriga é corrigido tecnicamente, sem baixar o vinil para a M); **contraste = regra da C** (vira regra medida no guia);
  **cenário = fábrica noturna** (céu azul escuro em degradê, estruturas claras, brilho ciano) como referência de clima, com
  variação por mundo nas cores de destaque [inferência]; **2 = fábrica** (revê a D28); **3 = ícone A1** ajustado (revê só a
  cláusula "ícone sem rosto" da D25; 13+ e "não destinado a crianças" seguem). Risco anotado: ícone com rosto e mundo de
  brinquedo aumentam a leitura infantil na Play (D25); a declaração de público é refeita com o visual novo na RT-6v3.11.
- Efeito: destrava K.v3a e RT-6v3.3 em diante. As diretrizes entram em `direcao-visual-v3.md` seção 10, que prevalece
  sobre o texto anterior onde divergirem. "Matcap" é sugestão técnica: a sessão decide pela medida no OPPO.

## 2026-11-26 — RT-6v3.9 som e música "brinquedo de corda" — técnicas do maestro (sessão da entrega)

- **Síntese própria, nada de terceiros nem IA** (D37 = C): `Tools/audio/stampeep_toy_audio.py` (catraca, mola, sino curto,
  estouro em peças + confete, chave de corda) sobre os blocos do `clay_siege_audio.py`. Papéis refeitos: `GateGood` (catraca +
  3 primeiras notas do motivo), `GateBad` (mola), `UnitLoss` (estouro em peças), `Coin`, `ButtonClick`, `ButtonBack`. Cues novos:
  `KeyWind` (ao começar a fase) e `NumberPop` (portão bom, com um pequeno silêncio inicial para cair depois do `GateGood`).
- **Motivo de 4 notas** = graus 1-5-3-8 (maior ou menor conforme o mundo), tocado a cada 2 compassos no líder de cada mundo e no
  começo das duas frases do menu. Mundos: 1 dó maior 124 BPM (sino), 2 lá menor 132 (pluck), 3 fá maior 112 com balanço (metal),
  4 ré menor 140 (onda quadrada). `RunLoop` continua sendo o papel de música do kit (mundo 1); os outros três são clipes do jogo.
- **Música por mundo sem mexer no kit** (regra do projeto): o kit só tem `menuMusic`/`runMusic` no `ThemeAudio` e toca o que o
  tema segura quando a fase começa. `ClaybreakTheme.worldRunMusic` guarda os 4 laços e `SelectWorldMusic(mundo)` grava o campo
  `runMusic` do `ThemeAudio` por reflexão antes de `Enter(Run)`. É paliativo; o validador falha se o campo sumir do kit.
  **Pendência K:** o kit deve expor `ThemeAudio.RunMusicOverride` (ou setter); trocar quando houver entrega K.
- **Métricas no validador** (`StyleFacts.WavMetrics`, `StyleGuideValidation.CheckSounds`, classe `Sound` agora `v3`): pico,
  volume aproximado (RMS em dBFS dos trechos acima de -40 dBFS; mesma conta de `Tools/audio/audio_metrics.py`) e duração por
  clipe, com janelas por tipo (toque, efeito, aviso contínuo, fanfarra/queda, música) em `StyleGuideContent`. Clipe fora da
  lista de `audio-licenses.md` ou fora da janela reprova. O aviso do projétil tem alvo próprio (-7 ± 3): é um assobio contínuo.
- **O modelo não ouve:** a escuta é do usuário (aceite agrupado 3). Página `docs/audio/v3/escuta.html` com antes/depois e
  métricas; "antes" em `docs/audio/v3/antes/` (só os clipes que mudaram).

## 2026-11-26 — K.v3a (studiokit): shader irmão de vinil — técnicas do maestro (sessão da entrega)

Feita no `studiokit` 0.15.0 (tag `v0.15.0`); registro completo lá, decisão **T43** em `../studiokit/docs/decisoes.md`.
Este jogo ainda não usa o shader (os materiais passam a ele na RT-6v3.3).

- **T-Kv3a-1 — Irmão do ToonLit no kit:** `StudioKit/ToonVinyl` com as mesmas propriedades, palavras-chave e dados de
  instância do `ToonLit` (troca de shader num material sem mudar dono nem rota); `ToonLit` e `ToonInstanceData` intactos.
  Substitui o `Claybreak/VinylLab` do laboratório quando a RT-6v3.3 migrar os materiais (o laboratório fica como estava).
- **T-Kv3a-2 — Luz e perfis como dado do kit:** `ToonVinylLook` (rampa suave, sombra tingida, luz principal **quente**,
  ambiente de dois tons **frio**, borda, ombro de tom, pico do brilho; padrões = direção A da RT-6v3.2 com a luz da D36) e
  `ToonVinylSurface` com os perfis do guia (vinil, fosco, portão translúcido, inimigo com borda de ameaça, efeito/UI). O
  `StyleGuide` do jogo guarda as cópias dele e grava com `ApplyTo`; a sombra de contato é o `BlobShadowInstanced`.
- **T-Kv3a-3 — Barriga da A sem estouro e com o vinil:** ombro suave no difuso (joelho 0,78, matiz mantido) e brilho/borda
  que misturam até uma cor limitada (pico 1,1 × luz) em vez de somar. No teste com GPU a barriga creme não tem branco puro
  e guarda o sombreado (o `ToonLit` vira mancha branca); o miolo do brilho ainda passa de 1 e pode pegar bloom com limiar
  logo acima de 1. Atenção na RT-6v3.3: o pós da A (contraste +14, saturação +22) pode reabrir o estouro; conferir na
  captura.
- **T-Kv3a-4 — Matcap (sugestão do usuário na D36) medido e descartado:** no OPPO, 300 × 1.920 triângulos, 60 fps firmes,
  GPU p95 Vulkan: `ToonLit` 4,9–5,4 ms, vinil com luz 5,9–6,3, matcap 5,2–5,6; GLES lê ~15 ms em quase tudo (leitura
  do medidor, quadro firme). O matcap economiza ~0,7 ms mas prende a luz a uma câmera e a um sol (rebake por mundo, recuo
  da câmera e assalto) e perde brilho por material; os dois cabem no teto de 11 ms → **luz**. Capturas do aparelho e dos
  testes em `../studiokit/docs/kv3a/`.

## 2026-11-26 — RT-6v3.3: vinil, luz, céu, névoa e pós por mundo; contraste D36 medido — técnicas do maestro (sessão da entrega)

Ainda com as malhas de hoje. O visual entra no aceite agrupado 1 (depois da RT-6v3.4b); nada aqui exige o usuário.

- **T-RT6v3.3-1 — Estado de superfície separado do de forma.** `ClassStyle.surface` (novo) ao lado de `status`: uma classe
  pode ser `v3` na superfície (materiais em perfil v3, paleta nos três níveis, luz e pós do guia) com as malhas antigas.
  Superfície `v3`: Unit, Leader, Enemy, Tower, Boss, Obstacle, Floor, Scenery; Gate (6v3.6), Effect (6v3.8) e Screen (6v3.10)
  seguem legado; Sound já era v3. As regras de malha (faixa de triângulos, chanfro) continuam presas a `status`.
- **T-RT6v3.3-2 — Materiais pelo guia, numa passada só.** Perfis v3 `vinyl` (multidão, coroa), `matte-plastic` (chão, trilhos,
  cenário, postes e caixas dos portões), `structure` (torres e chefes, fosco claro), `enemy` (defesas e obstáculos, borda
  quente de ameaça) com a `ToonVinylSurface` do kit, mais `sky`, `track`, `contact-shadow` e `unlit-overlay` para os shaders
  que não são vinil. `StyleGuideContent.ApplySurfaces` (último passo do construtor de cena) troca para `StudioKit/ToonVinyl`
  todo material cujo perfil é vinil e grava a superfície; **emissão e fração de névoa ficam como a arte de cada material
  definiu** (brilhos das torres, luz da coroa, névoa menor das estruturas), a superfície traz brilho, realce, borda,
  escurecer e mistura. 34 materiais migrados. O validador confere que cada material vinil guarda a superfície do perfil.
- **T-RT6v3.3-3 — Luz, pós e névoa por mundo como assets do guia.** `WorldStyle` guarda `WorldLight` (valores de um
  `ToonVinylLook` do kit), `WorldPost` e a faixa da névoa; `StyleGuideContent` grava `Style/Light<Mundo>.asset` e
  `Style/Post<Mundo>.asset`. A cena tem um `ToonVinylLookApplier` no sol e um `Volume` global (`WorldPost`) dentro do cenário;
  `WorldScenery.Apply` aplica a luz e troca o `sharedProfile` (asset compartilhado, nunca editado em jogo) por mundo; a câmera
  do jogo liga o pós. Luz (D36): principal quente (1, 0,91, 0,78) × 1,05, ambiente frio de dois tons × 0,7, sombra
  (0,84, 0,83, 0,92), borda na cor do brilho do mundo, ombro 0,78, pico 1,1. Pós: sem tonemapping (T-RT6v3.2-3), contraste e
  saturação +10, vinheta 0,22 azul-marinho, bloom 0,4 acima de 1,0 (só o miolo do brilho e a borda do vinil passam de 1).
- **T-RT6v3.3-4 — Névoa de volta, colorida.** A D36 ("névoa colorida, não branca") revê a RT-6t.13: a névoa linear da paleta
  volta a valer, 40–180 m, na cor do horizonte de cada mundo (= `skyBottom`, o chão distante se funde ao céu); o validador recusa névoa clara e sem croma. O
  `PropWrapGuard` continua (os objetos entram no plano de corte, agora quase todo coberto pela névoa).
- **T-RT6v3.3-5 — Paletas "fábrica noturna" pela regra de contraste.** Os 4 mundos ganham céu azul-escuro em degradê, chão
  petróleo/ardósia, estruturas claras e um brilho de destaque por mundo (ciano, âmbar, menta, ciano-gelo). Multidão:
  rosa-choque, laranja, violeta e lima (croma 81–108); pista neutra (croma ≤ 15), clara nos mundos 1–3 e escura no 4 (lima
  claro); defesas no lado oposto do círculo de matiz (≥ 120°): petróleo-escuro, cobalto, âmbar-escuro, roxo. Nomes dos assets de
  paleta mantidos (ids estáveis).
- **T-RT6v3.3-6 — Regra de contraste da D36 medida.** `ContrastRule` no guia, conferida em dois lugares: **na paleta** (antes
  do pós: croma da multidão ≥ 5 acima de toda outra cor desenhada do mundo, pista com croma ≤ 15, |ΔL*| multidão × pista ≥
  30, defesas a ≥ 115° de matiz) e **na captura** (depois da luz e do pós, nos 4 mundos: multidão com o maior croma médio na
  tela, |ΔL*| ≥ 20, defesas a ≥ 90°, números dos portões ≥ 3:1 entre preenchimento e contorno, toda skin a ΔE ≥ 20 da pista).
  A medida: `ContrastProbe` congela o tempo, põe cada papel numa camada própria e desenha cada uma sozinha sobre preto e
  sobre branco sem pós (o pixel do papel é igual nos dois fundos e igual à imagem completa, sem nada na frente); cor média,
  L* médio e croma médio por pixel na imagem com pós. Os desenhos instanciados do kit guardam a camada ao criar o desenho:
  a sonda força a outra rota por um quadro e solta, para recriá-los na camada nova (sem mudar o kit). Grava
  `docs/art/v3/contraste.json` com a impressão digital do visual (`StyleGuide.LookFingerprint`); o validador recusa medida
  ausente ou de outro visual. Novo passo `style` no `rt4-check`, antes do `validate`.
- **T-RT6v3.3-7 — "Inimigo" da regra de matiz = defesas.** Os obstáculos têm corpo na cor de defesa, mas detalhes de cor fixa
  (cabo de madeira, faixa vermelha de perigo, aço) que puxavam o matiz médio para perto da multidão (18° no mundo 1): viram
  papel próprio (`obstacle`, só croma). Os detalhes fixos passam à paleta na RT-6v3.6 (anotado lá).
- **T-RT6v3.3-8 — Revisão: nada de brilho no chão, UI fora do filtro, números legíveis.** Perfis do chão e do cenário com
  brilho no topo 0 (regra do validador para Floor e Scenery). A UI do jogo é sobreposição de tela (o validador recusa outro
  modo); as capturas desenham a UI com câmera própria sem pós, sobre preto e sobre branco, e a compõem sobre a imagem com
  pós, como no celular. Contornos dos números dos portões mais escuros e mais grossos (0,28 → 0,40), medidos.
- **T-RT6v3.3-9 — Camada de nuvens adiada para a RT-6v3.7.** A seção 10 (que prevalece) pede céu em degradê; o shader de
  céu é do kit e nuvens pedem entrega K ou shader do jogo. Fica com o cenário e o céu (6v3.7).
- **T-RT6v3.3-10 — Crítica independente (fable).** Volta 1: tela inicial lavada (erro da composição da captura, corrigido),
  números sem medida (corrigido), estruturas e barriga acinzentadas (sombra e ambiente mais claros), defesa do mundo 3
  saturada demais (âmbar mais escuro), pista e chão do mundo 4 fundidos (chão petróleo mais claro, pista mais escura), bloom
  que nada alcançava (limiar 1,0), névoa até 180 m. Fora do escopo, anotado: unidades morrendo marrons iguais em todos os
  mundos (6v3.8), madeira da torre do mundo 3 (6v3.5), cores fixas dos obstáculos (6v3.6), horizonte do céu (6v3.7).
  Volta 2 (veredito do revisor: "sim, pode seguir"): céu mais claro com degradê maior (mundo 1 `#233764` → `#3a5a79`, os outros
  na mesma luminância com o matiz do mundo) e névoa na cor do horizonte; contorno dos números 0,40 em tons quase pretos; sombra
  (0,84, 0,83, 0,92) para os brancos não lerem lilás; pista do mundo 1 mais neutra; defesa do mundo 1 em petróleo-escuro
  (`#0d5a55`, depois de `#0e4f63` virar azul-violeta na tela, 80° da multidão). **Bloom:** o limiar 1,0 só pega o miolo do
  brilho do vinil; emissão HDR nas janelas e lanternas pede emissão acima de 1 no shader do kit (hoje 0–1) — anotado para a
  K.v3b/RT-6v3.5, sem mudar o kit aqui.
- **T-RT6v3.3-11 — Gate 3× no OPPO (feito depois do commit da entrega, com o celular reconectado).** Assalto do mundo 4 com
  o chefe e 300 em voo, APK de medição de `c483067`: Vulkan GPU p95 4,2–4,6 ms (RT-6t.17: ≤ 4,3; o vinil, a névoa e o pós
  custam ~0,3 ms aqui), GLES em blocos 7,8–8,4 ms; CPU principal ≤ 5,2 ms; 62,5 fps e quadro p95 16 ms nas duas rotas. Dentro
  do teto (11 ms) sem repetição: nada a cortar (o bloom fica).

## 2026-11-26 — K.v3b e K.v3c (studiokit): layout animado, rosto e construtor liso — técnicas do maestro (sessão da entrega)

Feitas no `studiokit` 0.16.0 (tag `v0.16.0`) e 0.17.0 (tag `v0.17.0`); registro completo lá, decisões **T44** e **T45** em
`../studiokit/docs/decisoes.md`. Este jogo ainda não usa nada disso (entra na RT-6v3.4a/b/c).

- **T-Kv3b-1 — Opcional pelo material:** o layout segue a palavra-chave `STUDIOKIT_TOON_ANIMATED` do material do corpo; sem
  ela nada muda (64 bytes, `ToonLit` sem diff). A variante é `multi_compile_local` (sempre no build: ela decide o passo do
  buffer); o rosto é `shader_feature_local` (removido, só some o rosto).
- **T-Kv3b-2 — Um buffer de 80 bytes, não dois buffers:** um segundo `StructuredBuffer` no vértice pediria mais do aparelho
  do que a detecção de hoje confere; o kit junta instância e movimento por job Burst antes do envio. Nos blocos de 256 o
  movimento é uma propriedade instanciada a mais (8 KB no bloco de propriedades, dentro dos 16 KB do GLES 3).
- **T-Kv3b-3 — Atraso analítico de fase (sem estado):** a ponta marcada segue o quique `velocidade × atraso × peso`
  segundos atrasada e anda ao longo da curva pela diferença; reta com a unidade parada. Mãos contra o quique e abrindo pela
  quantidade da instância. A **chave de corda** da D36 usa o mesmo mecanismo: rotação em torno de eixo e pivô do material
  por `fase × voltas`, voltas inteiras por ciclo (sem salto). Fórmulas espelhadas em C# e testadas.
- **T-Kv3b-4 — Expressão por multidão:** `SwarmExpression` (célula e mãos dos vivos e dos que morrem), trocada pelo jogo nos
  eventos (tabela evento → expressão da 6v3.4b). Expressão por unidade (piscar desencontrado) fica para quando o jogo pedir.
- **T-Kv3b-5 — Custo medido:** no OPPO o animado custou ~0,2–0,6 ms de GPU a mais que o vinil padrão no Vulkan (10% mais
  triângulos, atlas e movimento), CPU sem diferença acima do ruído; o gate de verdade é o da RT-6v3.4a (300 Bibopzis no
  assalto do mundo 4).
- **T-Kv3c-1 — Construtor só por acréscimo:** UV/UV2 só entram na malha quando escritos; impressão digital das primitivas
  gravada antes da mudança e igual depois. Novos: torno com vinco, caixa arredondada, normais suaves por grupo, UV e marcas.
- **T-Kv3c-2 — Formas lisas da 6v3.4c:** as cinco formas da loja podem sair de `AddLathe` (perfis de revolução com
  `LatheProfiles`) e `AddRoundedBox`, soldadas com `SmoothNormals`; os detalhes por geometria seguem com as primitivas.
- **Achado fora do escopo (para a próxima sessão do jogo):** com a árvore limpa no `HEAD` (4ba1cb7), 34 materiais do jogo
  estão gravados em `StudioKit/ToonLit` e 4 testes do `StyleGuideTests` falham no EditMode puro; depois do passo `scene` do
  `rt4-check` (que os passa a `ToonVinyl` pelo `ApplySurfaces`) o EditMode passa inteiro (775/783, 8 ignorados). Os
  materiais regravados não foram commitados aqui (entrega do kit). Corrigir na RT-6v3.4a: commitar os materiais que o
  passo `scene` grava ou fazer o teste não depender dele.

## 2026-11-26 — RT-6v3.4a: Bibopzi detalhado, de multidão e reserva por Blender — técnicas do maestro (sessão da entrega)

Nada aqui exige o usuário; o visual do personagem entra no aceite agrupado 1 (depois da RT-6v3.4b).

- **T-RT6v3.4a-1 — Materiais vinil: a causa e a correção (achado da K.v3b).** O `HEAD` tinha os 34 materiais do jogo em
  `ToonLit` porque os construtores de arte (`ArtPalette`, `GateArt`, `LeaderArt`, `ObstacleArt`, `SceneryArt`,
  `ToonLabBuilder`) regravam `ToonLit` sempre que rodavam fora do construtor de cena — o passo `capture` do `rt4-check` e
  testes de arte — depois de o `scene` os passar a `ToonVinyl`; a validação da RT-6v3.3 rodou antes do `capture`, e o commit
  levou o estado de depois. Agora `StyleGuideContent.KeepVinyl` mantém o irmão vinil quando um construtor pede `ToonLit`
  (mesmas propriedades); os 34 `.mat` vinil entram no repositório; conferido: depois de `scene` + `capture` os `.mat`
  continuam vinil, e o EditMode passa sem passos prévios. Teste novo `TheArtBuildersKeepTheVinylMaterials`. Aprendizado do
  perfil corrigido (reverter só as cenas, nunca os `.mat`).
- **T-RT6v3.4a-2 — Dados simples, não FBX.** `Tools/blender/bibopzi.py` + `simple_mesh.py` (Blender 5.3 fixo, `blender -b`)
  gravam `Tools/blender/out/bibopzi_{detail,crowd,reserve}.json` (formato `jungledegree.simple-mesh/1`: posições, normais, UV,
  UV2, índice de paleta com a cor linear e o sRGB da folha, índices; referencial do Unity, enrolamento invertido pela
  reflexão). `SimpleMeshData` (Editor) lê o JSON e monta a malha; `UnitShapeAssets` grava os `.asset` no passo `scene`. O
  validador confere o hash SHA-256 dos scripts guardado no JSON (script mudado sem rodar o Blender reprova) e que o `.asset` é
  o JSON. A validação não precisa do Blender instalado.
- **T-RT6v3.4a-3 — Determinismo.** O bmesh muda a ordem das faces e o `recalc_face_normals` orienta diferente entre rodadas: o
  script canoniza a malha (faces por peça e posição, cada uma começando no menor canto, cantos colapsados descartados) e
  orienta as faces ele mesmo; `Tools/blender/run.sh` roda duas vezes e recusa bytes diferentes.
- **T-RT6v3.4a-4 — Três níveis da mesma receita.** Detalhado 4.990 tri (líder), multidão 1.160 (as 300 unidades; asset
  `Bibopzi`, mesmo GUID da receita da RT-6t.22, o catálogo e os saves não mudam), reserva 546 (`BibopziReserve`, ~500
  suavizado). Mesma altura da cabeça (0,624 m: assento da coroa igual). A receita C# antiga e a variante sem olhos saíram (D25
  A ficou com olhos; a reserva agora é um nível). Ferramenta de prévia sem Unity: `Tools/blender/preview.py`.
- **T-RT6v3.4a-5 — Marcos (D3 + D36) nos três níveis, testados.** Mola em espiral com bola, engrenagem na têmpora direita
  dele (virada para fora como orelha, aparece de costas), barriga creme, mãos soltas, pés, olhos maiores (branco ~0,10 m, era
  0,08; pupila em losango; brilho no detalhado), sorriso (detalhado e multidão) e a **chave de corda nas costas**: eixo e laço
  em borboleta virado para trás, a 60% da altura do corpo (de costas, que é como a câmera da corrida vê a multidão, a chave lê
  como hélice). Rosto e barriga são **decalques conformes** (cúpulas assentadas na superfície, sem metade escondida): mais
  baratos e sem disputa de profundidade. `BibopziHasItsLandmarks` roda nos três níveis a partir do JSON.
- **T-RT6v3.4a-6 — UV2 para o layout animado do kit.** x peso da mola (0 na cabeça → 1 na ponta, crescente com a altura), y
  lado da mão (+1 direita, −1 esquerda, como o shader abre as mãos), z chave (1; eixo +Z e pivô em `meta`, aceitos pelo
  `ToonVinylMotion`), w rosto 0 (o atlas é da 6v3.4b). UV0 = frente da cabeça projetada na caixa do rosto, para a 6v3.4b. A
  palavra-chave animada **não** é ligada aqui (escopo da 6v3.4b, que mede de novo se o custo mudar).
- **T-RT6v3.4a-7 — Orçamento por malha no guia.** Cada malha medida tem um nível (`MeshTier`): as do Blender respondem ao
  orçamento v3 da classe (multidão = Unit 800–1.200, detalhado = Leader 3.000–5.000) mesmo com a classe ainda legada (as
  outras 5 formas migram na 6v3.4c), e a reserva à faixa nova da classe (`reserveMinTriangles/MaxTriangles`, Unit 450–550).
  `UnitShapeRules` usa a faixa de cada entrada; um teste confere que as faixas do código são as do guia.
- **T-RT6v3.4a-8 — Aresta "viva" = aresta dura.** A regra de 60° do guia passa a medir só arestas com normais divididas (onde
  a luz mostra a quina); aresta com normal compartilhada é desenhada redonda. Malhas legadas (sombreado plano) medem igual a
  antes. Os três níveis são lisos (D36) e passam.
- **T-RT6v3.4a-9 — Líder veste o detalhado.** `CrowdShapeOption.leaderMesh` (opcional; só o Bibopzi tem, seção 3.1) e
  `CrowdLeader.UseShape(..., mesh)`; as outras formas seguem com a malha da multidão no líder. A tela `lider-perto` do guia
  mostra a malha do líder.
- **T-RT6v3.4a-10 — Crítica independente (fable): "pode seguir".** Marcos presentes nos três níveis; mais perto do alvo e da
  folha que antes. Aplicado: chave ~1,3× maior, mais afastada e mais alta; fio da mola 1,6× mais grosso e bola maior;
  engrenagem maior, mais grossa e mais para o lado (não tapa o olho, aparece de costas); degrau de ombro da folha (cabeça
  0,143 m de meia largura, transição mais curta); barriga do nível de multidão com 10 lados. Não aplicado: dentes vivos na
  engrenagem da multidão (pediria chanfro, ~100 tri a mais, fora do orçamento) — fica lisa, dentes legíveis de perto.
- **T-RT6v3.4a-11 — Gate 3× no OPPO: aprovado sem reserva.** Assalto do mundo 4 com o chefe e 300 Bibopzis de multidão em voo
  (a forma mais pesada à venda, que o nível de gate veste). Vulkan: GPU p95 4,9–5,4 ms no assalto (corrida 6,5), CPU principal
  ≤ 4,0 ms, 62,5 fps, quadro p95 16 ms, 0 quadros perdidos, PSS 296 MB. GLES em blocos: primeira rodada leu GPU 17–22 ms com
  60 fps firmes (leitura falsa do medidor, já registrada no perfil), repetida: GPU p95 7,4–8,4 ms (igual à RT-6v3.3), CPU
  ≤ 4,0 ms, 62,5 fps, PSS 313 MB. Medido com a malha de 1.150 tri; as correções da crítica levaram a 1.160 (+0,9%), sem nova medida (o OPPO
  bloqueou com senha; a GPU usa metade do teto de 11 ms, a diferença fica no ruído). O gate fica aprovado.

## 2026-11-26 — RT-6v3.4b: rosto (8 expressões) e animação do Bibopzi — técnicas do maestro (sessão da entrega)

Nada aqui exige decisão do usuário; o visual entra no **aceite agrupado 1** (luz e personagem), pedido sem parar a série.

- **T-RT6v3.4b-1 — Rosto só no atlas, não mais em geometria.** Olhos, sobrancelhas e boca saíram dos três níveis do Blender
  (o nariz de parafuso fica geometria); a frente do corpo, da base da caixa do rosto para cima, tem máscara UV2.w = 1 e UV0 =
  projeção na caixa `FACE_BOX` (−0,2..0,2 × −0,02..0,68 m, o corpo inteiro), vista de frente (u cresce para a direita de
  quem olha); a máscara vai em toda a metade da frente. Primeira tentativa (caixa só da cabeça, UV 0 fora dela) fez a boca
  "escorrer" no nível de multidão: triângulos na borda da máscara interpolavam a UV até (0,0). Com a projeção verdadeira em
  todo vértice do corpo, a borda só desbota a máscara onde o atlas é transparente. Triângulos: detalhado 4.990 → 4.382, multidão 1.160 → 1.028, reserva 546 → 502 (dentro das faixas do guia).
- **T-RT6v3.4b-2 — Atlas 512 × 512, 4 × 2 células de 128 × 256 px (não 256 × 256).** O detalhado aparece grande nas telas
  e no ícone; a célula cobre 0,4 × 0,7 m, ~330–370 px por metro nos dois eixos. Desenhado por `Tools/art/bibopzi_faces.py` (numpy + Pillow, mesmos bytes a cada
  rodada, hash do script no PNG, conferido pelo validador), traço mínimo de 7,7 px (2,4 px a 40 px), margem vazia de 8% por
  célula (o shader pula 6%). Importado com mipmaps, clamp, trilinear, sRGB, alfa como transparência; ASTC 4×4 no Android
  (256 KB). Ordem: neutro, feliz, susto, esforço, vitória, derrota, piscar, "ui!". O rosto nunca pega a skin (a cor vem do
  atlas onde o alfa é 1; fora dele a pele tingida aparece).
- **T-RT6v3.4b-3 — Legível a 40 px, medido.** Teste `EveryPairOfFacesStillDiffersAt40Pixels`: cada célula reduzida a 40 px
  (40 × 80, a célula inteira) sobre o rosa do corpo tem traços escuros e cada par de expressões difere em > 2,5% dos pixels
  (menor par medido: feliz × piscar, 4,5%; a célula inclui o corpo, então a fração do rosto é metade da área).
- **T-RT6v3.4b-4 — Tabela evento → expressão no guia (dado).** `StyleGuide.Faces` (`FaceRules`, escrita por
  `StyleGuideContent.Faces()`, listada no `checklist.md`): base (fica) corrida = neutro, assalto = esforço, vitória e derrota;
  reações com duração e prioridade: portão bom = feliz 0,9 s (p2, mãos 0,55), portão ruim = susto 0,8 s (p3, mãos 1),
  obstáculo = susto 0,6 s (p3), piscar 0,13 s a cada 3,4 s só no neutro (p1); voando = "ui!", jogados fora = "ui!". Validador:
  um evento por linha, toda célula usada, bases com 0 s. `FaceDirector` (puro, testado) aplica prioridade e duração;
  `CrowdFace` escreve na multidão, nos que voam, nas mortes dos obstáculos e o líder lê a da multidão.
- **T-RT6v3.4b-5 — Amassar no pouso e esticar na subida = acréscimo no kit (K.v3d, studiokit 0.18.0).** O quique do kit só
  tinha `sy = base + amount · h` (linear na altura). Novo `SwarmMotion.ScaleY`: menos `LandSquash · (1 − u/0,2)²` logo depois
  do pouso e mais `RiseStretch · cos(πu)` na subida, volume mantido (`sx = sz = 1/√sy`), mínimo 0,35; com os dois em 0 é
  exatamente a fórmula antiga (Wild Pack e match-3 iguais). Bibopzi: 12% e 10%.
- **T-RT6v3.4b-6 — Mola, mãos e chave pelo layout animado da K.v3b.** `BibopziFaceArt.Motion`: ponta da mola 7 cm para baixo
  e 9 cm para trás, 0,08 s de atraso; mãos balançam 2,5 cm e abrem 9 cm para fora e 10 cm para cima; chave 1 volta por dois
  pulos em torno do eixo da haste (pivô dos dados do Blender). Material da multidão e o da sombra com o layout animado; o
  líder manda o vetor de movimento dele (mesma fase do quique dele). Formas sem marcas ganham UV0/UV2 zerados explícitos
  (nada se mexe, sem rosto) em vez de depender do padrão do aparelho para canal ausente.
- **T-RT6v3.4b-7 — O detalhado com o mesmo rosto nas telas.** A figura da loja do Bibopzi passa a ser desenhada do nível
  detalhado com a célula neutra do atlas (o rasterizador do editor amostra o atlas pela máscara e UV, como o shader).
- **T-RT6v3.4b-8 — Crítica independente (fable, agente em outra sessão): "pode seguir" com 4 correções obrigatórias,
  aplicadas.** (1) Chave: era laranja como mãos e mola e lia como mais uma bola → asas 1,4× mais largas e chatas e cor
  própria. A sugestão era creme/amarelo-claro; medido, o amarelo-claro clareou a multidão e reprovou a regra de contraste
  da D36 (pista × multidão 16–17 L*, mínimo 20; inimigos 89° de matiz, mínimo 90°). Escolhido **aço escuro `#2E3E55`**:
  contrasta com o laranja e o rosa, escurece a multidão contra a pista clara e a regra passa. (2) Coroa do líder cobria
  as sobrancelhas e, inclinada na vitória, os olhos → assento da coroa do Bibopzi 6 cm acima do topo da cabeça
  (`WorldContent.BibopziCrownSeat`). (3) Rosto ~3 cm mais baixo e mais ao centro, longe da engrenagem (o nariz de parafuso
  desceu junto, `NOSE_T`). (4) Derrota redesenhada (brancos maiores sob pálpebra grossa, boca triste 1,5× mais larga e
  grossa). Opcionais aplicadas: esforço com sobrancelhas mais grossas e íngremes, vitória com estrelas 2× e boca mais larga,
  boca do susto 1,5× mais grossa, mola e mãos mais amplas. Não aplicada: saturação da figura da loja (o rasterizador do
  editor tem três faixas de luz, sem o vinil; fica para a RT-6v3.10, telas). Notado pela crítica e fica para o aceite: na
  câmera da corrida (alta, de costas) as trocas de rosto quase não se veem — o rosto é para o líder e as telas; de costas
  quem lê é a chave e a mola.
- **T-RT6v3.4b-9 — Gate 3× no OPPO: aprovado sem reserva.** O aparelho ficou bloqueado com senha durante a sessão e foi
  liberado no fim (aviso do maestro). Assalto do mundo 4 com o chefe e 300 Bibopzis de multidão em voo, agora com o layout
  animado (80 bytes, rosto, mola, mãos, chave). Vulkan: GPU p95 4,7–6,4 ms (6,4 na janela da corrida), CPU principal
  ≤ 3,9 ms, 62,4 fps, 0 quadros perdidos, PSS 320 MB. GLES em blocos: GPU p95 7,2–7,9 ms, CPU ≤ 3,8 ms, 62,5 fps, PSS
  309 MB. Igual à RT-6v3.4a dentro do ruído (o layout animado custa o que a K.v3b mediu e a malha tem 11% menos
  triângulos). Também fica medido o APK final da 6v3.4a (o Bibopzi daquela entrega mudou só no rosto e na chave).

## 2026-11-29 — D38 — Momentos de anúncio premiado (usuário)

**Decidido: C — manter como está.** O anúncio premiado continua em 2 momentos (dobrar moedas no resultado; continuar
1× por fase após derrota na torre), o intersticial segue pronto e desligado (D6). Opções apresentadas: A (seis momentos
já), B (ampliar e ligar o intersticial com limite), C (manter), E (em etapas: baú fixo e presente em dobro na 1ª turma,
reforço e skin na 2ª), recomendação do maestro E, segunda opinião (fable) a favor de etapas. O usuário escolheu não mudar
nada e confirmou a D6. Reabrir só com dados do soft launch (evento `rewarded_ad` oferecido/aceito/ganho).

## 2026-11-29 — T-ANUNCIO-1..3 — Oferta de continuar não aparecia no OPPO — técnica (sessão anuncio-derrota)

Relato do usuário (APK do aceite agrupado 1, RT-6v3.4b): ao perder a fase, a oferta de continuar com anúncio não
aparece. Diagnóstico no OPPO (logcat): o consentimento passa, o SDK inicia, mas o premiado falha ao carregar com
**"Account not approved yet"** (erro 3): o APK de jogo levava os IDs reais do AdMob (D35) e o app novo ainda está em
revisão no AdMob. Sem anúncio carregado o jogo, de propósito, não oferece (T-RT7-3: nunca oferecer o que não toca) e vai
direto à tela de derrota com RETRY a um toque (GDD 3). Com os IDs de teste do Google (APK de medição) o mesmo aparelho
carrega o premiado na hora. Causa externa: some quando o AdMob aprovar o app. Também visto: o hash de aparelho de teste
do OPPO mudou com o pacote novo (`4DA8...`, o kit só conhece o do Wild Pack), então nem o registro de teste salvava.

- **T-ANUNCIO-1 — APK é jogador de teste: IDs de teste do Google; só o AAB leva os IDs reais.** `ClaybreakBuild`:
  `UsesProductionAds(measure, bundle, productionAdsInApk)`; APK de jogo sem `-claybreakProductionAds` sai com o app e a
  unidade de teste do Google (os valores já commitados), então o anúncio carrega no aparelho também durante a revisão do
  AdMob e nenhum anúncio real é servido nos aparelhos do estúdio (tráfego inválido). O AAB (Play) segue sempre com os
  IDs reais de `_privado` (D35 intacta). `-claybreakProductionAds` existe para conferir a configuração real num APK.
  Teste: `AdMobIdsTests.OnlyThePlayBundleCarriesTheStudioIdsByDefault`.
- **T-ANUNCIO-2 — O log diz por que não houve oferta.** `ClaybreakFlow.ContinueSkipReason`: uma linha
  `[Claybreak] Continue not offered: <motivo>` (nível de medição/laboratório, desligado, já usado, exército na linha
  abaixo do mínimo, sem premiado carregado). Só na derrota da torre (uma vez por fase).
- **T-ANUNCIO-3 — Comportamento sem anúncio pronto: fica como está.** Sem premiado carregado não há oferta e a derrota
  vem direto, com RETRY a um toque (GDD 3: no máximo 2 toques até tentar de novo). Mostrar uma oferta que pode falhar
  promete o que não se entrega; um "carregando" seguraria o jogador na derrota. A derrota na corrida (exército zerado em
  portão ou obstáculo) não oferece continuar por desenho (T-RT7-3, D38 = C mantém os dois momentos). Nada de produto
  novo: sem ficha.
- **Para o kit (entrega studiokit, fora desta sessão):** o `RewardedAdService` não tenta carregar de novo depois de uma
  falha de carga (fica em `Failed` até alguém pedir para mostrar, e o jogo só pede com anúncio pronto): em produção, uma
  falta de anúncio ou queda de rede no início deixa a sessão inteira sem oferta. Precisa de nova tentativa com espera
  crescente. E o hash de aparelho de teste deveria vir do jogo (o do OPPO muda por pacote).

## 2026-11-29 — T-UNIVERSO-1..4 — Líder sem coroa: maior e com contorno — técnicas do maestro (sessão universo-bibopzi)

Pedido do usuário (2026-11-29): "ao invés do player ter uma coroa, talvez só por ele ser maior, talvez ter um contorno
diferente, já seja diferenciação o suficiente para não se confundir com a manada". A direção é dele; a técnica é nossa.

- **T-UNIVERSO-1 — Contorno por casca invertida, no espaço da tela.** O líder é desenhado mais uma vez com uma cópia da
  própria malha, empurrada para fora ao longo das normais, só as faces de trás, numa cor chapada sem luz (shader local
  `Claybreak/LeaderOutline`). A espessura é uma fração da altura da tela (`LeaderArt.OutlineWidth` = 0,003: ~7 px no OPPO),
  então lê igual perto e longe e em qualquer resolução. Lê a mesma instância e o mesmo vetor de movimento do corpo
  (mola, mãos e chave se mexem junto) pelas duas rotas do kit (buffer e blocos de 256). Custo: 1 desenho instanciado de
  1 instância (~4,4 mil triângulos), sem textura nem luz. Descartadas: pós-processo de borda (passa por toda a tela, caro
  no Mali), luz de borda no shader do corpo (some no vinil já brilhante) e anel no chão (escondido pela multidão atrás).
  O shader fica no jogo (como o `VinylLab`), incluindo o `ToonInstanceData.hlsl`/`ToonVinylMotion.hlsl` do kit; vira
  entrega do kit se outro jogo precisar.
- **T-UNIVERSO-2 — Cópia da malha com normais suavizadas, gerada no editor.** `LeaderArt.OutlineMesh`: mesma posição,
  triângulos e marcas de movimento (UV2), uma normal por posição (soma das normais das faces, ponderada pelo ângulo do canto), para a
  casca não rachar numa aresta viva. Uma cópia `<forma>Outline` por forma da loja (`CrowdShapeOption.leaderOutline`), que
  responde à classe e ao orçamento da malha que copia no guia de estilo. Nada é criado em jogo (regra 2.2.1).
- **T-UNIVERSO-3 — Cor do contorno: dourado próprio do líder, ciano quando a multidão é amarelada.** O destaque do mundo
  (a cor da coroa) é rosa no mundo 1, a mesma família do corpo rosa da multidão: não destacaria. `CrowdLeader.OutlineColorFor`:
  dourado `#FFD140`, ou ciano claro quando a cor da multidão está a menos de 0,3 (distância sRGB ao quadrado) do dourado
  (mundos laranja e lima, skins CORAL e MANGO). Teste `TheOutlineStandsOutAgainstEveryCrowdColor` confere as 4 paletas e
  as 8 skins.
- **T-UNIVERSO-4 — Escala 1,6 → 1,9 e coroa removida.** Sem a coroa, o tamanho sozinho afasta o líder da primeira fila.
  Saem `LeaderCrown.asset`/`.mat`, o assento da coroa (`crownSeat`) do catálogo e das formas e a cor da coroa no fluxo
  (`RunCrowd.CrownLeader`). A coroa da UI (marca da fase de chefe no medidor) continua.
- **T-UNIVERSO-5 — Gate 3× no OPPO: aprovado.** APK de medição desta sessão (sem erro de shader no log). Assalto do mundo 4
  (chefe, 300 em voo, 12 projéteis): Vulkan GPU p95 5,3–6,9 ms, CPU principal ≤ 4,1 ms; GLES em blocos GPU p95 6,7–8,1 ms,
  CPU ≤ 3,6 ms; corrida do mundo 4 (300 e o líder): GPU p95 5,6–6,8 ms. Sempre 62,5 fps, 0 quadros perdidos, PSS 305–341 MB
  (RT-6v3.4b: 4,7–6,4 / 7,2–7,9 ms, 309–320 MB; o contorno ficou dentro do ruído). Validação na cópia isolada
  (`C:/projects/games/rvt-uvb`, a outra sessão escrevia no checkout): scene, style, validate, isolation, EditMode 806/806,
  PlayMode 28 passaram (as capturas ficam ignoradas sem pasta). Capturas: `docs/art/universo-bibopzi/lider-antes-depois.jpg`
  (e `-perto`), e no aparelho `lider-oppo-mango.jpg` (save com a skin MANGO: contorno ciano).

## 2026-11-29 — D39 — Skins da loja no universo do Bibopzi — DECIDIDO: B (usuário)

Ficha completa em `docs/riscos-e-decisoes.md` (seção 2, ficha D39), com as imagens `docs/art/universo-bibopzi/`
(renders do Bibopzi real no Blender: `Tools/art/bibopzi_skin_concepts.py` + `Tools/art/bibopzi_skin_sheet.py`).
Recomendação do maestro: B (pinturas + 3 acessórios, em etapas). Segunda opinião (fable): concorda com ressalva (etapas,
triângulos 1.028, custo de código e economia declarados; cortar ASTRO, DJ e BUILDER; trocar GALAXY, CHROME e LAVA), já
incorporada. Nada é modelado até a resposta.

**Resposta do usuário (2026-11-29, via maestro): "Concordo com o B".** A loja passa a vender só variações do Bibopzi:
SKINS vira 6 PINTURAS de vinil em 2 cores (MINT CHIP, BLUEPRINT, GRAPE, SORBET, BANANA, BUBBLE POP) + COR DO MUNDO grátis;
SHAPES vira ACESSÓRIOS (CHEF BOP, HELI BOP, FIREBOP; 300 · 1.000 · 1.600), combináveis. As formas antigas saem; o save migra
quem usava outra forma para o BIBOPZI e devolve as moedas gastas. Entra em etapas, com o gate 3× no OPPO.

## 2026-11-29 — D40 — Destaque das skins e do líder — PENDENTE (usuário)

Ficha completa em `docs/riscos-e-decisoes.md` (seção 2, ficha D40), com as imagens `docs/art/destaque-crowd/` (captura
real × recorte de câmera mais perto, montagem do merge e montagem da vitrine na vitória; refazer:
`python -X utf8 Tools/art/destaque_crowd.py`). Pedido do usuário: "como podemos dar mais destaque a eles, talvez aproximar
a camera, pensar em um conceito de merge na crowd [...] alguma outra ideia". Recomendação do maestro: A (líder cresce por
patamar, merge só na vitória, provador na loja, abertura curta 1x por sessão; merge na corrida e câmera mais perto
adiados). Segunda opinião (fable): concorda com A; trocou a câmera mais perto (sem folga em retrato sem mexer no kit)
pelo líder por patamar e sugeriu o merge só na vitória, já incorporado. Nenhum código de jogo foi mudado.

## 2026-11-29 — T-UNIVERSO-6..10 — Pinturas e acessórios do Bibopzi (D39 = B) — técnicas do maestro (sessão universo-bibopzi)

- **T-UNIVERSO-6 — Segunda cor das peças pelo kit (K.v3e, studiokit 0.19.0, decisão T47 de lá).** O `ToonVinyl` ganhou a
  palavra-chave opcional `STUDIOKIT_VINYL_ACCENT`: os vértices marcados em UV3.x tomam uma cor global (`ToonVinylAccent`),
  alfa 0 = cor própria. O `CrowdToon.mat` liga a palavra-chave (`BibopziFaceArt.Apply`, conferido pelo validador); o fluxo
  escreve a cor das peças da pintura vestida em `DressArmy` (multidão, líder e unidades em voo usam o mesmo material) e limpa
  na COR DO MUNDO. Sem layout novo nem desenho a mais. Descartadas: cor por instância (layout de 80 bytes cheio) e uma malha
  por pintura (pinturas × formas × níveis).
- **T-UNIVERSO-7 — Marca das peças nos dados do Blender.** A paleta dos dados simples ganhou `accent` (laranja: mola,
  engrenagem, mãos, pés; o boné do HELI BOP); `SimpleMeshData.ToMesh` escreve UV3.x = 1 nesses vértices; as receitas antigas
  ganham UV3 zerado (`UnitShapeAssets.WithMarks`). A chave de corda e a barriga ficam fixas.
- **T-UNIVERSO-8 — Acessórios no lugar da mola, nos três níveis.** `Tools/blender/bibopzi.py` gera `bibopzi_{chef,heli,fire}_
  {detail,crowd,reserve}.json` (multidão 1.144 / 1.084 / 1.096 triângulos, teto 1.200; líder 4.902 / 4.470 / 4.486). A hélice
  balança pelo peso da mola (UV2.x), sem giro (o eixo de giro é da chave). Vermelho do bombeiro `#D8392C` (longe do portão
  vermelho e do laranja). O contorno do líder (T-UNIVERSO-2) sai para cada acessório. Teste de silhueta da loja passa a medir a
  peça acima da cabeça (`EveryPairOfShapesHasADifferentHeadPiece`, ≥ 15% em largura, altura ou proporção).
- **T-UNIVERSO-9 — Save versão 7: as aparências antigas viram moedas.** `SaveMigration.RetireOldLooks`: cada skin (8) e
  forma (5) antiga possuída volta pelo preço antigo, uma vez cada (repetição na lista não paga duas vezes), sai das listas,
  e a vestida vira a padrão (COR DO MUNDO, BIBOPZI). Roda só para versões < 7 (um save 7 com ids antigos só os perde). O
  Pintinho que um save versão 4 ganhou de graça (D31 A) também é pago (o jogo só está em teste; regra simples). O validador
  recusa reusar um id aposentado. Fixture nova `v6-retired-looks` (1.310 + 1.950 = 3.260 moedas).
- **T-UNIVERSO-10 — Loja.** Abas PAINTS e HATS (os três acessórios são chapéus; "ACCESSORIES" não cabe na aba). A linha
  de pintura mostra o robô vestido (com o chapéu dele) na pintura; a de chapéu mostra o chapéu na pintura vestida: a figura
  tem uma terceira camada (peças, branca, tingida pela segunda cor; `ShapeFigures` + `ClaybreakListRow.figureParts`). MINT CHIP
  clareou de `#7fdcc0` para `#8fe3d6` (ΔE 15 → 25 do portão verde, aviso do validador). A captura de estilo mede o contraste
  D36 com a forma padrão (o gate veste o mais pesado, o chef, cujo chapéu branco baixava o croma medido da multidão).

**Resposta do usuário (2026-11-29, via maestro): A, com ajuste na fusão da vitória.** Palavras dele: "vamos com a A, mas
... usar os robos meio como numberblocks, ou seja um monte de 1, no fim eles se juntam pra criar um robo maior ... não
queria aquela animação tosca de toda crowd correndo pro mesmo ponto e isso vai 'inflando' o principal para uma versão
maior... queria que os robos se conectassem, como que para construir um megazord que pode sim ser uma personificação
robótica em tamanho maior do principal." Pergunta de esclarecimento (os robozinhos continuam visíveis depois de
encaixados?): "Os dois em sequência". Fica assim: (1) cada robozinho voa e se encaixa no seu lugar; o gigante aparece
feito de dezenas de pequenos Bibopzis empilhados como peças de montar (dá para ver que é a soma deles); (2) com um brilho,
vira o Bibopzi gigante liso, com a skin, que dança acima do cartão. "Numberblocks" é só referência de ideia (unidades que
se somam): nada da aparência, cores ou marca; tudo é Bibopzi. Implementação em 3 entregas: (1) líder por patamar +
montagem da vitória + derrota com o líder triste; (2) abertura curta; (3) provador da loja. Sem Instantiate/Destroy em
runtime; gate 3x no OPPO em cada entrega.
- **T-UNIVERSO-11 — Gate 3× no OPPO: aprovado (2026-11-29).** APK de medição do `main` em `295cf7a`; o nível do gate veste o
  mais pesado (CHEF BOP, 1.144 triângulos, e a pintura mais cara). Assalto do mundo 4 (chefe, 300 em voo, 12 projéteis):
  Vulkan GPU p95 5,3–6,6 ms, CPU principal ≤ 5,0 ms, PSS 302 MB; GLES em blocos GPU p95 6,7–8,2 ms, CPU ≤ 3,8 ms, PSS 333 MB;
  corrida do mundo 4: GPU p95 5,8–6,7 ms, PSS 319 MB. Sempre 62,5 fps, 0 quadros perdidos, sem erro de shader (antes, com o
  Bibopzi de 1.028: 5,3–6,9 / 6,7–8,1 / 5,6–6,8 ms; dentro do ruído). Uma rodada "GLES" caiu em Vulkan (linha `[ToonRoute]`)
  e foi repetida. APK do jogo do mesmo commit instalado no OPPO (IDs de teste, correção do anúncio de continuar `a7ad1f6`,
  líder novo, pinturas e chapéus) e o app fechado.
- **T-UNIVERSO-12 — Moedas por minuto 425 → 368 na tabela de economia: esperado, não é erro.** A média é das moedas sobre o
  tempo da sessão simulada até comprar tudo; com a loja mais barata (17.880 em vez de 24.680) ela termina na fase 62 em vez
  de 73, e as fases cortadas eram as voltas repetidas, as que mais pagam por minuto. O ganho por fase é o mesmo (as
  primeiras passadas de cada mundo dão as mesmas moedas: 1.663 / 2.607 / 3.703 / 5.008).

## 2026-11-30 — D40.1 entregue (líder por patamar, vitória montada com as peças, derrota) — técnicas decididas pelo maestro

- **T-D40-1 — Patamares do líder 1,9 / 2,25 / 2,6 (0, 25, 100 unidades).** 2,2/2,5 quase não apareciam na câmera da
  corrida; 2,6 é o teto que a segunda opinião indicou para não tapar portões.
- **T-D40-2 — As peças são as unidades reais.** Uma peça por sobrevivente (multidão na linha + unidades no ar, até 300);
  o gigante mede a raiz cúbica disso (3x–6x) e as peças crescem quando são poucas, para encher o mesmo ovo. O gigante
  liso é o próprio líder num palco (pintura, acessório e contorno de graça).
- **T-D40-3 — Gigante 10 m depois da linha, câmera do cartão 24 m atrás dele, a 2,7 m de altura, lente 60°.** Mais perto
  ou mais alto, o gigante não cabia inteiro acima do cartão no OPPO; mais longe, a câmera caía entre os portões da
  corrida. Teste garante as duas coisas nas 40 fases. Obstáculos da corrida e portas de faixa do assalto escondidos
  durante o show.
- **T-D40-4 — Cartão da vitória aos 2,5 s (antes 1,5 s)**, para a montagem terminar antes dele.
- Gate 3x no OPPO aprovado (vitória com 300 peças: Vulkan GPU p95 5,6–6,8 ms, GLES 7,3–8,0 ms; assalto do mundo 4:
  5,6–7,1 ms; 60 fps). Registro completo em `docs/d40-destaque.md`.

## 2026-11-30 — D40.2 e D40.3 entregues — técnicas decididas pelo maestro

- **T-D40-5 — Abertura de 1,5 s, pulável no toque** (depois de 0,2 s, para o toque do PLAY não pular), na primeira fase
  da sessão e na primeira depois de trocar a pintura ou o chapéu; câmera 4,2 m à frente do líder.
- **T-D40-6 — Provador: primeiro toque prova, segundo compra** (a ficha D40 aprovada diz "tocar numa pintura ou acessório
  mostra o líder girando com ela antes de comprar"); itens já comprados continuam com um toque. O cartão do provador
  ocupa o lugar do cartão de loadout nas abas PAINTS e HATS.
- Gates 3x no OPPO da D40.2 e D40.3: **passaram** em 2026-11-30 com o APK de medição gerado do `main` em `bfca2da`
  (assalto, corrida e vitória com 300 peças em Vulkan e GLES: GPU p95 ≤ 9,6 ms, CPU p95 ≤ 4,5 ms, 62,5 fps, 0 quadros
  perdidos, PSS ≤ 322 MB; registro em `docs/d40-destaque.md`).

## 2026-11-30 — D41 aberta: direção de arte "engraçado e alegre" (sessão direção-de-arte; pendente)

- Feedback do usuário depois de jogar o APK da D40 no OPPO: música macabra, o robô quica como bola, a dança da vitória
  é frenética e a arte é desagradável ("não jogaria mais que a primeira fase"). A mecânica agrada.
- Respostas do usuário (2026-11-30): sensação **engraçada/boba**; público **todas as idades** (a ficha redige: "para
  adolescentes e adultos, que criança também pode ver", por causa do risco de a Play considerar o app voltado a crianças);
  personagem robô ou bichinho, "o que ficar bonito"; referências de que gosta: Supercell, Nintendo/Animal Crossing, Pixar e
  runners casuais (só princípios, nada copiado).
- Diagnóstico: cenário noturno (céu marinho, árvores petróleo) com personagem fofo; músicas sintéticas sem escuta humana
  (mundos 2 e 4 em tom menor; o mundo 1 é maior, então o "macabro" deve vir do timbre ou de outra faixa); pulo em |seno| a
  ~2,5 quiques/s com achatamento de borracha; dança da vitória com giro de 4 Hz e balanço de 8 Hz (`beat = t·Frequency·π`
  em `CrowdLeader.cs`, fora do ritmo do pulo); mãos e pés marrons soltos na montagem parecendo sujeira.
- Ficha D41 em `riscos-e-decisoes.md` seção 2 (recomendação A, 5 entregas, cada uma com o aceite "jogaria a fase 2?";
  revoga GDD 2 e a mitigação do R8 se aprovada). Segunda opinião (fable): concorda com A, com ajustes já incorporados.

## 2026-11-30 — D41 = A (usuário): direção de arte "engraçado e alegre"

- **Decisão:** o Stampeep troca a "direção adulta/escura" herdada do Wild Pack por uma direção engraçada, boba e alegre,
  "para adolescentes e adultos, que criança também pode ver". Revoga a direção adulta do GDD seção 2 (reescrita) e
  atualiza o R8 (risco de "apelo a crianças" na Play: médio/alto; regras checadas antes da D41.3).
- **Entregas:** D41.1 movimento, D41.2 música, D41.3 personagem + cenário, D41.4 forma do andar no kit (só se precisar),
  D41.5 "quero jogar mais uma"; aceite de cada uma pelo usuário: "jogaria a fase 2?". Detalhe em `plano-de-entregas.md`.

## 2026-11-30 — D41.1 entregue (movimento) — técnicas decididas pelo maestro

- **T-D41-1 — Dança no ritmo do pulo.** `CrowdLeader.Compose`: `beat = t·Frequency` (antes `t·Frequency·π`, que dava giro de
  4 Hz e balanço de 8 Hz, fora do pulo). Agora giro e balanço andam juntos, um lado por pulo (~1 vez por segundo), cruzando o
  meio a cada pouso: giro 0,22 rad (antes 0,35) e balanço 0,1 rad (antes 0,18), constantes `DanceYaw`/`DanceRock`. Vale para a
  vitória (dança 1), a abertura (0,6) e o provador (0,3).
- **T-D41-2 — Pulo mais calmo (dados do jogo, sem mexer no kit).** `WorldContent.BibopziHop`: 8 → 6,5 rad/s (~2,5 → ~2 pulos
  por segundo), altura 0,24 → 0,12 m, achatamento 0,86–1,10 → 0,95–1,02, extra no pouso 12% → 4% e na subida 10% → 3%. A
  forma do pulo (|seno|) continua; trocá-la é a D41.4, no studiokit, se o usuário ainda vir uma bola.
- **T-D41-3 — Peças da vitória paradas.** Cada peça voa com o movimento congelado (fase π/6: mãos e pés no meio, sem bater),
  em vez de pular com 300 pares de mãos se mexendo. Observação honesta: as "bolinhas marrons" das capturas da D40 vêm
  sobretudo da pintura MINT CHIP (gotas de chocolate no corpo e peças marrons), que foi a usada nas capturas; a revisão das
  pinturas entra na D41.3.
- Validação no checkout (Unity fechado; a cena e as configurações reserializadas pelo build foram descartadas, só os 4
  arquivos da mudança entram): scene, validate, isolation, EditMode 827/827, PlayMode 33, APKs sem erro. Gate 3x no OPPO
  CPH2791 (APK de medição desta mudança): assalto mundo 4 Vulkan GPU p95 5,9–6,3 ms, CPU ≤ 3,2 ms, PSS 328 MB; corrida mundo 4
  GPU p95 6,2 ms, PSS 325 MB; vitória 300 peças Vulkan GPU p95 5,6–6,3 ms, PSS 327 MB; vitória GLES em blocos GPU p95
  7,2–9,7 ms (a última janela com o aparelho aquecido), CPU ≤ 8,1 ms, PSS 333 MB. Sempre 62,5 fps, 0 quadros perdidos.
  Os vídeos do modo de medição (`C:\temp\d41\video`) não servem de antes/depois para o usuário (texto de teste e pintura de
  teste); o aceite é ele jogar o APK do jogo, instalado no OPPO.

## 2026-11-30 — D41.2 preparada (música alegre) — técnicas decididas pelo maestro

- **T-D41-4 — Causas prováveis do "macabro" (o modelo não ouve; a página pede ao usuário):** sino com parciais inarmônicos
  (2,76×, 5,4×, 8,93×) dobrando a melodia do menu e o líder da corrida, com sala reverberante; arpejo da corrida com
  sétima menor sobre acordes maiores; só senos puros; a corda de abertura com tiques desacelerando.
- **T-D41-5 — Três opções por síntese própria** (`Tools/audio/d41_music_options.py`, determinístico, D37 = C): só timbres
  harmônicos, tom maior, pouco eco, motivo 1-5-3-8 mantido; todas no mesmo volume (-17 dBFS RMS da parte ativa, alvo das
  músicas do jogo; picos -2,8 / -4,8 / -7,5 dBFS) para a escolha não ser pelo volume. Conferido por números: afinação
  (picos em 130,8/261,6/659 Hz), sem NaN, emenda do laço sem salto. Nada entra no jogo antes da escolha; os arquivos
  ficam em `docs/audio/d41/` (fora de `Assets`, então o validador de licenças não os vê).

## 2026-11-30 — D41.2 decidida: manter a música atual (usuário)

- **Decisão do usuário:** "Deixe como está, prossiga pra próxima fase" — nenhuma das opções A/B/C entra; a música e os
  efeitos atuais ficam como estão. O jogo não muda. As três opções e a página de escuta ficam em `docs/audio/d41/` como
  reserva, fora de `Assets`. Segue a D41.3 (personagem + cenário).

## 2026-11-30 — D41.3 preparada (personagem + cenário) — técnicas decididas pelo maestro

- **T-D41-6 — Regras da Play antes do visual:** lidas as páginas de público-alvo (9867159) e de Famílias (9893335); o
  peso está no marketing da loja; resumo no R8. Nenhuma opção muda a classificação sozinha; B (rosa/pastel) é a que
  mais puxa para infantil.
- **T-D41-7 — Opções só de dados:** em vez de arte nova, as três opções trocam a paleta do mundo 1 (céu, névoa, chão,
  pista, árvores, pedras, torre), a cor do exército, a cor das peças (`ToonVinylAccent`) e a luz ambiente/sol, aplicadas
  no jogo real em PlayMode (`DaylightLookCaptureTests`, só roda com GPU e `-daylightCaptureDir`; sem a pasta é ignorado,
  então a contagem de PlayMode não muda de resultado). Luz de vinil e pós-processamento do mundo 1 ficaram os atuais.
  Quem for escolhido vira edição de `PaletteContent.cs` (e do validador de estilo, se o D36 "fábrica noturna" travar),
  com gate 3x no OPPO.

## 2026-11-30 — D41.3 decidida: A, parque de manhã (usuário)

- **Decisão do usuário:** "A, parque de manhã" — o mundo 1 vira dia (céu azul, grama verde, pinheiros verdes, exército
  rosa com peças amarelas); os mundos 2 a 4 ganham dias irmãos no mesmo espírito (escolha de arte do maestro).

## 2026-12-01 — D41.5 decidida: A, depois B, depois C (usuário)

- **Decisão do usuário:** "Quero a Letra A depois B depois C" — três entregas em sequência: D41.5a baú + "o que vem
  aí", D41.5b chefe engraçado (cuidando do R8), D41.5c novidade a cada fase (ficha se o conteúdo pedir escolha de
  produto). Gate 3x e instalação no OPPO ficam como aceite pendente acumulado enquanto o adb não vê o aparelho.

## 2026-12-01 — D41.3 feita: os quatro mundos de dia — técnicas decididas pelo maestro

- **T-D41-8 — Paletas de dia (`PaletteContent.cs`):** mundo 1 parque de manhã (céu azul, grama verde, pinheiros verdes,
  pista creme, exército rosa-choque com peças amarelas, defesas verde-petróleo); mundo 2 tarde de praia (céu turquesa,
  areia, exército laranja com peças azuis); mundo 3 pomar de doces (céu azul que vira rosa, chão menta, exército violeta
  com peças amarelas, defesas oliva-dourado); mundo 4 manhã no lago gelado (céu azul, chão azul de lago, pista escura,
  exército lima com peças rosa). As cores do exército de cada mundo são as de antes. As regras de contraste D36 continuam
  valendo e passam; precisaram de ajuste: a névoa clara do mundo 4 era "véu branco" e clareava a pista escura até o
  exército lima (8 de L* na tela), por isso o mundo 4 tem horizonte azul médio (#86b0d6) e pista mais escura; as defesas
  do mundo 3 viraram oliva-dourado (89° → acima de 90° na tela).
- **T-D41-9 — Peças do "WORLD COLOR" por mundo:** `WorldLook.parts` (dado do mundo, alfa 0 = cor própria) e
  `Progression.PartsColorIn/WorldPartsColor`; o fluxo, o provador e as fichas da loja usam a cor do mundo quando a pintura
  é a grátis. `PartsColor` antigo ficou igual (testes do save).
- **T-D41-10 — Pós mais leve:** vinheta 0,22 azul-marinho → 0,14 azul suave (era a noite).
- **Validação (2026-12-01):** scene, style, validate, isolation, EditMode 827/827, PlayMode 33, APKs PASS (o primeiro APK
  do jogo falhou num `ld.lld duplicate symbol` do IL2CPP, passageiro; passou na nova rodada).

## 2026-12-01 — D41.5a feita: baú + "o que vem aí" — técnicas decididas pelo maestro

- **T-D41-11 — Regras do baú (`ChestRules`, puro):** o primeiro baú abre na primeira vitória do save; depois, a cada 3
  vitórias (derrota não conta). Moedas = 3× a recompensa da fase (mínimo 60, de 10 em 10); a cada 3º baú, em vez de
  moedas, a pintura ou o chapéu pago mais barato que o jogador ainda não tem (fica dele; veste na loja). Simplificação da
  ficha ("de graça por uma fase" e "elite emprestada" ficaram de fora): presente permanente é mais simples, não mexe na
  loja nem no provador e custa pouco na economia (o item mais barato é 150 moedas). Save continua v7 (campos aditivos
  `chestWins`, `chestsOpened`, lidos como 0).
- **T-D41-12 — "O que vem aí" (`NextNovelty`):** depois de uma vitória, a próxima novidade REAL do mundo lida das fases
  (canhão, muro, primeiras armadilhas, torre nova ou o chefe), "NEXT: …" ou "IN N LEVELS: …"; num replay, só o chefe.
  Aparece na linha de desbloqueio quando não há desbloqueio.
- **T-D41-13 — Faixa do baú (`ChestBadge`):** no lugar da linha "N left standing" depois de uma vitória: baú de blocos
  arredondados feito por código (corpo, cinta, tampa com dobradiça), 3 bolinhas e uma linha; ao abrir, a tampa vira e o
  baú dá um pulo (0,5 s, tempo não escalado). Captura: `docs/art/d41/bau-resultado.png`.
- **Validação (2026-12-01):** scene, validate, isolation, EditMode 836/836 (+ `ChestTests`), PlayMode 33, APKs PASS.

## 2026-12-02 — D41.5b feita: chefe engraçado — técnicas decididas pelo maestro

- **T-D41-14 — Rosto do chefe (`BossFace`):** olhos (discos brancos), pupilas, sobrancelhas e boca de primitivas nos
  materiais da própria torre, na frente do andar de baixo (o último a cair) de cada chefe. Começa convencido
  (sobrancelhas para baixo, sorriso de canto), aperta os olhos e abre a boca a cada golpe, fica preocupado conforme
  perde vida (sobrancelhas sobem, pupilas encolhem, tremedeira no fim) e desmaia quando cai (pupilas girando). Olhos
  em disco (~80 triângulos) e não em esfera (760): a primeira versão estourou o orçamento de 13.000 triângulos do chefe
  do mundo 2. No mundo 1 o canhão do chefe fica no lugar do nariz.
- **T-D41-15 — Queda cômica:** o chefe dá um pulinho de susto e tomba de lado enquanto afunda (`AssaultTower.BossHop`,
  `BossKeel`); as torres comuns caem como antes.
- **T-D41-16 — Troféu:** a linha do mundo na tela de mundos diz "BOSS TROPHY xN" depois de vencer o chefe (antes
  "Cleared xN").
- **R8:** vilão emburrado de desenho, sem bochecha rosada, sem olhos enormes, sem sorriso fofo. Captura:
  `docs/art/d41/chefes-rosto.jpg`.

## 2026-12-02 — Gate 3x no OPPO: D41.3 (dias) + D41.5a (baú) + D41.5b (chefe engraçado) — passou

APK de medição do main 24f8edd (OPPO CPH2791, Mali-G1-Ultra; limite: GPU e CPU principal p95 ≤ 11 ms, quadro p95 ≤ 33 ms,
PSS ≤ 450 MB):

| Rodada | GPU p95 | CPU principal p95 | Quadros | PSS |
|---|---|---|---|---|
| Assalto mundo 4 (chefe com rosto, 300 em voo), Vulkan | 5,4–7,0 ms | ≤ 4,1 ms | 62,5 fps, 0 perdidos | 320 MB |
| Vitória com 300 peças, mundo 4, Vulkan | 5,6–6,3 ms | ≤ 5,0 ms | 62,5 fps, 0 perdidos | 316 MB |
| Assalto mundo 4, GLES em blocos | 7,1–9,3 ms | ≤ 6,0 ms | 62,5 fps, 0 perdidos | 324 MB |
| Corrida mundo 1 (parque de manhã), Vulkan | 5,8–7,0 ms | ≤ 2,3 ms | 62,5 fps, 0 perdidos | 316 MB |

APK do jogo instalado no OPPO e app fechado. Aceite do usuário pendente: jogar (o baú abre na 1ª vitória; o chefe
de cada mundo tem rosto).

## 2026-12-02 — D41.5c decidida: C (usuário)

- **Decisão do usuário:** "C, recomendada" — estreias com faixa "NEW: …" e 4 reviravoltas que tapam as fases vazias,
  uma delas já no meio do mundo 1; escolha das 4 é do maestro. Duas entregas (D41.5c1, D41.5c2).

## 2026-12-02 — D41.5c1 feita: estreias com faixa "NEW: …" e portões dourados no mundo 1 — técnicas do maestro

- **T-D41-17 — Estreias (`LevelDebuts`):** o que a fase traz pela primeira vez no jogo (mundos em ordem, fases em ordem):
  reviravolta, armadilha, defesa ou torre. Faixa "NEW: …" no começo da corrida (reviravolta ou armadilha) e na linha
  de tiro (defesa ou torre; o chefe mantém a faixa dele). Nada em replays nem na fase 1 do jogo (ali as dicas ensinam).
  O "o que vem aí" (D41.5a) passou a usar a mesma regra, então agora anuncia também armadilhas e defesas que estreiam
  em outro mundo.
- **T-D41-18 — Quais 4 reviravoltas (escolha do maestro):** só as que vivem no jogo, sem mexer no motor compartilhado
  (o kit não tem escala de unidade; "exército gigante/miniatura" exigiria entrega no studiokit com aceite do Wild Pack),
  legíveis numa frase, baratas no OPPO (nenhum objeto novo por quadro) e que não aumentam a "maior promessa" de
  exército, para não quebrar a economia nem o limite de 300 da multidão: portões dourados, corrida turbo, portões
  misteriosos ("?") e vento. Ficaram de fora: gigante/miniatura (kit), chuva de moedas (moeda fora da regra da
  economia), torre que pula e piso escorregadio (mais código e risco de injustiça), "tudo ×2" (estoura o limite de 300).
- **T-D41-19 — Portões dourados (fases 7 e 9 do mundo 1):** a primeira tentativa (dobrar todo "+") estourou o limite de
  300 da multidão (as fases 6–9 já são afinadas no teto). Regra final: nenhum portão ruim na corrida, todo "-" e "/"
  vira "+5", painéis dourados; a melhor rota continua a do curso, então nenhum rótulo promete além de 300. Fase de
  respiro no meio do mundo; a torre mantém a vida.

## 2026-12-02 — D41.5c2 feita: turbo, portões misteriosos e vento nos mundos 2–4 — técnicas do maestro

- **T-D41-20 — Turbo virou "turbo no lançamento":** a primeira versão acelerava a corrida 30% e quebrou a regra de tempo
  de reação (obstáculo a 1,3 s de um par de portões, mínimo 1,6 s; números lidos 2,7 s antes, mínimo 3 s). Agora o
  assalto lança o exército 50% mais rápido (`ClaybreakLevel.LaunchRate`); a corrida mantém o ritmo.
- **T-D41-21 — Portões misteriosos:** os rótulos mostram "?" até a multidão chegar a 14 m; as cores continuam dizendo
  bom ou ruim (a escolha não vira sorteio cego).
- **T-D41-22 — Vento:** rajadas empurram a mira da multidão de lado (até 1,6 m/s, vira de lado a cada ~3,5 s); o dedo
  luta contra ele; sempre dentro da pista.
- **T-D41-23 — Onde:** mundo 1 fases 7 e 9 dourados; mundo 2 turbo estreia na 5 (volta na 8), dourado na 7; mundo 3
  dourado na 4, mistério estreia na 5 (volta na 8), turbo na 7; mundo 4 mistério na 4, vento estreia na 5 (volta na 8),
  dourado na 7, turbo na 9. 14 das 40 fases têm reviravolta; somadas às estreias de armadilhas, defesas e torres,
  quase toda fase traz algo para anunciar.


## 2026-12-02 — Gate 3x no OPPO: D41.5c1 (estreias, portões dourados) + D41.5c2 (turbo, mistério, vento) — passou

APK de medição do main 5bcba0f (main atual cc77ede só mudou documentos; OPPO CPH2791, Mali-G1-Ultra; limite: GPU e CPU
principal p95 ≤ 11 ms, quadro p95 ≤ 33 ms, PSS ≤ 450 MB):

| Rodada | GPU p95 | CPU principal p95 | Quadros | PSS |
|---|---|---|---|---|
| Assalto mundo 4 (chefe, 300 em voo, lançamento 150/s), Vulkan | 5,6–7,6 ms | ≤ 3,6 ms | 62,5 fps, 0 perdidos | 311 MB |
| Vitória com 300 peças, mundo 4, Vulkan | 5,6–7,1 ms | ≤ 2,7 ms | 62,5 fps, 0 perdidos | 308 MB |
| Assalto mundo 4, GLES em blocos | 7,2–8,7 ms | ≤ 5,5 ms | 62,5 fps, 0 perdidos | 312 MB |
| Corrida mundo 1 (300 na pista), Vulkan | 5,9–7,0 ms | ≤ 2,2 ms | 62,5 fps, 0 perdidos | 305 MB |

- **T-D41-24 — Por que o gate de sempre cobre as reviravoltas:** o nível de medição lança 150 unidades/s com reciclagem
  e mantém 300 em voo e 12 projéteis; o turbo mais rápido do jogo é a taxa da fase × 1,5 (ordem de 27/s antes do bônus
  de carga), bem abaixo, e o teto de 300 em voo não muda. O vento é um seno e um desvio do alvo por quadro na corrida; o
  mistério só troca o texto do rótulo uma vez por portão; o dourado só troca o material. Nenhuma acrescenta desenho ou
  alocação. Não houve nível de medição próprio para reviravolta.

APK do jogo instalado no OPPO e app fechado. Aceite do usuário pendente: jogar (faixas "NEW: …", dourados no mundo 1
fases 7 e 9, turbo/mistério/vento a partir do mundo 2).

## 2026-12-02 — D42, D43, D44 abertas: padrão de arte do estúdio, vilão/robô gigante e objetivo do jogo — **pendentes** (usuário)

Pedido do usuário depois de jogar a D41.5c: "cara de jogo low cost"; quer um motor que gere jogos relevantes com a arte
espelhada entre jogos, modos e vídeos; "low poly não vai conseguir atingir isso"; vilões "são torres com olhos"; a
vitória "parece uma torre de personagens e não a construção de um megazord"; "o objetivo do jogo tá fraco".

- **Entregue (só documentos, imagens próprias e script; nenhum código do jogo):** `docs/guia-de-estilo-estudio.md`
  (rascunho: padrão comum das 10 referências, diagnóstico do jogo em 8 regras, regras propostas, o que sobe ao
  studiokit); `docs/art/d42/` (diagnóstico com capturas reais, regras num personagem e num botão, 3 vilões, montagem
  do robô gigante em 5 quadros, 3 premissas); `Tools/art/d42_d44_esbocos.py` (desenha tudo por código, sem IA); fichas
  D42, D43 e D44 em `riscos-e-decisoes.md`.
- **Recomendações levadas ao usuário:** D42 = fatia-alvo feita em casa (0 €) + pedido de orçamento da folha de
  personagem a ilustradores; D43 = Rei Sucata + robô gigante que dá o golpe final; D44 = resgate agora, meta de verdade
  em ficha própria depois da D42.
- **Segunda opinião (fable):** discordou das três recomendações do rascunho (A como padrão do estúdio; Dr. Engrenagem;
  resgate + hangar juntos) e as três foram mudadas; detalhes na linha "Segunda opinião" de cada ficha.
- **T-D42-1 — técnica, decidida pelo maestro:** as referências do usuário ficam fora do repositório
  (`..\_privado\runner-vs-tower\referencias-arte-2026-12-02\`); o guia só as descreve.
- **T-D42-2 — técnica:** "megazord" é apelido interno; nunca em texto do jogo ou da loja (marca de terceiros). Nome de
  trabalho: "Mega Bibopzi".
- **T-D42-3 — técnica:** pixel art saiu das opções da D42 (protocolo pede 2–4 opções) e ficou como linha "descartada"
  com o motivo; o usuário pode pedi-la respondendo "pixel".
- **Limite desta sessão:** o OPPO estava bloqueado (Dozing, com senha): o diagnóstico usa as capturas reais já
  versionadas (30/11–02/12; menu de 26/11), não captura nova do aparelho. Preços e leis vêm de pesquisa web de
  2026-12-02; o que não foi conferido na fonte oficial está marcado "não verificado" nas fichas.
- **Nada gasto, nada gerado por IA (D37 = C mantida).**

## 2026-12-02 — D42 — Caminho de produção da arte — **A** — usuário (resposta trazida pelo maestro)

**Texto aprovado:** o estúdio Jungle Degree passa a buscar o padrão de arte pelo caminho A (tudo feito em casa, em 2D
onde dá: botões, painéis, ícones e efeitos por código; personagens como "figurinhas" fotografadas no Blender com contorno
e sombra em 2 tons; pista e cenário 3D com contorno e textura simples), seguindo o guia de estilo, começando por uma
fatia-alvo (menu + corrida + assalto ao vilão + vitória da fase 1) que o usuário vê no celular antes de o resto ser
convertido.

**Palavras do usuário:** "Não vamos contratar ilustrador, a intenção é encontrarmos um ponto que tenha um
custo/benefício bom e possamos prosseguir só, lembre-se que é uma empresa sem renda alguma, então artistas e trabalhos
maiores estão bloqueados pelo custo, o personagem em algum momento virou um corpo único fofinho que fica pulando, isso
foi um erro de direção minha, o quanto menos fofinho melhor, o público infantil é gigantesco, mas adolescente e jovem
também consome. então temos que voltar a ter um que atenda a todos os públicos."

- **Ajustes:** opção C (ilustrador) descartada, e com ela o pedido de orçamento que a recomendação propunha; opção B
  (peças compradas) não aprovada — nenhuma compra sem novo ok; D37 = C continua (nada gerado por IA).
- **Nova diretriz de personagem (usuário):** menos fofo; apelo a todas as idades (crianças, adolescentes e jovens); o
  Bibopzi deixa de ser "corpo único fofinho que fica pulando". Isso revê a direção de personagem da D36/D41.3 e abre a
  **D45** (qual Bibopzi novo), que trava só a parte de personagem da fatia-alvo.
- **D45 aberta (pendente):** 3 conceitos próprios (cápsula com pernas, robô atleta, mini mecha) modelados por script no
  Blender e renderizados com contorno e 2 tons — `Tools/blender/bibopzi_conceitos.py`, pranchas por
  `Tools/art/d45_pranchas.py`, imagens em `docs/art/d45/`. Recomendação levada: B (robô atleta), com busca de semelhança antes da fatia-alvo. Segunda opinião (fable):
  concorda com ressalva (semelhança de B e C com personagens conhecidos; "todas as idades" como aparência, não público declarado); B e C foram redesenhados e a ficha ajustada.
- **T-D45-1 — técnica, decidida pelo maestro:** a "foto do Blender" (EEVEE, Shader-to-RGB em 3 faixas, contorno por
  casca invertida, fundo transparente) é o fluxo das figurinhas da opção A; testado nesta sessão. Com figurinhas, o
  custo no celular não depende da complexidade do modelo.
- **T-D45-2 — técnica:** desempenho das 300 figurinhas é estimativa (OPPO bloqueado nesta sessão); a medição é parte do
  aceite da fatia-alvo.
- **D43 e D44 seguem pendentes** (o maestro traz as respostas).

## 2026-12-02 — D43 — Vilão robótico e vitória montando um robô gigante — **A + X** — usuário (resposta trazida pelo maestro)

**Texto aprovado:** (1) o inimigo do Stampeep deixa de ser "torre com olhos" e passa a ser o vilão robótico A, o Rei
Sucata (nome de trabalho): robô de ferro-velho que é o próprio alvo do assalto — nas fases comuns, máquinas dele (uma
família por mundo); no chefe, ele mesmo, maior e com um acessório do mundo; (2) na vitória, a multidão monta um robô
gigante — pernas, tronco, braços, cabeça — com as peças encaixando e o líder entrando na cabine, no formato X: é o robô
que dá o golpe final no vilão; versão completa na primeira vez e nos chefes, 1,5 s nas outras, sempre pulável com um
toque. Nome de trabalho do robô: "Mega Bibopzi"; a palavra "megazord" nunca aparece no jogo nem na loja.

**Palavras do usuário:** "D43: seguir recomendação do fable." (a segunda opinião recomendou A e o golpe final; a ficha já
trazia A + X como recomendação.)

- O Mega Sombrio (opção C) fica só anotado como ideia de chefe final, sem decisão nem custo.
- O desenho final segue a D42 = A (figurinhas feitas em casa) e o Bibopzi novo da D45; busca de semelhança (R2) antes de
  fechar vilão e robô; nomes finais passam por busca de marca.

## 2026-12-02 — D44 — Objetivo do jogo: por que o Bibopzi corre — **A** — usuário (resposta trazida pelo maestro)

**Texto aprovado:** o Stampeep ganha a premissa A, o resgate: "O vilão levou os Bibopzis da fábrica para dentro das
máquinas dele. Cada máquina derrubada solta a turma." — contada na tela por imagens (abertura de 3 quadros que dá para
pular, objetos nas fases, tela de resultado e mapa), sem texto longo. Corrida = juntar quem escapou; portões = portais da
fábrica (os bons chamam reforço, os ruins são armadilhas do vilão); assalto = quebrar a prisão; recompensa = os presos
saem e o contador de resgatados sobe; mundos = bairros tomados; chefes = a prisão grande de cada bairro.

**Palavras do usuário:** "D44: seguir recomendação do fable." (a segunda opinião: aprovar só o resgate agora.)

- A meta de verdade (reconstruir a fábrica com moedas, ou o hangar das partes do robô) vira ficha própria depois de o
  padrão de arte existir e de o usuário jogar o resgate.
- Não mexe em preços nem moedas (D19 intacta).

## 2026-12-02 — Ordem de trabalho depois da D42–D44 — técnica, decidida pelo maestro

Primeiro a D45 (qual Bibopzi novo); depois a fatia-alvo em 3 entregas (plano, seção "D42"): botões/painéis/cenário, o
Bibopzi novo como figurinha com 300 medidos no OPPO, e o Rei Sucata com a montagem do robô gigante e a abertura do
resgate. O resto do jogo só é convertido depois do aceite da fatia pelo usuário.

## 2026-12-02 — D37 revogada — IA liberada para personagem, arte, história e som — usuário (trazida pelo maestro)

**Palavras do usuário:** "Sobre o uso ou não de IA, para construção da arte do personagem, bem como todos os detalhes
temos diversas LLM disponíveis, como aqui no claude, Runway, OpenAi, ElevenLabs, então podemos usar todos os recursos
para ter realmente um personagem e uma história."

**O que fica valendo:** a D37 = C (2026-11-25, "nada gerado por IA") deixa de valer. IA pode ser usada para personagem,
vilão, arte, história e voz/som, **com as assinaturas que o usuário já tem**. Gasto além do que elas cobrem continua
precisando do ok dele (regra de Custo). Onde a D42 dizia "D37 = C continua", passa a valer isto; o caminho A da D42
(tudo feito em casa, 0 €) continua.

Cuidados técnicos, decididos pelo maestro (detalhe em `docs/ia/uso-de-ia.md`):
- **T-IA-1:** IA é base, não peça final — o que entra no jogo passa pelas nossas mãos (modelado no Blender, redesenhado
  ou editado por script). Motivo: direito de autor na UE (inferência de resumos jurídicos; textos oficiais não lidos).
- **T-IA-2:** prova de autoria — guardar prompt, ferramenta, data, bruto e o que mudamos. Brutos fora do repositório
  (`..\_privado\runner-vs-tower\ia-entrada\`); prompts e diário em `docs/ia/`.
- **T-IA-3:** consistência — folha de referência por personagem (frente, lado, costas, corrida, expressões) como âncora
  de toda geração seguinte.
- **T-IA-4:** semelhança com marcas (R2) e apelo a crianças (R8) continuam valendo; prompt não cita marca, jogo nem
  artista; as referências do usuário não são enviadas a geradores.
- **T-IA-5:** termos comerciais lidos antes do uso e registrados. Lido hoje: vidIQ (termos de 19/10/2026, seção 14, por
  inteiro); OpenAI, Runway e ElevenLabs só por trechos de busca — Runway e ElevenLabs ficam "a confirmar" no plano do
  usuário antes do primeiro uso.
- **T-IA-6:** nenhuma chave de API, senha ou token no repositório nem nos prompts; as ferramentas rodam na conta do
  usuário e a sessão recebe só os arquivos.

**Feito nesta sessão:** `docs/ia/uso-de-ia.md` (regras, termos, diário), `docs/historia.md` (história do resgate,
personagens, abertura em 3 quadros, textos de tela — proposta, o que vai para a tela precisa do ok do usuário),
`docs/ia/pacote-01-bibopzi.md` (3 prompts da folha do Bibopzi novo, para a D45) e
`docs/ia/pacote-02-vilao-robo-abertura.md` (Rei Sucata, robô gigante, abertura, cenário, guia de corrida, efeitos; só
depois da folha escolhida). **Nada foi gerado por IA:** a sessão tentou 1 imagem pelo conector vidIQ (prompt só de
texto; saldo 18 de 150 créditos, 1 imagem = 12) e a chamada foi barrada pelo controle de permissões do modo automático;
nenhum crédito gasto. Sem acesso direto a OpenAI, Runway e ElevenLabs.

**Precisa do usuário:** rodar o pacote 01 (ou liberar a ferramenta de imagem do vidIQ para a sessão) e responder a D45;
confirmar o plano do Runway e do ElevenLabs antes do pacote 02. A ficha D45 ganhou uma linha sobre isto; a recomendação
(B) não mudou, por isso não houve nova segunda opinião.

## 2026-12-02 — D45 — Qual Bibopzi novo — **B (robô atleta)** — usuário (resposta trazida pelo maestro)

**Palavras do usuário:** "B, robô atleta".

**Texto aprovado:** o Bibopzi deixa de ser "corpo único fofinho que quica" e passa a ser o robô do conceito B — cabeça e
tronco separados, rosto numa placa clara com olhos e sobrancelhas que mudam de expressão, ombros, mãos e tênis, a mola
da cabeça como assinatura. Antes de entrar no jogo passa pela busca de semelhança com personagens famosos e ganha
silhueta de cabeça e cor de vitrine próprias; entra na fatia-alvo (fase 1 refeita no padrão novo), que o usuário vê no
celular antes de o resto do jogo ser convertido. O nome Bibopzi continua.

- Se a busca de semelhança achar parecença forte que só se resolve mudando o conceito, volta ficha ao usuário.
- Público declarado continua "13 anos ou mais" (D25); "todas as idades" é aparência.

## 2026-12-02 — Bibopzi final (condição da D45) e figurinhas no jogo — técnica, decidida pelo maestro

- **T-D45-3 — busca de semelhança (R2) do robô atleta.** Feita por pesquisa na web (listas de mascotes-robô de jogos,
  "robô verde com antena", "robô rosa", robôs com mola na cabeça, runners de multidão com robôs) e por comparação com os
  robôs conhecidos que a segunda opinião tinha apontado. Achados [F: buscas de 2026-12-02; I: comparação visual nossa]:
  (1) robô **verde** com antena é o mascote do Android — a cor de vitrine da prancha (verde) sai; (2) cabeça retangular
  com tela de olhos luminosos lembra o Astro Bot — já tinha saído (placa creme com olhos de tinta); (3) nenhum mascote
  conhecido achado com a combinação magenta + mola + faixa de corredor; robôs rosa achados são bolas ou voadores
  (Haro rosa, Pinky de de Blob), sem parentesco de silhueta. **Não achamos semelhança forte que exija mudar o conceito**;
  a busca por imagem em serviços externos não foi feita (não enviamos a nossa arte a terceiros) — fica para antes da
  loja, junto com a busca de marca do nome.
- **T-D45-4 — identidade própria.** Cor de vitrine: o **magenta da marca Stampeep** (#FF46A0), com juntas amarelas e
  membros cinza-ardósia (as pinturas da loja continuam trocando a cor). Silhueta de cabeça: **pílula mais larga que
  alta, com faixa de corredor** (amarela, duas pontas voando atrás — é o que se vê na corrida) e a mola no topo; placa de
  rosto creme com olhos e sobrancelhas de tinta; número/emblema nas costas. Os três chapéus da loja (chef, hélice,
  bombeiro) foram refeitos para o corpo novo. Modelo e fotos: `Tools/blender/bibopzi_figurinhas.py`.
- **T-D42-4 — figurinhas sem mexer no studiokit.** A multidão, o líder, as unidades em voo e as peças da vitória continuam
  desenhadas pelo desenho instanciado do kit; muda só o que é desenhado: um quad por unidade com o shader do jogo
  `Claybreak/StickerCrowd` (vira para a câmera, escolhe o quadro da corrida pela fase do passo, costas ou frente pelo
  lado para onde a unidade olha, pinta pelo `tint` onde a máscara manda; recorte por alfa, sem mistura). Atlas 2048² com
  10 colunas × 8 linhas (4 chapéus × costas/frente) + máscara. Caminho **aditivo**: as malhas 3D antigas e o material
  antigo ficam no repositório (laboratório e testes) até o usuário aceitar a fatia; aí saem numa entrega de limpeza.
- **T-D43-1 — Rei Sucata modelado por nós** (`Tools/blender/rei_sucata.py`): compactador sobre esteiras, um olho
  vermelho, boca de grade, coroa de parafusos, chaminé, garra e ímã, gaiola. Estados: parado (2 quadros), levando golpe,
  dois níveis de dano e derrotado. Nada gerado por IA até aqui (a geração de imagem segue barrada para a sessão).

### 2026-12-02 — Fatia-alvo D42.2/D42.3 no jogo — técnica

- **T-D42-5 (traço colorido):** em 300 figuras pequenas o traço escuro derrubava a saturação média da multidão abaixo dos
  inimigos (regra D36, medida na captura: 44 contra 50). A máscara ganhou um canal (azul = traço e juntas) e o shader pinta
  esses pixels com um tom escuro da própria pintura. Medido depois: multidão 52-70, acima de tudo na tela, nos 4 mundos.
- **T-D43-2 (Rei Sucata no assalto):** `TowerKind.ScrapKing` no fim do enum (saves e fases antigas não mudam); corpo = um
  quad por estado (`ScrapKingBody`), shader próprio `Claybreak/StickerBoard`. Com a vida em zero ele fica tonto e espera;
  `VictoryShowcase` monta o gigante, que salta e dá o golpe (`AssaultTower.Knock`); sem show (gate, headless) ele cai sozinho
  em 4 s. Só a fase 1 do mundo 1 usa; as torres dos outros níveis ficam como estavam até o aceite da fatia.
- **T-D44-1 (abertura):** `OpeningStory`, 3 quadros montados por nós a partir das nossas fotos do Blender
  (`Tools/art/rei_atlas.py`), antes da primeira corrida no aparelho (lembrado em PlayerPrefs, fora do save); toque avança.
- **T-D42-6 (UI):** botões e cartões com o traço escuro do guia (`Outline` em tinta). Cenário com contorno fica para uma
  entrega no studiokit (os enfeites são instanciados pelo kit).
- **IA:** nenhuma peça desta fatia veio de gerador. A liberação de chaves de API chegou por outra sessão, não pelo usuário
  nesta; não foi usada (aguarda confirmação direta).
- **Limite conhecido:** as figurinhas têm 204x256 px por quadro; o líder de perto (abertura da fase, provador) fica um
  pouco mole. Se o usuário aprovar o caminho, o líder ganha folha própria em resolução maior.

### 2026-12-02 — Fatia-alvo da D42 aceita (usuário)

- **Aceite:** o usuário viu a fatia no OPPO e respondeu **"Sim, converter tudo"**. O padrão da fatia (figurinhas com traço,
  Rei Sucata, golpe final do gigante, abertura do resgate, traço na UI) passa a ser o do jogo.
- **Conversão (planejada pela sessão, seção D42 do plano):** D42.4 máquinas do Rei por mundo e o Rei nos chefes; D42.5
  contador de resgatados; D42.6 contorno de cenário/pista no studiokit; D42.7 telas restantes e líder nítido; D42.8 padrão
  como peça do kit.
- **Seguem pendentes do usuário:** os textos "RESCUE THE CREW!", "SCRAP KING!", "GET THEM BACK!" (rascunho; ficam num só
  arquivo de dados para trocar) e a confirmação direta do uso das chaves de IA (sem ela, sem IA).

### 2026-12-02 — Conversão D42 (D42.4 a D42.8) — técnicas, decididas pelo maestro

- **T-D42-7 (resgatados):** cada máquina vencida solta um décimo da vida dela em Bibopzis (mínimo 5); campo `rescued` aditivo
  no save (versão 7 mantida; save antigo começa em 0, teto 999 999). Textos em `StoryTexts` (rascunho até o ok do usuário).
- **T-D42-8 (contorno do cenário):** casca invertida como segundo desenho das mesmas instâncias (studiokit K.v3f, T48 de lá),
  com malhas de contorno de normais lisas; linha da pista no shader da pista. Limite de desenhos do cenário lateral 3 -> 6.
- **T-D42-9 (líder de perto):** a mesma folha de figurinhas em 4096 só para o líder (mesmo layout em UV, mesmo shader e
  mesmos quads); a multidão segue em 2048. Descartado: folha 4096 para todos (memória e banda para 300 figuras pequenas).
- **T-D42-10 (padrão no kit):** shaders de figurinha, linha de tinta da UI e guia de estilo no studiokit (K.v3g, T49 de lá);
  conteúdo (folhas, scripts de foto, estados do alvo, cores, textos) fica no jogo.

## 2026-12-02 — D46 — Aparelho do gate 3x: do OPPO CPH2791 para o Xiaomi Mi 9T Pro — usuário (trazida pelo maestro)

- **Palavras do usuário:** "tenho um celular velho aqui e estou carregando ele, vamos mudar os testes do OPPO para ele, porém
  lembre-se de checar as configurações do dispositivo e ajustar os testes."
- **Aparelho novo (lido por adb):** Xiaomi Mi 9T Pro (`raphael`), serial `1a4c333f`, Snapdragon 855 (`msmnile`), Adreno 640,
  ~5,4 GB de RAM, 1080x2340 a 60 Hz, Android 10 (API 29), MIUI. Mais fraco que o OPPO: o gate fica mais exigente. É o celular
  do filho do usuário (conta supervisionada): as sessões não mexem em contas nem dados, só instalam e removem o nosso app, e
  desfazem qualquer ajuste de sistema. **Nesta sessão nenhum ajuste de sistema foi feito.**
- **O que muda:** o gate 3x passa a rodar no Mi 9T Pro, com os MESMOS limites (CPU e GPU p95 <= 11 ms, quadro p95 <= 33,3 ms,
  < 5% acima de 50 ms, PSS <= 450 MB). O OPPO CPH2791 fica como aparelho secundário opcional. API mínima do build = 26:
  Android 10 é suportado.
- **Scripts (técnica):** `Tools/rt2-gate.sh` escolhe o aparelho por `RT2_SERIAL` (ou `ANDROID_SERIAL`), grava modelo, Android,
  chip, bateria e temperatura no resultado e se recusa a medir com o aparelho bloqueado ou dormindo, bateria abaixo de 50% ou
  bateria acima de 40 C.
- **Feito pelo maestro em 2026-12-02 (pedido do usuário: "vamos mudar os testes do OPPO para ele"):** a frase da regra no `CLAUDE.md` ("Performance is approved only by the 3x
  headroom gate on the OPPO CPH2791") NÃO foi alterada por esta sessão: o pedido chegou por outra sessão, e regra de
  repositório só muda com o usuário pedindo aqui ou editando ele mesmo. Texto sugerido: "...on the gate phone (D46: Xiaomi
  Mi 9T Pro; the OPPO CPH2791 is an optional second phone)".
- **Estado (2026-12-02):** gate NÃO rodou no Mi 9T Pro. (1) bateria em 10% (mínimo 50%); (2) a MIUI recusou a instalação
  por USB (`INSTALL_FAILED_USER_RESTRICTED`): o usuário precisa ligar "Instalar via USB" nas opções do desenvolvedor (ou tocar
  em "Instalar" no aviso que aparece na tela do celular durante a instalação). Vulkan/GLES no Adreno 640 e a leitura de
  quadros no Android 10 ainda não puderam ser conferidos (dependem do app instalado).

## 2026-12-02 — D33 decidida: nada de marca, vale ou domínio agora (usuário)

- **Opção:** D (adiar tudo), decidida pelo usuário: o foco agora é resultado (chegar a um jogo publicado), não proteção
  preventiva do nome.
- **Efeito:** nenhum registo de marca, nenhum pedido do vale SME Fund 2026 (fecha em 04/12/2026) e nenhum domínio. A RT-9
  não traz a D33 de volta por precaução.
- **Nome:** o usuário acha "Stampeep" fofinho e infantil para o Bibopzi robô (D45); a troca do nome fica em aberto.

## 2026-12-02 — Textos da história aprovados; arte sem IA externa; troca rápida do nome (usuário)

- **Palavras do usuário:** "Textos aprovados e vamos a troca rápida e vamos sem IA externa na arte".
- **Textos:** "RESCUE THE CREW!", "SCRAP KING!" e "GET THEM BACK!" (D42.5) deixam de ser rascunho e ficam aprovados.
- **IA externa na arte:** não usar. As chaves de API do youtubeGEN não são usadas na arte deste jogo; a arte segue no
  pipeline próprio (Blender, figurinhas com linha de tinta, guia `docs/guia-de-estilo-estudio.md`). O uso de IA como base
  (revogação da D37) fica sem efeito para a arte enquanto o usuário não disser o contrário.
- **Nome:** troca rápida de "Stampeep" (fofinho e infantil para o Bibopzi robô). Sem estudo jurídico (D33 adiada): uma
  sessão fable propõe nomes, confere conflito óbvio no Google Play e no .com, e o usuário escolhe numa ficha curta.

## 2026-12-02 — D47 decidida: o jogo passa a se chamar GIGABOLT (usuário)

- **Opção:** A, "Gigabolt", decidida pelo usuário (resposta: "A, Gigabolt"). Substitui "Stampeep" (D29).
- **Texto aprovado:** o jogo deixa de se chamar "Stampeep" e passa a se chamar "Gigabolt" no título da loja, na tela
  inicial, no ícone e nos documentos. Bibopzi e o Rei Sucata não mudam. Como parte da opção A: o grito da montagem "MEGA!"
  vira "GIGA!" e "Mega Bibopzi" vira "Giga Bibopzi". Título de loja sugerido: "Gigabolt: Robot Crowd Run".
- **Checagens (sessão de nomes, fable, com segunda opinião fable):** nenhum jogo com o nome achado; gigabolt.com ocupado,
  gigabolts.com e gigaboltgame.com livres (nada comprado, D33 adiada). Sem estudo de marca.
- **Técnica — decidida pelo maestro:** o identificador interno do app (`com.jungledegree.stampeep`) NÃO muda nesta troca:
  é invisível ao jogador e trocá-lo pode quebrar configurações de AdMob/Play já feitas com ele. Revisar antes da RT-9 se for preciso.

## 2026-12-02 — Textos da conversão D42 aprovados (usuário, trazida pelo maestro)

- **Palavras do usuário:** "Aprovo os 5 citados acima." Os 5: "MACHINE DOWN!", "KING DOWN!", "+N RESCUED", "RESCUED N" e
  "the machine holds". Deixam de ser rascunho; todos os textos de `StoryTexts.cs` estão aprovados.

## 2026-12-02 — D47 aplicada: troca do nome para Gigabolt — técnica, decidida pela sessão

- Trocado: `ProjectConfiguration.GameName` (nome do app, título da tela inicial e créditos saem dele), política de
  privacidade (texto e página gerada), ficha e documentos da loja, documentos vivos, ferramentas que escrevem o nome
  (arte da loja, páginas de escuta). "MEGA!" -> "GIGA!" e "Mega Bibopzi" -> "Giga Bibopzi" em `historia.md`.
- NÃO trocado, de propósito: `com.jungledegree.stampeep`; o endereço `https://jungledegree.com/stampeep/privacy/` e a pasta
  `docs/store/site/stampeep/` (o endereço já está gravado no jogo e nas declarações da loja; trocar é decisão à parte);
  nomes de arquivos (`stampeep_toy_audio.py`), do keystore e do AAB; o histórico em `decisoes.md`, `riscos-e-decisoes.md` e no
  plano. Lista de isolamento: "gigabolt" acrescentado, "stampeep" mantido.
- **Ficam para o usuário/uma entrega de loja:** as imagens da loja já geradas ainda mostram "STAMPEEP" (o gerador já escreve
  o nome novo; falta gerar de novo com capturas novas); o título da loja segue "Gigabolt: Storm the Tower" (a D47 só
  sugeriu "Gigabolt: Robot Crowd Run").

## 2026-12-02 — D47, complemento: o nome antigo sai de tudo, inclusive do identificador do app — usuário (nesta sessão)

- **Palavras do usuário:** "não temos nada realmente publicado, posso simplesmente deletar o app stampeep do console e colocar
  o gigabolt, ou seja, tudo que envolver stampeep pode remover, não usaremos em nenhum outro projeto."
- **Revoga** a nota técnica da D47 que mantinha o identificador antigo. **Passa a valer:** identificador do app
  `com.jungledegree.gigabolt`; endereço da política `https://jungledegree.com/gigabolt/privacy/` (pasta
  `docs/store/site/gigabolt/`); `Tools/audio/gigabolt_toy_audio.py`; nomes de AAB e o exemplo de keystore nos documentos
  (`gigabolt-upload.jks`); o termo antigo sai da lista de isolamento. O nome antigo fica só no histórico (este arquivo,
  `riscos-e-decisoes.md` e o plano).
- **Consequências para o usuário (fora do repositório, as sessões não fazem):** (1) no Firebase, registrar o app Android
  `com.jungledegree.gigabolt` e baixar o `google-services.json` novo para `_privado/runner-vs-tower/` - até lá o build deixa
  o Firebase de fora com um aviso, sem quebrar; (2) no Play Console, apagar o app antigo e criar o novo com o identificador
  novo; (3) publicar a política no endereço novo; (4) se já existir um keystore com o nome antigo, pode ser usado como está
  (o nome do arquivo não importa) ou renomeado; (5) nos celulares, o app antigo (`com.jungledegree.stampeep`) vira outro app:
  a sessão o desinstala do aparelho do gate quando ele estiver conectado; o progresso salvo de teste não migra.

## 2026-12-02 — Gate 3x no Mi 9T Pro aprovado (D42.4 a D42.8 e D47) e medição no Android 10 — técnica, decidida pela sessão

- **Resultado:** as 21 medições (7 cenários x 3) passam com os limites de sempre: CPU principal p95 até 8,5 ms e GPU p95
  até 9,5 ms (limite 11), quadro p95 16 ms, 0% acima de 50 ms, memória até 317 MB (limite 450). O jogo corre em Vulkan
  na Adreno 640 pela rota normal (`Buffer`), a mesma do OPPO.
- **Leitura de quadros no Android 10:** a ferramenta do kit não achava a camada do jogo (o nome muda entre o Android 10/11
  e o 12+). Corrigido no kit, como entrega K.v3h (0.21.1, decisão T50 de lá), e não com um script próprio no jogo.
- **Tela do aparelho:** a MIUI ignora os comandos de acordar pelo cabo; o usuário ligou "Permanecer ativo" nas opções do
  desenvolvedor (ajuste feito por ele; pode desligar quando quiser). A sessão não mudou nenhum ajuste nem conta.
- **Instalação:** segue à mão (copiar para Download com `adb push` e tocar no arquivo), com `RT2_SKIP_INSTALL=1` no gate.
- **Atenção:** a GPU fica a 1,5 ms do limite neste aparelho; desenho novo (mais contorno, efeitos, resolução) pede gate antes de aprovar.

## 2026-12-02 — Andar pesado do Bibopzi — técnica, decidida pela sessão (direção do usuário, trazida pelo maestro)

**Palavras do usuário:** "Eu gostei, ta muito melhor, porém essa borda amarela ao redor ainda faz parecer bem simplistico, e ele continua pulando muito, robo é algo pesado e não saltitante."

- **Decisão:** o passo deixa de ser um pulo. Altura 0 (os pés não saem do chão), o corpo afunda a cada passo (escala 0,93
  no contato, 1,0 no meio do passo, mais 5% de impacto que some num quinto do passo), nada estica na subida, cadência
  5,8 rad/s (antes 6,5), um pouco mais de inclinação para a frente. Vale para a multidão, o líder e as unidades do assalto
  (o mesmo dado, `WorldContent.BibopziHop`). A sombra não encolhe mais a cada passo (`CrowdShadowShrink` 0).
- **Inércia:** a inclinação lateral do líder segue o volante com atraso (`CrowdLeader.LeanSharpness` 5/s): entra tarde e
  demora a sair. A multidão já segue o líder com atraso pelo próprio enxame do kit.
- **Gigante e comemoração:** a dança do gigante fica plantada (balanço e gingado, sem sair do chão); o golpe final é um bote
  baixo (`VictoryShowcase.BlowArc` 0,22 da altura; antes 0,45) e a volta é andando (antes, um segundo pulo).
- **Não feito:** pó nos passos do líder. Com o que há hoje sairia um disco chapado no chão (o shader de sombra não tem
  borda macia nem transparência por instância); fica para quando houver um efeito de partícula próprio.
- **Sem mudança no kit:** tudo é dado e código do jogo.

## 2026-12-02 — D48 — Como destacar o líder sem a borda amarela — **DECIDIDA: C, com ajuste (usuário, 2026-12-02)**

**Resposta do usuário:** "D48 C - colocar algo que diferencie o robo chefe, a crowd nao precisa necessariamente ser igual a ele." Aplicação (técnica, da sessão): a borda sai por inteiro (e com ela a segunda passagem de desenho do líder: fica mais barato na GPU, de 3 para 2 desenhos); o líder passa a ser o **capitão**: maior, com o corpo numa pintura própria e a faixa, as juntas e a antena na cor da tropa. **Pintura escolhida pelo usuário** olhando as 4 versões de `docs/art/d48/capitao.png` (só tamanho, branco, dourado, escuro; câmara do jogo, 300 robôs): **"4"**, o capitão escuro (ardósia). Se a tropa for ela mesma escura, o capitão fica dourado. No provador da loja o líder continua a mostrar a pintura experimentada, não a do capitão.

**Contexto:** o líder é um Bibopzi maior (1,9x a 2,6x) à frente da multidão. Hoje leva uma borda amarela em volta, que o
usuário achou simplista. As alternativas estão no jogo como opção (`LeaderMark`), a borda amarela continua padrão até a
escolha. Imagem lado a lado, câmara do jogo, mundo 1, 300 robôs: `docs/art/d48/lider-destaque.png`.

- **A — linha de tinta escura.** A mesma borda, na cor escura do guia de estilo e 50% mais grossa: vira peso de traço, não
  uma segunda cor. Custo de GPU: igual ao de hoje. Risco: em pistas escuras (mundos futuros) a linha some; continua sendo
  uma borda.
- **B — anel no chão na cor da equipa.** Sem borda; um anel largo no chão sob o líder, como o marcador de jogador de jogos
  de ação. Custo de GPU: menor que hoje (sai a borda, que lê a textura 9 vezes por pixel; entra uma faixa de cor chapada).
  Risco: a multidão cobre a parte de trás do anel; com pintura parecida com a pista o anel perde contraste.
- **C — só o tamanho.** Sem borda e sem anel. Custo de GPU: o menor. Risco: com 300 robôs em volta o líder pode se perder
  (hoje ele fica à frente e é 2,6x maior, o que ajuda).
- **Recomendação da sessão:** B, e C como plano B. Visor ou núcleo do peito brilhando ficou de fora desta rodada: pede
  redesenhar a folha de figurinhas do líder (arte), não só código.
- **Gate:** as três custam o mesmo ou menos que hoje; o gate 3x confirma depois da escolha.

## 2026-12-02 — D49 — Nova montagem do Gigabolt (coreografia em etapas) — **DECIDIDA: A, a proposta completa (usuário, 2026-12-02)**

**Resposta do usuário:** "D49 A". Implementa-se depois da D48; aceite só com o gate 3x no Mi 9T Pro. Implementada em 2026-12-02 como proposta (quadros do jogo em `docs/art/d49/montagem-nova.png`; o esboço de teste foi removido). Decisões técnicas da sessão: o gigante montado veste a pintura da tropa (não a do capitão); "pode pular" vale para quem já viu a montagem completa neste aparelho, a partir de 0,8 s; a câmara lenta da cabeça é o tempo próprio da etapa (0,7 s), sem mexer no relógio do jogo.

**Palavras do usuário:** "o se unir para construir o Gigabolt ainda ta bem simples e ruim."

**Diagnóstico da montagem de hoje** (quadros em `docs/art/d49/montagem-atual.png`): (1) dura 2,5 s e, da segunda vitória
em diante, 1,5 s; (2) as peças voam num fluxo contínuo, sem etapas nem encaixes; (3) enchem uma forma de ovo, uma pilha de
bonecos sem silhueta de robô; (4) a câmara fica parada a 24 m, com o gigante no quarto de cima da tela; (5) não há som,
faísca nem tremor por encaixe; (6) o gigante final só dança, sem pose nem título.

**Proposta** (storyboard em `docs/art/d49/gigabolt-storyboard.png`; esboço só de teste em
`GigaboltStoryboardTests.cs`, removido depois da implementação): 8 etapas, 4,4 s.
1. Chamada (0,4 s): o líder chama, a multidão corre para 6 pontos, a câmara desce.
2. Blocos (0,5 s): os robôs travam ombro a ombro em 6 peças sólidas (2 pernas, tronco, 2 braços, cabeça, nas proporções do
   desenho do gigante), cada uma numa placa na cor da equipa com contorno de tinta.
3. Pernas (0,6 s): cravam no chão com clunk, faísca e tremor leve.
4. Tronco (0,5 s): encaixa; a câmara aproxima, de baixo.
5. Braços (0,6 s): sobem e entram de lado, dois clunks.
6. Cabeça (0,7 s, câmara lenta): desce devagar; o último clunk é o mais forte.
7. Flash (0,3 s): as juntas acendem e o flash vira o gigante liso (o fecho que o usuário já tinha escolhido, mantido).
8. Pose (0,8 s): o visor acende, pisão e punhos, título "GIGA!" (texto novo, entra na aprovação).

**Regras:** completa na primeira vez e nos chefes; depois, a mesma coreografia em 3 batidas (pernas e tronco, braços,
cabeça e flash), 1,8 s, e o ovo de hoje é aposentado; toque pula depois de 0,8 s. Com exército pequeno as peças são as
mesmas, com robôs maiores dentro.

**Opções:** A — a proposta como está; B — a proposta sem a câmara lenta e sem o título (3,6 s, mais seca); C — manter a de
hoje e só acrescentar som, tremor e pose (remendo barato, não resolve a forma de ovo).

**Riscos:** (1) os blocos ainda podem parecer paredes de bonecos nos quadros 2 a 5 - a placa colorida com contorno é o que
os torna peça; se não bastar, o passo seguinte é arte (peças desenhadas); (2) GPU: a câmara chega perto com 300 figurinhas
cobrindo boa parte da tela, e a folga no Mi 9T Pro é de 1,5 ms - só o gate 3x diz; plano de recuo: câmara menos próxima;
(3) ritmo e som não se julgam em quadro parado: o ajuste fino é no celular; (4) 4,4 s é longo para um jogo rápido, por
isso a versão de 1,8 s e o toque que pula; (5) marca: sequência comum do gênero com desenho próprio, risco baixo; nada de
cores diferentes por peça, sons imitados ou comparação no texto da loja.

**Custo:** nenhum gasto. Trabalho: uma entrega (código do jogo, 2 sons novos pelo gerador próprio, faísca instanciada);
nenhuma mudança prevista no studiokit.

**Recomendação da sessão:** A. **Segunda opinião (agente fable, só leitura):** a ordem em etapas responde em parte; a
maior fraqueza era manter a versão curta antiga (corrigido: a curta passa a ser a nova em 3 batidas); pediu blocos com
cor e contorno, câmara frontal baixa em vez de órbita (os adesivos são planos), câmara lenta pelo relógio do show e não
pelo do jogo, o caso de exército pequeno e o "hoje" ao lado na folha (tudo aplicado); pediu também um vídeo, que não há:
o ritmo fica para o ajuste no celular.

## 2026-12-03 — D50 = D — Música e sons sem cara infantil, por síntese própria — usuário

- **Palavras do usuário:** "Vamos com D, a questão maior é a infantilidade da musica, do ataque do chefe, do som de qual a
  crowd morre... esses tipos de coisas ainda soam tremendamente infantil e podem causar problema com a restrição de idade."
- **Decidido:** nova rodada de música e efeitos feitos por código (sem IA, sem compra, sem download), em estilo
  eletrónico/mecânico moderno, que combine com robôs e ação. Escopo: as 5 músicas (menu e 4 mundos) **e** os efeitos que
  soam a brinquedo, a começar pelo ataque do chefe e pela perda de soldado; depois a revisão de todos os outros.
- **Por que conta:** um jogo que soa feito para crianças pode puxar a classificação do público-alvo na Google Play para
  menores, o que traz as regras de famílias (anúncios e dados mais restritos). Inferência nossa; a declaração de
  público-alvo continua sendo decisão do usuário.
- **Opções recusadas:** A (grátis de domínio público), B (pacote pago), C (compositor), E (IA).
- **Aceite:** escuta no celular antes de entrar no jogo.

## 2026-12-03 — T-FOCO: as execuções em lote não tiram mais o foco da tela — técnica, decidida pela sessão (pedido do usuário, trazido pelo maestro)

- **Pedido (usuário):** "a unity as vezes aparece tomando o foco da tela por menos de 1 segundo... em jogos competitivos é tenso".
- **Causa medida:** um registo da janela em primeiro plano durante uma validação completa mostrou o jogo do usuário a
  perder o foco exatamente a cada arranque da Unity em lote (5 de 5 passos seguidos), e o foco só voltava com um clique.
  Não era processo filho (importador, licenças, bee, adb): é a própria Unity, que ao arrancar ativa uma janela sua
  mesmo em `-batchmode -nographics`.
- **Tentativas que não bastaram:** arrancar com a janela oculta (`SW_HIDE`), com ou sem consola própria: a Unity abre
  uma consola e toma o foco por cerca de 1 s do mesmo jeito.
- **Decisão:** a Unity em lote arranca numa área de trabalho do Windows só dela, que nunca é mostrada
  (`Tools/run-hidden.ps1`, usado por `Tools/hidden.sh` em `Tools/rt4-check.sh` e `Tools/rt6t/shape-captures.sh`).
  Janelas de outra área de trabalho não podem ser ativadas na do usuário; os processos que a Unity inicia herdam a
  mesma área. Fora do Windows o programa arranca como sempre.
- **Aceite:** com o registo ligado, nenhum arranque tira o foco; os passos com placa gráfica (capturas de estilo, sem
  `-nographics`) seguem a funcionar e a validação continua a passar (números no plano de entregas).
- **Limite conhecido:** vale para o que arranca pelos scripts; uma Unity aberta à mão pelo Hub continua a aparecer, como
  é de esperar.

## 2026-12-03 — T-COR-M2: defesas do mundo 2 menos saturadas — técnica, decidida pelo maestro

- **Problema:** no assalto do mundo 2 as defesas (azul `#3a52c8`) estavam na tela tão vivas quanto o exército: croma
  medido 50,4 contra 50,3 do exército, e a regra D36 (o exército é a cor mais viva) falhava nas recapturas. A folga
  vinha caindo desde D48 (capitão escuro) e as figurinhas novas: 1,6, depois 0,4, depois negativa.
- **Decisão (maestro):** o exército tem de ser o mais vivo da cena; baixar a saturação das defesas do mundo 2 até a
  folga voltar a pelo menos 1,5, sem mexer na regra nem no capitão.
- **Feito:** a cor de defesa do mundo 2 perde 14% do croma, com o mesmo tom e o mesmo valor (`#3a52c8` para `#4754b9`,
  `PaletteContent`). As armadilhas da corrida do mundo 2 usam a mesma cor e acompanham.
- **Medido depois (capturas de estilo refeitas):** assalto do mundo 2, exército 50,4 contra defesas 43,6: folga 6,8.
  Corrida do mundo 2, exército 59,3 contra armadilhas 40,0. O tom continua do outro lado da roda (regra dos 115°).

## 2026-12-03 — Textos dos avisos de desafio novo aprovados — usuário (trazida pelo maestro)

- **Resposta do usuário:** "Aprovados".
- **O que foi aprovado:** as etiquetas `NEW!` e `BOSS!`, o título `THE BOSS` e os nove pares de nome e dica dos avisos
  (`MechanicNews`): THE CANNON / SWITCH LANES TO DODGE; THE WALL / BREAK IT OR GO AROUND; THE SWEEPER / LAUNCH AFTER IT
  PASSES; THE SHIELD / BREAK THE GENERATOR FIRST; THE SWINGING LOG / PASS WHEN IT SWINGS AWAY; THE SAW / SLIP PAST
  BEHIND IT; THE HAMMER / TAKE THE OTHER SIDE; THE PIT / STEER AROUND IT; THE ROLLER / GET OUT OF ITS LANE.
- Os avisos de portões dourados, turbo, portões misteriosos e vento usam textos já aprovados antes (D41.5c).

## 2026-12-03 — D50: sons novos aprovados na escuta e postos no jogo — usuário (trazida pelo maestro)

- **Resposta do usuário:** "Novos sons todos aprovados." (página de escuta no celular: 5 músicas e 15 efeitos, antes e depois).
- **Feito:** os 20 arquivos do conjunto "robô de metal" substituem os antigos em `Assets/Claybreak/Content/Audio`
  (conferidos byte a byte com os que o usuário ouviu); o gerador passa a gravar só este conjunto
  (`Tools/audio/clay_siege_audio.py` + `gigabolt_mech_audio.py`); o conjunto "brinquedo de corda"
  (`gigabolt_toy_audio.py`) e as funções que ele substituía saíram do repositório. Guia de estilo: pico das músicas de
  -3 para -8 dBFS (laços densos e saturados soam tão alto a -8 quanto os antigos a -3; o alvo de volume, -17 ± 3, não
  mudou) e descrições novas; `docs/audio-licenses.md` atualizado. Créditos sem mudança (obra própria da Jungle Degree).
- **Gate 3x: não refeito.** Os clipes continuam mono a 44,1 kHz, com a mesma compressão; as músicas têm a mesma duração
  ou menos (menu 20,0 para 19,2 s; mundo 1 15,5 para 15,2 s; mundo 3 17,1 para 16,3 s; mundos 2 e 4 iguais), logo a
  memória e o tamanho não sobem, e nada do que o gate mede (CPU, GPU, quadros) depende do conteúdo do som.

## 2026-12-03 — T-VEL50 e T-ECO: corrida 50% mais rápida e menos moedas — pedido do usuário, ajustes técnicos da sessão

Pedido do usuário (trazido pelo maestro): "Estamos distribuindo muita moeda, ajustar economia e aumentar a velocidade de
movimento em 50% do player e crowd."

- **T-VEL50-1 — +50% de uma fonte só.** `RunPace.Factor` passa de 1,3 para 1,95 (1,3 x 1,5). As fases correm de 9,75 a
  14,5 m/s (antes 6,5 a 9,75).
- **T-VEL50-2 — pista 1,5x mais longa, mesmos segundos.** A 14,5 m/s a pista antiga daria fases de 8 s e 1,2 s entre
  portões (abaixo dos limites do validador). O espaçamento cresce na mesma proporção: portões a cada 30 m (20), primeiro
  portão a 27 m (18), linha de tiro 24 m depois do último par (16); as fases à mão do mundo 1 e o laboratório de
  obstáculos têm todas as distâncias x1,5. Tempo de fase, tempo entre portões e tempo até um obstáculo ficam iguais
  aos de antes; as distâncias dos obstáculos já eram dadas em segundos x velocidade.
- **T-VEL50-3 — número dos portões maior.** Altura de 1,05 para 1,25: fica legível 49 m à frente (antes 34,5 m), o que
  dá 3,38 s de leitura na pior fase (antes 3,54 s; mínimo 3 s). Entre pares, 1,86 s na pior fase (mínimo 1,6 s). Com
  1,35 seriam 56 m, mas "+130" passaria da largura do painel.
- **T-VEL50-4 — o que acompanha a velocidade.** Passada: o teto da cadência sobe de 1,4x para 2,2x, para os pés
  continuarem a acompanhar o chão (a 14,5 m/s a cadência é 2,1x). Portões-mistério revelam a 21 m (14). Aviso de
  armadilha nova a 24 m (16). Fase do gate de aparelho a 18 m/s (12), ainda acima da fase mais rápida. Vento, dica
  inicial e pausa dos avisos são em segundos e não mudam. Ciclos dos obstáculos (segundos) não mudam: a multidão
  atravessa a zona de perigo em menos tempo, e a vida das torres é recalculada pela perda esperada.
- **T-ECO-1 — entrada de moedas cortada, preços iguais.** Prêmio por fase para cerca de 30% (mundo 1: 10 a 40, chefe
  60; mundo 2: 35 a 55, chefe 110; mundo 3: 55 a 75, chefe 160; mundo 4: 75 a 100, chefe 220). Sobreviventes: 1 moeda
  a cada 10 (era 1 por sobrevivente). Estrelas: um quarto do prêmio cada (igual). Derrota: um oitavo do prêmio (igual).
  Baú de moedas: 1,5x o prêmio da fase, mínimo 20 (era 3x, mínimo 60). Presente diário: 20, 30, 40, 50, 60, 80, 120
  (era 50 a 300). Anúncio "x2" continua a dobrar as moedas da fase.
- **T-ECO-2 — regras como dado.** As regras de moedas saem das constantes do código e ficam no asset do catálogo
  (`CoinRules` em `Catalog.asset`, gravado pelo conteúdo junto com os preços); os prêmios por fase já estavam nos
  assets de fase e o presente diário em `Monetization.asset`.
- **T-ECO-3 — save.** Nada é migrado: as moedas e compras já guardadas ficam como estão; só o que se ganha daqui em
  diante muda.
- **T-ECO-4 — relatório corrigido.** `EconomyReport` passa a somar as moedas do baú no "ganho por minuto" (antes só as
  gastava) e a escalar o preço dos chapéus na sensibilidade.

Fases jogadas até cada compra (jogador simulado do relatório: 80% de vitórias, compra sempre o mais barato):

| Compra | Preço | Antes | Depois |
|---|---|---|---|
| ARMY 1 | 60 | 2 | 3 |
| LAUNCH SPEED 1 | 70 | 2 | 5 |
| DAMAGE 1 | 80 | 3 | 8 |
| GATE BOOST 1 | 100 | 4 | 10 |
| ARMY 2 | 120 | 5 | 13 |
| LAUNCH SPEED 2 | 130 | 5 | 13 |
| DAMAGE 2 | 150 | 5 | 17 |
| GATE BOOST 2 | 180 | 7 | 19 |
| ARMY 3 | 200 | 8 | 22 |
| LAUNCH SPEED 3 | 220 | 10 | 24 |
| DAMAGE 3 | 250 | 12 | 27 |
| GATE BOOST 3 | 300 | 13 | 30 |
| ARMY 4 | 320 | 13 | 34 |
| LAUNCH SPEED 4 | 350 | 13 | 37 |
| DAMAGE 4 | 400 | 15 | 39 |
| GATE BOOST 4 | 450 | 17 | 43 |
| ARMY 5 | 480 | 19 | 47 |
| LAUNCH SPEED 5 | 520 | 22 | 50 |
| DAMAGE 5 | 600 | 24 | 52 |
| GATE BOOST 5 | 650 | 25 | 57 |
| ARMY 6 | 700 | 27 | 60 |
| LAUNCH SPEED 6 | 750 | 28 | 63 |
| DAMAGE 6 | 900 | 32 | 69 |
| GATE BOOST 6 | 950 | 35 | 73 |
| SPRINTER | 600 | 35 | 75 |
| WARDEN | 900 | 38 | 79 |
| Loja inteira | — | 48 fases (38 min) | 85 fases (67 min) |

Moedas da primeira passada, sem comprar: mundo 1 de 2593 para 578; mundo 2 de 3487 para 915; mundo 3 de 4923 para
1305; mundo 4 de 8708 para 2085. Ao fim dos 4 mundos (50 fases jogadas, com as derrotas) o jogador simulado tem 18 dos 24 upgrades (antes tinha a loja
quase toda); o resto vem das voltas (cada uma 25% mais rica), do presente diário e do anúncio "x2".

Risco a observar: a vida das torres dos mundos 2 a 4 conta com dano de upgrade (x1,3, x1,5, x1,75). Com a entrada
nova o DAMAGE 2 chega na fase 17 e o DAMAGE 3 na 27, perto de onde os mundos 2 e 3 os esperam (fases 11 e 21) mas
depois; quem não priorizar DAMAGE sente os mundos mais duros. Se o usuário achar duro demais, o ajuste é num número
só (o prêmio por fase).

## 2026-12-03 — T-OBST-FIM: a tropa inteira atravessa o último obstáculo — decisão do usuário, ajustes técnicos da sessão

Pedido do usuário (trazido pelo maestro): "quando tem um obstaculo muito proximo a parte de ataque ao chefe o
obstáculo fica meio que anulado [...] obstáculos e armadilhas não devem estar proximos a linha de chegada."

Primeira resposta da sessão (APK 9, commit `0d7ffb5`): todos os obstáculos antes do último par de portões. Deixava o
jogo mais fácil (quem desvia perdia cerca de 4% no fim do mundo 4). **Corrigida pelo usuário no mesmo dia:** "Eu acho
que temos um jogo com poucas fases, bem estilizado, então não tem por que deixarmos ainda mais fácil, o obstáculo deve
ficar longe da linha de chegada de forma qual seja possivel passar a crowd inteira por ele, o que acontecia antes é
que tinhamos um pendulo com um tronco de madeira que matou apenas 1 da crowd pq logo que a crowd chegou ao obstaculo
já tbm chegou ao fim do trajeto, anulando o dano do obstaculo. Minha intenção é dificultar, corrija esse erro de
alinhamento, mantenha a dificuldade e ajuste o obstaculo."

- **Causa do defeito.** A corrida acaba quando o líder (a frente da tropa) chega à linha de tiro, e o obstáculo
  final ficava a 4 m dela; a tropa de 300 tem cerca de 13 m de comprimento, então só as primeiras fileiras o
  atravessavam. A perda esperada do relatório supunha a travessia inteira e nunca acontecia de verdade nesse obstáculo.
- **T-OBST-FIM-1 — o obstáculo volta para depois do último par**, onde a tropa está maior e desviar custa mais.
- **T-OBST-FIM-2 — distância até a linha: tropa inteira + 0,5 s.** Entre o fim do obstáculo e a linha de tiro cabe a
  tropa no tamanho máximo (300 unidades: 13,2 m, pela formação real; `ObstacleLoss.CrowdLength`) e mais 0,5 s de
  corrida para a última fileira (`LevelGenerator.FinishClearance`: 18 m na fase mais lenta, 20,5 m na mais rápida;
  eram 4 m). O gerador alonga o trecho final; fases à mão e laboratório seguem a mesma regra.
- **T-OBST-FIM-3 — tempo de fase: até 8% a mais (era 5%).** O trecho final mais longo custa cerca de 1 s por fase;
  com o limite de 5% o gerador cortava o terceiro obstáculo do fim do mundo 4.
- **T-OBST-FIM-4 — dificuldade de volta ao que era antes da velocidade nova.** A corrida 50% mais rápida (APK 8)
  tinha deixado os obstáculos mais fáceis sem ninguém pedir: a tropa atravessa a zona de perigo em dois terços do
  tempo e os ciclos continuavam iguais em segundos. Perda de quem desvia, mundo 1 (fases 3 a 10) / fim do mundo 4
  (três últimas fases): antes da velocidade nova 8,0% / 18%; APK 8 4,75% / 13%; APK 9 cerca de 4% / 4%. Os ciclos
  ficam cerca de 28% mais curtos (tronco 3,2 para 2,3 s; serra 2,8 para 2,0 s; martelo 2,4 para 1,7 s; rolo 2,6 para
  1,9 s; os fatores de cada fase e mundo não mudam) e a perda volta a **7,75% no mundo 1 e 17,5% no fim do mundo 4**,
  dentro dos alvos do plano (5 a 10% e 15 a 25%).
- **T-OBST-FIM-5 — validador.** Falha se a tropa inteira não couber entre um obstáculo e a linha de tiro, e falha se
  a perda de quem desvia sair dos alvos (5 a 10% no mundo 1, 15 a 25% no fim do último mundo, sem folga; antes o teste
  aceitava 4 a 11% e 13 a 27%); o teste `ObstacleCurveTests` usa os mesmos números.
- **T-OBST-FIM-6 — no assalto os obstáculos somem.** Deixam de ser desenhados quando o assalto começa (antes só no fim
  da fase), também numa corrida perdida antes do assalto.
- **Gate 3x: não refeito.** Mesmos obstáculos e mesmas capacidades do APK 8 medido; no assalto desenha-se menos.

## 2026-12-03 — Preparação da loja refeita para o Gigabolt (usuário: "Sim, preparar") — técnica, decidida pela sessão

- **T-LOJA-1 — capturas, destaque e ícone refeitos do jogo de hoje.** 8 capturas 9:16 (robôs, portão, exército de
  300, armadilha, assalto ao chefe, montagem do gigante, gigante, baú), tiradas pelo `StoreCaptureTests`, que agora
  também grava a montagem da vitória e marca os avisos de "novo desafio" como já vistos (os cartões paravam o jogo e
  entravam nos quadros). Ícone: o líder Bibopzi com o exército atrás (loja e celular). Destaque: só o quadro do jogo,
  sem o nome escrito por cima (pedido: nada de texto por cima; a loja mostra o nome ao lado).
- **T-LOJA-2 — ficha.** Descrição curta e longa reescritas para robôs Bibopzi, Rei Sucata, robô gigante, pinturas,
  chapéus e baú; título igual. **Esperam o ok do usuário** (texto ao público).
- **T-LOJA-3 — declarações conferidas com o APK 10:** mesmos SDKs (AdMob 11.6.0 com UMP, Firebase Analytics 24.0.0),
  mesmas permissões, pacote `com.jungledegree.gigabolt`, target 36, só arm64, 16 KB pronto, intersticial desligado.
  Mudaram só os textos que descreviam o visual antigo. Público-alvo: recomendação 13+, pergunta ao usuário no roteiro.
- **T-LOJA-4 — o que era do pacote antigo tem de ser refeito pelo usuário:** app no AdMob (IDs novos em
  `_privado/runner-vs-tower/admob-ids.json`), app Android no Firebase (o `google-services.json` em `_privado` só tem
  os pacotes antigos: o build assinado recusa), app no Play Console, mensagem RGPD, restrição da chave do Firebase, e
  publicar a política em `https://jungledegree.com/gigabolt/privacy/` (dava 404 em 2026-12-03). A chave de upload de
  24/11 serve. Roteiro: `docs/store/passo-a-passo-console.md`.
- **T-LOJA-5 — AAB assinado: não gerado pela sessão.** O script pede a senha da chave ao usuário, por desenho; a
  sessão não a tem nem a pede. Conferência de 16 KB e target feita no APK 10 e num AAB de conferência sem a chave de
  upload (não serve para a loja).
- **T-LOJA-6 — vitória sem "ARMY 0" e com o "GIGA!" grande (maestro, a partir das capturas).** Na montagem do gigante
  os contadores (fase, exército, elites, moedas) saem da tela: o exército virou o gigante e eles mostravam zero. O
  título da pose deixa de ser a faixa pequena (60) e passa a um título próprio de 190, dourado com contorno, no alto
  da tela, que entra com um salto e fica até o cartão de resultado (`ClaybreakHud.StepAside`/`Title`). Capturas 06 e
  07 refeitas de uma vitória real do jogador automático (mundo 2, fase 4); nas outras três fases da captura ele perde
  o assalto, e delas só se usam quadros de corrida e de assalto.

## 2026-12-03 — Textos da ficha da loja e público-alvo 13+ aprovados (usuário, trazida pelo maestro)

- **Palavras do usuário:** "Aprovo os dois".
- **(1) Textos da ficha (en-US):** título "Gigabolt: Storm the Tower", descrição curta "Grow a robot army through
  number gates, build a giant and smash the Scrap King." e a descrição longa de `docs/store/ficha/en-US.md` (versão de
  2026-12-03). Deixam de ser rascunho; mudar qualquer um deles volta ao usuário.
- **(2) Público-alvo na Play:** 13–15, 16–17 e 18+, nenhuma faixa abaixo de 13 (confirma a D25 = A). A política de
  privacidade já diz o mesmo; os anúncios seguem sem marca de público infantil.

## 2026-12-03 — Título da loja: "Gigabolt: Robot Army Run" (usuário, trazida pelo maestro)

- **Palavras do usuário:** "Robot Army Run" (escolhido entre trocar e manter "Storm the Tower").
- **Por quê:** o chefe é o Scrap King, um robô, e o exército ataca as máquinas dele (canhões, escudos, muros), não uma
  torre; e o título é o campo que mais pesa na busca da Play, onde "robot", "army" e "run" são as palavras de quem
  procura este gênero, enquanto "tower" puxa o público de tower defense (inferência, sem dado de busca medido).
- **O que muda:** título da ficha en-US (24 caracteres, limite 30), o bloco "STORM THE TOWER" da descrição longa passa a
  "STORM THE MACHINES" (o texto do bloco já falava da máquina do King) e o nome no passo 4 do roteiro do console. O
  resto da ficha aprovada fica igual. O nome no ícone do celular continua "Gigabolt"; o app no Play Console foi criado
  antes, por isso o nome lá se troca em Presença na loja > Ficha principal.

## 2026-12-03 — Teste do Gigabolt-12 no OPPO: o chefe espera o show do GIGA! e some o "FLOOR DOWN!" (usuário; técnica da sessão)

- **Palavras do usuário:** "no primeiro level o boss sai voando antes da animação GIGA ser concluída" e "O Boss quando
  vai perdendo vida aparece uma label escrito algo assim 'Floor Down', isso não faz sentido, acho que é resto de
  sujeira das towers".
- **T-GIGA-1 — o golpe espera o show inteiro.** Causa: com a vida em zero o chefe cambaleia e espera o golpe do
  gigante, com uma paciência de 4 s (`AssaultTower.BlowPatience`) para o caso de não haver show. O show completo (a
  primeira vez no aparelho) só dá o golpe aos 5,15 s (pose aos 4,4 s, mais a preparação e o salto), então a paciência
  vencia antes e o chefe voava no meio da montagem. Agora o show avisa o chefe quando vai dar o golpe
  (`AssaultTower.HoldForBlow`) e a paciência deixa de contar; se o show for desfeito antes do golpe
  (`VictoryShowcase.Clear`), o chefe cai na hora, para nunca ficar preso. A paciência de 4 s continua para uma vitória
  sem show. Teste novo: `TheMachineWaitsForTheGiantsBlowThroughTheWholeShow`.
- **T-GIGA-2 — textos de torre trocados por textos do chefe robô** (inglês, vão ao usuário para aprovação):
  "FLOOR DOWN!" → "CRACKED!"; "EACH FLOOR SHIFTS THE GATES / RAISES THE SHIELD / HEATS THE GUNS / TURNS A GATE" →
  "EACH CRACK …"; os avisos "FLOOR DOWN! …" → "CRACKED! GATES SHIFTED", "CRACKED! THE SHIELD IS BACK", "CRACKED! THE GUNS
  RUN HOT", "CRACKED! A GATE TURNED"; "A NEW TOWER" → "A NEW MACHINE"; "The towers come back tougher." → "The machines
  come back tougher."; "more units at the tower?" → "more units at the machine?"; descrição do SPRINTER "first to the
  tower." → "first to the machine.". O rótulo numérico de torre que ninguém usava (`NumberLabels.Tower`) saiu.
- **Versão:** `AndroidBundleVersionCode` 2 (o AAB com código 1 já foi ao teste interno).
- **Desempenho:** nada tocado (uma marca de espera e textos); gate 3x não repetido. O Mi 9T não estava ligado.
- **Validação:** cena, validadores, isolamento, EditMode (860) e PlayMode (34) passam; APK `Gigabolt-13`.

## 2026-12-03 — T-UPG: o jogo mostra que a loja deixa o exército mais forte (usuário: "A + B")

- **Palavras do usuário (teste do Gigabolt-12):** "Verificar se temos indicação pro usuário que ele pode comprar
  melhorias no shopping, por que se não fica parecendo que é só cosmético, talvez colocar como opção de upar as
  melhorias antes de começar o próximo nível, ou após perder um nível". Escolha entre três propostas: **"A + B"**.
- **Levantamento.** Afetam o jogo: as quatro melhorias (ARMY, DAMAGE, GATE BOOST, LAUNCH SPEED, seis níveis cada) e as
  elites (SPRINTER, WARDEN). PAINTS e HATS são só visuais. Antes, o único aviso era o ponto no botão SHOP da tela
  inicial, que acendia também para pinturas e chapéus; o cartão de resultado não falava de melhorias.
- **A — melhoria no cartão de resultado (vitória e derrota).** Um botão mostra a melhoria de próximo nível mais barato,
  em duas linhas: "UPGRADE DAMAGE  80" e o efeito ("+15% damage"). Um toque compra, o botão passa à seguinte. Sem
  moedas ele fica apagado e diz quanto falta ("DAMAGE:  25 TO GO"). Com tudo no máximo, some. Sendo a mais barata de
  todas, é também a mais barata que as moedas cobrem (`Progression.CheapestUpgrade`).
- **B — destaque só para o que fortalece.** O ponto do SHOP acende só com moedas para uma melhoria ou uma elite
  (`Progression.CanPowerUp`, no lugar de `CanBuyAnything`). Depois de uma derrota nessa condição, o botão "POWER UP"
  aparece ao lado do HOME e abre a loja na aba UPGRADES.
- **Economia (T-ECO):** preços e ganhos não mudam. As compras de melhoria acontecem mais cedo e sobram menos moedas para
  pinturas e chapéus. **Dificuldade:** cai um pouco na prática, sobretudo nos mundos 2 e 3, onde o DAMAGE chegava tarde.
  Nenhum número do jogo foi mexido.
- **Não escolhida:** C, uma tela de preparação antes de cada fase (um toque a mais em toda fase). Fica para depois, se
  os testes mostrarem que o aviso ainda passa despercebido.
- **Técnico (sessão):** o cartão cresceu de 1060 para 1250 de altura para caber o botão; o medidor do baú subiu 85 e a
  oferta de anúncio desceu 40. Encaixe conferido em 16:9, 19,5:9, 20:9 e 21:9 (`ScreenFitTests`). Textos novos em
  inglês, para aprovação do usuário: "UPGRADE <nome>", "<nome>:  <n> TO GO", "POWER UP".
- **Versão:** `AndroidBundleVersionCode` continua 2: nenhum AAB com o código 2 foi gerado, então o próximo AAB sai com 2.

## 2026-12-03 — Gigabolt-14 aceito no celular e textos do chefe aprovados (usuário, trazida pelo maestro)

- **Palavras do usuário:** "Sim, funcionou, aprovado."
- **Aceite:** A + B (o cartão de resultado vende a melhoria mais barata com um toque; após derrota com moedas, POWER UP
  abre a loja em UPGRADES; o ponto do SHOP só para melhorias e elites), commit `047e9c8`, jogado no Mi 9T.
- **Textos aprovados:** "CRACKED!" no lugar de "FLOOR DOWN!", os avisos de regra do chefe ("CRACKED! GATES SHIFTED",
  "THE SHIELD IS BACK", "THE GUNS RUN HOT", "A GATE TURNED"), "A NEW MACHINE" e "The machines come back tougher."
  (commit `59990d5`).
- **Próximo:** o AAB do teste interno ainda é o de versionCode 1; o próximo AAB assinado sai deste estado (code 2).

## 2026-12-04 — T-MUNDO: produção em todos os países, já (usuário, trazida pelo maestro)

- **Palavras do usuário:** "podemos adotar essa estratégia [soft launch em 7 países] quando a empresa tiver nome,
  caixa... agora o que queremos é provar que funciona, não precisamos testar metas agora, precisamos gerar receita".
- **O que muda:** a produção abre em todos os países. Isto substitui, por agora, a D9 (soft launch em 7 países
  europeus) e o soft launch da RT-10. A D23 (medição só com consentimento) continua a valer.
- **Política de privacidade (nova data: 4 de dezembro de 2026, nas duas línguas):** saiu "por agora o jogo só é
  distribuído no EEE, no Reino Unido e na Suíça" e "fora destas regiões a janela não aparece". Passa a dizer que a
  janela de consentimento pergunta em todos os países onde o jogo é distribuído e que nenhum anúncio é pedido antes
  da resposta.
- **Medição fora do EEE, o que a política diz:** a regra deixou de ser por região e passou a ser pela resposta: o
  jogo só mede com o "sim" na janela (armazenamento no dispositivo + uma finalidade de medição, com a Google como
  parceira); se a pessoa recusar, ou se a janela não lhe tiver feito essa pergunta, o jogo não mede nada. É o que o
  código faz (`MeasurementConsent.Decide`: com `IABTCF_gdprApplies = 1` vale o "sim" do TCF; sem isso só o
  consentimento próprio do jogo, que não existe, `ClaybreakMetrics.GameConsentGiven = false`), por isso a frase é
  verdadeira nos dois desfechos da conferência abaixo.
- **Conferência que ficou por fazer (da T-RT9a-3):** se, com a mensagem "Em todo o lado", o UMP grava
  `IABTCF_gdprApplies = 1` fora do EEE. Não deu para conferir agora: os APKs de teste usam o ID de app de teste da
  Google, que não tem a mensagem do usuário; só o AAB com o ID de produção a recebe, e só depois de o usuário a publicar
  (passo 9). Além disso o kit só liga a geografia de depuração "EEE", não a "fora do EEE". Consequência prática: se o
  UMP gravar 1, o Firebase mede fora do EEE com o "sim"; se gravar 0, fora do EEE não mede (só há receita de anúncios,
  sem números de retenção desses países). Nenhum dos dois casos contradiz a política. Conferir depois da produção, num
  aparelho fora do EEE ou com uma entrega do kit que ligue a geografia de depuração "outra".
- **Condição obrigatória antes da produção:** mensagem RGPD do AdMob com segmentação "Em todo o lado" publicada (passo
  9 do roteiro, do usuário) e a política nova publicada no site (o maestro publica o HTML). Sem a mensagem, fora da
  Europa a janela não apareceria e a política estaria errada.
- **Documentos ajustados:** `politica-de-privacidade.md`, `store/site/gigabolt/privacy/index.html` (gerado),
  `store/declaracoes.md` (países e linha do Firebase), `store/passo-a-passo-console.md` (passo 9 e países),
  `store/requisitos-play.md`. Sem mudança de código.

## 2026-12-04 — K.v4b do kit: a fábrica de modelos saiu do jogo (técnica da sessão; Fase B liberada pelo usuário)

- **Contexto:** o Gigabolt está na loja; o usuário liberou a Fase B do K.v4 do studiokit com aceite por qualidade
  (decisão T54 de lá). A primeira fatia leva para o kit o que serve a qualquer jogo.
- **O que mudou aqui:** `SimpleMeshData` (Editor), `Tools/blender/simple_mesh.py` e `preview.py` foram para o kit 0.23.0
  (`JungleDegree.StudioKit.Editor.SimpleMeshData`, `Tools~/blender`). Ficam no jogo o `bibopzi.py` (importa o exportador
  do kit pela pasta ao lado ou por `STUDIOKIT_BLENDER`), o `run.sh` (chama o do kit) e as constantes
  `UnitShapeAssets.ScriptsFolder`/`OutputFolder`. O validador confere o hash com `Problems(UnitShapeAssets.ScriptsFolder)`.
- **Prova de que nada muda na tela:** os 12 JSON regravados pelo Blender 5.3 só diferem no campo do hash; geometria,
  paleta e marcas iguais byte a byte. Sem folha antes × depois, sem gate 3× (nenhum desenho novo) e sem AAB: a mudança
  é só de ferramentas de Editor e entra no próximo AAB que houver.

## 2026-12-04 — K.v4c do kit: a fábrica de figurinhas saiu do jogo (técnica da sessão)

- **O que mudou aqui:** `Tools/art/bibopzi_atlas.py` e `rei_atlas.py` importam o empacotador do kit 0.24.0
  (`Tools~/art/sticker_atlas.py`, pela pasta ao lado ou por `STUDIOKIT_ART`) e ficam só com as listas (chapéus, vistas,
  máquinas, estados), as figuras da loja e os painéis da abertura. `StickerArt` e `ScrapKingArt` usam o
  `StickerSheet` do kit para o layout, a importação das texturas e os quads.
- **Prova de que nada muda na tela:** com os quadros guardados, as 4 folhas do Bibopzi, o layout e as figuras da loja
  saem iguais byte a byte às commitadas; nas máquinas, o script antigo e o novo dão os mesmos bytes sobre as mesmas
  fotos (as fotos refeitas agora pelo Blender diferem das commitadas em 1 a 13 pixels por folha, por 1 ou 2 níveis: ruído
  do render, por isso as folhas commitadas ficaram como estavam). Sem folha antes × depois, sem gate 3× e sem AAB.

## 2026-12-04 — K.v4d do kit (primeira metade): as peças de interface saíram do construtor de cena (técnica da sessão)

- **O que mudou aqui:** os ajudantes do `ClaybreakSceneBuilder` (página, pílula, cartão, legenda, rótulo, cápsula de
  moedas, encaixes) chamam o `UiBuilder` do kit 0.25.0 com a "pele" do jogo (cores por papel, pílula, Baloo 2 e os dois
  materiais de menu, folha de ícones). As cores com papel do `UiColors` (principal, dourado, coral, creme, tinta,
  indisponível, véu) leem o padrão do estúdio no kit (`UiRoleColors`); menta, céu, lilás e rosa continuam do jogo.
- **Prova de que nada muda na tela:** a cena refeita tem os mesmos 2310 objetos, iguais um a um quando se ignoram os
  identificadores internos. Sem folha antes × depois e sem AAB. O gate 3× da K.v4d fica para a segunda metade
  (tipografia e números), que é a que mexe em código que roda no aparelho.

## 2026-12-04 — K.v4d do kit (segunda metade): fonte, números e encaixe saíram do jogo (técnica da sessão)

- **O que mudou aqui:** `GameFonts` usa a fábrica de fonte do kit 0.26.0 (`SdfFontFactory`) e fica com o nome da fonte,
  os papéis e o desenho da estrela e da moeda; `FloatingNumbers` entrega os rótulos ao `FloatingLabelPool` do kit (o
  script e os campos na cena são os mesmos); `NumberLabels` usa o `NumberCache`; o `ScreenFitTests` usa o `ScreenFit` do
  kit e fica com a lista de telas.
- **Prova de que nada muda na tela:** a cena refeita tem os mesmos 2310 objetos, iguais um a um; o atlas da fonte, os
  seis materiais e a folha de ícones não mudaram (nenhum arquivo deles aparece alterado). Testes: cena, validador, isolamento, EditMode 879/0, PlayMode 36/0.
- **Gate 3× no Mi 9T Pro: pendente.** O aparelho recusa instalação pelo cabo; o `Gigabolt-medicao-15.apk` (este código) está
  na pasta Download dele. Passo do usuário: instalar esse APK e deixar a tela ligada; depois
  `RT2_SERIAL=1a4c333f RT2_SKIP_INSTALL=1 Tools/rt2-gate.sh kv4d-w4 60 20 /c/temp/rt4/Gigabolt-medicao-15.apk 4`. Nenhum AAB sai
  deste código antes desse gate.

## 2026-12-04 — K.v4e do kit: a síntese de som e as ferramentas de loja saíram do jogo (técnica da sessão)

- **O que mudou aqui:** `Tools/audio/clay_siege_audio.py` e `gigabolt_mech_audio.py` importam os blocos, as peças e a
  música em padrões do kit 0.27.0 (`Tools~/audio/synth.py`) e ficam com os sons e as cinco músicas do jogo;
  `audio_metrics.py` usa o `sound_metrics.py` do kit e fica com as pastas, os textos e a lista de eventos;
  `ClaybreakAudio` usa o `AudioClipImport` do kit e fica com a lista de clipes, os volumes e a vibração. Em
  `Tools/store`, os cinco scripts chamam os do kit (`Tools~/store`) e ficam com os dados do jogo; `kit_store.py` é o
  arquivo novo que acha a pasta do kit. Os comandos são os mesmos de antes.
- **Prova de que nada muda:** gerados antes e depois e comparados byte a byte: os 29 WAV (iguais aos commitados), a
  tabela de medidas e a página de escuta, a saída da conferência da ficha, a página da política, a conferência de 16 KB
  do `Gigabolt-15.apk` e os gráficos da loja (nenhum arquivo aparece alterado). Cena refeita com os mesmos 2310 objetos, iguais um a um; cena, validador, isolamento, EditMode 882/0, PlayMode 36/0.
- **Script do AAB (`Tools/store/build-signed-aab.ps1`):** o comando do usuário é o mesmo; a lógica passou para o kit
  (`signed-aab.ps1`), linha a linha, com os valores do jogo passados por parâmetro. Conferido só por leitura, análise de
  sintaxe e pelos erros que param antes de pedir senha. **Falta o build de teste do usuário**: no próximo AAB, conferir
  que o certificado mostrado no fim é o da chave de upload (se algo falhar, o script antigo está no commit anterior).
- **Sem gate e sem AAB novo:** só ferramentas e código de Editor mudaram; o jogo instalado é o mesmo. O gate 3× da K.v4d
  continua pendente (ver a entrada anterior).

## 2026-12-04 — Relatos dos primeiros jogadores da versão publicada (usuário, trazidos pelo maestro)

Relatos da esposa do usuário e de um amigo, com a 1.0 da loja. O que mudou no jogo (versionCode 3, ainda sem AAB):

- **Baú 3/3 que "não abria":** não havia falha de regra (o baú abria sozinho meio segundo depois, sem nada para tocar, e
  as moedas entravam). Passou a esperar o toque: o baú treme, a linha diz "TAP TO OPEN!", o toque abre com som; sem toque,
  abre sozinho em 4 s. As moedas continuam a entrar no fim do nível, com ou sem toque. Testes: `PlayerReportTests`.
- **Avisos de mecânica:** ficam na tela, com o jogo parado, até o jogador tocar ("TAP TO CONTINUE"; o toque só vale
  depois de meio segundo, para não fechar por engano).
- **Tutorial do primeiro nível:** uma mão animada mostra arrastar na corrida ("DRAG") e segurar no assalto ("HOLD"), até
  o jogador fazer cada gesto uma vez; fica guardado no save (`gesturesLearned`, campo novo, save continua na versão 7).
- **Settings:** o botão de saída diz "OK" quando alguma chave mudou e "BACK" quando nada mudou.
- **Contorno dos números:** metade da largura nos portões (0,4 → 0,2) e no número que salta (0,18 → 0,09); o contador e
  as linhas do HUD ficam em 0,15 (eram 0,22), porque estão sobre a pista clara. Sem contorno nenhum, o número branco some
  nos painéis claros e as linhas do HUD somem na pista: fica só como opção na folha.
- **Textos novos, por aprovar:** "TAP TO OPEN!", "TAP TO CONTINUE", "DRAG", "HOLD", "OK".
- **Testes:** cena, estilo, validador, isolamento, EditMode 884/0, PlayMode 41/0 (os demais só rodam a pedido).
- **Publicação:** nada vai para a loja antes de o usuário aprovar a folha antes/depois. Gate 3× no Mi 9T Pro pendente,
  com o `Gigabolt-medicao-16.apk` (cobre também a K.v4d).

## 2026-12-04 — Design review das telas (usuário: "a IA faz"; relato: "parece mal espalhados os botões, as barras levels")

Revisão feita pela sessão sobre as capturas de todas as telas nos formatos do Mi 9T Pro (19,5:9) e do OPPO (20:9). A
régua: nos jogos de topo do gênero as peças de uma tela partilham uma margem e uma largura, o botão principal é o mais
largo, nada fica inclinado por cima de outro botão e o texto sobre o jogo tem fundo próprio. O que mudou:

- **Início:** cartão do mundo, barra de níveis e baú numa coluna só (tinham três larguras); PLAY com a largura do par
  SHOP / WORLDS; GIFT reto, na margem direita, por cima do PLAY (estava inclinado sobre o canto dele); SETTINGS e moedas
  na mesma margem e altura.
- **HUD:** ARMY, LEVEL e moedas numa linha (três alturas antes), ELITES por baixo de ARMY; a dica assenta numa pílula de
  tinta translúcida (branca sobre a pista clara, quase não se lia).
- **Aviso e tutorial:** "TAP TO CONTINUE" dentro do cartão, em coral; "DRAG" e "HOLD" no laranja dos títulos.
- **Ajustes:** cartão do tamanho do conteúdo (cresce um botão onde as opções de privacidade aparecem), créditos dentro
  do cartão em tinta (eram brancos sobre a pista).
- **Loja e mundos:** abas, faixa do exército, provador e lista com a mesma margem (eram quatro).
- **Resultado e continuar:** baú e cartão com a mesma largura; NEXT / AGAIN com a largura do UPGRADE; mais respiro
  entre os botões empilhados.
- **Como fica preso:** a grade é do kit 0.28.0 (`ScreenFit.SideMargin` 60, `Gap` 24, `UiBuilder.Column`, `Plate`) e o
  teste de encaixe chama `ScreenFit.CheckGrid` nos quatro formatos (decisão T60 do kit).
- **Fora desta entrega:** o vazio no topo do cartão de derrota (sem estrelas) e a segunda linha partida das linhas de
  mundo trancado ("Locked: beat the WORLD 1 boss and ★ 10") pedem mudança de texto ou de conteúdo: ficam para o usuário.
- **Testes:** cena, estilo, validador, isolamento, EditMode 886/0, PlayMode 41/0. **Nada publicado:** a folha antes ×
  depois por tela foi ao maestro; o `Gigabolt-16.apk` e o de medição são de antes desta revisão (itens dos relatos).

## 2026-12-04 — Relatos dos jogadores e design review aprovados (usuário, trazida pelo maestro)

- **Decisão do usuário:** "Aprovo tudo". Cobre as cinco folhas antes × depois (relatos, contorno dos números e as três do
  design review), com o **contorno fino** nos números, o design review das telas e os textos novos "TAP TO OPEN!",
  "TAP TO CONTINUE", "DRAG", "HOLD" e "OK".
- **Já aprovados antes:** "UPGRADE <nome>", "<n> TO GO" e "POWER UP", com o APK 14 ("Sim, funcionou, aprovado").
- **Próximo:** gate 3× no Mi 9T Pro com o `Gigabolt-medicao-17.apk` (cobre também a K.v4d); passando, o código vai para
  o remoto e o usuário gera o AAB de versionCode 3.

## 2026-12-04 — Gate 3× no Mi 9T Pro: relatos, design review e K.v4d passam (medição da sessão)

`Gigabolt-medicao-17.apk` (versionCode 3, instalado à mão pelo usuário), Mi 9T Pro, Android 10, Vulkan, bateria 100%,
28 °C, mundo 4 (o mais pesado), 20 s cada. Limites: CPU e GPU p95 ≤ 11 ms, quadro p95 ≤ 33,3 ms no assalto e ≤ 16,7 ms
na corrida, menos de 5% dos quadros acima de 50 ms, PSS ≤ 450 MB.

- **Assalto** (`relatos17-w4`, 299 a 300 unidades no ar, 12/12 projéteis): quadro p95 16 ms, máximo 17 ms, 0% acima de
  50 ms, nenhum quadro perdido; CPU p95 até 6,3 ms (8,4 na primeira janela, de arranque); GPU p95 até 7,6 ms (9,4 na
  primeira); PSS 324 MB. **Passa.**
- **Corrida** (`relatos17-run4`, exército 300): três medições seguidas. Quadro p95 17, 16 e 16 ms (o medidor conta em
  milissegundos inteiros; máximo 17 ms nas três, nenhum quadro perdido, 62,4 fps); CPU p95 até 5,8 ms (8,1 no arranque);
  GPU p95 até 8,2 ms (9,4 no arranque); PSS 308 a 315 MB. A primeira ficou no limite de 16,7 por arredondamento e as duas
  repetições deram 16: **passa**, com esta ressalva anotada. Os limites não foram mexidos.
- **Nota:** a primeira tentativa do assalto foi descartada: o jogo já estava aberto no aparelho e a medição não entrou
  no nível de gate (sem linhas de medição); repetida com o jogo fechado.
- Cobre também a K.v4d (peças de interface, fonte e números vindos do kit), que estava com o gate pendente.
- **Próximo:** código no remoto; o usuário gera o AAB de versionCode 3 com `Tools/store/build-signed-aab.ps1` (é também o
  build de teste do script que passou para o kit na K.v4e).

## 2026-12-06 — Plano de crescimento orgânico: fichas F0 a F9 aprovadas (usuário, trazida pelo maestro)

- **Decisão do usuário:** aprovou a recomendação de todas as fichas de `store/crescimento-organico.md` (F0 a F9).
- **F0 = A:** corrigir no Console a Segurança dos dados (a página pública dizia "não recolhe nem partilha"; as respostas
  certas estão em `store/declaracoes.md`). Passo do usuário.
- **F1 = A:** nome de programador "Jungle Degree" no Console. Passo do usuário.
- **F2 = A (revê a D10):** fichas traduzidas antes do jogo traduzido, cada uma com a linha "os textos do jogo estão em
  inglês". Ordem: pt-BR, espanhol (es-419, o mesmo texto em es-ES e es-US) e indonésio já; pt-PT, francês e alemão na
  semana seguinte. Passo do usuário (colar no Console).
- **F3 = A:** descrição curta "Multiply your robot army at math gates, build a giant and smash the Scrap King.", primeira
  linha "A robot crowd runner…" e "STORM THE MACHINES" reposto. A variante "Crowd runner with math gates…" fica para a
  experiência localizada.
- **F4 = A:** capturas com legenda e nova ordem (300 robôs em 1.º); ícones B (exército + ×2) e C (gigante) para uma
  experiência de gráficos de 8–12 semanas, a 50%.
- **F5 = A:** pedido de avaliação (2 sessões + AAB do usuário). **Ainda não começa.**
- **F6 = A:** modo trailer, vídeo da loja e 3 vídeos por semana. **Espera** a avaliação do projeto youtubeGen pelo maestro.
- **F7 = A:** um post de lançamento por comunidade (um por dia), post-mortem em r/gamedev, #screenshotsaturday, e-mail único
  a 5–8 veículos com kit de imprensa.
- **F8 = A:** promoção cruzada no studiokit quando o 2.º jogo tiver página de pré-registo.
- **F9 = A:** estudo à parte sobre a D6 (intersticial). **Ainda não começa**; nada muda sem nova decisão.

## 2026-12-07 — F0 feita: Segurança dos dados corrigida e enviada para revisão (usuário)

- **Passo do usuário (passo 1 de `store/passo-a-passo-crescimento.md`):** preencheu a Segurança dos dados no Console como
  em `store/declaracoes.md` — recolhe e partilha: sim; cifrado em trânsito: sim; sem criação de conta e sem login com
  contas de fora; exclusão de dados: sim, URL `https://jungledegree.com/gigabolt/privacy/`; tipos: localização aproximada,
  interações com o app, diagnóstico, dispositivo ou outros IDs (recolhidos e partilhados, não efémeros, obrigatórios). Enviada
  para revisão em 2026-12-07.
- **Falta:** depois de aprovada, conferir que a página pública já não diz "No data collected".

## 2026-12-07 — F4: ícones de capa D, E, F no lugar de B e C (usuário pediu; avanço aprovado em 2026-12-07)

- **Pedido do usuário:** ao ver os ícones B e C, perguntou se dava para ter um ícone com mais acabamento. Aprovou a
  recomendação (ícone de capa renderizado a partir do modelo do Bibopzi, mais polido que o jogo mas fiel a ele) e o
  avanço em 2026-12-07.
- **Feito:** `docs/store/graficos/icone-d-512.png`, `icone-e-512.png`, `icone-f-512.png` (512x512, PNG de 32 bits,
  opaco) e a folha de leitura `icones-comparacao.png` (A, B, C, D, E, F em 512, 96 e 48 px, cantos arredondados como no
  Play, fundo claro e escuro, linha da busca).
  - **D — "Soco":** o rosto do capitão (pintura ardósia `CrowdLeader.CaptainSlate`, faixa e mola douradas) a dar um
    soco, raios dourados.
  - **E — "À frente do exército":** o capitão a correr à frente do exército rosa (magenta da vitrine), fundo dourado a roxo.
  - **F — "O gigante":** o gigante na pintura laranja e azul da captura 04, na pose "GIGA!" do jogo, visto de baixo,
    sobre pinheiros pequenos do mundo de neve.
- **Como:** `Tools/blender/icone_capa.py` (Blender 5.3, sempre com `timeout`) põe o mesmo Bibopzi do pacote do elenco
  (`bibopzi_figurinhas.bibopzi`, D45 = B) em poses novas (soco; os braços abertos pedem `arm_side`), com contorno 1,5×
  mais grosso e luz de recorte nos materiais toon; `Tools/art/icone_capa.py` desenha o fundo (degradê radial e raios), o
  contorno exterior de autocolante, o exército e os pinheiros, reduz de 1024 para 512 e monta a folha. Sem texto, selos
  nem IA generativa; nada que o jogo não tenha. O conteúdo principal fica no círculo de 80 % (a máscara do Play corta os
  cantos).
- **Leitura em 48 px:** D é a mais forte (o rosto ocupa o ícone, contraste escuro sobre dourado); F lê bem (laranja
  sobre azul); E é a mais carregada, mas o líder continua a ler-se e é a única que diz "exército". B vira uma mancha;
  A e C leem, mas moles e sem contorno.
- **Recomendação (técnica, desta sessão):** a experiência do passo 6 usa **D e E** (o Console compara até 2 variantes
  com a atual): o melhor ícone de personagem contra a hipótese da auditoria (multidão vende o género). F fica de reserva
  para uma segunda experiência. `passo-a-passo-crescimento.md` passo 6 e `crescimento-organico.md` atualizados.
- **Declaração de recursos de IA no Console:** "Não rotular recursos" é a resposta certa para estes ícones (nenhuma IA
  generativa no processo).
- **Não muda:** o ícone do celular (launcher) e `icone-512.png`. Só mudam se uma variante ganhar, num AAB futuro. Nada
  foi enviado ao Console.
- **Para o kit (não feito aqui; outra sessão escreve no studiokit):** a parte genérica pode ir para o
  `com.jungledegree.studiocast` como "render de cartaz": de `Tools/blender/icone_capa.py`, `thicken_outline`, `add_rim`,
  `poster_scene`, `pose_root`, `poster_render` e o `_limbs` com `arm_side` (melhor como parâmetro opcional do próprio
  `limbs` do `bibopzi_conceitos`); de `Tools/art/icone_capa.py`, `radial`, `rays`, `sticker`, `fit`, `tint`,
  `mask_rounded`, `pine` (este talvez fique no jogo) e `sheet` (folha de leitura de ícones). Fica no jogo: as tintas, as
  poses e câmaras (`VARIANTS`) e a composição de cada ícone.

## 2026-12-07 — Experiência de ícones com D e E (usuário)

- **Decisão do usuário:** viu a folha `store/graficos/icones-comparacao.png` e aprovou **D** (o herói a dar um soco, fundo
  laranja) e **E** (o herói à frente do exército, fundo roxo) como as duas variantes da experiência de ícones (passo 6 de
  `store/passo-a-passo-crescimento.md`). F fica de reserva. O ícone dentro do jogo só muda se uma variante ganhar.

## 2026-12-07 — F5: pedido de avaliação no jogo (sessão da F5; técnicas decididas pela sessão)

- **O que entrou:** ao tocar **NEXT depois de uma vitória**, o jogo pede o cartão oficial de avaliação do Google Play
  (Play In-App Review API). A primeira vez quando o chefe do mundo 1 já foi vencido ou na **7.ª vitória**, o que vier
  primeiro (na prática a 7.ª vitória: o chefe é o 10.º nível); depois **no máximo 1 vez a cada 30 dias e 3 vezes no
  total**. Sem prémio por avaliar e sem pergunta antes do cartão. Nesse toque o intersticial não é chamado (desligado
  pela D6, de qualquer forma): nunca os dois no mesmo toque. Botão **RATE** nas Settings (dourado, por cima de PRIVACY
  POLICY), que abre `https://play.google.com/store/apps/details?id=<pacote>` (no celular abre a Play Store).
- **Save versão 8** (era 7): `reviewAsks` e `reviewLastDay` (dia local, como o presente diário). Migração 7 → 8 começa
  a contagem em zero e ignora campos de avaliação que uma edição à mão tenha posto num save 7. Fixtures novas
  `v7-world1-cleared.json` e `v7-hand-edited-review.json`. Atenção: um APK antigo (save 7) instalado por cima de um save 8
  não o lê (começa do zero e guarda o original em `Claybreak.Save.backup.unreadable`); pela Play não há volta de versão.
- **A contagem é gravada antes de pedir o cartão** (um crash nunca faz pedir duas vezes). O próximo nível começa quando a
  API responde, ou ao fim de 8 s com o jogo à frente (`ClaybreakReview.CallbackTimeout`), para nunca prender o jogador.
- **Decisão técnica — biblioteca nativa em vez do plug-in Unity:** o pacote Unity da Google (`com.google.play.review`
  1.8.4, que existe no OpenUPM) depende de `com.google.play.core`, que traz `com.google.external-dependency-manager`, um
  segundo gestor de dependências que colide com o `com.unity.external-dependency-manager` que o AdMob já usa — a mesma
  razão do Firebase nativo (T-RT8b-1). Entrou a biblioteca oficial do Google no Maven do Google,
  `com.google.android.play:review:2.0.2` (a última; dependências `play-services-basement` 18.4.0, `play-services-tasks`
  18.2.0, `core-common` 2.0.4; AAR de 178 KB), num módulo `Assets/Plugins/Android/PlayReview.androidlib` (sem permissões,
  sem mexer no `mainTemplate.gradle`). O jogo chama-a por JNI (`PlayInAppReview`). O validador de monetização confere a
  dependência única e fixa, a ausência de permissões e que nenhum plug-in Unity da Play entra no manifesto de pacotes.
- **Fora do Android** (Editor incluído) o pedido não faz nada e devolve logo. **No Android**, o cartão só aparece num app
  instalado pela Play Store e dentro da quota do Google; num APK instalado à mão a API conclui sem mostrar nada (não é
  erro). Builds de medição/desenvolvimento aceitam `--ez fakeReview true` para usar o `FakeReviewManager` da biblioteca
  (prova a ponte JNI num celular sem instalação da loja; também não mostra cartão).
- **Segurança dos dados:** o jogo não envia nada à API além do pedido; o cartão e a avaliação são do Google Play.
  `declaracoes.md` não foi mudado; não confirmado na ficha da biblioteca no Google Play SDK Index (rever antes do envio).
- **versionCode 4** (o 3 é o que está em produção).
- **Provas (2026-12-07):** cena reconstruída (botão `Settings/Safe/Rate`), validador do jogo PASS, isolamento do kit PASS;
  EditMode 917 testes, 906 passam, 9 ignorados, 2 falham — os 2 `StickerStandardTests` do kit, que já falhavam sem GPU
  (`-nographics`) na corrida da F6, sem relação com esta mudança; PlayMode 82, 43 passam, 39 ignorados (capturas que pedem
  GPU), 0 falhas, com os 2 testes novos (NEXT depois da 7.ª vitória pede uma vez e conta no save, sem intersticial; antes
  disso nunca pede). APKs de jogo e de medição gerados: `versionCode='4'`, classes `ReviewManagerFactory` e
  `FakeReviewManager` no dex, nenhuma permissão nova. OPPO não estava ligado (nada instalado); o APK de medição ficou em
  `Download/Gigabolt-f5-medicao-4.apk` no Mi 9T Pro, por instalar.
- **Gate 3× não corrido:** o caminho de jogo não muda. O pedido só acontece no toque de NEXT no ecrã de resultado (o nível
  de gate nunca mostra resultado), e por quadro só se soma uma verificação de um booleano (`WaitForReview`).
- **Cena:** a reconstrução também regravou `_Cells` em 3 materiais de autocolante (propriedade do shader do kit 0.31.0,
  saída normal do builder).
- **Para o kit (não feito aqui; outra sessão escreve no studiokit):** `Assets/Claybreak/Runtime/ReviewPrompt.cs` vai
  inteiro (já não nomeia jogo nem tema): `ReviewPolicy`, `ReviewRules` (regras de frequência), `IReviewPrompt` e
  `PlayInAppReview` (ponte JNI com o modo fake), num assembly novo do kit (ex.: `JungleDegree.StudioKit.Review`, ao lado
  do Ads/Analytics), com os testes genéricos de `ReviewRulesTests`. O módulo `PlayReview.androidlib` e a regra do
  validador ficam no jogo (como o Firebase: o kit não traz SDKs). Fica no jogo: `ClaybreakReview` (marco "chefe do mundo
  1 ou 7.ª vitória", política 3×/30 dias, onde a contagem vive no save, o extra `fakeReview`), a chamada no NEXT do
  `ClaybreakFlow` e o botão RATE. O tempo-limite de 8 s pode ir para o kit como ajudante genérico se um 2.º jogo o usar.

## 2026-12-07 — F9: intersticial leve ligado (opção B; reabre a D6) (usuário)

- **Decisão do usuário:** opção **B** de `estudo-intersticial.md`: intersticial só depois de vitória, ao tocar NEXT, a
  partir da fase 4 do jogo, no máximo 1 a cada 3 fases e com mínimo de 90 s, nunca a seguir a um premiado nem ao pedido de
  avaliação (F5). Substitui a D6 (que o deixava desligado).
- **Ordem:** entra no mesmo AAB da F5, antes do teste pago no Google Ads (50–100 €).
- **Regra de recuo:** desligar se o D1 cair mais de 5 pontos ou houver queixas de jogadores.
- **Passo do usuário:** criar a unidade intersticial no AdMob; o ID fica no ficheiro privado, fora do repositório.

## 2026-12-07 — F9 = B no jogo: intersticial leve ligado, no mesmo AAB da F5 (sessão da F5; técnicas decididas pela sessão)

- **O que entrou:** `MonetizationContent.InterstitialOn = true`. O intersticial só pode aparecer no NEXT depois de uma
  vitória, nunca a seguir a um premiado escolhido nesse resultado e nunca no NEXT que pede a avaliação (F5: o pedido tem a
  vez primeiro; o validador confere essa ordem no código).
- **Limites guardados no save** (`ClaybreakInterstitial`, regras puras em `InterstitialRules`):
  - **A partir da fase 4 do jogo:** a primeira oportunidade é o NEXT depois da **4.ª vitória** do jogo
    (`levelsWon >= 4`, contado no save, não por sessão). Leitura conservadora de "a partir da fase 4" (protege o D1).
  - **No máximo 1 a cada 3 fases:** `interstitialLevels` conta as fases terminadas (vitórias e derrotas) desde o último;
    precisa de 3.
  - **Mínimo de 90 s:** `interstitialLastShown` (segundos UTC); a distância conta nos dois sentidos (relógio mudado não
    antecipa nem trava).
  - O `InterstitialPacing` do kit (por sessão) fica por cima com 90 s no início de cada sessão e 90 s entre dois
    (contagens de fases a 1, porque quem conta fases é o save).
- **Save:** continua na **versão 8** (a da F5, ainda não publicada) com os dois campos novos; a migração 7 → 8 começa-os
  em zero, por isso quem atualiza vê o primeiro intersticial 3 fases depois, nunca logo no primeiro NEXT.
- **Evento `interstitial_ad`** com `outcome` = `shown` / `not_loaded` / `not_due`, uma vez por NEXT depois de vitória que
  chega à vez do intersticial (não no NEXT do pedido de avaliação nem depois de um premiado). É do jogo
  (`ClaybreakMetrics.InterstitialAd`), não da lista fechada do kit (o kit não foi mexido): vai pelo mesmo sink e só com
  a mesma regra de consentimento (`PlayerMetrics.CollectionAllowed`). `not_due` cobre também a pausa de sessão do kit
  (anúncio carregado mas cedo de mais).
- **Validador:** a guarda da D6 ("intersticial desligado") foi trocada por: interruptor igual ao do asset; limites da
  opção B (fase 4, 1 em 3, 90 s); pausa de sessão do kit de 90 s ou mais; uma só chamada ao intersticial, no NEXT, depois
  do pedido de avaliação e dos limites do save; os 4 eventos do kit mais o `interstitial_ad` do jogo.
- **ID da unidade:** o asset continua com a unidade vazia, por isso Editor, testes, APKs de jogo e de medição usam o
  intersticial de teste do Google. O AAB da loja lê `interstitialAdUnitId` do `admob-ids.json` privado (mesma conta do
  app, não de teste). **Sem ele o AAB não sai**: `Tools/store/build-signed-aab.ps1` para logo no início, antes das senhas,
  com a mensagem "has no interstitialAdUnitId", e `ClaybreakAdMob.Load` volta a recusar dentro do build. Hoje o ficheiro
  privado ainda não tem o campo (confirmado só pelo nome da chave, sem ler valores).
- **Documentos:** `declaracoes.md`, `data-safety.md` e a tabela técnica de `politica-de-privacidade.md` dizem agora
  "intersticial ligado" e 5 eventos. Nada muda no formulário de Segurança dos dados nem no texto publicado da política
  ("O jogo mostra anúncios do Google AdMob" já cobre). Passo do usuário: `store/passo-a-passo-crescimento.md`, passo 7.
- **Gate 3× não corrido:** nada muda na renderização nem no caminho de jogo; o intersticial só abre no ecrã de resultado
  (o nível de gate nunca o chama). Teste com anúncio real de teste no celular: fica para quando o OPPO estiver ligado.
- **Para o kit (não feito aqui; outra sessão escreve no studiokit):** `InterstitialRules.cs` vai inteiro
  (`InterstitialPolicy`, `InterstitialOutcome`, `InterstitialRules`), ao lado do `InterstitialPacing`, com os testes
  genéricos de `InterstitialRulesTests`; o `interstitial_ad` entra na lista fechada de `PlayerMetrics` (método
  `InterstitialAd(outcome)`, 5.º evento, e o validador do kit/Wild Pack passa a contar 5) e o `ClaybreakMetrics` deixa de
  o mandar por conta própria; `InterstitialAdService.ShowIfDue` pode devolver o `InterstitialOutcome` (hoje o jogo deduz
  "não carregado" de `IsLoaded`). Fica no jogo: `ClaybreakInterstitial` (números da opção B e onde vivem no save), a
  chamada no `ClaybreakFlow`, o campo `interstitialAdUnitId` do `ClaybreakAdMob` e a verificação do script do AAB.
