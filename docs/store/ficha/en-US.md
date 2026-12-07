# Store listing — Gigabolt — English (en-US)

Copy each block into Play Console > Grow users > Store presence > Main store listing. Character counts were checked by
`Tools/store/check_listing.py` (limits: title 30, short description 80, full description 4000).

## App name (title)

```text
Gigabolt: Robot Army Run
```

## Short description

```text
Multiply your robot army at math gates, build a giant and smash the Scrap King.
```

## Full description

```text
A robot crowd runner: pass the math gates, grow your army to 300, build a giant and bring the Scrap King's machines down.

The Scrap King emptied the robot factory and locked the crew inside his machines. One Bibopzi got away. Run, gather an army and get them back.

PICK THE RIGHT GATE
Every math gate changes your army: add, multiply, or lose robots. Read the numbers fast, drag left or right and choose the path that makes your army bigger.

DODGE THE TRAPS
Swinging spiked logs, sliding saws, slamming hammers, open pits and rolling spikes cut through the crowd. Steer your robots out of the way or watch the count drop.

STORM THE MACHINES
At the end of the run your army throws itself at the King's machine. Cannons, shields, sweeping arms and walls fight back. Drag to aim, hold to launch and break it open before you run out of robots.

BUILD THE GIANT
Win, and the survivors snap together into one giant robot for the final blow.

FOUR WORLDS, FOUR BOSSES
40 levels across four worlds, each with its own look and defenses, and the Scrap King himself waiting at level 10.

MAKE THE ARMY YOURS
Spend the coins you win on upgrades, elite units (Brute, Sprinter, Warden), paints and hats for the whole army. Every few wins a chest opens with coins, a paint or a hat.

PLAY YOUR WAY
- One-finger controls, short levels.
- Daily gift for coming back.
- No account and no login: your progress stays on your phone.
- Optional rewarded ads: watch one only if you want double coins or a second chance.

Gigabolt contains ads. Privacy policy and data choices are in the game's Settings screen.
```

## Notes for the reviewer (not for the store)

- **2026-12-06 (F3 = A, growth plan `../crescimento-organico.md`):** short description and first line now use the
  genre's search terms ("math gates", "crowd runner"); "Every math gate" in PICK THE RIGHT GATE. The live listing still
  said "STORM THE TOWER": pasting this full text fixes it. Approved by the user with the plan (`docs/decisoes.md`).

- **Status (2026-12-03, store preparation):** short and full description rewritten for today's game (Bibopzi robots,
  the Scrap King, the giant, paints, hats, chest). Title changed to "Gigabolt: Robot Army Run" by the user on 2026-12-03. **Approved by the user on 2026-12-03**
  ("Aprovo os dois", `docs/decisoes.md`): title, short and full description as written above.
- Facts behind each claim: 300 = `ArmyLimit.Units`; 40 levels = D12 (4 worlds × 10); obstacle kinds =
  `ObstacleKind` (SwingingLog, Saw, Hammer, Hole, SpikedRoller); defenses = `CannonDefense`, `ShieldDefense`,
  `SweeperDefense`, `AssaultWall`; story, Scrap King and the giant = `StoryTexts`, `VictoryBuild`, `docs/historia.md`
  (D43, D44); elites, paints and hats = `WorldContent` (BRUTE, SPRINTER, WARDEN; shop tabs PAINTS and HATS); chest =
  `ChestRules` (every 3 wins: coins, or a paint or hat not owned yet); daily gift = `DailyReward`; rewarded ad offers =
  `ClaybreakFlow` ("x2 COINS", continue once); save only on the phone = `SaveStore` (PlayerPrefs).
- Adult direction (D25 A, R8): action verbs, no "kids", "children", "cute", "family", "educational", "baby", "toddler".
  No "best", "#1", "top", "free", "new", prices, rankings, emojis or calls to action like "download now" (Play metadata
  policy). No other game, brand or person named.
- Not promised: online play, events, leaderboards, offline play (ads need the network), real-money purchases.
