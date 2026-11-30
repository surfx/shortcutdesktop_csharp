#!/bin/bash
# Instala o atalho do programa no menu de aplicativos do usuário.
source "$(dirname "${BASH_SOURCE[0]}")/vars.sh"

# Escapa os caracteres usados como delimitador e como substituição no sed.
escape_sed() {
    printf '%s' "$1" | sed -e 's/[\\&|]/\\&/g'
}

mkdir -p "$(dirname "$DESKTOP_TARGET")"
sed \
    -e "s|@EXEC@|$(escape_sed "$EXECUTABLE")|g" \
    -e "s|@START_SCRIPT@|$(escape_sed "$START_SCRIPT")|g" \
    -e "s|@PROJECT_DIR@|$(escape_sed "$PROJECT_DIR")|g" \
    "$DESKTOP_TEMPLATE" > "$DESKTOP_TARGET"
chmod +x "$DESKTOP_TARGET"

# Atualiza o cache de serviços do KDE Plasma para que o novo/atualizado
# atalho seja reconhecido e possa ser aberto por clique duplo.
kbuildsycoca6 2>/dev/null || true

echo "Atalho instalado em $DESKTOP_TARGET"
