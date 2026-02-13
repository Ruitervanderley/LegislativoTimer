# Uso

## Versao atual (Python/Flet)
```powershell
python main.py
```

Fluxo:
1. Login.
2. Menu principal.
3. Cronometro com controles.

Atalhos do cronometro:
- `Enter`: iniciar
- `Space`: pausar/retomar
- `R`: reiniciar
- `P`: parar (confirmacao)
- `F`: tela cheia
- `T`: alternar tema
- `M`: modo minimalista
- `Esc`: voltar ao menu

## Versao WPF (migracao)
```powershell
dotnet run --project wpf/LegislativoTimer.Wpf/LegislativoTimer.Wpf.csproj
```

Fluxo atual:
1. Login com usuario e senha do `database.db`.
2. Menu principal com acesso a cronometro e usuarios.
3. Cronometro com controles, presets de tempo, tema e modo minimalista.
4. Audio de inicio e fim.
5. Se houver segunda tela, abre display espelhado com tempo e progresso em destaque.
6. Gerenciamento de usuarios: listar, criar, excluir e resetar senha.
