# Estrutura do projeto

## Pastas principais
- `assets/`: logo, banner e arquivos de audio.
- `config/`: `config.ini`, `config.json` e sessao local.
- `src/`: aplicacao atual Python/Flet.
- `wpf/`: nova aplicacao Windows nativa em .NET.
- `scripts/`: scripts auxiliares de manutencao.
- `tests/`: testes locais do projeto Python.
- `docs/`: documentacao tecnica e operacional.

## Codigo Python (`src/`)
- `src/app/`: telas e fluxo principal.
- `src/core/`: logica de cronometro, audio e voz.
- `src/ui/`: login, tema e componentes visuais.
- `src/utils/`: config, licenca, atualizador e utilitarios.

## Scripts auxiliares (`scripts/`)
- `scripts/migrations/migrar_senhas.py`: migracao de senhas antigas para hash.
- `scripts/refactors/`: scripts de refatoracao pontual.

## Convencoes
- Artefatos gerados (`__pycache__`, `bin`, `obj`) nao devem ser versionados.
- Documentacao oficial deve ficar em `docs/`.
- Arquivos de teste devem ficar em `tests/`.
