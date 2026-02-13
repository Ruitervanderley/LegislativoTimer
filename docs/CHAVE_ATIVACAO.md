# Chave de ativação – como funciona

A **chave de ativação** (ou **license key**) é a chave que o cliente digita na tela **Ativação** do app (ex.: `legislativo-timer-ouvidor-2025`). Ela serve para **vincular esta instalação (este computador) ao cliente correto** (tenant). O vencimento por **usuário** é outro mecanismo (perfil no Supabase ou `data_expiracao` local). Ver **ATIVACAO_E_VENCIMENTO.md** para a relação entre ativação e vencimento.

## Fluxo

1. **Tela Ativação** – O usuário digita a chave e clica em Ativar.
2. **Validação** – O app chama o Supabase (tabela `tenants`) e verifica se existe uma linha com essa `license_key` e se o tenant está ativo (`is_active`) e dentro da validade (`valid_until`).
3. **Tenant** – Se válido, o app guarda o **tenant_id** (e opcionalmente o nome do tenant) no cache local (`config/license.json`).
4. **Login** – Na tela de login, o usuário entra com e-mail/senha do **Supabase Auth**. O perfil dele em `profiles` tem o mesmo **tenant_id** que veio da ativação. Só usuários desse tenant aparecem na lista de “Gerenciar usuários”.
5. **Uso** – Tudo no app (perfis, cronômetro, etc.) fica no escopo desse tenant.

## Onde configurar

- **Tenants** – No Supabase, tabela `public.tenants` (criada pelo script `supabase-setup.sql`). Cada linha é um cliente/licença com `license_key`, `name`, `is_active`, `valid_until`.
- **Nova chave** – Inserir uma nova linha em `tenants` com uma `license_key` única. Os usuários (Auth + perfis) desse cliente usarão o `tenant_id` dessa linha.

## Resumo

| Item            | Onde                          |
|-----------------|-------------------------------|
| Chave digitada  | Tela Ativação do app          |
| Validação       | Tabela `tenants` no Supabase  |
| Escopo de dados | `tenant_id` em `profiles`     |
