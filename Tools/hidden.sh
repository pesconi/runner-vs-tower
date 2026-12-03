# Sourced by the tools that start Unity in batch. T-FOCO (docs/decisoes.md, 2026-12-03): the program runs on a Windows
# desktop of its own (Tools/run-hidden.ps1), so it never takes the keyboard focus from what the user has in front.
# Outside Windows it is started as it is. Usage: hidden <program> [arguments...]; returns the program's exit code.
HIDDEN_PS1=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/run-hidden.ps1
hidden() {
  if command -v powershell.exe >/dev/null 2>&1; then
    MSYS_NO_PATHCONV=1 powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$(cygpath -w "$HIDDEN_PS1")" "$(cygpath -w "$1")" "${@:2}"
  else
    "$@"
  fi
}
