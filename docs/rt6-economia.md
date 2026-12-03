# RT-6 — Economia simulada e fases (gerado por `EconomyReport`, não editar à mão)

Preços e curvas **[P]** do catálogo (`WorldContent.WriteCatalog`), jogados por um jogador simulado com as
regras reais (`Progression`). Premissas **[I]** (sem analytics ainda, D4):

- corrida = pista até a linha de tiro ÷ velocidade da fase (ritmo x1,95; média 13,9 s por fase jogada); depois dela, assalto + resultado em 39 s na vitória e 19 s na derrota;
- 80% de vitórias; 60 unidades na linha de tiro, 40% sobrevivem (2 estrelas);
- compra o mais barato que puder, upgrades antes de elites, skins e formas; joga os 4 mundos em ordem (40 fases)
  e, depois do último, fica nas voltas dele (cada volta 25% mais forte e 25% mais rica).

Média: **182 moedas por minuto** de jogo.

| Mundo | Primeira passada termina em | Fases jogadas | Moedas ganhas até ali |
|---|---|---|---|
| world1 | 10,9 min | 13 | 586 |
| world2 | 20,8 min | 25 | 1512 |
| world3 | 31,2 min | 38 | 2840 |
| world4 | 41,1 min | 50 | 4946 |

| # | Compra | Preço | Fases jogadas | Minutos de jogo | Volta do mundo |
|---|---|---|---|---|---|
| 1 | ARMY 1 | 60 | 3 | 2,3 | 0 |
| 2 | LAUNCH SPEED 1 | 70 | 5 | 4,0 | 0 |
| 3 | DAMAGE 1 | 80 | 8 | 6,5 | 0 |
| 4 | GATE BOOST 1 | 100 | 10 | 8,4 | 0 |
| 5 | ARMY 2 | 120 | 13 | 10,9 | 0 |
| 6 | LAUNCH SPEED 2 | 130 | 13 | 10,9 | 0 |
| 7 | DAMAGE 2 | 150 | 17 | 13,9 | 0 |
| 8 | GATE BOOST 2 | 180 | 19 | 15,7 | 0 |
| 9 | ARMY 3 | 200 | 22 | 18,1 | 0 |
| 10 | LAUNCH SPEED 3 | 220 | 24 | 19,9 | 0 |
| 11 | DAMAGE 3 | 250 | 27 | 22,2 | 0 |
| 12 | GATE BOOST 3 | 300 | 30 | 24,7 | 0 |
| 13 | ARMY 4 | 320 | 34 | 27,9 | 0 |
| 14 | LAUNCH SPEED 4 | 350 | 37 | 30,3 | 0 |
| 15 | DAMAGE 4 | 400 | 39 | 32,0 | 0 |
| 16 | GATE BOOST 4 | 450 | 43 | 35,1 | 0 |
| 17 | ARMY 5 | 480 | 47 | 38,4 | 0 |
| 18 | LAUNCH SPEED 5 | 520 | 50 | 41,1 | 1 |
| 19 | DAMAGE 5 | 600 | 52 | 42,4 | 1 |
| 20 | GATE BOOST 5 | 650 | 57 | 46,4 | 1 |
| 21 | ARMY 6 | 700 | 60 | 49,1 | 1 |
| 22 | LAUNCH SPEED 6 | 750 | 63 | 51,4 | 2 |
| 23 | DAMAGE 6 | 900 | 69 | 56,2 | 2 |
| 24 | GATE BOOST 6 | 950 | 73 | 59,5 | 2 |
| 25 | SPRINTER | 600 | 75 | 61,3 | 3 |
| 26 | WARDEN | 900 | 79 | 64,3 | 3 |
| 27 | skin BUBBLE POP | 1600 | 85 | 69,3 | 3 |

Total: **12030 moedas**, tudo comprado em **69 minutos** (85 fases).

## Sensibilidade

