# Seguranca

## Armazenamento de credenciais
Se o recurso "Lembrar usuario" estiver ativo, as credenciais podem ficar salvas em `config/user_prefs.json` em texto simples. Em ambientes institucionais, considere desativar ou trocar por um token seguro.

## Banco de dados
O banco `database.db` armazena senhas e expiracao. As senhas devem estar em hash (bcrypt).

## Chaves
Nao mantenha `private_key.pem` em repositorios publicos. Isso permite forjar assinaturas/licencas.

## Atualizacoes
O atualizador consulta a API do GitHub. Garanta que a origem e confiavel e que a assinatura e valida.

## Recomendacoes
- Restringir permissoes do diretorio `config/` e `database.db`.
- Evitar salvar senhas em texto simples.
- Auditar logs para identificar falhas de login.
