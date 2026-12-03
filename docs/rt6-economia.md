# RT-6 — Economia simulada e fases (gerado por `EconomyReport`, não editar à mão)

Preços e curvas **[P]** do catálogo (`WorldContent.WriteCatalog`), jogados por um jogador simulado com as
regras reais (`Progression`). Premissas **[I]** (sem analytics ainda, D4):

- corrida = pista até a linha de tiro ÷ velocidade da fase (ritmo x1,95; média 12,3 s por fase jogada); depois dela, assalto + resultado em 39 s na vitória e 19 s na derrota;
- 80% de vitórias; 60 unidades na linha de tiro, 40% sobrevivem (2 estrelas);
- compra o mais barato que puder, upgrades antes de elites, skins e formas; joga os 4 mundos em ordem (40 fases)
  e, depois do último, fica nas voltas dele (cada volta 25% mais forte e 25% mais rica).

Média: **189 moedas por minuto** de jogo.

| Mundo | Primeira passada termina em | Fases jogadas | Moedas ganhas até ali |
|---|---|---|---|
| world1 | 10,7 min | 13 | 586 |
| world2 | 20,4 min | 25 | 1512 |
| world3 | 30,5 min | 38 | 2840 |
| world4 | 39,9 min | 50 | 4946 |

| # | Compra | Preço | Fases jogadas | Minutos de jogo | Volta do mundo |
|---|---|---|---|---|---|
| 1 | ARMY 1 | 60 | 3 | 2,3 | 0 |
| 2 | LAUNCH SPEED 1 | 70 | 5 | 4,0 | 0 |
| 3 | DAMAGE 1 | 80 | 8 | 6,4 | 0 |
| 4 | GATE BOOST 1 | 100 | 10 | 8,3 | 0 |
| 5 | ARMY 2 | 120 | 13 | 10,7 | 0 |
| 6 | LAUNCH SPEED 2 | 130 | 13 | 10,7 | 0 |
| 7 | DAMAGE 2 | 150 | 17 | 13,6 | 0 |
| 8 | GATE BOOST 2 | 180 | 19 | 15,3 | 0 |
| 9 | ARMY 3 | 200 | 22 | 17,7 | 0 |
| 10 | LAUNCH SPEED 3 | 220 | 24 | 19,5 | 0 |
| 11 | DAMAGE 3 | 250 | 27 | 21,7 | 0 |
| 12 | GATE BOOST 3 | 300 | 30 | 24,1 | 0 |
| 13 | ARMY 4 | 320 | 34 | 27,3 | 0 |
| 14 | LAUNCH SPEED 4 | 350 | 37 | 29,6 | 0 |
| 15 | DAMAGE 4 | 400 | 39 | 31,3 | 0 |
| 16 | GATE BOOST 4 | 450 | 43 | 34,3 | 0 |
| 17 | ARMY 5 | 480 | 47 | 37,3 | 0 |
| 18 | LAUNCH SPEED 5 | 520 | 50 | 39,9 | 1 |
| 19 | DAMAGE 5 | 600 | 52 | 41,2 | 1 |
| 20 | GATE BOOST 5 | 650 | 57 | 45,0 | 1 |
| 21 | ARMY 6 | 700 | 60 | 47,6 | 1 |
| 22 | LAUNCH SPEED 6 | 750 | 63 | 49,9 | 2 |
| 23 | DAMAGE 6 | 900 | 69 | 54,5 | 2 |
| 24 | GATE BOOST 6 | 950 | 73 | 57,6 | 2 |
| 25 | SPRINTER | 600 | 75 | 59,3 | 3 |
| 26 | WARDEN | 900 | 79 | 62,3 | 3 |
| 27 | skin BUBBLE POP | 1600 | 85 | 67,0 | 3 |

Total: **12030 moedas**, tudo comprado em **67 minutos** (85 fases).

## Sensibilidade

- Primeira passada do world1 (10 fases, sem comprar): **578 moedas** = 3% da loja (17880).
- Primeira passada do world2 (10 fases, sem comprar): **915 moedas** = 5% da loja (17880).
- Primeira passada do world3 (10 fases, sem comprar): **1305 moedas** = 7% da loja (17880).
- Primeira passada do world4 (10 fases, sem comprar): **2085 moedas** = 12% da loja (17880).
- Preços x0,75: tudo comprado em **60 minutos** (76 fases, volta 3).
- Preços x1,5: tudo comprado em **77 minutos** (98 fases, volta 4).

Vieses conhecidos: a taxa de vitória e os sobreviventes não mudam com os upgrades nem com as voltas mais
fortes, e a renda futura de anúncio recompensado e recompensa diária (RT-7) não entra.

## Fases (dados gerados; vida antes das voltas)

