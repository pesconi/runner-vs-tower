# Checklist de estilo (gerado)

Gerado de `StyleGuide` por `Claybreak.Editor.StyleChecklist`. Não editar à mão: mude o guia em `StyleGuideContent` e rode `Tools/rt4-check.sh` (passo `scene`) ou `-executeMethod Claybreak.Editor.StyleChecklist.WriteAndQuit`.
Cada linha é uma regra que a captura deve cumprir; classe `legado` = ainda no visual anterior (o guia descreve o que o jogo tem hoje).

## Classes

- [ ] **Unit** (forma legado, superfície v3): teto atual 600 triângulos e 1 chamadas por objeto; meta v3 800–1200 triângulos, até 1 chamadas, reserva 450–550 triângulos, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Leader** (forma legado, superfície v3): teto atual 400 triângulos e 1 chamadas por objeto; meta v3 3000–5000 triângulos, até 1 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Enemy** (forma legado, superfície v3): teto atual 2200 triângulos e 16 chamadas por objeto; meta v3 1500–3000 triângulos, até 1 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Tower** (forma legado, superfície v3): teto atual 6000 triângulos e 70 chamadas por objeto; meta v3 6000–12000 triângulos, até 4 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Boss** (forma legado, superfície v3): teto atual 13000 triângulos e 75 chamadas por objeto; meta v3 8000–15000 triângulos, até 4 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Gate** (forma legado, superfície legado): teto atual 400 triângulos e 10 chamadas por objeto; meta v3 100–2000 triângulos, até 2 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Obstacle** (forma legado, superfície v3): teto atual 700 triângulos e 1 chamadas por objeto; meta v3 100–2500 triângulos, até 1 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Floor** (forma legado, superfície v3): teto atual 200 triângulos e 2 chamadas por objeto; meta v3 100–4000 triângulos, até 1 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Scenery** (forma legado, superfície v3): teto atual 300 triângulos e 1 chamadas por objeto; meta v3 300–1500 triângulos, até 1 chamadas, nenhuma aresta viva acima de 60° (chanfro).
- [ ] **Effect** (forma legado, superfície legado): sem malha própria.
- [ ] **Sound** (forma v3, superfície legado): sem malha própria.
- [ ] **Screen** (forma legado, superfície legado): sem malha própria.

## Paletas (antes do pós; tolerância ΔE CIE76 ≤ 3 sobre os três níveis: base, sombra, destaque)

### Pastel

| Papel | Classe | Base | Sombra | Destaque |
|---|---|---|---|---|
| skyTop | Scenery | #5bb8f5 | #4c99e1 | #74d6f4 |
| skyBottom | Scenery | #c4e8ff | #a5c1eb | #e7f9ea |
| fog | Scenery | #c4e8ff | #a5c1eb | #e7f9ea |
| ground | Floor | #7ccb5c | #68a855 | #a2f25e |
| track | Floor | #fbf7ee | #d3cddb | #fde2bb |
| trackStripe | Floor | #efe6d4 | #c9bfc3 | #fcddae |
| crowd | Unit | #ff2e9a | #d6268e | #fd2a77 |
| foliageDark | Scenery | #3d9b47 | #338141 | #5cd453 |
| foliageLight | Scenery | #93da62 | #7bb55a | #b6f65f |
| trunk | Scenery | #9a6a44 | #81583f | #e18d4d |
| rock | Scenery | #f2ecdc | #cbc4ca | #fce0b3 |
| uiAccent | Screen | #ff6f91 | #ff6f91 | #ff6f91 |
| uiInk | Screen | #3b2f4a | #3b2f4a | #3b2f4a |
| structureLight | Tower | #fffaf0 | #d6d0dd | #fde2ba |
| structureDark | Tower | #5b7bd6 | #4c66c5 | #7f9dea |
| structureDetail | Tower | #ffcf3a | #d6ac35 | #fdbb2d |
| defense | Enemy | #1f8a6e | #1a7365 | #2fbf82 |

