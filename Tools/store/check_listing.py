"""RT-9a: checks every store listing in docs/store/ficha/*.md against the Google Play limits and the adult-direction
word list (R8, D25). The check and the word lists are the kit's since K.v4e (studiokit Tools~/store/listing_check.py);
this script keeps the folder and this game's own forbidden words.

Usage: python -X utf8 Tools/store/check_listing.py  (exit 1 on any problem)
"""
import sys

import kit_store
import listing_check

GAME_WORDS = ("clay siege",)  # the game's first working title

if __name__ == "__main__":
    sys.exit(1 if listing_check.check(kit_store.ROOT / "docs" / "store" / "ficha", GAME_WORDS) else 0)