Potencial = exército no melhor caminho dos portões (teto 300) × melhor portão da fileira. Maior promessa = maior número que
um portão da corrida pode mostrar em qualquer caminho, com as caixas (nunca passa de 300, RT-6t.14). Defesas: M muralha,
C canhão (intervalo, pedras), V varredor, E escudo (parte do dano que segura). Obstáculos (RT-6t.19): T tronco, S serra,
Ma martelo, B buraco, R rolo, com o ciclo em segundos. Perda esperada = parte do exército do melhor caminho que os obstáculos
matam até a linha de tiro (estimativa `ObstacleLoss` [I]: quem desvia lê o obstáculo e acerta o momento em ±0,3 s; quem
não desvia corre reto pelo meio); a vida da torre é calibrada sobre o exército de quem desvia.

### WORLD 1 (world1) — paleta Pastel, 144 árvores e 64 pedras, dano esperado x1, abre com 0 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | Keep | 1 | 110 | 10 | 9,75 m/s, 12,0 s | 80 | 160 | — | — | C3.0s/2 | 10 |
| LEVEL 2 | Keep | 1 | 250 | 10 | 9,75 m/s, 14,8 s | 160 | 480 | — | — | M60 C2.2s/4 | 15 |
| LEVEL 3 | Forge | 2 | 280 | 12 | 10,75 m/s, 13,7 s | 194 | 582 | T4,15 | 6% / 21% | C2.3s/4 V3.4s | 20 |
| LEVEL 4 | Keep | 2 | 310 | 12 | 10,75 m/s, 14,4 s | 198 | 522 | T3,7 | 3% / 20% | M70 C2.0s/4 | 20 |
| LEVEL 5 | Forge | 3 | 420 | 14 | 10,75 m/s, 15,4 s | 297 | 852 | Ma3,1 | 1% / 18% | C1.9s/5 V3.0s | 25 |
| LEVEL 6 | Keep | 3 | 450 | 15 | 11,75 m/s, 15,2 s | 283 | 735 | T3,5 Ma2,75 | 4% / 35% | M90 C1.8s/5 V3.0s | 30 |
| LEVEL 7 | Keep | 3 | 460 | 14 | 10,75 m/s, 16,7 s | 299 | 870 | Ma2,7 T3,65 | 9% / 28% | M80 C1.85s/5 V3.0s | 30 |
| LEVEL 8 | Keep | 3 | 490 | 15 | 11,75 m/s, 15,7 s | 298 | 840 | T3,55 Ma2,7 | 3% / 28% | M90 C1.8s/5 | 35 |
| LEVEL 9 | Forge | 3 | 500 | 15 | 11,75 m/s, 15,7 s | 300 | 780 | Ma2,65 T3,5 | 7% / 32% | M90 C1.7s/6 V2.9s | 35 |
| BOSS | Boss (ShiftGates) | 4 | 510 | 16 | 11,75 m/s, 15,7 s | 298 | 798 | T3,2 Ma2,4 | 5% / 30% | M100 C1.6s/6 V2.8s | 60 |

### WORLD 2 (world2) — paleta PorDoSol, 116 árvores e 80 pedras, dano esperado x1.3, abre com 10 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | World2Tower | 1 | 110 | 14 | 10,75 m/s, 10,4 s | 82 | 164 | T3,7 | 4% / 23% | M20 C2.2s/4 | 35 |
| LEVEL 2 | World2Tower | 1 | 200 | 15 | 10,75 m/s, 10,3 s | 162 | 300 | S4,1 | 3% / 25% | M40 C2.1s/4 | 35 |
| LEVEL 3 | World2Tower | 1 | 370 | 15 | 10,75 m/s, 10,3 s | 198 | 540 | S3,1 | 4% / 27% | M70 C2.05s/5 E50/45% | 40 |
| LEVEL 4 | Forge | 2 | 460 | 16 | 11,75 m/s, 12,3 s | 256 | 684 | T3,5 | 7% / 22% | C1.95s/5 V3.2s | 40 |
| LEVEL 5 | World2Tower | 2 | 540 | 17 | 11,75 m/s, 13,0 s | 257 | 729 | S3,0 Ma2,6 | 1% / 27% | M100 C1.9s/5 V3.1s | 45 |
| LEVEL 6 | World2Tower | 2 | 550 | 17 | 11,75 m/s, 13,1 s | 299 | 795 | T3,4 S2,95 | 9% / 39% | M100 C1.8s/6 E80/50% | 45 |
| LEVEL 7 | World2Tower | 3 | 570 | 18 | 11,75 m/s, 15,7 s | 298 | 792 | Ma2,5 T3,3 | 8% / 34% | M100 C1.75s/6 | 50 |
| LEVEL 8 | Forge | 3 | 600 | 19 | 12,75 m/s, 14,7 s | 300 | 834 | S2,85 Ma2,45 | 5% / 36% | M100 C1.65s/6 V2.9s E90/55% | 50 |
| LEVEL 9 | World2Tower | 3 | 610 | 19 | 12,75 m/s, 14,8 s | 296 | 855 | T3,2 S2,8 | 8% / 31% | M110 C1.6s/7 V2.9s | 55 |
| BOSS | World2Boss (ShieldReturns) | 4 | 620 | 20 | 12,75 m/s, 14,7 s | 300 | 750 | Ma2,4 S2,8 | 7% / 38% | M110 C1.5s/7 V2.8s E90/60% | 110 |

