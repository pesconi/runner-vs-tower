# Gigabolt — estudo do intersticial (F9: reabrir a D6)

Escrito em 2026-12-07 (sessão filha do maestro, só estudo). **Nada mudou no jogo, no kit, no Play Console nem no
AdMob.** Lido: D6, T-RT7-1..3, D38 e o registo F0–F9 em `decisoes.md`; `store/crescimento-organico.md` (secção 7 e
F9); GDD 7.1–7.4; `store/declaracoes.md`; o código do kit (`Runtime/Ads/InterstitialAdService.cs`,
`InterstitialPacing.cs`, `AdUnitSettings.cs`, `Runtime/Analytics/PlayerMetrics.cs`) e do jogo
(`ClaybreakFlow.cs`, `ClaybreakAds.cs`, `Editor/MonetizationContent.cs`, `Editor/MonetizationValidation.cs`).

Legenda de fiabilidade das fontes: **[A]** oficial (Google), **[B]** relatório de rede de anúncios com dados próprios
(viés comercial, mas números reais), **[C]** blogue/guia de fornecedor (opinião ou regra prática), **[I]** inferência
nossa.

---

## 1. Situação hoje

**Premiados (D6 + D38 = manter):** dois momentos, ambos opcionais, com o ganho escrito no botão e só com anúncio
carregado:

| Momento | Onde | Quantas vezes |
|---|---|---|
| Dobrar as moedas | Ecrã de resultado | 1× por resultado (vitória ou derrota) |
| Continuar | Assalto, quando o exército cai (≥ 10 unidades na linha) | 1× por fase, "NO THANKS" claro |

Numa sessão de ~6 fases o jogador vê até ~6 ofertas de dobrar e 0–2 de continuar; quantas aceita não se sabe ainda
(evento `rewarded_ad` oferecido/aceite/ganho existe, a amostra é minúscula).

**Intersticial:** está **pronto e desligado**. O kit tem `InterstitialAdService` (não carrega nada enquanto desligado,
espera o consentimento UMP, mantém um anúncio pré-carregado, chama sempre o jogo de volta) e `InterstitialPacing`
(limites como dado, testados). O jogo já o chama no sítio certo: **só depois de uma vitória, ao tocar NEXT**, nunca
logo a seguir a um premiado escolhido nesse resultado, com o áudio do jogo em pausa. Interruptor:
`MonetizationContent.InterstitialOn = false`; limites [P] de hoje: 3 fases e 180 s antes do primeiro, 3 fases e 180 s
entre dois. O validador `MonetizationValidation` **falha** se o interruptor for ligado (guarda da D6) e exige
≥ 2 fases e ≥ 60 s antes do primeiro. Não há unidade de intersticial no AdMob (o ficheiro de IDs fora do repositório
só tem a do premiado).

**Receita observada:** 17 instalações, ~0,70 € → **~0,04 € por instalação**. Amostra minúscula: uns poucos jogadores
ativos fazem este número, e parte pode ser do próprio estúdio (as visualizações próprias não devem contar e não se
deve clicar). Serve de ordem de grandeza, não de base de projeção.

---

## 2. Mercado: quanto rende um intersticial

### eCPM (receita por 1.000 impressões), Android

| Região / país | Intersticial Android (USD) | Fonte | Fiab. |
|---|---|---|---|
| EUA | ~14 | Appodeal, Q4 2024, citado por Adapty | B |
| Reino Unido | ~8,5 | idem | B |
| Coreia do Sul | ~11 | idem | B |
| Europa (média) | ~3,6 a 5,3 | Appodeal Q4 2024 lido de gráfico; Playio 2026 | B / C |
| Ásia-Pacífico (média) | ~5,5 | Appodeal Q4 2024 lido de gráfico | B |
| Brasil, Índia, Indonésia | não encontrado em fonte pública recente; regra de mercado: 0,5–2 | — | I |
| Tendência casual Android | −11% ano a ano, perto do mínimo de 3 anos | TopOn H1 2025 | B |

