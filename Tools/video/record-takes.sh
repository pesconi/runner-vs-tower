#!/usr/bin/env bash
# Growth plan F6: records the trailer takes (Claybreak.Tests.TrailerTakes) with the Unity Recorder. The Editor runs WITH a
# window (the Recorder waits for the end of each frame, which batchmode never reaches), on a desktop of its own
# (Tools/hidden.sh), so it does not take the user's focus. Unity Editor CLOSED on this project.
# Every take stops at 110 s of game or 900 s real (TrailerTakes); this script stops Unity after LIMIT seconds (default 3600).
# Usage (Git Bash, repository root): Tools/video/record-takes.sh [out=/c/temp/gigabolt-videos/takes] [take,take,...]
# Then: python -X utf8 Tools/video/make_videos.py <out> <videos folder> --ffmpeg <ffmpeg.exe>
set -uo pipefail
OUT=${1:-/c/temp/gigabolt-videos/takes}
ONLY=${2:-}
LIMIT=${LIMIT:-3600}
UNITY=${UNITY:-"/c/Program Files/Unity/Hub/Editor/6000.6.7f1/Editor/Unity.exe"}
ROOT=$(cd "$(dirname "$0")/../.." && pwd)
PROJECT=$(cd "$ROOT" && pwd -W 2>/dev/null || pwd)
mkdir -p "$OUT"
WIN_OUT=$(cd "$OUT" && pwd -W 2>/dev/null || echo "$OUT")
source "$ROOT/Tools/hidden.sh"
EXTRA=()
if [ -n "$ONLY" ]; then EXTRA=(-trailerTakes "$ONLY"); fi
timeout "$LIMIT" bash -c "source '$ROOT/Tools/hidden.sh'; hidden \"\$@\"" _ "$UNITY" -buildTarget Android -projectPath "$PROJECT" \
  -logFile "$WIN_OUT/record.log" -runTests -testPlatform PlayMode -testFilter Claybreak.Tests.TrailerTakes \
  -trailerDir "$WIN_OUT" "${EXTRA[@]}" -testResults "$WIN_OUT/record.xml"
code=$?
grep -oE 'test-run [^>]*total="[0-9]+" passed="[0-9]+" failed="[0-9]+"' "$OUT/record.xml" 2>/dev/null
grep -h "\[Trailer\]" "$OUT/record.log" 2>/dev/null
if [ $code -eq 124 ]; then echo "TIMEOUT after $LIMIT s: check for a Unity.exe left running on this project"; fi
exit $code
