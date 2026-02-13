# Instalar Supabase CLI no Windows

O comando `supabase` não foi encontrado porque o **Supabase CLI** não está instalado. Use uma das opções abaixo.

---

## Opção 1: Usar npx (sem instalar globalmente)

Se você tem **Node.js** instalado, pode rodar o CLI com `npx`:

```powershell
cd D:\PROJETOS\LegislativoTimer

# Login (abre o navegador)
npx supabase login

# Vincular ao projeto
npx supabase link --project-ref bkrzceraqesbsptqerdx

# Deploy das Edge Functions (CORS corrigido)
npx supabase functions deploy create-user
npx supabase functions deploy delete-user
npx supabase functions deploy reset-password
```

Na primeira vez, o `npx supabase` pode demorar um pouco (baixa o pacote).

---

## Opção 2: Instalar o CLI com Scoop

1. **Instalar o Scoop** (em PowerShell normal, não precisa ser admin):

   ```powershell
   Set-ExecutionPolicy RemoteSigned -Scope CurrentUser
   irm get.scoop.sh | iex
   ```

2. **Instalar o Supabase CLI**:

   ```powershell
   scoop bucket add supabase https://github.com/supabase/scoop-bucket.git
   scoop install supabase
   ```

3. **Depois**, na pasta do projeto:

   ```powershell
   cd D:\PROJETOS\LegislativoTimer
   supabase login
   supabase link --project-ref bkrzceraqesbsptqerdx
   supabase functions deploy create-user
   supabase functions deploy delete-user
   supabase functions deploy reset-password
   ```

---

## Depois do deploy

Recarregue o painel web (F5) e tente **criar usuário** de novo. O erro de CORS deve sumir.
