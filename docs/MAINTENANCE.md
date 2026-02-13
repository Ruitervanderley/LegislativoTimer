# Manutencao

Guia rapido para manter o LegislativoTimer estavel em producao.

## Rotina semanal
1. Validar login e inicio do cronometro.
2. Conferir data/hora e expiracao de usuarios.
3. Testar audio de inicio e fim.
4. Testar modo minimalista e alternancia de tema no cronometro.
5. Fazer backup de `database.db` e `config/`.

## Rotina mensal
1. Revisar erros recorrentes nos logs.
2. Verificar validade de licencas.
3. Atualizar dependencias em ambiente de teste.

## Limpeza de ambiente
- Python: ignorar `__pycache__/`.
- WPF: ignorar `bin/` e `obj/`.
- Nao armazenar builds dentro da pasta principal do projeto para release final.
- Script util: `powershell -ExecutionPolicy Bypass -File scripts/cleanup_local.ps1`.

## Release
1. Executar smoke test Python: `python main.py`.
2. Executar build WPF: `dotnet build wpf/LegislativoTimer.sln`.
3. Testar login, menu e cronometro.
4. Atualizar `docs/STATUS_FINAL.md` quando houver entrega oficial.
