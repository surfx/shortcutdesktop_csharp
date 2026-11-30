#!/bin/bash
# Script de publish do Shortcut Desktop
# Gera o executável para um runtime específico.
#
# Uso: ./scripts/publish.sh [runtime] [output_dir]
# Exemplos:
#   ./scripts/publish.sh              # linux-x64 em ./publish
#   ./scripts/publish.sh linux-arm64  # linux-arm64 em ./publish
#   ./scripts/publish.sh linux-x64 ./dist/publish/x64
set -e

cd "$(dirname "$0")/.."

RUNTIME="${1:-linux-x64}"
OUTPUT_DIR="${2:-./publish}"

echo "=== Publishing Shortcut Desktop ($RUNTIME) ==="
echo "Runtime: $RUNTIME"
echo "Saída: $OUTPUT_DIR"

dotnet publish -c Release -r "$RUNTIME" --self-contained false -o "$OUTPUT_DIR"

echo ""
echo "Publish concluído. Saída em $OUTPUT_DIR/"
echo "Para executar: $OUTPUT_DIR/ShortcutDesktop"
