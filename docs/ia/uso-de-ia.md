# Uso de IA generativa no Gigabolt — regras e registro (2026-12-02)

**Decisão do usuário (2026-12-02), que revoga a D37 = C:** "Sobre o uso ou não de IA, para construção da arte do
personagem, bem como todos os detalhes temos diversas LLM disponíveis, como aqui no claude, Runway, OpenAi, ElevenLabs,
então podemos usar todos os recursos para ter realmente um personagem e uma história."

IA liberada para personagem, vilão, arte, história e voz/som, **com as assinaturas que o usuário já tem**. Gasto além do
que essas assinaturas cobrem continua precisando do ok dele (regra de Custo do perfil). As regras abaixo são técnicas,
decididas pelo maestro (T-IA-1 a T-IA-6 em `decisoes.md`).

## 1. Regras

1. **IA é base, não peça final.** Nada gerado entra no build direto. O que entra no jogo é refeito por nós a partir da
   base: modelado no Blender, redesenhado em vetor por script, editado, remontado. Motivo: na União Europeia, obra feita
   só por IA tende a não ter direito de autor; a nossa versão, com escolhas e trabalho humanos documentados, é a que
   defendemos e registramos.
2. **Prova de autoria.** Para cada peça que nasce de IA guardamos: o prompt, a ferramenta e o modelo, a data, o arquivo
   bruto, e o que mudamos (script, commit). Brutos em `..\_privado\runner-vs-tower\ia-entrada\<pacote>\` (fora do
   repositório); prompts e o diário em `docs/ia/` (seção 4).
3. **Âncora de consistência.** Cada personagem tem uma **folha de referência** (frente, lado, costas, corrida,
   expressões). Toda geração seguinte usa a folha como imagem de referência e o mesmo parágrafo de descrição. Sem folha
   aprovada pelo usuário, não se gera cena nem animação desse personagem.
4. **Semelhança e público.** Prompt nunca cita marca, jogo, estúdio, série ou artista. Todo resultado passa pela busca
   de semelhança (R2) antes de virar base, e pela lista de "apelo a crianças" (R8).
5. **Termos antes de usar.** Cada ferramenta só é usada depois de os termos de uso comercial estarem resumidos na
   seção 2. O que está "a confirmar" é confirmado pelo usuário na conta dele antes do primeiro uso.
6. **Segredos.** Nenhuma chave de API, senha ou token no repositório nem nos prompts. As ferramentas rodam na conta do
   usuário; a sessão recebe só os arquivos gerados.
7. **O que não se envia.** Dados pessoais, capturas com contas, e material de terceiros. As referências de arte do
   usuário (jogos publicados) não são enviadas como imagem de referência a nenhum gerador.

## 2. Termos lidos (2026-12-02)

| Ferramenta | Uso aqui | O que os termos dizem | Situação |
|---|---|---|---|
| **vidIQ** (conector desta conta) | imagem, voz, música | Termos de 19/10/2026, seção 14: a vidIQ não reivindica nem licencia o conteúdo gerado; uso "pessoal ou comercial" permitido, sujeito a direitos de terceiros e aos termos do fornecedor do modelo; sem atribuição obrigatória; sem garantia contra infração; o usuário indeniza a vidIQ. Prompts e imagens enviadas: **os termos não tratam** (política de privacidade não lida). [F: vidiq.com/terms, lido por agente] | Pode ser usado só com prompt de texto; **não enviar** a folha do personagem como referência até ler a política de privacidade. Saldo em 2026-12-02: 18 de 150 créditos (renova em 15/12); 1 imagem = 12 a 28 créditos conforme o modelo. |
| **OpenAI** (ChatGPT / imagens) | folhas de personagem, cenas | Termos para a Europa: o usuário mantém os direitos sobre o que envia e é dono do resultado, na medida da lei; o resultado pode não ser único. [F: openai.com/policies, trecho de busca; página inteira não lida] | Liberado para os pacotes; o usuário roda na conta dele. Confirmar nas configurações se os dados são usados para treino e desligar se quiser. |
| **Runway** | animar a folha (corrida, abertura) | Central de ajuda: o conteúdo gerado é do usuário em qualquer plano, sem restrição de uso comercial por parte da Runway. Um site de terceiros diz o contrário para o plano grátis. [F: help.runwayml.com "Usage rights", trecho de busca; **a confirmar** no plano do usuário] | Usar só para rascunho de movimento (guia de animação), nunca como arte final. |
| **ElevenLabs** | vozes curtas, efeitos | Planos pagos incluem licença comercial (fora serviços em beta); plano grátis não permite uso comercial e exige atribuição; a música tem regras próprias por nível, e o nível grátis proíbe uso em jogos. [F: elevenlabs.io central de ajuda, trecho de busca] | Usar só se o plano do usuário for pago: **a confirmar**. O validador de áudio do jogo exige registro em `docs/audio-licenses.md`. |
| **Claude** (esta sessão) | história, roteiros, nomes, prompts | Texto produzido nas sessões de trabalho do projeto. | Em uso (`docs/historia.md`). O usuário revê e aprova o texto que vai para a tela. |

Direito de autor na UE: resolução do Parlamento Europeu de março de 2026 (resumo da Jones Day) e análise da DLA Piper de
abril de 2026 — conteúdo inteiramente gerado por IA não deve ter proteção; a contribuição humana identificável, sim.
Textos oficiais não lidos por nós.

## 3. Fluxo de um personagem

1. O usuário escolhe a direção (ficha) → 2. pacote de prompts gera 4–8 folhas de referência → 3. o usuário escolhe uma
(ou mistura) → 4. busca de semelhança (R2) e lista do R8 → 5. nós modelamos no Blender seguindo a folha
(`Tools/blender/`), com contorno e 2 tons → 6. as figurinhas saem do nosso modelo, não da imagem de IA → 7. diário
atualizado.

## 4. Diário de gerações

| Data | Pacote | Ferramenta / modelo | O que foi gerado | Bruto | O que fizemos depois |
|---|---|---|---|---|---|
| 2026-12-02 | — | — | Nada gerado ainda. A sessão tentou 1 imagem pelo vidIQ (folha do Bibopzi, só texto) e a ferramenta foi bloqueada pelo controle de permissões da sessão; nenhum crédito gasto. | — | Pacote 01 pronto para o usuário rodar. |
