# Pacote 02 — Rei Sucata, robô gigante e abertura (depois da D45)

**Só rodar depois de existir `ancora-bibopzi.png`** (a folha escolhida do Pacote 01): ela entra como imagem de
referência em todo prompt que mostra o Bibopzi, para o personagem não mudar de cara. História e falas em
`docs/historia.md`. Tudo aqui é **base**: vilão, robô e quadros são refeitos por nós no padrão do guia.

**O que preciso de você (usuário), quando chegar a hora:**
1. OpenAI (imagem): prompts 1 a 5, 2 versões de cada. Salvar em
   `C:\projects\games\_privado\runner-vs-tower\ia-entrada\pacote-02-vilao-robo-abertura\` como
   `rei-1.png, rei-2.png, maquinas-1.png…, mega-1.png…, abertura-q1-1.png…` (nome do prompt + número).
2. Runway (opcional, só guia de movimento): prompt 6, a partir da pose de corrida da âncora. Salvar `corrida-guia.mp4`.
   Antes, confirmar no seu plano que o uso comercial vale (ver `uso-de-ia.md`).
3. ElevenLabs (opcional, só se o seu plano for pago): prompts 7. Salvar `.wav`/`.mp3` com o nome indicado.
4. Avisar "pacote 02 pronto".

Bloco de estilo, igual em todos os prompts de imagem:

```text
Style: modern casual mobile game 2D cartoon, thick dark-purple outline, flat colors with two-tone cel shading and one
glossy highlight, clean vector look. No text, no logos, no watermark. Original design, not based on any existing
character or franchise. Funny, not scary; no blood, no weapons.
```

## 1. `rei` — folha do Rei Sucata

```text
Character design reference sheet, the SAME character in three full-body views (front, side, back) plus two expression
close-ups (smug, furious with steam). The character: "Scrap King", a vain, grumpy junkyard compactor robot who crowned
himself with his own bolts. Big boxy trapezoid body of patched steel plates (dark slate with rust-orange and olive
patches, rivets), one large red glowing eye under heavy angry metal brows, a grille mouth with square teeth, a crooked
crown of golden bolts, a smoking rust-orange chimney on his back, tank treads instead of legs, one long crane arm
ending in a three-finger claw and one short arm ending in a red horseshoe magnet. Small cages hang from his sides.
He is about six times taller than the small green toy robot in the reference image; show that robot next to him for
scale. Ridiculous more than frightening. Plain light cream background.
[+ bloco de estilo]   [imagem de referência: ancora-bibopzi.png]
```

## 2. `maquinas` — a família de máquinas do mundo 1 (Parque)

```text
A lineup of four tall stationary junkyard machines built by the Scrap King, same patched-steel look (dark slate, rust
orange, olive patches, rivets, one red eye each, golden bolts): a turnstile gate tower, a safe-shaped cage machine, a
ticket-booth press, and a small crane. Each has a visible cage with silhouettes of small robots inside and a big
padlock on the front. Front view, evenly lit, plain light cream background, each clearly separated.
[+ bloco de estilo]
```

## 3. `mega` — o robô gigante feito da turma

```text
Design sheet for a giant robot assembled from hundreds of the small green toy robots in the reference image. Five
panels left to right showing the assembly: (1) two legs made of stacked small robots locking into big golden boots,
(2) a trapezoid chest with a golden emblem snapping on, (3) two arms with golden fists attaching at round shoulder
joints, (4) a helmet head with a clear cockpit where one small robot sits as pilot, and a giant coiled spring antenna,
(5) the finished giant striking a triumphant pose with one fist raised. The small robots' faces remain visible as
studs along the edges of every part. Same green and golden palette as the reference robot. Original design: no animal
parts, no swords, no red-blue-white-yellow-black team color scheme. Plain light cream background.
[+ bloco de estilo]   [imagem de referência: ancora-bibopzi.png]
```

## 4. `abertura-q1`, `abertura-q2`, `abertura-q3` — os 3 quadros (retrato 9:16)

```text
q1: Inside a bright, cheerful toy factory, a conveyor belt delivers small green toy robots (the one in the reference
image) who high-five each other. Warm morning light, clean shapes, lots of empty space at the bottom for a button.

q2: Same factory, now under a huge dark shadow. A giant rusty crane claw reaches in from the top and lifts cages full
of the small green robots; one robot slips out of the claw and falls toward the bottom of the frame, arms flailing,
funny not tragic. A single big red eye glows in the shadow.

q3: Low angle on a wide running track at sunrise. The small green robot who fell stands up in the foreground, back
three-quarter view, cracking his neck, determined. Far ahead at the end of the track, a tall rusty machine with cages
and one red eye. Lots of sky.
[cada um + bloco de estilo]   [imagem de referência: ancora-bibopzi.png]
```

## 5. `cenario` — pista e fundo do mundo 1 (retrato 9:16)

```text
Mobile runner game environment concept, portrait. A wide cream-colored race track with painted lane stripes and low
rails runs straight to the horizon through a sunny city park: rounded stylized trees with layered leaf clumps, flower
beds, lamp posts, benches, a few scrap piles left by the villain, soft hills and a toy-factory skyline far away, fluffy
clouds. Background less saturated than characters, lighter values, clear silhouettes. No characters.
[+ bloco de estilo]
```

## 6. Runway — guia de movimento da corrida (não é arte final)

```text
Image-to-video from the running pose of ancora-bibopzi.png. Prompt: "The toy robot runs in place in a loop, side view,
energetic athletic run cycle with clear arm and leg swing, the spring antenna bouncing, locked camera, plain
background." 4 seconds. Uso: só para tirarmos o ritmo e as poses-chave do ciclo de corrida que animamos no Blender.
```

## 7. ElevenLabs — efeitos (só com plano pago confirmado)

```text
bibopzi-apito-feliz:   "short cheerful robotic chirp-whistle, toy-like, two rising notes, 0.5 seconds"
bibopzi-apito-bravo:   "short determined robotic buzz-whistle, toy-like, one falling note, 0.4 seconds"
rei-risada:            "grumpy metallic tin-can laugh, cartoon villain, comedic, 1.5 seconds, no words"
rei-resmungo:          "annoyed metallic grumble with a steam hiss, cartoon, 1 second, no words"
mega-clank-1..5:       "heavy satisfying metal clank, toy robot part locking in place" (5 variações, cada uma mais aguda)
mega-pronto:           "bright triumphant brass-and-synth stinger, 1.5 seconds"
```

Cada arquivo aprovado entra em `docs/audio-licenses.md` (ferramenta, plano, data) antes de ir ao jogo; o validador
recusa áudio sem registro.
