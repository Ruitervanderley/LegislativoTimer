-- Perfil do admin ruitervanderley@gmail.com
-- User UID: 65437235-ec65-4576-b28a-a0f13638906d
-- Tenant ID: d324df62-2bad-4c96-b84d-d0d1cba6929a (Câmara Municipal de Ouvidor)
-- Cole no SQL Editor do Supabase e clique em Run.

insert into public.profiles (id, tenant_id, email, display_name, is_admin)
values (
  '65437235-ec65-4576-b28a-a0f13638906d',
  'd324df62-2bad-4c96-b84d-d0d1cba6929a',
  'ruitervanderley@gmail.com',
  'Administrador',
  true
)
on conflict (id) do nothing;

-- Perfil do admin admin@camara.org (senha: admin123)
-- User UID: 24711ca1-5f8e-4478-a1e9-3441dee2e807
-- Tenant ID: d324df62-2bad-4c96-b84d-d0d1cba6929a (Câmara Municipal de Ouvidor)
insert into public.profiles (id, tenant_id, email, display_name, is_admin)
values (
  '24711ca1-5f8e-4478-a1e9-3441dee2e807',
  'd324df62-2bad-4c96-b84d-d0d1cba6929a',
  'admin@camara.org',
  'Admin',
  true
)
on conflict (id) do nothing;
