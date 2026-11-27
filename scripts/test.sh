#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

command -v mcs >/dev/null 2>&1 || { echo "Falta mcs (paquete mono-devel)." >&2; exit 1; }

mcs -out:"$TMP/tests.exe" \
  "$ROOT/src/SoundFilter.cs" \
  "$ROOT/tests/SoundFilterTests.cs"

mono "$TMP/tests.exe"
