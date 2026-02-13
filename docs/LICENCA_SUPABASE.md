# Licenciamento e identidade do app (Supabase)

O aplicativo usa **Supabase** para dar identidade ao cliente (tenant) e permitir **bloqueio remoto** quando não houver mais contrato.

## Fluxo

1. **Primeira execução (sem licença em cache):** é exibida a tela **Ativação**, onde o usuário informa a chave fornecida por você.
2. O app consulta a tabela `tenants` no Supabase. Se a chave for válida, ativa e guarda em cache local (`config/license.json`).
3. **Execuções seguintes:** o app revalida a licença com o Supabase (ou usa o cache por até 7 dias se estiver offline).
4. Se você **desativar** o tenant (`is_active = false`) ou a data **valid_until** passar, o app mostra a tela **Acesso não disponível** e só permite fechar.

## Tabela no Supabase

Crie a tabela no SQL Editor do seu projeto Supabase:

```sql
-- Tabela de tenants (clientes): uma linha por licença
create table if not exists public.tenants (
  id uuid primary key default gen_random_uuid(),
  name text not null,
  license_key text not null unique,
  is_active boolean not null default true,
  valid_until date,
  logo_url text,
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now()
);

-- Índice para a busca por chave (usada pelo app)
create index if not exists idx_tenants_license_key on public.tenants(license_key);

-- RLS: o app usa a chave anônima e só precisa ler por license_key
alter table public.tenants enable row level security;

create policy "Permitir leitura por license_key (app)"
  on public.tenants for select
  using (true);

-- Opcional: só o backend (service_role) insere/atualiza
create policy "Inserir/atualizar apenas service role"
  on public.tenants for all
  using (auth.role() = 'service_role');
```

**Inserir um cliente (exemplo):**

```sql
insert into public.tenants (name, license_key, is_active, valid_until)
values (
  'Câmara Municipal de Ouvidor',
  'sua-chave-unica-gerada-aqui',
  true,
  '2026-12-31'
);
```

## Bloquear um cliente

Quando o contrato acabar, basta desativar ou expirar a licença:

```sql
-- Opção 1: desativar (bloqueia na hora na próxima validação)
update public.tenants
set is_active = false, updated_at = now()
where license_key = 'chave-do-cliente';

-- Opção 2: colocar data no passado
update public.tenants
set valid_until = current_date - 1, updated_at = now()
where license_key = 'chave-do-cliente';
```

O app revalida na abertura e periodicamente; em até 7 dias offline o cliente ainda pode usar (graça), depois precisa de rede para revalidar.

## Configuração no app

O app procura a URL e a chave do Supabase em:

1. **Arquivo:** `config/supabase.json` (na pasta do executável ou em `AppContext.BaseDirectory`).
2. **Variáveis de ambiente:** `SUPABASE_URL` e `SUPABASE_ANON_KEY` (sobrescrevem o arquivo).

Exemplo de `config/supabase.json`:

```json
{
  "supabaseUrl": "https://SEU_PROJECT_ID.supabase.co",
  "supabaseAnonKey": "sua-chave-anon-publica"
}
```

- **supabaseUrl:** URL do projeto (Dashboard → Settings → API).
- **supabaseAnonKey:** chave **anon** (public), não a service_role.

## Identidade do cliente

Após ativar, o app usa:

- **name** do tenant: exibido no menu principal (ex.: "Câmara Municipal de Ouvidor").
- **logo_url** (opcional): reservado para uso futuro (logo por cliente).

O cache fica em `config/license.json` (não versionar; pode ser apagado para forçar nova ativação).

## Resumo

| Você faz | Efeito no app |
|----------|----------------|
| Cria tenant com `license_key` e `is_active = true` | Cliente ativa com essa chave e usa o app |
| `update tenants set is_active = false` | Na próxima validação, app mostra "Acesso não disponível" |
| `valid_until` no passado | Mesmo efeito: licença expirada |
| Não configurar Supabase | Sem arquivo/variáveis: tela de ativação mostra erro ao ativar. Com cache antigo: app aceita cache (modo offline/dev) |
