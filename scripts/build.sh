#!/bin/bash
# Compila o Shortcut Desktop em Release.
source "$(dirname "${BASH_SOURCE[0]}")/vars.sh"
cd "$PROJECT_DIR" || exit 1
dotnet restore
dotnet build -c Release && echo "Executável: $EXECUTABLE"
