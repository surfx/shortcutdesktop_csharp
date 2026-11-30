#!/bin/bash
# Script de publish (autocontido) do Shortcut Desktop
set -e

cd "$(dirname "$0")/.."

RUNTIME="${1:-linux-x64}"

echo "=== Publishing Shortcut Desktop (self-contained, $RUNTIME) ==="
dotnet publish -c Release -r "$RUNTIME" --self-contained false -o ./publish

echo ""
echo "Publish concluído. Saída em ./publish/"
echo "Para executar: ./publish/ShortcutDesktop"
