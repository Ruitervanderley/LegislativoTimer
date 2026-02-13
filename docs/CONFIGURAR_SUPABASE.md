# Configurar Supabase para o LegislativoTimer

Siga estes passos para deixar o licenciamento funcionando.

---

## 1. Criar conta e projeto no Supabase

1. Acesse **[supabase.com](https://supabase.com)** e faça login (ou crie uma conta).
2. Clique em **New project**.
3. Preencha:
   - **Name:** por exemplo `legislativo-timer`
   - **Database Password:** crie uma senha forte e guarde (para o banco).
   - **Region:** escolha a mais próxima (ex.: South America (São Paulo)).
4. Clique em **Create new project** e espere o projeto ficar pronto (alguns segundos).

---

## 2. Criar a tabela de licenças

1. No menu lateral, abra **SQL Editor**.
2. Clique em **New query**.
3. Copie **todo** o conteúdo do arquivo **`docs/supabase-setup.sql`** deste repositório e cole no editor.
4. Clique em **Run** (ou Ctrl+Enter).
5. Confira a mensagem de sucesso. Deve aparecer algo como “Success. No rows returned” ou aviso de que a tabela já existe.

Com isso você terá:
- Tabela **`tenants`** com as colunas usadas pelo app.
- Um registro de exemplo (Câmara Municipal de Ouvidor) para testar.

---

## 3. Pegar a URL e a chave do projeto

1. No menu lateral, vá em **Project Settings** (ícone de engrenagem).
2. Clique em **API** no submenu.
3. Anote:
   - **Project URL**  
     Exemplo: `https://abcdefghijk.supabase.co`
   - **Project API keys** → **anon** **public**  
     É a chave longa que aparece em “anon public”. Não use a **service_role** no app.

---

## 4. Configurar o app

O app procura a configuração em **`config/supabase.json`** na pasta onde o executável está (por exemplo `bin/Debug/net8.0-windows/` ao rodar pelo Visual Studio).

**Opção A – Criar o arquivo manualmente**

1. Na pasta do executável, crie a pasta **`config`** (se não existir).
2. Crie o arquivo **`config/supabase.json`** com o conteúdo abaixo, trocando pelos seus valores:

```json
{
  "supabaseUrl": "https://SEU_PROJECT_REF.supabase.co",
  "supabaseAnonKey": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

Substitua:
- `https://SEU_PROJECT_REF.supabase.co` → pelo **Project URL** do passo 3.
- `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...` → pela chave **anon public** do passo 3.

**Opção B – Usar o projeto (recomendado)**

1. Na pasta **`wpf/LegislativoTimer.Wpf/config/`** do repositório, copie **`supabase.json.example`** e renomeie a cópia para **`supabase.json`**.
2. Abra **`supabase.json`** e preencha `supabaseUrl` e `supabaseAnonKey` com os valores do passo 3.
3. Dê **Build** no projeto. O arquivo **`config/supabase.json`** é copiado automaticamente para a pasta de saída (onde fica o .exe).

---

## 5. Testar no app

1. **Apague** o cache de licença (se existir):  
   Arquivo **`config/license.json`** na pasta do executável.
2. Execute o LegislativoTimer.
3. Deve aparecer a tela **“Ativação do aplicativo”**.
4. Digite a chave do cliente de exemplo: **`legislativo-timer-ouvidor-2025`**.
5. Clique em **Ativar**.
6. Se aparecer “Ativado com sucesso”, em seguida deve abrir a tela de **Login**. No **Menu Principal** deve aparecer o nome **“Câmara Municipal de Ouvidor”**.

Se der erro “Chave inválida” ou “Serviço de licença não configurado”, confira:
- **config/supabase.json** na pasta do executável com **supabaseUrl** e **supabaseAnonKey** corretos.
- Se o script **supabase-setup.sql** foi executado sem erro e o registro de exemplo existe na tabela **tenants**.

---

## 6. Adicionar novos clientes

No Supabase, abra **SQL Editor** e execute (ajustando nome, chave e data):

```sql
insert into public.tenants (name, license_key, is_active, valid_until)
values (
  'Nome do cliente (ex: Assembleia de XYZ)',
  'chave-unica-que-voce-inventar',
  true,
  '2026-12-31'
);
```

Entregue a **chave** (`chave-unica-que-voce-inventar`) ao cliente para ele usar na tela de Ativação.

---

## 7. Bloquear um cliente

No **SQL Editor**:

```sql
-- Bloquear pela chave do cliente
update public.tenants
set is_active = false, updated_at = now()
where license_key = 'chave-do-cliente';
```

Na próxima vez que o app revalidar (abertura ou após o período offline), o usuário verá a tela **“Acesso não disponível”**.

---

## Resumo rápido

| Onde           | O que fazer |
|----------------|-------------|
| Supabase       | Criar projeto → SQL Editor → rodar `docs/supabase-setup.sql` |
| Project Settings → API | Copiar **Project URL** e **anon public** |
| App            | Criar `config/supabase.json` na pasta do exe com essa URL e chave |
| Teste          | Apagar `config/license.json`, abrir o app, ativar com `legislativo-timer-ouvidor-2025` |

---

## Usuário administrador

No app, apenas usuários **administradores** veem as opções **Gerenciar usuários** e **Configurações** no menu. Os demais usuários veem só **Iniciar Cronômetro**, **Sair** e **Fechar aplicativo**.

Para marcar um usuário como admin no banco local (SQLite), use o **Gerenciar usuários** com um usuário que já seja admin, ou ajuste direto no banco: a tabela `usuarios` tem a coluna `admin` (1 = admin, 0 = usuário normal). Exemplo em SQL (no seu banco `database.db`, com uma ferramenta como DB Browser for SQLite):

```sql
-- Tornar o usuário 'admin' (ou outro) administrador
UPDATE usuarios SET admin = 1 WHERE usuario = 'admin';
```

Se a tabela ainda não tiver a coluna `admin`, crie e defina um admin:

```sql
ALTER TABLE usuarios ADD COLUMN admin INTEGER NOT NULL DEFAULT 0;
UPDATE usuarios SET admin = 1 WHERE usuario = 'seu_usuario_admin';
```
