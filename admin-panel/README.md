# Painel de controle – LegislativoTimer

Interface web do sistema para listar, criar, editar, redefinir senha e remover usuários.  
Você entra com **e-mail e senha de um administrador** (não usa service_role no navegador).

## Como usar

1. Abra o arquivo **index.html** no navegador (duplo clique ou arraste para o Chrome/Edge).
2. Preencha:
   - **URL do Supabase**: ex. `https://bkrzceraqesbsptqerdx.supabase.co`
   - **Chave anon**: a chave “anon” / “publishable” do projeto (Project Settings → API).
   - **E-mail** e **Senha** de um usuário que seja **administrador** no app.
3. Clique em **Entrar**.
4. Use a tabela para **Editar**, **Redefinir senha** ou **Remover**. Use **+ Novo usuário** para criar.

## Requisitos

- As **Edge Functions** `create-user`, `delete-user` e `reset-password` devem estar publicadas no Supabase (para criar, remover e redefinir senha).
- Criar/editar perfil usa a REST API com seu token de admin.

## Segurança

- A chave **anon** pode ficar no navegador (é pública).
- A **service_role** não é usada aqui; tudo é feito com o token do admin logado.
