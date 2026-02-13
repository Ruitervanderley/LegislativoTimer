# Arquitetura

## Visao geral
O LegislativoTimer e um aplicativo desktop em Python com interface Flet. Ele fornece:
- Tela de login
- Menu principal
- Cronometro de fala com controles e atalhos
- Configuracoes e gerenciamento de usuarios

## Modulos principais
- `main.py`: ponto de entrada, configura `sys.path` e inicia o Flet
- `src/ui/login.py`: tela de login
- `src/app/menu_principal.py`: menu principal
- `src/app/cronometro_app.py`: cronometro e UX principal
- `src/core/cronometro.py`: logica do tempo
- `src/core/voice.py`: comandos de voz
- `src/ui/tema.py`: tema e cores
- `src/utils/config.py`: configuracoes e paths
- `src/utils/verify_license.py`: validacao de licenca
- `src/utils/atualizador.py`: checagem de atualizacoes

## Estrutura de diretorios
- `assets/`: imagens e sons
- `config/`: arquivos de configuracao
- `src/app/`: telas e fluxos do app
- `src/ui/`: UI e tema
- `src/core/`: logica de negocio
- `src/utils/`: utilitarios

## Fluxo principal
1. `main.py` inicia o Flet e chama `login_page`.
2. Login valido chama `mostrar_menu`.
3. No menu, o usuario inicia o cronometro e navega para o `CronometroControl`.
4. O cronometro usa `Cronometro` (core) e timers async para atualizar UI.

## Dados e configuracao
- Banco local SQLite: `database.db`.
- Configuracoes INI: `config/config.ini`.
- Configuracoes JSON: `config/config.json`.
- Preferencias locais (se habilitado): `config/user_prefs.json`.

## Dependencias externas
- Flet para UI.
- `speech_recognition`, `pyttsx3` e `pyaudio` para voz.
- `requests` e `cryptography` para checagem de atualizacao.
