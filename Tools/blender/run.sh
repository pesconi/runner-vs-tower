#!/usr/bin/env bash
# RT-6v3.4a: re-writes the simple-mesh data of Tools/blender/out with the pinned Blender (5.3), then checks it is
# deterministic (a second run gives the same bytes): the base and the accessories (chef, heli, fire), three levels each.
# Usage (Git Bash, repository root): Tools/blender/run.sh [--preview <png>]
# After it, rebuild the scene (Tools/rt4-check.sh <out> "scene") so the mesh assets follow the data.
set -euo pipefail
BLENDER=${BLENDER:-"/c/Program Files/Blender Foundation/Blender 5.3/blender.exe"}
HERE=$(cd "$(dirname "$0")" && pwd)
LOG=$("$BLENDER" -b --factory-startup -P "$HERE/bibopzi.py" 2>&1 | grep -E '^\[bibopzi\]|Error|Traceback' || true)
echo "$LOG"
if echo "$LOG" | grep -q 'FAILED\|Traceback'; then
  echo "FAIL: the script stopped"
  exit 1
fi
for v in "" _chef _heli _fire; do
  for level in detail crowd reserve; do
    grep -q '"format"' "$HERE/out/bibopzi${v}_$level.json"
  done
done
SUM=$(cat "$HERE"/out/*.json | md5sum)
"$BLENDER" -b --factory-startup -P "$HERE/bibopzi.py" > /dev/null 2>&1
if [ "$SUM" != "$(cat "$HERE"/out/*.json | md5sum)" ]; then
  echo "FAIL: two runs wrote different data"
  exit 1
fi
echo "PASS: data written and deterministic"
if [ "${1:-}" = "--preview" ]; then
  # The base in <png>, each accessory in <png without .png>_<accessory>.png (rows: detail, crowd, reserve).
  "$BLENDER" -b --factory-startup -P "$HERE/preview.py" -- "$2" "$HERE"/out/bibopzi_detail.json "$HERE"/out/bibopzi_crowd.json \
    "$HERE"/out/bibopzi_reserve.json > /dev/null 2>&1
  echo "preview: $2"
  for v in chef heli fire; do
    "$BLENDER" -b --factory-startup -P "$HERE/preview.py" -- "${2%.png}_$v.png" "$HERE/out/bibopzi_${v}_detail.json" \
      "$HERE/out/bibopzi_${v}_crowd.json" "$HERE/out/bibopzi_${v}_reserve.json" > /dev/null 2>&1
    echo "preview: ${2%.png}_$v.png"
  done
fi
