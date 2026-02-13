# Instalacao

## Requisitos
- Python 3.10+ para a versao atual (Flet).
- .NET 8 SDK para a nova versao WPF.
- Windows recomendado para operacao da camara.

## Python/Flet
```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
python main.py
```

Opcional:
- `run.bat`
- `run.sh`

## WPF/.NET
```powershell
dotnet --version
dotnet restore wpf/LegislativoTimer.sln
dotnet build wpf/LegislativoTimer.sln
dotnet run --project wpf/LegislativoTimer.Wpf/LegislativoTimer.Wpf.csproj
```

## Observacoes
- A versao WPF usa os mesmos assets e banco local (`database.db`).
- Para voz no Python, pode ser necessario instalar `PyAudio`.
