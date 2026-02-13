# CLI de usuários – LegislativoTimer (Windows)

CLI para adicionar, editar, listar, redefinir senha e remover usuários do Supabase (Auth + tabela `profiles`) usando a **service role key**. Use apenas em ambiente controlado; não exponha a service role key.

## 1. Configuração

### 1.1 Obter a Service Role Key

1. No Supabase: **Project Settings** (ícone engrenagem) → **API**.
2. Em **Project API keys**, copie a chave **service_role** (secret).  
   **Não use a chave `anon` (publishable).**

### 1.2 Arquivo de config

Na pasta do executável `lt-users.exe` (ou na pasta atual), crie **supabase-cli.json**:

```json
{
  "supabaseUrl": "https://bkrzceraqesbsptqerdx.supabase.co",
  "supabaseServiceRoleKey": "eyJhbGc...sua-service-role-key",
  "licenseKey": "legislativo-timer-ouvidor-2025"
}
```

Ou use o **tenant ID** em vez da chave de licença:

```json
{
  "supabaseUrl": "https://xxx.supabase.co",
  "supabaseServiceRoleKey": "sua-service-role-key",
  "tenantId": "d324df62-2bad-4c96-b84d-d0d1cba6929a"
}
```

- **supabaseUrl**: URL do projeto (Settings → API).
- **supabaseServiceRoleKey**: chave **service_role** (secret).
- **tenantId** ou **licenseKey**: um dos dois; se usar **licenseKey**, o CLI resolve o tenant automaticamente.

## 2. Compilar o CLI

```powershell
cd D:\PROJETOS\LegislativoTimer\cli\LegislativoTimer.Cli
dotnet publish -c Release -o publish
```

O executável ficará em **publish\lt-users.exe**. Copie **supabase-cli.json** para essa pasta (nunca commite a service role no repositório).

## 3. Comandos

Execute na pasta que contém **supabase-cli.json** (ou use `--config=C:\caminho\supabase-cli.json`).

### Listar usuários

```powershell
.\lt-users list
```

### Adicionar usuário

```powershell
.\lt-users add usuario@exemplo.org --password "SenhaSegura123" --name "Nome do Usuário" --admin --valid-until 2025-12-31
```

- **--password** (obrigatório): senha do usuário.
- **--name**: nome de exibição.
- **--admin**: marcar como administrador.
- **--valid-until**: data de validade (yyyy-MM-dd).

### Editar perfil

```powershell
.\lt-users edit usuario@exemplo.org --name "Novo Nome" --admin false --valid-until 2026-06-30
```

- **--name**: novo nome de exibição.
- **--admin true|false**: é ou não administrador.
- **--valid-until**: data (yyyy-MM-dd) ou deixe vazio para remover validade.

### Redefinir senha

```powershell
.\lt-users reset-password usuario@exemplo.org "NovaSenha123"
```

### Remover usuário

```powershell
.\lt-users delete usuario@exemplo.org
```

Remove o usuário do Auth; o perfil em `profiles` é removido em cascade.

## 4. Ajuda

```powershell
.\lt-users --help
```

## 5. Segurança

- **Nunca** commite **supabase-cli.json** com a service role key no Git.
- Use o CLI apenas em máquina confiável (ex.: seu PC ou servidor de deploy).
- A service role ignora RLS; quem tem o arquivo pode criar/editar/remover qualquer usuário do tenant configurado.