- [ ] Clima: parque de manhã, céu azul, grama verde, pinheiros verdes, pista creme neutra, multidão rosa-choque com peças amarelas, defesas verde-petróleo
- [ ] Luz (vinil): sol (50, -30, 0), principal #ffe8c7 × 1.05 (direta 0.78); ambiente céu #a8c7ff chão #879d98 × 0.7; sombra #d6d4eb; contorno #ffe593 × 0.55; rampa 0.12; ombro 0.78; pico 1.1.
- [ ] Névoa na cor `fog` da paleta, 40–180 m.
- [ ] Pós: exposição 0, contraste 10, saturação 10, vinheta 0.14 (#1f2947), bloom 0.4 acima de 1; sem tonemapping; UI fora do pós.

### PorDoSol

| Papel | Classe | Base | Sombra | Destaque |
|---|---|---|---|---|
| skyTop | Scenery | #3fb6e8 | #3597d5 | #54dcf1 |
| skyBottom | Scenery | #d2f3f7 | #b0cae3 | #eefada |
| fog | Scenery | #d2f3f7 | #b0cae3 | #eefada |
| ground | Floor | #e9d98f | #c4b484 | #fbd578 |
| track | Floor | #fbf8f1 | #d3cede | #fde3bd |
| trackStripe | Floor | #efe8da | #c9c1c9 | #fcdfb3 |
| crowd | Unit | #f0600a | #ca5009 | #fc5c08 |
| foliageDark | Scenery | #2f9a78 | #27806e | #47d38d |
| foliageLight | Scenery | #86d6a2 | #71b295 | #a9f59f |
| trunk | Scenery | #9a6a44 | #81583f | #e18d4d |
| rock | Scenery | #f7e7c4 | #cfc0b4 | #fdd79c |
| uiAccent | Screen | #f26a5a | #f26a5a | #f26a5a |
| uiInk | Screen | #2d2448 | #2d2448 | #2d2448 |
| structureLight | Tower | #fffaf2 | #d6d0df | #fde2bb |
| structureDark | Tower | #3f86c0 | #356fb1 | #5db4dd |
| structureDetail | Tower | #ffb347 | #d69541 | #fda237 |
| defense | Enemy | #4754b9 | #3c46aa | #6a72d8 |

- [ ] Clima: tarde de praia, céu turquesa, chão de areia, pista creme neutra, multidão laranja com peças azuis, defesas azul-cobalto
- [ ] Luz (vinil): sol (50, -30, 0), principal #ffe8c7 × 1.05 (direta 0.78); ambiente céu #a8c7ff chão #ada2a9 × 0.7; sombra #d6d4eb; contorno #ffd59a × 0.55; rampa 0.12; ombro 0.78; pico 1.1.
- [ ] Névoa na cor `fog` da paleta, 40–180 m.
- [ ] Pós: exposição 0, contraste 10, saturação 10, vinheta 0.14 (#1f2947), bloom 0.4 acima de 1; sem tonemapping; UI fora do pós.

### Doce

| Papel | Classe | Base | Sombra | Destaque |
|---|---|---|---|---|
| skyTop | Scenery | #86ccff | #71a9eb | #a6e6f6 |
| skyBottom | Scenery | #ffe0ef | #d6badc | #fdcab9 |
| fog | Scenery | #ffe0ef | #d6badc | #fdcab9 |
| ground | Floor | #96dcb4 | #7eb7a6 | #b9f6ad |
| track | Floor | #fdfaf4 | #d5d0e0 | #fde3be |
| trackStripe | Floor | #f1e9ea | #cac1d7 | #fcdebf |
| crowd | Unit | #a03cff | #8632eb | #c644f6 |
| foliageDark | Scenery | #49b37f | #3d9575 | #68e78d |
| foliageLight | Scenery | #b2eec6 | #96c6b6 | #cdf9b2 |
| trunk | Scenery | #b07a5a | #946553 | #ee965f |
| rock | Scenery | #ffc6dc | #d6a4ca | #fdb3aa |
| uiAccent | Screen | #2fa7e6 | #2fa7e6 | #2fa7e6 |
| uiInk | Screen | #24435a | #24435a | #24435a |
| structureLight | Tower | #fffaf4 | #d6d0e0 | #fde2bd |
| structureDark | Tower | #d86a9a | #b5588e | #f96f8b |
| structureDetail | Tower | #5ff2c2 | #50c9b2 | #6cfaac |
| defense | Enemy | #9a8a08 | #817307 | #e1b709 |

- [ ] Clima: pomar de doces, céu azul que vira rosa, chão menta, pista creme neutra, multidão violeta com peças amarelas, defesas oliva-dourado
- [ ] Luz (vinil): sol (50, -30, 0), principal #ffe8c7 × 1.05 (direta 0.78); ambiente céu #a8c7ff chão #90a3b6 × 0.7; sombra #d6d4eb; contorno #a7f8dd × 0.55; rampa 0.12; ombro 0.78; pico 1.1.
- [ ] Névoa na cor `fog` da paleta, 40–180 m.
- [ ] Pós: exposição 0, contraste 10, saturação 10, vinheta 0.14 (#1f2947), bloom 0.4 acima de 1; sem tonemapping; UI fora do pós.

### Aurora

| Papel | Classe | Base | Sombra | Destaque |
|---|---|---|---|---|
| skyTop | Scenery | #6cbcf2 | #5b9cdf | #8bdcf3 |
| skyBottom | Scenery | #86b0d6 | #7192c5 | #bce0ea |
| fog | Scenery | #86b0d6 | #7192c5 | #bce0ea |
| ground | Floor | #2f7a9e | #276591 | #47a9bb |
| track | Floor | #1c2030 | #181b2c | #2b2c39 |
| trackStripe | Floor | #272c3e | #212539 | #3b3d49 |
| crowd | Unit | #9be21c | #82bc1a | #bbf81a |
| foliageDark | Scenery | #2f8a6a | #277362 | #47bf7e |
| foliageLight | Scenery | #7fc9a5 | #6ba798 | #a8f1aa |
| trunk | Scenery | #6a5a52 | #594b4b | #a17c61 |
| rock | Scenery | #cfdff2 | #aeb9df | #f8f3e2 |
| uiAccent | Screen | #ff8a5c | #ff8a5c | #ff8a5c |
| uiInk | Screen | #22313f | #22313f | #22313f |
| structureLight | Tower | #f4f9ff | #cdcfeb | #fceace |
| structureDark | Tower | #4a64b0 | #3e53a2 | #708ad0 |
| structureDetail | Tower | #6af0ff | #59c7eb | #79fae3 |
| defense | Enemy | #7a2f9e | #662791 | #b941bb |

- [ ] Clima: manhã no lago gelado, céu azul-claro, chão azul de lago, pista escura neutra, multidão lima com peças rosa, defesas roxas
- [ ] Luz (vinil): sol (50, -30, 0), principal #ffe8c7 × 1.05 (direta 0.78); ambiente céu #a8c7ff chão #6c81af × 0.7; sombra #d6d4eb; contorno #adf7ff × 0.55; rampa 0.12; ombro 0.78; pico 1.1.
- [ ] Névoa na cor `fog` da paleta, 40–180 m.
- [ ] Pós: exposição 0, contraste 10, saturação 10, vinheta 0.14 (#1f2947), bloom 0.4 acima de 1; sem tonemapping; UI fora do pós.

## Contraste (D36, CIELAB; paleta antes do pós e captura dos 4 mundos depois dele)

- [ ] A multidão tem o maior croma da tela: ≥ 5 acima de qualquer outra cor do mundo na paleta; ≥ 0 acima de pista, chão, cenário, inimigos, torre e céu na captura.
- [ ] Pista neutra (croma ≤ 15) e longe da multidão em valor: |ΔL*| ≥ 30 na paleta, ≥ 20 na captura.
- [ ] Inimigos na cor complementar: matiz a ≥ 115° da multidão na paleta, ≥ 90° na captura.
- [ ] Números dos portões legíveis: preenchimento × contorno ≥ 3:1 na captura.
- [ ] Toda skin a ΔE ≥ 20 da pista na captura (depois do pós).

### Cores iguais em todos os mundos

| Papel | Classe | Base | Sombra | Destaque |
|---|---|---|---|---|
| gateGood | Gate | #5ad1a0 | #5ad1a0 | #5ad1a0 |
| gateBad | Gate | #ff6b81 | #ff6b81 | #ff6b81 |

## Materiais

- [ ] Perfil `legacy-toon` (legado): Toon lit, 3-band ramp (before v3): gate panels' classes still legacy. Shaders: StudioKit/ToonLit.
- [ ] Perfil `legacy-translucent` (legado): URP Unlit, transparent: gate panels, effect shadows. Shaders: Universal Render Pipeline/Unlit.
- [ ] Perfil `legacy-text` (legado): TextMeshPro distance field: menu, HUD, gate and floating numbers. Shaders: TextMeshPro/.
- [ ] Perfil `legacy-ui-text` (legado): The built-in text shader of the dynamic font (UI.Text and TextMesh: health labels, a few HUD texts). Shaders: GUI/Text Shader.
- [ ] Perfil `legacy-sky` (legado): The sky gradient (reads the palette globals). Shaders: StudioKit/SkyGradientScreen.
- [ ] Perfil `legacy-track` (legado): The striped track. Shaders: StudioKit/StripedTrack.
- [ ] Perfil `legacy-blob-shadow` (legado): The instanced blob shadow of the crowd. Shaders: StudioKit/BlobShadowInstanced.
- [ ] Perfil `vinyl` (v3): v3: the character's glossy vinyl (soft ramp, warm key, highlight and rim, also on top). Shaders: StudioKit/ToonVinyl. Superfície: brilho 0.6 (tamanho 0.35, no topo 1), contorno 1 #ffffff, escurecer 0.
- [ ] Perfil `matte-plastic` (v3): v3: matte plastic for the floor, the rails, the scenery and the gate posts; no gloss on faces looking up. Shaders: StudioKit/ToonVinyl. Superfície: brilho 0.12 (tamanho 0.6, no topo 0), contorno 0.45 #ffffff, escurecer 0.
- [ ] Perfil `structure` (v3): v3: light matte plastic of the towers and bosses (the night factory's clear structures), a cool rim; no gloss on top. Shaders: StudioKit/ToonVinyl. Superfície: brilho 0.22 (tamanho 0.5, no topo 0), contorno 0.7 #ffffff, escurecer 0.
- [ ] Perfil `enemy` (v3): v3: darkened vinyl with a warm threat rim (defenses and obstacles). Shaders: StudioKit/ToonVinyl. Superfície: brilho 0.45 (tamanho 0.35, no topo 0.5), contorno 1.4 #ff6b57, escurecer 0.12.
- [ ] Perfil `sky` (v3): v3: the night sky gradient of the world (palette sky top/bottom). Shaders: StudioKit/SkyGradientScreen.
- [ ] Perfil `track` (v3): v3: the neutral striped track (unlit stripes, no gloss). Shaders: StudioKit/StripedTrack.
- [ ] Perfil `contact-shadow` (v3): v3: the contact shadow, a round blob under each figure (D36). Shaders: StudioKit/BlobShadowInstanced.
- [ ] Perfil `unlit-overlay` (v3): v3: unlit translucent overlays of the play area (lane marker, danger strip, shield dome). Shaders: Universal Render Pipeline/Unlit.
- [ ] Perfil `leader-outline` (v3): v3: the leader's outline, an unlit inverted hull in the world's accent (universo-bibopzi, replaces the crown). Shaders: Claybreak/LeaderOutline.
- [ ] Perfil `sticker` (v3): D42.2: figures drawn as stickers - frames photographed with the outline and the 2-tone shading in them, cut out by alpha, facing the camera (the crowd, the leader and its rim). Shaders: StudioKit/StickerInstanced, StudioKit/StickerBoard.
- [ ] Perfil `ink-outline` (v3): D42.6: the ink line of the scenery, an unlit inverted hull around the trees, the rocks and the rails. Shaders: StudioKit/ToonOutline.
- [ ] Perfil `gate-glow` (v3): v3: translucent gate with a lit edge, no depth write (RT-6v3.6). Sem shader ainda.
- [ ] Perfil `ui-effect` (v3): v3: unlit UI and effects (RT-6v3.8/3.10). Sem shader ainda.

- [ ] **Unit** usa só: CrowdToon (vinyl), CrowdShadow (contact-shadow), CrowdSticker (sticker).
- [ ] **Leader** usa só: LeaderOutline (leader-outline), LeaderStickerOutline (sticker), LeaderSticker (sticker).
- [ ] **Enemy** usa só: Iron (enemy), IronWarm (enemy), Soot (enemy), Steel (enemy), Wall (enemy), ShieldCore (enemy), ShieldDome (unlit-overlay), Danger (unlit-overlay).
- [ ] **Tower** usa só: ScrapVault (sticker), ScrapPress (sticker), ScrapCrane (sticker), ScrapFurnace (sticker), ScrapFreezer (sticker), Stone (structure), StoneDark (structure), StoneLight (structure), StoneWarm (structure), Wood (structure), Banner (structure), Terracotta (structure), ClayDark (structure), Moss (structure), Bone (structure), Health (structure), Glow (structure), GlowHot (structure), WoodDark (structure), Thatch (structure), Lantern (structure), Brick (structure), Frost (structure), Basalt (structure), Ice (structure).
- [ ] **Boss** usa só: ScrapRei1 (sticker), ScrapRei2 (sticker), ScrapRei3 (sticker), ScrapRei4 (sticker).
- [ ] **Gate** usa só: GateGood (legacy-translucent), GateBad (legacy-translucent), GateGoodLit (legacy-translucent), GateBadLit (legacy-translucent), GateOff (legacy-translucent), GateGold (legacy-translucent), GatePostToon (matte-plastic), Crate (matte-plastic), Baloo2 Gate Good (legacy-text), Baloo2 Gate Bad (legacy-text).
- [ ] **Obstacle** usa só: ObstacleToon (enemy).
- [ ] **Floor** usa só: GroundToon (matte-plastic), Line (matte-plastic), StripedTrack (track), LaneMarker (unlit-overlay), RailsOutline (ink-outline).
- [ ] **Scenery** usa só: PropsToon (matte-plastic), PropsOutline (ink-outline), SkyGradient (sky).
- [ ] **Effect** usa só: Shadow (legacy-translucent), GigaboltPart (unlit-overlay), Baloo2 Float (legacy-text).
- [ ] **Screen** usa só: Baloo2 Counter (legacy-text), Baloo2 Ink (legacy-text), Baloo2 Ui (legacy-text), Baloo2-ExtraBold SDF (legacy-text), GameIcons (legacy-text), Baloo2-ExtraBold (legacy-ui-text).

## Efeitos (limite de ativos ao mesmo tempo)

- [ ] **FloatingNumber**: até 12 (numbers that float up from a gate (FloatingNumbers pool)).
- [ ] **CounterPop**: até 1 (the army counter pop in the HUD).
- [ ] **UnitDeath**: até 512 (ballistic deaths of the instanced swarms (assault); the obstacles' ring is smaller).
- [ ] **CameraShake**: até 1 (the run camera's shake on a bad gate).
- [ ] **ProjectileImpact**: até 32 (stone and landing shadow of the cannon (pool)).
- [ ] **TowerBreak**: até 4 (tower floors crumbling (blocks per body)).

## Rosto do Bibopzi (evento → expressão, RT-6v3.4b)

Atlas de 8 células; base = fica até outra base; reação aparece sobre base e reação de prioridade menor ou igual; piscar a cada 3.4 s no rosto de corrida.

| Evento | Expressão | Duração | Prioridade | Mãos abertas |
|---|---|---|---|---|
| Run | Neutral | base | 0 | 0 |
| Blink | Blink | 0.13 s | 1 | 0 |
| GoodGate | Happy | 0.9 s | 2 | 0.55 |
| BadGate | Scared | 0.8 s | 3 | 1 |
| ObstacleHit | Scared | 0.6 s | 3 | 1 |
| Assault | Effort | base | 1 | 0.25 |
| Launch | Ouch | base | 0 | 1 |
| Thrown | Ouch | base | 0 | 1 |
| Victory | Victory | base | 5 | 1 |
| Defeat | Defeat | base | 5 | 0 |

## Sons (pico alvo ± tolerância, antes do mixer)

- [ ] `Coin`: role Coin: purchase (short double bell); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `GateGood`: role GateGood: crowd takes a good gate (ratchet + first three notes of the motif on a short bell); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `GateBad`: role GateBad: bad gate or obstacle loss (coil spring loosening); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `UnitLoss`: role UnitLoss: a figure bursts into pieces and confetti (assault); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `Finish`: role Finish; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `Victory`: role Victory; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.5–3 s.
- [ ] `Defeat`: role Defeat; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.5–3 s.
- [ ] `ButtonClick`: role ButtonClick: button press (ratchet tick); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.04–0.25 s.
- [ ] `ButtonBack`: role ButtonBack: back (lower tick); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.04–0.25 s.
- [ ] `AdReward`: role AdReward; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueCannonFire`: cue CannonFire; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueTowerFall`: cue TowerFall; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.5–3 s.
- [ ] `CueFloorBreak`: cue FloorBreak; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueWallBreak`: cue WallBreak; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueSweep`: cue Sweep; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueCrate`: cue Crate; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueBoss`: cue Boss; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.5–3 s.
- [ ] `CueProjectileWarning`: cue ProjectileWarning; pico -1 dBFS ± 1.5 dB; volume -7 ± 3 dBFS; 0.05–1.5 s.
- [ ] `CueStoneImpact`: cue StoneImpact; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueTowerHit`: cue TowerHit; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueKeyWind`: cue KeyWind: the wind-up key turns as a level starts; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueNumberPop`: cue NumberPop: the number of a good gate jumps; pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueDock`: cue Dock: a part of the giant snaps into place (D49); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `CueDockHeavy`: cue DockHeavy: the giant's head snaps in, and its stomp (D49); pico -1 dBFS ± 1.5 dB; volume -15 ± 5 dBFS; 0.05–1.5 s.
- [ ] `MenuLoop`: music: menus (the motif in C major, marimba and bell); pico -3 dBFS ± 1.5 dB; volume -17 ± 3 dBFS; 10–25 s.
- [ ] `RunLoop`: music: run and assault, world 1 (C major, 124 BPM, bell lead); pico -3 dBFS ± 1.5 dB; volume -17 ± 3 dBFS; 10–25 s.
- [ ] `RunLoopW2`: music: run and assault, world 2 (A minor, 132 BPM, pluck lead); pico -3 dBFS ± 1.5 dB; volume -17 ± 3 dBFS; 10–25 s.
- [ ] `RunLoopW3`: music: run and assault, world 3 (F major, 112 BPM, swing, brass lead); pico -3 dBFS ± 1.5 dB; volume -17 ± 3 dBFS; 10–25 s.
- [ ] `RunLoopW4`: music: run and assault, world 4 (D minor, 140 BPM, square lead); pico -3 dBFS ± 1.5 dB; volume -17 ± 3 dBFS; 10–25 s.
