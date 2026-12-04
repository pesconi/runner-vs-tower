# Passo a passo para publicar o Gigabolt no teste interno

Refeito em **2026-12-03** para o jogo de hoje e para o pacote `com.jungledegree.gigabolt` (D47). Siga na ordem, no
computador. A IA não clica no Play Console nem no AdMob, não envia nada e nunca vê senhas. Onde aparece **"Peça à
IA"**, cole a frase numa sessão.

Tempo: cerca de 2 horas, mais a espera das revisões do Google.

## O que já está pronto e o que muda com o nome novo

| Coisa | Estado |
|---|---|
| Ficha, ícone, destaque, capturas | prontos em `docs/store/` (textos aprovados por você em 2026-12-03) |
| Respostas das declarações | prontas em `docs/store/declaracoes.md` |
| Política de privacidade | texto completo, com os dados da empresa; **falta publicar no endereço novo** (passo 1) |
| Chave de upload | existe em `C:\Users\<você>\keys\` (feita em 24/11); serve para o Gigabolt (passo 5) |
| AdMob, Firebase, Play Console | o que foi feito em novembro era do pacote antigo: **refazer** (passos 2, 3, 4) |

O app antigo no Play Console, no AdMob e no Firebase não é mais usado. Pode apagar ou deixar; não atrapalha.

---

## 1. Publicar a política no endereço novo (10 min)

1. Copie a pasta `docs/store/site/gigabolt/` para o repositório do site (`jungledegree-site`), na raiz, ao lado de
   `wild-pack/`, e publique o site. Ou **peça à IA:** "Publica a política do Gigabolt no site."
2. Abra https://jungledegree.com/gigabolt/privacy/ no celular. Tem de abrir a página (hoje dá "não encontrado").

O texto não tem campo por preencher (`make_privacy_html.py --check` passa). Não há dado da empresa em falta.

## 2. AdMob: app novo e unidade premiada (10 min)

1. Entre em https://admob.google.com com a conta **business** da empresa.
2. **Apps > Adicionar app > Android**. "Está publicado numa loja?" → **Não**. Nome: `Gigabolt`.
3. Dentro do app: **Unidades de anúncio > Adicionar > Premiado**. Nome: `Gigabolt rewarded`.
4. O AdMob mostra dois códigos (são públicos, não são senha):
   - ID do app: `ca-app-pub-...~...` (tem `~`)
   - ID da unidade premiada: `ca-app-pub-.../...` (tem `/`)
5. Abra `C:\projects\games\_privado\runner-vs-tower\admob-ids.json` no Bloco de Notas e troque os dois valores:
   `androidAppId` recebe o do app, `rewardedAdUnitId` o da unidade. Guarde. Este arquivo fica **fora do
   repositório**; nunca cole os IDs num arquivo do projeto nem numa conversa.

O jogo só usa esses IDs no AAB da loja. Os APKs de teste usam os anúncios de teste do Google.

## 3. Firebase: app com o pacote novo (10 min)

1. Entre em https://console.firebase.google.com e abra o projeto do jogo (ainda chamado "Clay Siege").
2. **Visão geral do projeto > Adicionar app > Android**. Nome do pacote: `com.jungledegree.gigabolt` (exatamente).
   Apelido: `Gigabolt`. SHA-1: vazio. **Registar app**.
3. Baixe o `google-services.json` e ponha em `C:\projects\games\_privado\runner-vs-tower\`, **substituindo** o que
   está lá. Nunca dentro da pasta do projeto.
4. Pule o resto do assistente com **Seguinte**.

Sem este passo o AAB não é gerado (o build recusa: o arquivo atual é do pacote antigo).

## 4. Play Console: criar o app (10 min)

1. Entre em https://play.google.com/console com a conta da empresa.
2. **Criar app**: nome `Gigabolt: Robot Army Run`; idioma padrão **English (United States) – en-US**; **Jogo**;
   **Gratuito**; marque as declarações. Criar app.

## 5. Gerar o AAB assinado (20 min, quase tudo espera)

1. Feche o Unity se estiver aberto neste projeto.
2. No PowerShell, na pasta `C:\projects\games\RunnerVsTower`:

   ```powershell
   powershell -ExecutionPolicy Bypass -File Tools\store\build-signed-aab.ps1 -Keystore $HOME\keys\stampeep-upload.jks
   ```

   (A chave é a que você criou em 24/11. Se quiser, renomeie o arquivo para `gigabolt-upload.jks` e troque o nome no
   comando; a senha é a mesma. Uma chave nova também serve: veja o fim deste documento.)
3. Ele pede a senha da chave (não aparece na tela). Espere cerca de 10 minutos.
4. No fim ele mostra o arquivo `C:\temp\rt9b\Gigabolt-0.1.0-1.aab` e o certificado. Confira que **não** diz
   "Android Debug". Anote a linha **SHA1** (vai no passo 10).
5. **Peça à IA:** "Confere o AAB do Gigabolt em C:\temp\rt9b." (Ela confere pacote, versão, target, 16 KB,
   assinatura e que os IDs do AdMob e o Firebase do pacote novo estão dentro.)

## 6. Enviar ao teste interno (15 min)

1. Play Console > Gigabolt > **Testar e lançar > Testes > Teste interno**.
2. Aba **Testadores > Criar lista de e-mails**: nome `Equipa`, o seu e-mail (e o da Flávia, se quiser).
3. **Criar nova versão**. Aceite **a assinatura de apps do Google Play** (padrão).
4. Arraste o `.aab`. O pacote tem de ser `com.jungledegree.gigabolt`. **Este envio fixa o pacote para sempre**; se
   aparecer outro, pare e peça à IA.
5. Notas da versão (en-US): `First internal test build.` **Seguinte > Guardar e publicar**.
6. Copie o **link de participação**, abra no celular com a mesma conta Google da lista e instale pela Play.
   Antes, desinstale o Gigabolt de teste que está no celular (a assinatura é outra; o progresso de teste se perde).

## 7. Declarações do app (40 min)

Play Console > **Política > Conteúdo do app**. Copie as respostas de `docs/store/declaracoes.md`:

| Item no Console | Seção de `declaracoes.md` |
|---|---|
| Política de privacidade | 9 (`https://jungledegree.com/gigabolt/privacy/`) |
| Anúncios | 2 (**Sim**) |
| Acesso ao app | 5 (tudo disponível sem acesso especial) |
| Classificação de conteúdo | 4 (questionário, categoria Jogo) |
| Público-alvo e conteúdo | 3 (13–15, 16–17 e 18+) |
| Segurança dos dados | 1 (4 tipos de dados, tabela) |
| ID de publicidade | 6 (**Sim**, publicidade e prevenção de fraude) |
| Governo, finanças, saúde, notícias etc. | 7 (todos **Não**) |

