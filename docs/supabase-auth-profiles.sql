-- ============================================================
-- LegislativoTimer: Auth + perfis (Opção A - Supabase Auth)
-- Execute no SQL Editor do Supabase DEPOIS do supabase-setup.sql
-- ============================================================

-- 1) Tabela profiles: um por usuário do Auth, ligado ao tenant
create table if not exists public.profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  tenant_id uuid not null references public.tenants(id) on delete cascade,
  email text not null,
  display_name text not null default '',
  is_admin boolean not null default false,
  valid_until date,
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now(),
  unique(tenant_id, email)
);

create index if not exists idx_profiles_tenant_id on public.profiles(tenant_id);

comment on table public.profiles is 'Perfis dos usuários do app (Auth + tenant + admin/validade)';

-- 2) RLS
alter table public.profiles enable row level security;

-- Usuário lê só o próprio perfil
create policy "Usuário lê próprio perfil"
  on public.profiles for select
  using (auth.uid() = id);

-- Admin do mesmo tenant lê todos os perfis do tenant
create policy "Admin lê perfis do tenant"
  on public.profiles for select
  using (
    tenant_id in (
      select tenant_id from public.profiles where id = auth.uid() and is_admin = true
    )
  );

-- Admin do mesmo tenant pode atualizar perfis do tenant (is_admin, valid_until, display_name)
create policy "Admin atualiza perfis do tenant"
  on public.profiles for update
  using (
    tenant_id in (
      select tenant_id from public.profiles where id = auth.uid() and is_admin = true
    )
  )
  with check (true);

-- Inserção: só via Edge Function (service_role) ou trigger após signup
-- Remoção: admin do tenant pode deletar (ou só via Edge Function)
create policy "Admin deleta perfis do tenant"
  on public.profiles for delete
  using (
    tenant_id in (
      select tenant_id from public.profiles where id = auth.uid() and is_admin = true
    )
  );

-- INSERT em profiles: não permitir pelo client (criação de usuário é via Edge Function)
-- Se quiser que o primeiro usuário crie o próprio perfil no signUp, use trigger (opcional):
-- create or replace function public.handle_new_user()
-- returns trigger language plpgsql security definer set search_path = public
-- as $$
-- begin
--   insert into public.profiles (id, tenant_id, email, display_name, is_admin)
--   values (new.id, new.raw_user_meta_data->>'tenant_id', new.email, coalesce(new.raw_user_meta_data->>'display_name',''), false);
--   return new;
-- end;
-- $$;
-- create trigger on_auth_user_created after insert on auth.users for each row execute function public.handle_new_user();

-- 2.1) Função RPC para o app obter o próprio perfil (SECURITY DEFINER evita recursão nas políticas RLS)
create or replace function public.get_my_profile()
returns setof public.profiles
language sql
security definer
set search_path = public
stable
as $$
  select * from public.profiles where id = auth.uid() limit 1;
$$;

comment on function public.get_my_profile() is 'Retorna o perfil do usuário autenticado (auth.uid()). Usar via POST /rest/v1/rpc/get_my_profile com Bearer token.';

grant execute on function public.get_my_profile() to authenticated;
grant execute on function public.get_my_profile() to anon;

-- 2.2) RPC para admin listar perfis do tenant (evita recursão na política "Admin lê perfis do tenant")
create or replace function public.get_tenant_profiles(p_tenant_id uuid)
returns setof public.profiles
language plpgsql
security definer
set search_path = public
stable
as $$
begin
  if not exists (
    select 1 from public.profiles
    where id = auth.uid() and tenant_id = p_tenant_id and is_admin = true
  ) then
    return;
  end if;
  return query
  select * from public.profiles
  where tenant_id = p_tenant_id
  order by display_name;
end;
$$;

comment on function public.get_tenant_profiles(uuid) is 'Lista perfis do tenant; só retorna dados se o usuário for admin desse tenant.';

grant execute on function public.get_tenant_profiles(uuid) to authenticated;

-- 2.3) RPC para admin atualizar perfil do tenant (evita recursão na política "Admin atualiza perfis do tenant")
create or replace function public.update_tenant_profile(
  p_tenant_id uuid,
  p_email text,
  p_display_name text,
  p_is_admin boolean,
  p_valid_until date default null
)
returns void
language plpgsql
security definer
set search_path = public
as $$
begin
  if not exists (
    select 1 from public.profiles
    where id = auth.uid() and tenant_id = p_tenant_id and is_admin = true
  ) then
    raise exception 'Sem permissão';
  end if;
  update public.profiles
  set display_name = p_display_name,
      is_admin = p_is_admin,
      valid_until = p_valid_until,
      updated_at = now()
  where tenant_id = p_tenant_id and email = p_email;
end;
$$;

comment on function public.update_tenant_profile(uuid, text, text, boolean, date) is 'Atualiza perfil do tenant; só executa se o usuário for admin desse tenant.';

grant execute on function public.update_tenant_profile(uuid, text, text, boolean, date) to authenticated;

-- 3) Habilitar Auth por email/senha (já é padrão no Supabase)
-- Em Authentication > Providers > Email: confirme que está Enabled.
-- Desative "Confirm email" se quiser login imediato sem confirmação por e-mail.

-- 4) Primeiro usuário admin (faça após criar o usuário em Authentication > Users)
-- a) Supabase: Authentication > Users > Add user → e-mail e senha. Copie o "User UID".
-- b) Obtenha o tenant_id: select id from public.tenants where license_key = 'sua-chave';
-- c) Insira o perfil (substitua USER_UID, TENANT_UUID e o e-mail):
-- insert into public.profiles (id, tenant_id, email, display_name, is_admin)
-- values ('USER_UID', 'TENANT_UUID', 'admin@exemplo.org', 'Administrador', true);
