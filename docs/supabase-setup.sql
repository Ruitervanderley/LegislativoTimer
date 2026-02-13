-- ============================================================
-- LegislativoTimer: tabela de licenças (tenants) no Supabase
-- Execute este script no SQL Editor do seu projeto Supabase.
-- ============================================================

-- 1) Tabela de clientes (uma linha por licença)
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

-- 2) Índice para o app buscar por chave
create index if not exists idx_tenants_license_key on public.tenants(license_key);

-- 3) Comentários (opcional, para documentar no dashboard)
comment on table public.tenants is 'Clientes/licenças do LegislativoTimer; o app valida por license_key';
comment on column public.tenants.license_key is 'Chave única que o cliente digita na tela de Ativação';
comment on column public.tenants.is_active is 'false = app mostra tela de bloqueio';
comment on column public.tenants.valid_until is 'Data de validade; passou = bloqueado';
comment on column public.tenants.name is 'Nome exibido no menu do app (ex: Câmara Municipal de X)';

-- 4) Row Level Security (RLS)
alter table public.tenants enable row level security;

-- Política: o app (chave anon) pode apenas LER
create policy "App pode ler tenants"
  on public.tenants for select
  using (true);

-- Inserir/atualizar/deletar: use o SQL Editor (como postgres) ou um backend com service_role.
-- O Table Editor do Supabase usa anon; para inserir pela interface, descomente a linha abaixo (menos seguro):
-- create policy "Permitir insert/update pelo dashboard" on public.tenants for all using (true) with check (true);

-- 5) Cliente de exemplo (para testar o app)
-- Troque a chave e o nome conforme seu cliente. Depois rode o app e ative com essa chave.
insert into public.tenants (name, license_key, is_active, valid_until)
values (
  'Câmara Municipal de Ouvidor',
  'legislativo-timer-ouvidor-2025',
  true,
  '2026-12-31'
)
on conflict (license_key) do nothing;
