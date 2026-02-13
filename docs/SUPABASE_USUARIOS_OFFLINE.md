# Usuários no Supabase + modo offline seguro

Recomendações para usar o Supabase como fonte da verdade dos usuários e manter uso offline seguro.

---

## Duas abordagens

### Opção A – Supabase Auth + perfis (recomendada, mais segura)

- **Login:** Supabase Auth (email/senha). Senhas ficam só no Supabase, com hash e proteções deles.
- **Perfis:** tabela `profiles` no Supabase (vinculada a `auth.users`): `tenant_id`, `is_admin`, `valid_until`, etc.
- **Offline:** o cliente Supabase guarda o refresh token. Enquanto o token for válido (ex.: 7 dias), o app considera o usuário logado e usa dados em cache (perfil, lista de usuários da última sincronização).
- **Vantagens:** senhas nunca passam pelo seu backend; revogação central (desativar usuário no Supabase); RLS por tenant; bom equilíbrio segurança/offline.

### Opção B – Tabela de usuários no Supabase + Edge Function para login

- **Login:** uma Edge Function recebe usuário/senha, confere hash (ex.: BCrypt) na tabela `app_users` e devolve um token/sessão.
- **Usuários:** tabela `app_users` no Supabase (username, password_hash, tenant_id, is_admin, valid_until). Acesso só via Edge Function ou service_role.
- **Offline:** cache local (ex.: SQLite) com cópia “somente leitura” da lista de usuários e um token de sessão com validade limitada; login offline só se já tiver sessão em cache válida.
- **Vantagens:** você controla o formato do usuário (username em vez de email); continua seguro (hash no Supabase, senha não trafegada em claro). Exige implementar e proteger a Edge Function.

---

## Recomendação: **Opção A (Supabase Auth + perfis)**

1. **Mais seguro:** Supabase cuida de senha, rate limit e 2FA no futuro.
2. **Menos código sensível:** não há função sua que receba senha e compare hash.
3. **Offline bem definido:** refresh token + cache de perfil e lista de usuários; política clara (ex.: “offline até 7 dias”).
4. **Revogação e controle:** você desativa o usuário no Supabase (ou altera `valid_until` no perfil) e, na próxima vez que o app estiver online, a sessão deixa de ser válida.

---

## Como fica o fluxo (Opção A)

### Online

1. **Login:** app chama `Supabase.Auth.SignIn(email, password)`. Supabase devolve sessão (access + refresh token).
2. **Perfil:** app lê a tabela `profiles` (por `user_id` do Auth) para saber `tenant_id`, `is_admin`, `valid_until`.
3. **Gerenciar usuários (admin):** app lista/insere/atualiza usuários via Supabase (Auth Admin API + tabela `profiles`), com RLS garantindo que só admin do tenant vê/edita o que deve.
4. **Sincronização offline:** app salva em SQLite (ou arquivo local) uma cópia da lista de usuários e o perfil atual, para uso offline.

### Offline

1. **App inicia:** tenta renovar a sessão (refresh token). Se não houver rede, usa sessão em cache se ainda estiver dentro do prazo (ex.: 7 dias).
2. **Se sessão em cache válida:** considera usuário logado; menu e cronômetro funcionam; “Gerenciar usuários” mostra lista em cache com aviso “Offline – dados da última sincronização”; criar/editar usuário fica desabilitado ou enfileirado para quando voltar online.
3. **Se não houver sessão em cache válida:** exige login (e portanto internet) para entrar de novo.

### Segurança extra

- **RLS na tabela `profiles`:** cada tenant só acessa seus usuários; só admin pode alterar `is_admin`/outros campos sensíveis (ou usar service_role só no backend).
- **Token no app:** guardar refresh token no armazenamento seguro do Windows (ex.: Credential Manager ou equivalente), não em arquivo de texto.
- **Offline limitado:** definir um tempo máximo (ex.: 7 dias) para uso sem reconectar; após isso exigir login online de novo.

---

## Resumo

| Aspecto | Recomendação |
|--------|----------------|
| Onde ficam os usuários? | Supabase (Auth + tabela `profiles`). |
| Modo offline | Cache de sessão (refresh token) + cache de lista de usuários e perfil; uso offline por tempo limitado (ex.: 7 dias). |
| Segurança | Supabase Auth para senhas; RLS nos perfis; token em armazenamento seguro no dispositivo. |
| Revogação | Desativar usuário ou alterar `valid_until` no Supabase; na próxima validação online o app deixa de aceitar a sessão. |

---

## Implementação feita no app

- **Login:** Supabase Auth (e-mail + senha). Fallback: SQLite local se Supabase não estiver configurado.
- **Perfis:** tabela `profiles` (veja `docs/supabase-auth-profiles.sql`). RLS: usuário lê próprio perfil; admin lê/atualiza perfis do mesmo tenant.
- **Cache offline:** sessão (tokens + perfil) em `config/auth_session.json`. Uso offline válido por 7 dias; depois exige login online.
- **Restaurar sessão:** ao abrir o app, tenta refresh do token; se estiver offline e o cache estiver dentro do prazo, entra direto no menu.
- **Gerenciar usuários:** quando logado via Auth, lista perfis do tenant pelo Supabase; **criar**, **remover** e **redefinir senha** estão integrados às Edge Functions (veja abaixo). Atualizar is_admin/valid_until funciona pela API REST.

### Primeiro usuário admin

1. Execute `docs/supabase-auth-profiles.sql`.
2. No Supabase: **Authentication > Users > Add user** (e-mail e senha). Copie o **User UID**.
3. No SQL Editor: `select id from public.tenants where license_key = 'sua-chave';` (copie o `id`).
4. Insira o perfil:  
   `insert into public.profiles (id, tenant_id, email, display_name, is_admin) values ('USER_UID', 'TENANT_UUID', 'admin@...', 'Admin', true);`
5. No app, faça login com esse e-mail e senha.

### Deploy das Edge Functions (criar / remover / redefinir senha)

Para o botão **Criar usuário**, **Remover** e **Redefinir senha** funcionarem no app (modo Supabase), faça o deploy das três funções:

```bash
# Na raiz do projeto (onde está a pasta supabase/)
supabase functions deploy create-user
supabase functions deploy delete-user
supabase functions deploy reset-password
```

Requer a CLI do Supabase (`supabase login` antes). As funções usam as variáveis de ambiente do projeto (SUPABASE_URL, SUPABASE_ANON_KEY, SUPABASE_SERVICE_ROLE_KEY), definidas automaticamente no deploy.
