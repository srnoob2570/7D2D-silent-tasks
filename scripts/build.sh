#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
GAME_DIR="${GAME_DIR:-$HOME/.local/share/Steam/steamapps/common/7 Days To Die}"
MANAGED="$GAME_DIR/7DaysToDie_Data/Managed"
HARMONY="$GAME_DIR/Mods/0_TFP_Harmony/0Harmony.dll"
OUT="$ROOT/SilencioTareas/SilencioTareas.dll"

for file in \
  "$MANAGED/Assembly-CSharp.dll" \
  "$MANAGED/LogLibrary.dll" \
  "$MANAGED/UnityEngine.CoreModule.dll" \
  "$MANAGED/UnityEngine.AudioModule.dll" \
  "$MANAGED/UnityEngine.dll" \
  "$MANAGED/netstandard.dll" \
  "$HARMONY"; do
  [[ -f "$file" ]] || { echo "Falta: $file" >&2; exit 1; }
done

command -v mcs >/dev/null 2>&1 || { echo "Falta mcs (paquete mono-devel)." >&2; exit 1; }

mcs -target:library -out:"$OUT" \
  -r:"$MANAGED/Assembly-CSharp.dll" \
  -r:"$HARMONY" \
  -r:"$MANAGED/LogLibrary.dll" \
  -r:"$MANAGED/UnityEngine.CoreModule.dll" \
  -r:"$MANAGED/UnityEngine.AudioModule.dll" \
  -r:"$MANAGED/UnityEngine.dll" \
  -r:"$MANAGED/netstandard.dll" \
  "$ROOT/src/SoundFilter.cs" \
  "$ROOT/src/SilencioTareas.cs"

echo "Compilado: $OUT"