### WORLD 3 (world3) — paleta Doce, 173 árvores e 49 pedras, dano esperado x1.5, abre com 25 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | World3Tower | 1 | 140 | 18 | 11,75 m/s, 9,7 s | 98 | 184 | T3,5 | 4% / 22% | M30 C1.9s/5 V3.1s | 55 |
| LEVEL 2 | World3Tower | 1 | 210 | 19 | 11,75 m/s, 9,7 s | 147 | 276 | B | 9% / 73% | M40 C1.85s/5 | 55 |
| LEVEL 3 | World3Tower | 1 | 310 | 19 | 11,75 m/s, 9,7 s | 129 | 369 | B | 2% / 75% | C1.75s/6 | 60 |
| LEVEL 4 | World2Tower | 2 | 350 | 20 | 12,75 m/s, 11,4 s | 184 | 507 | B | 7% / 63% | M60 C1.7s/6 V2.9s | 60 |
| LEVEL 5 | World3Tower | 2 | 450 | 21 | 12,75 m/s, 12,5 s | 188 | 531 | Ma2,45 T3,3 | 6% / 27% | C1.65s/6 | 65 |
| LEVEL 6 | World3Tower | 2 | 660 | 21 | 12,75 m/s, 12,4 s | 300 | 789 | S2,8 Ma2,4 | 3% / 30% | M110 C1.55s/7 V2.8s E100/55% | 65 |
| LEVEL 7 | World3Tower | 3 | 670 | 22 | 12,75 m/s, 14,8 s | 298 | 795 | B S2,75 | 8% / 73% | M120 C1.5s/7 | 70 |
| LEVEL 8 | World2Tower | 3 | 680 | 23 | 13,75 m/s, 14,2 s | 300 | 855 | T3,1 B | 18% / 68% | M120 C1.45s/7 | 70 |
| LEVEL 9 | World3Tower | 3 | 690 | 23 | 13,75 m/s, 14,2 s | 300 | 822 | Ma2,3 T3,05 | 7% / 31% | M120 C1.35s/8 V2.6s E90/60% | 75 |
| BOSS | World3Boss (Overheat) | 4 | 700 | 24 | 13,75 m/s, 13,0 s | 297 | 816 | S2,65 B T3,05 | 18% / 71% | M130 C1.3s/8 V2.5s E100/60% | 160 |

### WORLD 4 (world4) — paleta Aurora, 98 árvores e 98 pedras, dano esperado x1.75, abre com 45 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | World4Tower | 1 | 220 | 22 | 12,75 m/s, 10,2 s | 124 | 236 | Ma2,5 T3,35 | 4% / 32% | M40 C1.7s/6 V2.9s | 75 |
| LEVEL 2 | World4Tower | 1 | 310 | 23 | 12,75 m/s, 9,8 s | 160 | 312 | R3,45 | 1% / 56% | M60 C1.65s/6 E40/50% | 80 |
| LEVEL 3 | World4Tower | 1 | 410 | 24 | 12,75 m/s, 10,9 s | 140 | 399 | T3,2 R2,6 | 1% / 60% | C1.6s/7 E60/55% | 80 |
| LEVEL 4 | World3Tower | 2 | 540 | 25 | 13,75 m/s, 10,6 s | 188 | 525 | R2,55 B | 1% / 82% | C1.5s/7 E80/55% | 85 |
| LEVEL 5 | World4Tower | 2 | 640 | 26 | 13,75 m/s, 10,5 s | 228 | 624 | T3,05 R2,45 | 4% / 62% | C1.45s/7 E90/55% | 85 |
| LEVEL 6 | World4Tower | 2 | 660 | 26 | 13,75 m/s, 10,7 s | 244 | 696 | Ma2,2 T2,95 S2,6 | 13% / 47% | M120 C1.4s/8 | 90 |
| LEVEL 7 | World4Tower | 3 | 690 | 27 | 13,75 m/s, 12,9 s | 292 | 786 | S2,5 Ma2,15 B | 22% / 86% | M120 C1.35s/8 V2.5s E100/60% | 90 |
| LEVEL 8 | World3Tower | 3 | 800 | 28 | 14,5 m/s, 13,2 s | 279 | 777 | B S2,45 R2,25 | 10% / 75% | C1.25s/8 V2.4s | 95 |
| LEVEL 9 | World4Tower | 3 | 810 | 29 | 14,5 m/s, 13,3 s | 300 | 819 | R2,2 B T2,7 | 16% / 90% | M140 C1.2s/9 E110/65% | 95 |
| BOSS | World4Boss (TurnGate) | 4 | 890 | 30 | 14,5 m/s, 13,2 s | 296 | 810 | S2,4 R2,2 T2,7 | 13% / 59% | M160 C1.15s/9 V2.3s E120/65% | 220 |
