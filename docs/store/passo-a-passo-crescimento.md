# Passo a passo do Console — plano de crescimento (F0 a F5, F9)

Para o usuário. Decisões aprovadas em 2026-12-06 (`docs/decisoes.md`, plano em
[`crescimento-organico.md`](crescimento-organico.md)). **As sessões não enviam nada**: cada passo abaixo é feito por si
no Play Console. Os nomes dos menus podem estar um pouco diferentes na sua conta; o caminho é sempre a partir do app
**Gigabolt: Robot Army Run**.

Ordem: 1 e 2 já (são correções); 3 e 4 no mesmo dia; 5 uma semana depois; 6 só depois de a Play aprovar 3 e 4.

---

## 1. Segurança dos dados (F0) — urgente, ~15 min

A página pública diz "No data collected". Está errado: o jogo usa AdMob e Firebase.

1. Política e programas > **Conteúdo da app** > **Segurança dos dados** > Gerir / Editar.
2. Responder exatamente como em [`declaracoes.md`](declaracoes.md), seção "Segurança dos dados" (recolhe: **Sim**;
   cifrado em trânsito: **Sim**; os tipos e finalidades da tabela; o resto "não recolhido").
3. Guardar > Enviar para revisão.
4. Depois de aprovado, abrir a página da loja e conferir que já não diz "No data collected".

## 2. Nome de programador (F1) — ~5 min

1. Definições (ícone de engrenagem) > **Conta de programador** > Detalhes da conta > **Nome do programador**.
2. Escrever `Jungle Degree` > Guardar. (A Play pode pedir confirmação ou levar alguns dias a mostrar.)

## 3. Texto en-US novo (F3) — ~5 min

