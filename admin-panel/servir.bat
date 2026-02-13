@echo off
cd /d "%~dp0"
echo Abrindo painel em http://localhost:8080
echo Feche esta janela para parar o servidor.
start http://localhost:8080
python -m http.server 8080
