#!/bin/sh
# Rebuilds docs/Poliekran-guide-*.pdf from the Markdown guides.
# Needs pandoc 3+ and Chromium or Chrome (set CHROME=/path/to/chrome if it is not on PATH).
set -e
cd "$(dirname "$0")"
CHROME="${CHROME:-$(command -v chromium || command -v chromium-browser || command -v google-chrome)}"
LOGO="$(base64 -w0 '../For FUN (code)/assets/icon.png')"
PROFILE="$(mktemp -d)"
trap 'rm -rf "$PROFILE"' EXIT
if command -v cygpath >/dev/null 2>&1; then
  PROFILE_ARG="$(cygpath -m "$PROFILE")"
  DOCS_DIR="$(cygpath -m "$PWD")"
else
  PROFILE_ARG="$PROFILE"
  DOCS_DIR="$PWD"
fi
for l in ru en; do
  pandoc "guide-$l.md" -s --metadata pagetitle="Poliekran" --css guide.css --embed-resources -o "guide-$l.html"
  sed -i -e 's#<h1 id="[^"]*">#&<img class="logo" src="data:image/png;base64,'"$LOGO"'">#' \
         -e 's#<a href="guide-..\.md">\([^<]*\)</a>#\1#g' "guide-$l.html"
  "$CHROME" --headless --disable-gpu --no-sandbox --no-pdf-header-footer --user-data-dir="$PROFILE_ARG" --print-to-pdf="$DOCS_DIR/Poliekran-guide-$l.pdf" "file:///$DOCS_DIR/guide-$l.html" 2>/dev/null
  rm -f "guide-$l.html"
done
