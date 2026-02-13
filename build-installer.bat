@echo off
setlocal
cd /d "%~dp0"

echo Publicando o aplicativo...
dotnet publish wpf\LegislativoTimer.Wpf\LegislativoTimer.Wpf.csproj -c Release
if errorlevel 1 (
  echo Falha na publicacao.
  exit /b 1
)

set ISCC="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if not exist %ISCC% (
  echo Inno Setup nao encontrado em %ISCC%
  echo Instale em https://jrsoftware.org/isdl.php ou ajuste o caminho neste script.
  exit /b 1
)

echo Compilando o instalador...
%ISCC% installer\LegislativoTimer.iss
if errorlevel 1 (
  echo Falha na compilacao do instalador.
  exit /b 1
)

echo.
echo Instalador gerado em: release\LegislativoTimer-Setup-*.exe
endlocal
