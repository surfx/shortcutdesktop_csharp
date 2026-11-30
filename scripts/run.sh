#!/bin/bash
# Inicia o Shortcut Desktop.
# Uso: ./start.sh [--hidden]
# O script prende o terminal enquanto o programa estiver rodando e morre junto com ele.
source "$(dirname "${BASH_SOURCE[0]}")/vars.sh"

# O apphost .NET procura o runtime em $DOTNET_ROOT ou em /usr/share/dotnet.
# Quando o atalho é aberto por duplo clique, o Dolphin/systemd não herda o PATH
# do shell e não encontra o ~/.dotnet, fazendo o programa encerrar com status 131.
if [ -z "${DOTNET_ROOT:-}" ] && [ -x "$HOME/.dotnet/dotnet" ]; then
    export DOTNET_ROOT="$HOME/.dotnet"
fi
if [ -n "${DOTNET_ROOT:-}" ]; then
    export PATH="$DOTNET_ROOT:$PATH"
fi

if [ ! -x "$EXECUTABLE" ]; then
    echo "Executável não encontrado. Rode ./build.sh primeiro." >&2
    exit 1
fi

# Se já houver uma instância rodando, o SingleInstanceService impede a segunda
# e notifica a existente para mostrar a janela. Não há necessidade de matar nada aqui.

# Substitui o shell pelo programa: o terminal fica preso enquanto o programa roda
# e o script morre junto quando o programa é encerrado.
exec "$EXECUTABLE" "$@"