Cuidados:
- Estes números vêm de redes **com mediação** (vários compradores a competir). O Gigabolt usa só AdMob sem mediação;
  um estúdio pequeno costuma ficar **abaixo** destas médias [I].
- Na UE/EEE, jogadores que recusam anúncios personalizados no UMP recebem anúncios não personalizados, com eCPM mais
  baixo [I].
- As fichas traduzidas (F2) puxam para pt-BR, espanhol e indonésio: países de eCPM baixo. Uma mistura realista do
  Gigabolt fica **~1,5–5 € de eCPM médio** [I]; uso **3 €** como valor central.

### Impressões por jogador por dia

| O que dizem | Fonte | Fiab. |
|---|---|---|
| Hiper-casual: começar com 3–4 intersticiais + 2–3 premiados por dia; subir para 5–7 se a retenção aguentar | CAS.ai | C |
| A partir da 5.ª–6.ª impressão do dia a receita extra encolhe e o risco de abandono não | Playio (estudo citado sem origem verificável) | C, fraco |
| A carga aceitável depende do género: hiper-casual tolera muito, jogos com progressão toleram menos | Unity | C |

O Gigabolt fica entre hiper-casual e casual (tem mundos, loja, melhorias e chefes): a carga deve ficar **abaixo** da do
hiper-casual puro [I].

---

## 3. Efeito na retenção e frequência segura

**O que há de evidência:** não encontrei estudo público independente que meça a curva frequência → retenção. O que
existe são guias de redes (Unity, CrazyGames, CAS.ai) e relatos de experiências (PocketGamer.biz: +24% de receita de
intersticial só mudando o **sítio** do anúncio, sem mexer na frequência). Todos dizem o mesmo: **o sítio pesa mais que
o número**, e o método é medir D1/D7 ao lado da receita e baixar a frequência se a retenção cair sem ganho que pague
[C]. A Unity sugere olhar 2 semanas depois de mudar [C].

**Regras propostas para o Gigabolt** (as marcadas ✔ já estão no código):

| Regra | Porquê |
|---|---|
| ✔ Só entre fases, depois de uma **vitória**, ao tocar NEXT | Pausa natural; o jogador acabou de ganhar e escolheu continuar |
| ✔ Nunca no meio da jogada, nunca depois de derrota | Derrota + anúncio forçado é a combinação que mais irrita |
| ✔ Nunca logo a seguir a um premiado escolhido | Evita dois anúncios seguidos |
| ✔ Pré-carregado; se não houver anúncio, o jogo segue sem esperar | Nada de ecrã preto nem espera |
| Nunca antes da **fase 4 do jogo** (no total, não por sessão) | Proteger a primeira experiência, que decide o D1. Hoje o kit conta só por sessão: falta um limite "fases concluídas no total" |
| Mínimo de **3 fases** e **90 s** entre dois | Cada fase dura ~60–90 s com o resultado: ~1 anúncio a cada 3–5 min de jogo |
| Nada nos primeiros **90 s** de cada sessão | Abrir o jogo e levar anúncio parece "ao abrir o app" |
| Nunca no mesmo NEXT em que aparece o pedido de avaliação (F5) | A F5 usa o mesmo momento (NEXT depois de vitória); dois cartões seguidos estragam os dois |
| Limite diário (ex.: 12/dia) e limite por unidade no AdMob (frequency capping) | Rede de segurança contra erro de código |

**Diretrizes do AdMob** [A]: intersticial só em transições naturais entre conteúdos; não ao abrir nem ao sair do app;
não depois de cada ação do jogador; não pode aparecer de surpresa (pré-carregar e mostrar no momento previsto); o
jogador tem de perceber que está num anúncio e poder fechá-lo. O AdMob permite pôr um **limite de frequência por
unidade** na própria consola.

---

## 4. Regras do Play e do AdMob

