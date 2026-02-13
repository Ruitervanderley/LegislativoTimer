$ErrorActionPreference = "Stop"

Write-Host "Limpando artefatos locais..."

# Python cache
Get-ChildItem -Path . -Recurse -Directory -Filter "__pycache__" -ErrorAction SilentlyContinue | ForEach-Object {
    Remove-Item -Path $_.FullName -Recurse -Force
}
if (Test-Path ".pytest_cache") {
    Remove-Item ".pytest_cache" -Recurse -Force
    Write-Host "Removido .pytest_cache"
}

# WPF build output
if (Test-Path "wpf\\LegislativoTimer.Wpf\\bin") {
    Remove-Item "wpf\\LegislativoTimer.Wpf\\bin" -Recurse -Force
}
if (Test-Path "wpf\\LegislativoTimer.Wpf\\obj") {
    Remove-Item "wpf\\LegislativoTimer.Wpf\\obj" -Recurse -Force
}

Write-Host "Limpeza concluida."
