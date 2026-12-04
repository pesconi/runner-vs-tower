"""Puts the kit's store tools on the import path (K.v4e): the repositories sit side by side; STUDIOKIT_STORE overrides.
The scripts of this folder import this module first and keep only this game's data."""
import os
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0, os.environ.get("STUDIOKIT_STORE") or str(
    (ROOT.parent / "studiokit" / "com.jungledegree.studiokit" / "Tools~" / "store").resolve()))
