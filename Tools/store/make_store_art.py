"""RT-9a: Google Play graphics of Gigabolt, made only from frames the game drew (StoreCaptureTests), no mock-ups.

Input: the folder written by
  Unity -batchmode -runTests -testPlatform PlayMode -testFilter Claybreak.Tests.StoreCaptureTests -storeCaptureDir <folder>
(GPU, no -nographics). Frame names are stable (world-level-index-phase; vNN-victory = the victory show of a win), so the picks below repeat on a new capture
of the same code; if the game changes, look at the new frames and update PICKS / ICON_CROP.

Output:
  docs/store/graficos/capturas/0N-*.png   phone screenshots, 1080x1920 (9:16), RGB
  docs/store/graficos/destaque-1024x500.png  feature graphic, RGB (no alpha), a game frame with nothing written over it
  docs/store/graficos/icone-512.png        store icon, 512x512 32-bit PNG (opaque)
  Assets/Claybreak/Content/Icon/AppIcon.png  launcher icon source, 1024x1024 (same picture; ProjectConfiguration)

The image work is the kit's since K.v4e (studiokit Tools~/store/store_art.py); this script keeps the picks and the paths.

Usage: python -X utf8 Tools/store/make_store_art.py <capture folder>
"""
import pathlib
import sys

import kit_store
import store_art

ROOT = kit_store.ROOT
OUT = ROOT / "docs" / "store" / "graficos"
APP_ICON = ROOT / "Assets" / "Claybreak" / "Content" / "Icon" / "AppIcon.png"

# Order = order in the store. Each is a real frame of a real level played from the PLAY button (mid-game save).
PICKS = [
    ("01-robot-army", "w1-l6-00-run"),          # world 1: the leader and the Bibopzi army at the start line
    ("02-pick-the-gate", "w3-l8-08-run"),       # world 3: x2 or -30, the choice up close
    ("03-army-of-300", "w4-l10-14-run"),        # world 4 boss level: the army at the 300 cap
    ("04-dodge-the-traps", "w3-l8-14-run"),     # world 3: a swinging spiked log cuts the crowd
    ("05-storm-the-boss", "w4-l10-30-assault"), # world 4: the army streams at the Scrap King's machine
    ("06-build-the-giant", "w2-l4-v07-victory"),  # world 2, a win: the survivors snap together
    ("07-the-giant", "w2-l4-v09-victory"),      # the giant's pose over the fallen machine
    ("08-chest", "w2-l4-v15-victory"),          # the result card with the chest open
]
FEATURE_SOURCE = "wide-w3-l8-run"   # 2048x1000, HUD hidden: purple army taking the x2 gate, world 3
ICON_SOURCE = "w1-l6-00-run"        # 1080x1920: the leader's close-up with the army behind (no HUD inside the crop)
ICON_CROP = (130, 470, 890, 1230)   # square box around the leader's head and chest


def main():
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    folder = pathlib.Path(sys.argv[1])
    OUT.mkdir(parents=True, exist_ok=True)
    store_art.screenshots(folder, OUT / "capturas", PICKS)
    store_art.feature(folder, FEATURE_SOURCE, OUT / "destaque-1024x500.png")
    store_art.icon(folder, ICON_SOURCE, ICON_CROP, APP_ICON, OUT / "icone-512.png")
    store_art.report(OUT, ROOT)


if __name__ == "__main__":
    main()
