#!/bin/bash
# Script de release do Shortcut Desktop
# Compila para um ou mais runtimes e gera pacotes .tar.gz prontos para
# anexar em um GitHub Release.
#
# Uso: ./scripts/release.sh [versão] [runtimes...]
# Exemplos:
#   ./scripts/release.sh                  # versão do csproj, linux-x64
#   ./scripts/release.sh 1.0.0            # versão informada, linux-x64
#   ./scripts/release.sh 1.0.0 linux-x64 linux-arm64
set -euo pipefail

cd "$(dirname "$0")/.."

# Versão: primeiro argumento ou lida do csproj (ApplicationVersion)
VERSION="${1:-}"
shift || true

# Runtimes: argumentos restantes, padrão linux-x64
RUNTIMES=("${@:-linux-x64}")

if [ -z "$VERSION" ]; then
    VERSION=$(sed -n 's/.*<ApplicationVersion>\([^<]*\)<\/ApplicationVersion>.*/\1/p' ShortcutDesktop.csproj)
fi

if [ -z "$VERSION" ]; then
    echo "Erro: não foi possível determinar a versão. Informe como primeiro argumento." >&2
    exit 1
fi

RELEASE_DIR="dist/release/$VERSION"
rm -rf "$RELEASE_DIR"
mkdir -p "$RELEASE_DIR"

echo "=== Shortcut Desktop Release $VERSION ==="
echo "Runtimes: ${RUNTIMES[*]}"
echo "Saída: $RELEASE_DIR"

for RUNTIME in "${RUNTIMES[@]}"; do
    echo ""
    echo "--- Compilando para $RUNTIME ---"
    TMP_PUBLISH="$(mktemp -d)"
    ./scripts/publish.sh "$RUNTIME" "$TMP_PUBLISH"

    ARCHIVE_NAME="ShortcutDesktop-${VERSION}-${RUNTIME}.tar.gz"
    ARCHIVE_PATH="$RELEASE_DIR/$ARCHIVE_NAME"

    tar -czf "$ARCHIVE_PATH" -C "$TMP_PUBLISH" ShortcutDesktop

    echo "Gerado: $ARCHIVE_PATH"

    rm -rf "$TMP_PUBLISH"
done

echo ""
echo "Release concluído. Arquivos em:"
ls -lh "$RELEASE_DIR"
