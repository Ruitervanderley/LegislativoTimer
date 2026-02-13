# Desenvolvimento

## Estrutura de trabalho
- Aplicacao atual: `src/` (Python/Flet).
- Migracao em andamento: `wpf/` (C#/WPF).
- Scripts auxiliares: `scripts/`.
- Testes: `tests/`.

## Execucao dev (Python)
```powershell
python main.py
```

## Execucao dev (WPF)
```powershell
dotnet run --project wpf/LegislativoTimer.Wpf/LegislativoTimer.Wpf.csproj
```

## Testes
Teste basico Python:
```powershell
python tests/test_timer_launch.py
```

## Boas praticas
- Manter docs em `docs/`.
- Evitar dados sensiveis em logs.
- Manter paths centralizados em `src/utils/config.py`.
