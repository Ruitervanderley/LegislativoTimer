-- Cole este bloco no SQL Editor do Supabase e clique em Run.
-- Necessário para o painel conseguir salvar ao editar usuário (evita erro de recursão RLS).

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

grant execute on function public.update_tenant_profile(uuid, text, text, boolean, date) to authenticated;