1. Aumentar utilizadores (Grow users) > Presença na loja > **Fichas da loja** > Ficha da loja predefinida.
2. Abrir [`ficha/en-US.md`](ficha/en-US.md) e copiar **só o que está dentro dos blocos**:
   - Nome da app: não muda (`Gigabolt: Robot Army Run`).
   - **Descrição breve:** colar o bloco "Short description".
   - **Descrição completa:** apagar tudo e colar o bloco "Full description" inteiro (isto também corrige o "STORM THE
     TOWER" que ainda está na loja).
3. Ainda não guardar: seguir para o passo 4 na mesma página.

## 4. Capturas novas (F4) — ~5 min

1. Na mesma ficha, secção **Capturas de ecrã do telemóvel**: apagar as 8 que estão lá.
2. Carregar as 7 de `docs/store/graficos/capturas/`, **nesta ordem** (a ordem do carregamento é a da loja):
   `01-army-of-300`, `02-pick-the-gate`, `03-storm-the-machine`, `04-build-the-giant`, `05-dodge-the-traps`,
   `06-chest`, `07-lead-the-army`.
3. Ícone e gráfico de destaque: **não mexer** (o ícone entra na experiência, passo 6).
4. **Guardar** > Visão geral da publicação > **Enviar alterações para revisão**.

## 5. Traduções (F2) — ~10 min por idioma

Na Ficha da loja predefinida > **Gerir traduções** > **Adicionar as suas próprias traduções** > escolher o idioma >
colar os três blocos do arquivo (nome, descrição breve, descrição completa). As capturas ficam as mesmas (em inglês).

**Dia 1 (junto com o passo 3, ou logo a seguir):**

| Idioma no Console | Arquivo |
|---|---|
| Português (Brasil) – pt-BR | [`ficha/pt-BR.md`](ficha/pt-BR.md) |
| Espanhol (América Latina) – es-419 | [`ficha/es-419.md`](ficha/es-419.md) |
| Espanhol (Espanha) – es-ES | o mesmo texto de `es-419.md` |
| Espanhol (Estados Unidos) – es-US | o mesmo texto de `es-419.md` |
| Indonésio – id | [`ficha/id.md`](ficha/id.md) |

**Uma semana depois:**

| Idioma no Console | Arquivo |
|---|---|
| Português (Portugal) – pt-PT | [`ficha/pt-PT.md`](ficha/pt-PT.md) |
| Francês (França) – fr-FR | [`ficha/fr-FR.md`](ficha/fr-FR.md) |
| Francês (Canadá) – fr-CA | o mesmo texto de `fr-FR.md` |
| Alemão – de-DE | [`ficha/de-DE.md`](ficha/de-DE.md) |

Guardar > Enviar alterações para revisão. Se o Console oferecer "traduzir automaticamente", não usar para estes idiomas.

## 6. Experiência de ícones (F4) — ~10 min, depois de a Play aprovar os passos 3 e 4

Não começar enquanto houver alterações da ficha em revisão: mudar a ficha durante a experiência estraga a comparação.

1. Aumentar utilizadores > Presença na loja > **Experiências da ficha da loja** > **Criar experiência**.
2. Preencher:
   - Nome: `Icon D E 2026-12`
   - Ficha da loja: **Ficha da loja predefinida**
   - Tipo: **Gráficos predefinidos** (default graphics)
   - Métrica alvo: **Instaladores retidos** (retained first-time installers)
   - Número de variantes: **2**
   - Público da experiência: **50%** (metade vê a atual, a outra metade divide-se pelas variantes)
   - Nível de confiança e efeito mínimo: deixar os valores sugeridos.
3. Variante A: atributo **Ícone da app** → carregar `docs/store/graficos/icone-d-512.png` (ícone de capa: o rosto do
   Bibopzi capitão a dar um soco, raios dourados).
4. Variante B: atributo **Ícone da app** → carregar `docs/store/graficos/icone-e-512.png` (ícone de capa: o capitão a
   correr à frente do exército rosa).
   - Os ícones de capa D, E e F (2026-12-07) substituem B e C, que eram capturas do jogo e não liam bem em 48 px. A folha
     [`graficos/icones-comparacao.png`](graficos/icones-comparacao.png) compara todos em 512, 96 e 48 px. O F (o gigante)
     fica de reserva para uma segunda experiência.
   - Se o Console perguntar pela **Declaração de recursos de IA**, escolha **Não rotular recursos**: os ícones saem do
     modelo 3D do estúdio e de scripts próprios, sem IA generativa.
5. **Iniciar experiência.** Deixar correr 8 a 12 semanas.
6. Ler o resultado: só aplicar uma variante se o Console disser que é **melhor** com confiança. Empate ou "precisa de
   mais dados" = fica o ícone atual. Se aplicar uma variante, avise o maestro: o ícone do celular (dentro do jogo) tem de
   mudar também, e isso pede um AAB novo.

---

## 7. Intersticial (F9 = B) e pedido de avaliação (F5): unidade no AdMob e AAB de versionCode 4 — ~20 min

O jogo novo (versionCode 4) pede avaliação no NEXT depois da 7.ª vitória e mostra um intersticial leve (a partir da fase
4, no máximo 1 a cada 3 fases, mínimo 90 s). O AAB **não sai** sem a unidade do intersticial: o script para logo no
início com a mensagem "has no interstitialAdUnitId".

1. Entre em https://admob.google.com com a conta **business** da empresa e abra o app **Gigabolt**.
2. **Unidades de anúncio > Adicionar > Intersticial**. Nome: `Gigabolt interstitial`. Tipos de anúncio: deixe o que vier
   (imagem e vídeo). Opcional, como travão sem build: **Limite de frequência** de 1 impressão a cada 3 minutos por
   utilizador.
3. Copie o **ID da unidade** (`ca-app-pub-.../...`, tem `/`; é público, não é senha).
4. Abra `C:\projects\games\_privado\runner-vs-tower\admob-ids.json` no Bloco de Notas e acrescente, depois da linha do
   `rewardedAdUnitId` (com vírgula no fim dessa linha):
   `"interstitialAdUnitId": "ca-app-pub-.../..."` com o ID copiado. Guarde. Nunca cole o ID num arquivo do projeto nem
   numa conversa.
5. Feche o Unity deste projeto e gere o AAB no PowerShell, como da última vez:
   `powershell -ExecutionPolicy Bypass -File Tools\store\build-signed-aab.ps1 -Keystore <a sua chave de upload>`.
   Sai `C:\temp\rt9b\Gigabolt-0.1.0-4.aab`.
6. No Play Console: **Teste e lançamento > Produção > Criar nova versão**, envie o AAB, notas da versão (en-US) por
   exemplo "Bug fixes and small improvements.", e envie para revisão.
7. O cartão de avaliação só aparece em quem instalou pela Play; não aparece em APK de teste. Os intersticiais da
   unidade nova podem levar algumas horas a ter anúncios. **Não toque** nos seus próprios anúncios.

---

Quando terminar cada passo, basta dizer ao maestro "fiz o passo N" para ele registar nas decisões.
