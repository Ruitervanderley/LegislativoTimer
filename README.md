# Legislativo Timer

Cronômetro legislativo para controle de tempo de fala em sessões.

## Tecnologia

- **App:** WPF (.NET 8) em `wpf/LegislativoTimer.Wpf/`
- **Backend:** Supabase (auth, perfis, licença), SQLite local para dados offline

## Como rodar

```powershell
dotnet run --project wpf/LegislativoTimer.Wpf/LegislativoTimer.Wpf.csproj
```

Ou no Windows: **`run.bat`**

## Estrutura

| Pasta        | Conteúdo |
|-------------|----------|
| `wpf/`      | Solução e app WPF |
| `assets/`   | Logo e sons (start_sound.wav, end_sound.wav, logo.png) |
| `admin-panel/` | Painel web para administração (Supabase) |
| `docs/`     | Documentação – ver `docs/README.md` |
| `installer/`| Script Inno Setup para gerar o instalador |
| `release/`  | update.json e saída do instalador |
| `scripts/`  | Limpeza (bin/obj) e utilitários |

## Documentação

Índice em **`docs/README.md`** (instalação, Supabase, instalador, manutenção).