- Primeira passada do world1 (10 fases, sem comprar): **578 moedas** = 3% da loja (17880).
- Primeira passada do world2 (10 fases, sem comprar): **915 moedas** = 5% da loja (17880).
- Primeira passada do world3 (10 fases, sem comprar): **1305 moedas** = 7% da loja (17880).
- Primeira passada do world4 (10 fases, sem comprar): **2085 moedas** = 12% da loja (17880).
- Preços x0,75: tudo comprado em **62 minutos** (76 fases, volta 3).
- Preços x1,5: tudo comprado em **80 minutos** (98 fases, volta 4).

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
| LEVEL 3 | Forge | 2 | 270 | 12 | 10,75 m/s, 14,8 s | 194 | 582 | T3,0 | 9% / 25% | C2.3s/4 V3.4s | 20 |
| LEVEL 4 | Keep | 2 | 300 | 12 | 10,75 m/s, 14,4 s | 198 | 522 | T2,65 | 7% / 22% | M70 C2.0s/4 | 20 |
| LEVEL 5 | Forge | 3 | 420 | 14 | 10,75 m/s, 16,7 s | 297 | 852 | Ma2,2 | 1% / 19% | C1.9s/5 V3.0s | 25 |
| LEVEL 6 | Keep | 3 | 430 | 15 | 11,75 m/s, 16,5 s | 283 | 735 | T2,55 Ma1,95 | 8% / 38% | M80 C1.8s/5 V3.0s | 30 |
| LEVEL 7 | Keep | 3 | 440 | 14 | 10,75 m/s, 18,0 s | 299 | 870 | Ma1,95 T2,6 | 13% / 32% | M80 C1.85s/5 V3.0s | 30 |
| LEVEL 8 | Keep | 3 | 470 | 15 | 11,75 m/s, 17,0 s | 298 | 840 | T2,55 Ma1,9 | 5% / 30% | M90 C1.8s/5 | 35 |
| LEVEL 9 | Forge | 3 | 480 | 15 | 11,75 m/s, 17,0 s | 300 | 780 | Ma1,85 T2,55 | 12% / 35% | M90 C1.7s/6 V2.9s | 35 |
| BOSS | Boss (ShiftGates) | 4 | 490 | 16 | 11,75 m/s, 17,0 s | 298 | 798 | T2,3 Ma1,7 | 8% / 34% | M90 C1.6s/6 V2.8s | 60 |

### WORLD 2 (world2) — paleta PorDoSol, 116 árvores e 80 pedras, dano esperado x1.3, abre com 10 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | World2Tower | 1 | 100 | 14 | 10,75 m/s, 11,7 s | 82 | 164 | T2,65 | 9% / 27% | M20 C2.2s/4 | 35 |
| LEVEL 2 | World2Tower | 1 | 190 | 15 | 10,75 m/s, 11,6 s | 156 | 280 | S2,95 | 4% / 26% | C2.1s/4 V3.3s | 35 |
| LEVEL 3 | World2Tower | 1 | 350 | 15 | 10,75 m/s, 11,6 s | 198 | 540 | S2,2 | 8% / 28% | M60 C2.05s/5 E50/45% | 40 |
| LEVEL 4 | Forge | 2 | 440 | 16 | 11,75 m/s, 13,5 s | 256 | 684 | T2,5 | 11% / 26% | C1.95s/5 V3.2s | 40 |
| LEVEL 5 | World2Tower | 2 | 450 | 17 | 11,75 m/s, 14,3 s | 224 | 618 | S2,15 Ma1,85 | 3% / 36% | M80 C1.9s/5 V3.1s E60/50% | 45 |
| LEVEL 6 | World2Tower | 2 | 460 | 17 | 11,75 m/s, 14,3 s | 275 | 726 | T2,45 S2,1 | 18% / 45% | M80 C1.8s/6 V3.1s E60/50% | 45 |
| LEVEL 7 | World2Tower | 3 | 560 | 18 | 11,75 m/s, 17,0 s | 296 | 828 | Ma1,75 T2,4 | 13% / 39% | C1.75s/6 V3.0s E80/55% | 50 |
| LEVEL 8 | Forge | 3 | 570 | 19 | 12,75 m/s, 15,9 s | 300 | 834 | S2,05 Ma1,75 | 8% / 38% | M100 C1.65s/6 V2.9s E80/55% | 50 |
| LEVEL 9 | World2Tower | 3 | 580 | 19 | 12,75 m/s, 16,0 s | 296 | 828 | T2,3 S2,0 | 17% / 42% | M100 C1.6s/7 V2.9s E80/60% | 55 |
| BOSS | World2Boss (ShieldReturns) | 4 | 590 | 20 | 12,75 m/s, 15,9 s | 300 | 750 | Ma1,7 S2,0 | 11% / 40% | M110 C1.5s/7 V2.8s E80/60% | 110 |

