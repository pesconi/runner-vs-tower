#!/usr/bin/env bash
# RT-2 device gate (3x headroom) on the gate phone (D46: any connected phone, chosen by serial): the measurement APK runs the device-gate level
# (300 units in flight, cannon at its projectile limit, by itself, no touch needed) and is sampled with
# the kit's tools: SurfaceFlinger frame pacing + PSS (stage7-measure.sh) and the kit's frame timing
# probe (CPU main/render thread and GPU per 5 s window), next to this game's [ClaybreakGate] lines
# (units in flight and projectiles in the air at that moment).
# Usage (Git Bash, from the repository root, phone connected with USB debugging):
#   Tools/rt2-gate.sh <label> [fps=60] [seconds=20] [apk=/c/temp/rt2/Claybreak-measure.apk] [world=1]
# (RT-6: world N runs that world's device-gate level: its heaviest tower, its defenses and its scenery.)
# RT-6t.1: world "toonlab:N[:msaa[:hdr[:dying]]]" runs the toon lab instead: N instanced units of the crowd toon look;
# msaa 1|2|4 and hdr 0|1 override the pipeline asset (left out = project settings). Example:
#   Tools/rt2-gate.sh toon1000-m4-h1 60 20 /c/temp/rt4/Claybreak-measure.apk toonlab:1000:4:1
# RT-6t.5: a 5th field keeps D units dying at all times (the outer ring thrown out and popped back), e.g. the death gate
#   Tools/rt2-gate.sh toon1000-d512 60 20 /c/temp/rt6t5/Claybreak-measure.apk toonlab:1000:4:1:512
# The toon lab gate also needs frame p95 <= 16.7 ms at 60 fps; [DevFps] lines give the presented rate.
# RT-6t.4: world "run:N" measures the RUN of world N's device-gate level instead of its assault: the instanced crowd at
# its cap (D27: 300) running on the track with the world's scenery, looping back before the tower. Same gate as the toon lab
# (frame p95 <= 16.7 ms at 60 fps). Example:
#   Tools/rt2-gate.sh run-w3 60 20 /c/temp/rt4/Claybreak-measure.apk run:3
# RT-6t.11: RT2_EXTRA adds launch arguments to every run, e.g. the fallback draw route on OpenGL ES:
#   RT2_EXTRA="--ez chunks true -e unity -force-gles" Tools/rt2-gate.sh assault-w4-gles 60 20 <apk> 4
# The [ToonRoute] line of the log says the route, the API and the GPU.
# D40: RT2_EXTRA="--ez victory true" with an assault world measures the victory build instead (the army at its cap
#   builds the giant Bibopzi, replayed every 4 s), e.g. RT2_EXTRA="--ez victory true" Tools/rt2-gate.sh victory-w4 60 20 <apk> 4
# D46: the phone is not fixed. With more than one connected, pick it with RT2_SERIAL=<serial> (or adb's own
#   ANDROID_SERIAL); the model, Android version, GPU, battery and temperature are written at the top of the result.
#   The gate refuses to start when the phone is locked or asleep (no frames would be measured), under RT2_MIN_BATTERY
#   percent of battery (default 50; a low battery throttles) or hotter than RT2_MAX_TEMP tenths of a degree (default 400).
#   RT2_SKIP_INSTALL=1 measures the APK already installed by hand (a phone that refuses installs over USB).
#   RT2_SKIP_READY=1 skips these checks (never for a result that approves performance).
# Gate (SISTEMA.md 5.4 of the studio): CPU main p95 <= 11 ms, GPU p95 <= 11 ms, frame p95 <= 33.3 ms,
# < 5% of frames over 50 ms, PSS <= 450 MB, with inFlight=300 and projectiles at the level's limit.
set -euo pipefail
LABEL=${1:?label}
FPS=${2:-60}
SECONDS_TO_SAMPLE=${3:-20}
APK=${4:-/c/temp/rt2/Claybreak-measure.apk}
WORLD=${5:-1}
PKG=$(bash "$(dirname "$0")/app-id.sh")   # single source: ProjectConfiguration.ApplicationId
KIT_TOOLS="$(cd "$(dirname "$0")/../../studiokit/com.jungledegree.studiokit/Tools~" && pwd)"
OUT=/c/temp/rt2
mkdir -p "$OUT"

