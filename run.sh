#!/bin/bash

# LegislativoTimer - Script de Execução para Linux/Mac
# Sistema principal é WPF (Windows). Aqui só há a versão legada em Flet.

echo
echo "========================================"
echo "    LegislativoTimer (Flet - legado)"
echo "========================================"
echo

# Verifica se Python está instalado
if ! command -v python3 &> /dev/null; then
    echo "ERRO: Python3 não encontrado!"
    echo "Por favor, instale o Python 3.8 ou superior."
    echo
    exit 1
fi

# Verifica se pip está instalado
if ! command -v pip3 &> /dev/null; then
    echo "ERRO: pip3 não encontrado!"
    echo "Por favor, instale o pip3."
    echo
    exit 1
fi

# Verifica se as dependências estão instaladas
echo "Verificando dependências..."
if ! pip3 show flet &> /dev/null; then
    echo "Instalando dependências..."
    pip3 install -r requirements.txt
    if [ $? -ne 0 ]; then
        echo "ERRO: Falha ao instalar dependências!"
        exit 1
    fi
fi

echo
echo "Iniciando LegislativoTimer..."
echo

# Executa a aplicação
python3 main.py

# Se houver erro, mostra a mensagem
if [ $? -ne 0 ]; then
    echo
    echo "ERRO: A aplicação falhou!"
    echo "Verifique o arquivo de log para mais detalhes."
    echo
fi
