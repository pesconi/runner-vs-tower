"""RT-9a: builds the static privacy page from docs/politica-de-privacidade.md, so the published page and the reviewed
text never drift apart. Takes the "## English" and "## Português (Portugal)" sections (English first: the store
listing is en-US) and writes docs/store/site/gigabolt/privacy/index.html, one self-contained file (no scripts, no
external fonts, no trackers) ready to copy to the studio site.

Placeholders such as `<NIPC>` stay visible and highlighted: fill them in the Markdown, run this again, and the page
says "PREENCHER" nowhere. `--check` fails while any placeholder is left (run it before publishing).
The page builder is the kit's since K.v4e (studiokit Tools~/store/privacy_page.py); this script keeps the files, the
names and the two sections.

Usage: python -X utf8 Tools/store/make_privacy_html.py [--check]
"""
import sys

import kit_store
import privacy_page

ROOT = kit_store.ROOT
SOURCE = ROOT / "docs" / "politica-de-privacidade.md"
TARGET = ROOT / "docs" / "store" / "site" / "gigabolt" / "privacy" / "index.html"
# anchor, language, section title in the Markdown, link text, heading on the page (the first is the page's language)
SECTIONS = (("en", "en", "English", "English", "English"),
            ("pt", "pt-PT", "Português (Portugal)", "Português (Portugal)", "Português (Portugal) — Política de privacidade"))

if __name__ == "__main__":
    sys.exit(privacy_page.build(SOURCE, TARGET, "Gigabolt — Privacy Policy", "Jungle Degree · Gigabolt", SECTIONS,
                                bare_links=("www.cnpd.pt",), check="--check" in sys.argv, shown_from=ROOT))