**Público-alvo (decidido por você em 2026-12-03): marque 13–15, 16–17 e 18+.** Nenhuma faixa abaixo de 13: com uma
delas entram as regras de Famílias e o jogo teria de mudar. A Play pode achar o visual infantil e pedir mudança na
ficha; a revisão desta seção pode levar 7 dias ou mais.

Se uma pergunta não estiver no documento, não adivinhe: tire um print e **peça à IA**.

## 8. Ficha da loja (20 min)

Play Console > **Aumentar utilizadores > Presença na loja > Ficha principal da loja**:

1. Nome, descrição curta e descrição completa: os três blocos de `docs/store/ficha/en-US.md`.
2. Ícone: `docs/store/graficos/icone-512.png`. Destaque: `docs/store/graficos/destaque-1024x500.png`.
3. Capturas do telemóvel: todas as de `docs/store/graficos/capturas/`, na ordem dos números. Tablets: vazio.
4. **Definições da loja:** categoria **Jogo > Ação**; e-mail de contacto o da empresa; site
   `https://jungledegree.com`.

## 9. Mensagem RGPD no AdMob (15 min) — obrigatório antes da produção

Sem ela o jogo não pede consentimento e não mostra anúncios nem mede nada. O jogo vai para **todos os países**
(decisão de 2026-12-04) e a política de privacidade diz que a janela aparece em todos eles: isso só é verdade com a
segmentação **"Em todo o lado"** do ponto 3. Não peça produção antes de publicar esta mensagem.

1. AdMob > **Privacidade e mensagens > Regulamentos europeus**. Crie uma mensagem (ou edite a de novembro) e escolha
   o app **Gigabolt**.
2. Idiomas: **English** e **Português (Portugal)**. Opção **"Não consentir"**: ligada.
3. **Segmentação: "Em todo o lado"** (não "Países sujeitos ao RGPD"). URL da política: `https://jungledegree.com/gigabolt/privacy/`.
4. **Publicar**.

## 10. Proteger a chave do Firebase (10 min)

1. Play Console > Gigabolt > **Testar e lançar > Configuração > Integridade do app > Assinatura de apps**. Copie a
   **SHA-1 do certificado da chave de assinatura do app**.
2. Em https://console.cloud.google.com, no projeto do Firebase do jogo: **APIs e serviços > Credenciais > Android key
   (auto created by Firebase)**.
3. **Restrições de aplicação: Apps Android > Adicionar**, pacote `com.jungledegree.gigabolt`, uma linha por SHA-1: a
   do passo 10.1 e a da chave de upload (passo 5.4). **Peça à IA** a SHA-1 da chave de depuração deste PC, para os
   APKs de teste. Pode apagar as linhas do pacote antigo.
4. Guardar.

## 11. Conferir e avisar

1. No celular, instalado pela Play: abra o jogo, responda ao consentimento, jogue uma fase, veja um anúncio premiado
   (pode demorar dias a aparecer: o AdMob revê o app novo).
2. Em SETTINGS, toque no link da política: abre a página do passo 1.
3. Play Console > **Painel**: sem aviso vermelho. Se houver, print e **peça à IA**.
4. Diga à IA: "Teste interno do Gigabolt feito."

---

## Notas

- **Chave de upload nova (opcional).** Se preferir uma só do Gigabolt, antes do passo 5:

  ```powershell
  & "C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe" -genkeypair -v -keystore $HOME\keys\gigabolt-upload.jks -alias upload -keyalg RSA -keysize 2048 -validity 10000
  ```

  Guarde a senha num gestor de senhas e uma cópia do arquivo fora do computador. Perder a chave custa dias.
- **Teste fechado:** não é exigido para a conta da empresa (conta de organização; `requisitos-play.md`). Se o Console
  pedir 12 testadores por 14 dias ao solicitar produção, avise a IA.
- **Países e idioma:** produção em **todos os países** (decisão de 2026-12-04, no lugar da D9); idioma inglês (D10).
  No Play Console: **Testar e lançar > Produção > Países/regiões > Adicionar países/regiões > todos**. Antes disso, o
  passo 9 feito e a política nova publicada (passo 1; a de 4 de dezembro de 2026 já não fala só da Europa).
