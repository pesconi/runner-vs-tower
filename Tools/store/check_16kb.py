"""RT-9a: Google Play requirement for apps targeting Android 15+: every native library must load on 16 KB page devices.
The check is the kit's since K.v4e (studiokit Tools~/store/page_size_check.py); exit 1 if any 64-bit library is below 16 KB.

Usage: python Tools/store/check_16kb.py <apk-or-aab>
"""
import sys

import kit_store  # noqa: F401
import page_size_check

if __name__ == "__main__":
    if len(sys.argv) != 2:
        raise SystemExit(__doc__)
    sys.exit(page_size_check.main(sys.argv))