| Regra | O que diz | Gigabolt |
|---|---|---|
| Play — Better Ad Experiences (desde 30-09-2022) [A] | Proibido intersticial de ecrã cheio **inesperado**, quando o jogador escolheu fazer outra coisa; permitido em pausas naturais "como o fim de uma fase"; proibido vídeo de ecrã cheio antes do ecrã de carregamento | Cumpre: só no NEXT depois de vitória |
| Play — fechar o anúncio [A] | Intersticial de ecrã cheio tem de poder fechar-se ao fim de 15 s; os que não interrompem (ex.: depois do ecrã de pontuação num jogo) podem durar mais; alvo de fechar visível, sem clique acidental | O botão é do SDK do Google; o jogo não o cobre |
| AdMob — implementações proibidas [A] | Ao carregar ou sair do app; inesperado; repetido a cada clique; em ecrãs sem conteúdo; layout que leve a cliques acidentais | Cumpre com as regras da secção 3 |
| Play — Famílias [A] | Só se aplica a apps para crianças ou com público que inclua menores de 13 | **Não se aplica:** público 13–15, 16–17, 18+, não destinado a crianças (D25). Se o Console um dia disser que o jogo "pode atrair crianças", parar e rever (`declaracoes.md` secção 3) |
| Segurança dos dados | Mesmo SDK do premiado, mesmos dados | **Não muda** (F0 já declara AdMob) |
| Classificação de conteúdo | "Contém anúncios" já está declarado | **Não muda** |
| Classificação máxima dos anúncios no AdMob | PG hoje | Manter PG para a unidade nova |

**Conclusão:** ligar o intersticial **não muda nenhuma declaração** no Console nem a política de privacidade (que já
cobre o AdMob). Muda o contrato com o jogador, não o legal.

---

## 5. Opções, receita por 1.000 instalações e risco

**Modelo** [I]: dias ativos por instalação nos primeiros 90 dias ≈ 3–5 (com D1 ~30% e D7 ~10%, as metas do soft
launch); eCPM 1,5–5 € (central 3 €); preenchimento ~90%; uma parte dos jogadores nunca chega à fase 4. A receita dos
premiados de hoje é ~40 € por 1.000 instalações (amostra minúscula).

| Opção | Regras | Impressões por instalação (90 d) | Receita extra / 1.000 inst. | Risco na retenção |
|---|---|---|---|---|
| **A** Só premiados | Como hoje | 0 | 0 € (total ~40 €) | Nenhum |
| **B** Leve | A partir da fase 4 do jogo; 1 a cada 3 fases; mínimo 90 s; só no NEXT depois de vitória | ~3–7 | **~5–35 €, central ~15 €** (total ~55 €, +~35%) | Baixo: ~1 anúncio a cada 3–5 min de jogo, só em vitória |
| **C** Moderado | A partir da fase 3; 1 a cada 2 fases; mínimo 60 s; também depois de derrota | ~6–12 (menos dias ativos se o D1 cair) | **~10–60 €, central ~25 €** | Médio: D1 pode perder alguns pontos; derrota + anúncio gera reclamações |
| **D** B + "remover anúncios" | Compra única ~2,99 € que tira o intersticial (premiados ficam) | — | **+~2–10 €** (1–5 compradores por 1.000, ~2 € líquidos cada) | Baixo; dá saída a quem se irrita |

Leitura: C rende ~10 € a mais que B por 1.000 instalações e arrisca o D1, que é o que torna o teste pago (Google Ads)
viável. A diferença entre B e C é pequena demais para justificar o risco com tão poucos jogadores.

### O que D implica para o usuário

- **Conta de comerciante no Play Console** (perfil de pagamentos da organização): morada física da empresa, NIF/IVA
  português de 9 dígitos, conta bancária em Portugal; Portugal é local suportado [A]. A conta de organização já tem
  D-U-N-S e estatuto de comerciante UE (requisitos-play.md secção 5), por isso parte já está feita.
- **Taxa do Google:** 15% no primeiro milhão de USD por ano (programa de taxa reduzida, a confirmar no Console) [A].
  O Google cobra o IVA do comprador nos países onde é responsável pelo imposto; a receita líquida entra na empresa e
  tem de ir à contabilidade (fatura/relatório mensal do Google para o contabilista).
