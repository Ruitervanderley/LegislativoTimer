# Configuracao

## Arquivos
- `config/config.ini`: configuracao basica (tema, paths de assets, tamanho do cronometro)
- `config/config.json`: preferencias salvas em runtime (ex.: `ESCALA_GLOBAL`)
- `config/session.json`: sessao local simples
- `config/user_prefs.json`: usuario e senha lembrados (se habilitado)

## Tema
O tema padrao vem de `config.ini` e pode ser alternado na UI. O app usa tema claro e escuro com cores definidas em `src/ui/tema.py`.

## Banco de dados
- `database.db` contem usuarios, senha e data de expiracao.

## Assets
- Logos e sons ficam em `assets/` e sao resolvidos por `src/utils/config.py`.