if [ -n "${RT2_SERIAL:-}" ]; then export ANDROID_SERIAL="$RT2_SERIAL"; fi
adb start-server >/dev/null 2>&1
adb get-state >/dev/null || { echo "FAIL no phone (connect it, unlock it, accept USB debugging; several phones: RT2_SERIAL=<serial>)"; exit 1; }
prop() { adb shell getprop "$1" | tr -d ''; }
DEVICE="$(prop ro.product.manufacturer) $(prop ro.product.model) ($(prop ro.product.device), serial $(adb get-serialno | tr -d '')), Android $(prop ro.build.version.release) (API $(prop ro.build.version.sdk)), $(prop ro.board.platform)"
BATTERY=$(adb shell dumpsys battery | tr -d '' | awk '/^ *level:/ {print $2; exit}')
TEMP=$(adb shell dumpsys battery | tr -d '' | awk '/^ *temperature:/ {print $2; exit}')
echo "Phone: $DEVICE; battery $BATTERY%, $((TEMP / 10)).$((TEMP % 10)) C"
if [ "${RT2_SKIP_READY:-0}" != 1 ]; then
  if adb shell dumpsys window | tr -d '' | grep -q 'isKeyguardShowing=true'     || ! adb shell dumpsys power | tr -d '' | grep -q 'mWakefulness=Awake'; then
    echo "FAIL the phone is locked or asleep: unlock it and keep the screen on"; exit 1
  fi
  if [ "$BATTERY" -lt "${RT2_MIN_BATTERY:-50}" ]; then echo "FAIL battery $BATTERY% is under ${RT2_MIN_BATTERY:-50}%"; exit 1; fi
  if [ "$TEMP" -gt "${RT2_MAX_TEMP:-400}" ]; then echo "FAIL the battery is at $((TEMP / 10)) C: let the phone cool down"; exit 1; fi
fi
if [ "${RT2_SKIP_INSTALL:-0}" = 1 ]; then
  # The phone refuses installs over USB (MIUI without a SIM): the APK was copied to it and installed by hand.
  adb shell pm path "$PKG" >/dev/null 2>&1 || { echo "FAIL $PKG is not installed (RT2_SKIP_INSTALL=1: copy the APK with adb push and install it on the phone)"; exit 1; }
else
  adb install -r "$APK" >/dev/null || { echo "FAIL install (MIUI: Developer options > Install via USB; without a SIM: adb push the APK to /sdcard/Download, install it on the phone and run with RT2_SKIP_INSTALL=1)"; exit 1; }
fi
adb shell am force-stop "$PKG"
adb logcat -c
ACTIVITY=$(adb shell cmd package resolve-activity --brief "$PKG" | tr -d '\r' | tail -n 1)
read -r -a EXTRA_ARGS <<<"${RT2_EXTRA:-}"
if [[ "$WORLD" == toonlab:* ]]; then
  IFS=: read -r _ UNITS MSAA HDR DYING <<<"$WORLD"
  EXTRAS=(--ez toonlab true --ei units "${UNITS:-1000}")
  if [ -n "${DYING:-}" ]; then EXTRAS+=(--ei dying "$DYING"); fi
  if [ -n "${MSAA:-}" ]; then EXTRAS+=(--ei msaa "$MSAA"); fi
  if [ -n "${HDR:-}" ]; then
    if [ "$HDR" = 1 ]; then EXTRAS+=(--ez hdr true); else EXTRAS+=(--ez hdr false); fi
  fi
  adb shell am start -n "$ACTIVITY" "${EXTRAS[@]}" --ei fps "$FPS" "${EXTRA_ARGS[@]}" >/dev/null
  # Load, then the switch to the lab scene: the crowd is complete from its first frame.
  sleep "${RT2_SETTLE_SECONDS:-8}"
elif [[ "$WORLD" == run:* ]]; then
  adb shell am start -n "$ACTIVITY" --ez stress true --ez run true --ei world "${WORLD#run:}" --ei fps "$FPS" "${EXTRA_ARGS[@]}" >/dev/null
  # Load, auto start (1 s), the crowd at its cap from the first frame of the run.
  sleep "${RT2_SETTLE_SECONDS:-8}"
else
  adb shell am start -n "$ACTIVITY" --ez stress true --ei world "$WORLD" --ei fps "$FPS" "${EXTRA_ARGS[@]}" >/dev/null
  # Load, auto start (1 s), 300 units launched in 2 s, first wave in flight: sample after it settles.
  sleep "${RT2_SETTLE_SECONDS:-14}"
fi
echo "Phone: $DEVICE; battery $BATTERY%, $((TEMP / 10)).$((TEMP % 10)) C at the start" > "$OUT/gate-$LABEL.txt"
"$KIT_TOOLS/stage7-measure.sh" "rt2-$LABEL" "$SECONDS_TO_SAMPLE" "$PKG" | tee -a "$OUT/gate-$LABEL.txt"
adb logcat -d -s Unity | tr -d '\r' \
  | grep -E '\[DevTiming\] window|\[ClaybreakGate\]|\[Claybreak\]|\[ToonLab\]|\[DevFps\]' \
  | tail -n 24 | tee -a "$OUT/gate-$LABEL.txt"
adb logcat -d -s Unity | tr -d '\r' | grep -E '\[ToonRoute\]' | tail -n 2 | tee -a "$OUT/gate-$LABEL.txt" || true
echo "Saved: $OUT/gate-$LABEL.txt"