- **Trabalho contínuo:** reembolsos (o Play reembolsa e o jogo tem de retirar o benefício), restauração da compra sem
  servidor (o Play guarda as compras; reinstalar tem de as recuperar), testadores de licença, Segurança dos dados com
  "histórico de compras", política de privacidade e ficha ("Contém compras no app").
- Foi por este peso que a D6 recusou compras na v1. Com 1–5 compradores por 1.000 instalações, **não paga o trabalho
  enquanto o jogo tiver poucas centenas de instalações por mês** [I]. Reavaliar quando houver ≥ 5.000 instalações/mês
  ou se as avaliações reclamarem de anúncios.

---

## 6. Como medir depois de ligar

**Eventos do Firebase que já existem** (kit, lista fechada, só com consentimento): `game_session` (dias desde a
instalação → D1/D7), `level_start`, `level_end` (fase, vitória, tempo) e `rewarded_ad` (oferecido/aceite/ganho).

**Faltam:**
- `interstitial_ad` com resultado `shown` / `not_loaded` / `not_due` (5.º evento na lista fechada do kit). Sem ele não
  se sabe quantos intersticiais cada jogador viu.
- Receita por impressão: ligar o AdMob ao Firebase (passo do usuário no AdMob) dá o evento `ad_impression` com valor;
  confirmar na sessão técnica que respeita o consentimento de medição; alternativa: evento próprio a partir do
  `OnAdPaid` do SDK.

**Dia 1 (no AdMob):** a unidade nova tem pedidos, taxa de correspondência e impressões; impressões ≈ esperadas (não
zero, não uma por fase); nenhum aviso no Centro de políticas; nenhum pico estranho de cliques (tráfego inválido).

**Dia 7 (AdMob + Firebase + Play):**
- eCPM do intersticial por país; impressões por utilizador ativo por dia (alvo ~1–3);
- receita total por utilizador ativo, intersticial vs premiado;
- aceitação do premiado antes/depois (o intersticial não pode "comer" o premiado);
- funil das fases 4–8 (`level_end`) e D1 da coorte nova contra a anterior;
- desinstalações e avaliações que falem de anúncios (Play Console).

**Critério de recuo** [I]: com ≥ 200 instalações na coorte nova, D1 a cair mais de ~5 pontos contra a anterior, ou
2 avaliações a queixar-se de anúncios → baixar para 1 a cada 4 fases ou desligar. Hoje desligar exige um AAB novo
(não há configuração remota); uma unidade com limite de frequência no AdMob é o travão sem build.

**Honestidade estatística:** com dezenas de instalações por semana, uma queda de 5 pontos no D1 não se distingue do
ruído. O teste pago de 50–100 € no Google Ads é o que trará volume para ler; por isso faz sentido o intersticial já
estar ligado nessa coorte, para o teste pago medir a receita real por instalação.

---

## 7. Custo técnico

| Trabalho | Onde | Sessões |
|---|---|---|
| Limite "nunca antes da fase N do jogo" (contagem total, guardada) e limite diário em `InterstitialPacing`, com testes | studiokit | 0,5 |
| Evento `interstitial_ad` na lista fechada de `PlayerMetrics` (e no adaptador do Firebase), com testes | studiokit | (na mesma) |
| Aceitação do kit (validadores e teste de save do Wild Pack, regra do projeto) | studiokit | (na mesma) |
| Ligar o interruptor, limites da opção B, validador passa a aceitar "ligado com decisão registada", exclusão com o pedido de avaliação (F5) no mesmo NEXT, testes | jogo | 0,5 |
| Teste no telemóvel com anúncios de teste (sem gate 3×: nada muda na renderização) | jogo | (na mesma) |
| **Total B** | | **~1 sessão** + AAB do usuário |
| C | igual a B, outros números | ~1 sessão |
| D (compra "remover anúncios") | Play Billing no kit, restauração, reembolso, validadores, ficha e Data safety | **+2–3 sessões** + passos do usuário (comerciante, produto no Console, testadores) |

