#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
MODS_DIR="${MODS_DIR:-$HOME/.local/share/7DaysToDie/Mods}"
SOURCE="$ROOT/SilencioTareas"
TARGET="$MODS_DIR/SilencioTareas"

[[ -f "$SOURCE/SilencioTareas.dll" ]] || {
  echo "Falta SilencioTareas.dll. Ejecuta primero scripts/build.sh." >&2
  exit 1
}

mkdir -p "$MODS_DIR"

if [[ -e "$TARGET" && ! -L "$TARGET" ]]; then
  echo "Ya existe $TARGET y no es un enlace simbólico." >&2
  echo "Muévelo o bórralo antes de instalar; no lo toco para no perder tu configuración." >&2
  exit 1
fi

ln -sfn "$SOURCE" "$TARGET"
echo "Instalado: $TARGET -> $SOURCE"
echo "Reinicia el juego con EAC desactivado."
