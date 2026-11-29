# Save fixtures (RT-5, RT-6, RT-6t.6b, RT-6t.20, RT-6t.22, D39)

Real-format saves the save validator (`ClaybreakValidation`) and the tests (`SaveMigrationTests`) read.

- `v1-*.json`: exactly what the RT-4 slice wrote (`SaveData` version 1, `JsonUtility` field order). They
  must migrate to the current version and pass `SaveValidator` after `Progression` normalizes them.
- `v2-*.json`: the RT-5 format (world 1 with 7 levels); `v2-unknown-ids` has the problems a catalog change can
  cause (removed ids, steps out of range); `v2-world1-at-boss` must migrate to version 3 (world 1 with 10
  levels: the boss stars move to the 10th level).
- `v3-*.json`: the RT-6 format (four worlds, no crowd shape); must migrate to version 4 with the shape every
  older save was drawn with (`ball`, the Bolinha with eyes).
- `v4-*.json`: the RT-6t.6b format (the crowd shape picked for free, `shape`, no `ownedShapes`); must migrate to version 5
  owning the free `ball` plus the shape worn when it was on offer then (`ball` or `chick`): `v4-ball`, `v4-chick-bubblegum`
  (the Pintinho is kept without paying, D31 A), `v4-no-shape` (no `shape`: the Bolinha). `v4-hand-edited-shapes` wears a
  shape sold only since version 5 and lists an `ownedShapes` version 4 never had: both are ignored (owns `ball` only).
- `v5-*.json`: the RT-6t.20 format: shapes bought in the shop (`ownedShapes`), the worn one among them. Since version 6
  (RT-6t.22, 2026-11-25) the old default `ball` becomes the new default `bibopzi` (`v5-ball`); a bought shape stays
  (`v5-bunny`); every save owns `bibopzi` and keeps `ball`.
- `v6-*.json`: the RT-6t.22 format: same fields; `ball` was a pick like any other. Since version 7 (D39 = B, 2026-11-29)
  the shop sells only the Bibopzi's paints and accessories: every retired skin (`ember` ... `frost`) and shape (`ball`, `chick`,
  `bunny`, `froggy`, `penguin`) owned is paid back at its old price, once, and dropped; a worn one becomes the free default
  (`v6-ball-picked`, `v6-retired-looks`: 1310 coins + 150 + 500 + 300 + 1000 = 3260, wears the world color and Bibopzi). The
  older fixtures go through the same step.
- `damaged-*.json`: must be refused (fresh save, no crash).

Never edit a `v1-*` to `v6-*` file to make a test pass: it stands for a save already on a phone.
