#!/bin/bash
# Variáveis compartilhadas pelos scripts do projeto.
PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
BUILD_DIR="$PROJECT_DIR/bin/Release/net10.0"
EXECUTABLE="$BUILD_DIR/ShortcutDesktop"
START_SCRIPT="$PROJECT_DIR/scripts/start.sh"
DESKTOP_TEMPLATE="$PROJECT_DIR/shortcutdesktop.desktop"
DESKTOP_TARGET="${XDG_DATA_HOME:-$HOME/.local/share}/applications/shortcutdesktop.desktop"
