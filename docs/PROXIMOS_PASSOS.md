# O que fazer agora – Supabase Auth + usuários

Siga esta ordem para deixar login e usuários funcionando com o Supabase.

---

## 1. Já feito no Supabase (licença)

- [x] Projeto criado
- [x] Tabela `tenants` (script `supabase-setup.sql`)
- [x] `config/supabase.json` com URL e chave anon
- [x] App ativa com a chave e abre na tela de login

Se algo disso faltar, use **`docs/CONFIGURAR_SUPABASE.md`**.

---

## 2. Criar tabela de perfis e primeiro admin

### 2.1 Executar o SQL de perfis

1. No Supabase: **SQL Editor** → **New query**.
2. Copie **todo** o conteúdo de **`docs/supabase-auth-profiles.sql`**.
3. Cole e clique em **Run**.

Isso cria a tabela `profiles` e as políticas de segurança (RLS).

### 2.2 Habilitar login por e-mail (se ainda não estiver)

1. **Authentication** → **Providers** → **Email**.
2. Deixe **Enabled**.
3. Se quiser login imediato sem confirmar e-mail, desmarque **Confirm email**.

### 2.3 Criar o primeiro usuário admin

1. **Authentication** → **Users** → **Add user**.
2. Preencha **Email** e **Password** (ex.: `admin@camara.org` e uma senha forte).
3. Clique em **Create user**.
4. Na lista, clique no usuário e **copie o "User UID"** (UUID).

### 2.4 Inserir o perfil do admin (só 2 coisas para trocar)

Use **um único** comando SQL. O `tenant_id` é preenchido automaticamente pela chave de licença.

1. **Authentication** → **Users** → clique no usuário que você criou → **copie o "User UID"** (ex.: `a1b2c3d4-e5f6-7890-abcd-ef1234567890`).
2. **SQL Editor** → **New query**.
3. Cole o SQL abaixo e **troque só estes dois textos**:
   - **`COLE_O_USER_UID_AQUI`** → cole o User UID que você copiou (o UUID do usuário).
   - **`seu-email@exemplo.org`** → o **mesmo e-mail** com o qual você criou o usuário no passo 2.3 (ex.: `admin@camara.org`).
4. Se sua chave de licença **não** for `legislativo-timer-ouvidor-2025`, troque também essa string no SQL pela sua chave.
5. Clique em **Run**.

```sql
-- Troque COLE_O_USER_UID_AQUI pelo User UID (Authentication > Users > seu usuário)
-- Troque seu-email@exemplo.org pelo e-mail do usuário
-- Troque a license_key abaixo se for outra chave
insert into public.profiles (id, tenant_id, email, display_name, is_admin)
values (
  'COLE_O_USER_UID_AQUI',
  (select id from public.tenants where license_key = 'legislativo-timer-ouvidor-2025' limit 1),
  'seu-email@exemplo.org',
  'Administrador',
  true
);
```

**Exemplo preenchido** (só para você ver como fica):

```sql
insert into public.profiles (id, tenant_id, email, display_name, is_admin)
values (
  'a1b2c3d4-e5f6-7890-abcd-ef1234567890',
  (select id from public.tenants where license_key = 'legislativo-timer-ouvidor-2025' limit 1),
  'admin@camara.org',
  'Administrador',
  true
);
```

6. Se der certo, aparece **"Success. 1 row(s) affected"** (ou algo assim). Aí pode testar o login no app.

---

## 3. Testar login no app

1. Feche o app se estiver aberto.
2. **Apague** o arquivo `config/auth_session.json` (se existir), para forçar login de novo.
3. Abra o app.
4. Na tela de **Ativação**, use a mesma chave de licença de antes (ex.: `legislativo-timer-ouvidor-2025`).
5. Na tela de **Login**, use o **e-mail** e **senha** do usuário que você criou (ex.: `admin@camara.org`).
6. Deve abrir o **Menu principal** com seu nome e as opções **Configurações** e **Gerenciar usuários**.

Se der **"E-mail ou senha inválidos"**, confira:

- E-mail e senha iguais aos do Supabase (Auth > Users).
- O perfil foi inserido em `profiles` com o mesmo `id` do usuário em Auth.

Se der **"Perfil não encontrado"** (login Auth ok, mas perfil não aparece):

1. **Confirme que o perfil existe:** no SQL Editor do Supabase, rode:
   ```sql
   select id, tenant_id, email, display_name, is_admin from public.profiles
   where id = 'COLE_O_USER_UID_AQUI';
   ```
   (troque pelo User UID do usuário em Authentication > Users). Deve retornar 1 linha.

2. **RLS:** as políticas em `supabase-auth-profiles.sql` incluem *"Usuário lê próprio perfil"* (`auth.uid() = id`). Se você alterou as políticas, garanta que exista uma policy de `SELECT` com `using (auth.uid() = id)`.

3. **Sessão antiga:** apague `config/auth_session.json`, feche o app, abra de novo e faça login outra vez.

---

## 4. Deploy das Edge Functions (criar / remover / redefinir usuário)

Para **Criar usuário**, **Remover** e **Redefinir senha** funcionarem no app:

### 4.1 Instalar a CLI do Supabase (se ainda não tiver)

- Windows (PowerShell):  
  `irm https://windows.supabase.com/ps1 | iex`
- Ou: https://supabase.com/docs/guides/cli

### 4.2 Login e link do projeto

```bash
cd D:\PROJETOS\LegislativoTimer
supabase login
supabase link --project-ref SEU_PROJECT_REF
```

O **Project ref** está na URL do projeto: `https://app.supabase.com/project/bkrzceraqesbsptqerdx` → ref = `bkrzceraqesbsptqerdx`.

### 4.3 Deploy das três funções

```bash
supabase functions deploy create-user
supabase functions deploy delete-user
supabase functions deploy reset-password
```

### 4.4 Testar no app

1. **Gerenciar usuários**.
2. **Criar usuário**: e-mail, senha, marcar Admin (ou não), validade → **Criar**.
3. Depois: selecionar um usuário e testar **Remover** ou **Redefinir senha**.

Se der erro de rede ou 401, confira se o `config/supabase.json` está na pasta do executável e se as funções foram deployadas no mesmo projeto.

---

## 5. Resumo rápido

| Onde        | O que fazer |
|------------|-------------|
| Supabase   | Rodar `supabase-auth-profiles.sql` |
| Supabase   | Auth > Users > Add user (admin) |
| Supabase   | SQL: `insert into profiles (...)` com o UID do usuário e o tenant_id |
| App        | Login com e-mail e senha do admin |
| Terminal   | `supabase functions deploy create-user` (e delete-user, reset-password) |
| App        | Gerenciar usuários → Criar / Remover / Redefinir senha |

---

## 6. Modo offline

- Depois do primeiro login, a sessão fica em `config/auth_session.json`.
- Sem internet, o app tenta usar essa sessão por até **7 dias**.
- Depois disso é preciso estar online para fazer login de novo.

Se algo não funcionar, confira **`docs/CONFIGURAR_SUPABASE.md`** e **`docs/SUPABASE_USUARIOS_OFFLINE.md`**.
