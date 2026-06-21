#!/bin/bash
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$PATH:$DOTNET_ROOT:$DOTNET_ROOT/tools
cd "$(dirname "$0")"
echo "Iniciando TP Integrador..."
echo "Abrí http://localhost:5000 en tu navegador"
dotnet run --urls=http://localhost:5000