### WORLD 3 (world3) — paleta Doce, 173 árvores e 49 pedras, dano esperado x1.5, abre com 25 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | World3Tower | 1 | 140 | 18 | 11,75 m/s, 10,9 s | 98 | 184 | T2,55 | 9% / 26% | M30 C1.9s/5 V3.1s | 55 |
| LEVEL 2 | World3Tower | 1 | 210 | 19 | 11,75 m/s, 11,0 s | 147 | 276 | B | 9% / 73% | M40 C1.85s/5 | 55 |
| LEVEL 3 | World3Tower | 1 | 310 | 19 | 11,75 m/s, 11,0 s | 129 | 369 | B | 2% / 75% | C1.75s/6 | 60 |
| LEVEL 4 | World2Tower | 2 | 350 | 20 | 12,75 m/s, 12,6 s | 184 | 507 | B | 7% / 63% | M60 C1.7s/6 V2.9s | 60 |
| LEVEL 5 | World3Tower | 2 | 430 | 21 | 12,75 m/s, 13,7 s | 188 | 531 | Ma1,75 T2,35 | 10% / 31% | C1.65s/6 | 65 |
| LEVEL 6 | World3Tower | 2 | 600 | 21 | 12,75 m/s, 13,6 s | 300 | 789 | S2,0 Ma1,7 | 6% / 31% | M110 C1.55s/7 V2.8s E90/55% | 65 |
| LEVEL 7 | World3Tower | 3 | 610 | 22 | 12,75 m/s, 16,0 s | 298 | 795 | B S2,0 | 12% / 73% | M110 C1.5s/7 | 70 |
| LEVEL 8 | World2Tower | 3 | 620 | 23 | 13,75 m/s, 15,4 s | 297 | 846 | T2,25 B | 18% / 67% | C1.45s/7 V2.6s E80/55% | 70 |
| LEVEL 9 | World3Tower | 3 | 630 | 23 | 13,75 m/s, 15,3 s | 300 | 822 | Ma1,6 T2,2 | 12% / 34% | M120 C1.35s/8 V2.6s E90/60% | 75 |
| BOSS | World3Boss (Overheat) | 4 | 640 | 24 | 13,75 m/s, 16,3 s | 299 | 813 | S1,9 B T2,2 | 25% / 75% | M120 C1.3s/8 V2.5s E90/60% | 160 |

### WORLD 4 (world4) — paleta Aurora, 98 árvores e 98 pedras, dano esperado x1.75, abre com 45 estrelas

| Fase | Torre | Andares | Vida | Início | Corrida | Maior promessa | Potencial | Obstáculos | Perda esperada (desvia / reto) | Defesas | Prêmio |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LEVEL 1 | World4Tower | 1 | 210 | 22 | 12,75 m/s, 11,3 s | 124 | 236 | Ma1,8 T2,4 | 9% / 36% | M40 C1.7s/6 V2.9s | 75 |
| LEVEL 2 | World4Tower | 1 | 250 | 23 | 12,75 m/s, 10,9 s | 126 | 246 | R2,55 | 0% / 62% | M40 C1.65s/6 V2.8s E40/50% | 80 |
| LEVEL 3 | World4Tower | 1 | 400 | 24 | 12,75 m/s, 12,1 s | 140 | 399 | T2,3 R1,9 | 2% / 61% | C1.6s/7 E60/55% | 80 |
| LEVEL 4 | World3Tower | 2 | 410 | 25 | 13,75 m/s, 13,9 s | 137 | 390 | R1,85 B | 0% / 78% | M70 C1.5s/7 V2.7s | 85 |
| LEVEL 5 | World4Tower | 2 | 520 | 26 | 13,75 m/s, 13,8 s | 226 | 534 | T2,2 R1,8 | 10% / 69% | C1.45s/7 E70/55% | 85 |
| LEVEL 6 | World4Tower | 2 | 600 | 26 | 13,75 m/s, 14,0 s | 261 | 684 | Ma1,55 T2,15 S1,85 | 20% / 50% | M110 C1.4s/8 V2.6s E80/60% | 90 |
| LEVEL 7 | World4Tower | 3 | 680 | 27 | 13,75 m/s, 16,3 s | 300 | 783 | S1,8 Ma1,55 B | 22% / 82% | M120 C1.35s/8 E100/60% | 90 |
| LEVEL 8 | World3Tower | 3 | 760 | 28 | 14,5 m/s, 14,3 s | 279 | 777 | B S1,75 R1,65 | 14% / 75% | C1.25s/8 V2.4s | 95 |
| LEVEL 9 | World4Tower | 3 | 770 | 29 | 14,5 m/s, 14,4 s | 300 | 819 | R1,6 B T1,95 | 20% / 90% | M140 C1.2s/9 E110/65% | 95 |
| BOSS | World4Boss (TurnGate) | 4 | 840 | 30 | 14,5 m/s, 14,3 s | 296 | 810 | S1,7 R1,6 T1,95 | 18% / 60% | M150 C1.15s/9 V2.3s E120/65% | 220 |
