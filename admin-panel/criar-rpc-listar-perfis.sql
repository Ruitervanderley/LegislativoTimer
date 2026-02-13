-- Cole este bloco no SQL Editor do Supabase e clique em Run.
-- Isso cria a função que o painel web usa para listar usuários (evita erro 500/404).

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

grant execute on function public.get_tenant_profiles(uuid) to authenticated;
