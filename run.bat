@echo off
REM LegislativoTimer - Inicia o app WPF

echo.
echo ========================================
echo    Legislativo Timer
echo ========================================
echo.

where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo ERRO: .NET SDK nao encontrado. Instale em https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo Iniciando...
dotnet run --project wpf\LegislativoTimer.Wpf\LegislativoTimer.Wpf.csproj
if %errorlevel% neq 0 (
    echo.
    echo A aplicacao falhou.
    pause
)
exit /b 0