**Passos do usuário (B):** criar a unidade de intersticial no AdMob (classificação PG, opcional limite de frequência
1 a cada 3 min), pôr o ID no ficheiro de IDs fora do repositório, ligar o AdMob ao Firebase, gerar e enviar o AAB.
Esperar que a sessão da F5 termine (as duas mexem em `ClaybreakFlow.cs`).

---

## Fontes

- Google Play — Better Ad Experiences [A]: https://support.google.com/googleplay/android-developer/answer/12271244
- Google Play — política de anúncios [A]: https://support.google.com/googleplay/android-developer/answer/9857753
- AdMob — implementações de intersticial proibidas [A]: https://support.google.com/admob/answer/6201362
- AdMob — orientações de intersticial [A]: https://support.google.com/admob/answer/6066980
- AdMob — boas práticas de intersticial (PDF) [A]: https://services.google.com/fh/files/emails/interstitial_best_practices.pdf
- Google Play — Famílias [A]: https://support.google.com/googleplay/android-developer/answer/9893335
- Google Play — locais suportados para comerciantes [A]: https://support.google.com/googleplay/android-developer/answer/7160669
- Google Play — criar perfil de pagamentos [A]: https://support.google.com/googleplay/android-developer/answer/7161426
- Google Play — taxas de serviço [A]: https://support.google.com/googleplay/android-developer/answer/112622
- Appodeal, Quarterly Mobile eCPM Report Q4 2024 [B]: https://appodeal.com/wp-content/uploads/2025/03/Quarterly_Mobile_eCPM_Report_-_Q4_2024.pdf
- Adapty, intersticiais (números por país da Appodeal) [C sobre B]: https://adapty.io/blog/mobile-interstitial-ads/
- TopOn, Global Mobile Games Monetization Report 2025 H1 [B]: https://mores.toponad.com/reports/TopOn%20Global%20Mobile%20Games%20Monetization%20Report%20_%202025%20H1.pdf
- Tenjin, ad monetization in gaming (CAS.AI, trimestral) [B]: https://tenjin.com/tr/blog/ad-mon-gaming-2026/
- Playio, eCPM benchmarks 2026 [C, tabela confusa]: https://blog.playio.co/mobile-game-ecpm-benchmarks-2026
- Unity, boas práticas de intersticial [C]: https://unity.com/blog/best-practices-for-maximizing-revenue-from-interstitial-ads-in-your-app
- PocketGamer.biz, cinco experiências de anúncios [C]: https://www.pocketgamer.biz/what-five-in-game-ad-experiments-taught-us-about-player-behaviour-and-revenue/
- CrazyGames, ritmo de anúncios [C]: https://docs.crazygames.com/resources/midgame-ads-pacing/
- CAS.ai, monetização híbrida [C]: https://cas.ai/blog/hybrid-monetization-in-mobile-games-a-practical-guide/

---

# Ficha de decisão

**F9 — Ligar o intersticial? (reabre a D6)**

Hoje só há anúncios premiados: ~0,04 € por instalação (17 instalações, amostra minúscula). O intersticial já está
feito e desligado. As regras do Play e do AdMob permitem-no no fim de uma fase; nenhuma declaração no Console muda.

- **A) Manter só premiados.** 0 trabalho, 0 risco, ~40 € por 1.000 instalações.
- **B) Intersticial leve.** Só depois de vitória, a partir da fase 4, 1 a cada 3 fases, mínimo 90 s, nunca a seguir
  a um premiado nem ao pedido de avaliação. **+~15 € por 1.000 instalações** (5–35), risco baixo. ~1 sessão + 1 AAB +
  criar a unidade no AdMob.
- **C) Intersticial moderado.** A partir da fase 3, 1 a cada 2 fases, também depois de derrota. +~25 € (10–60),
  risco médio no D1.
- **D) B + compra "remover anúncios".** +2–10 €; exige conta de comerciante, IVA e contabilidade, reembolsos. +2–3
  sessões.

**Recomendação: B**, ligado depois da F5 e **antes** do teste pago no Google Ads, para esse teste medir a receita real
por instalação. Recuar se o D1 cair > 5 pontos ou houver queixas. D só quando houver ≥ 5.000 instalações/mês.

Responder: **A, B, C ou D.**
