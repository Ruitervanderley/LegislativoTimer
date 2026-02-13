# Troubleshooting

## App nao abre
- Confirme se `python` e `pip` estao no PATH.
- Reinstale dependencias: `pip install -r requirements.txt`.

## Tela vazia ou sem render
- Verifique se o Flet foi instalado corretamente.
- Inicie pelo `python main.py` para ver logs.

## Login falha mesmo com usuario valido
- Verifique a data de expiracao no `database.db`.
- Confirme se a senha esta em hash bcrypt ou texto (legado).

## Som nao toca
- Verifique os arquivos em `assets/`.
- Confirme se `RUTA_START_SOUND` e `RUTA_END_SOUND` apontam para paths validos.

## Voz nao funciona
- Instale `pyaudio`.
- Verifique acesso ao microfone.

## Atualizacao nao aparece
- Verifique acesso a internet.
- Confirme se o repositorio configurado e o correto.
