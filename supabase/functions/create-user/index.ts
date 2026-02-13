// Edge Function: criar usuário no Auth + perfil no tenant do admin
// Deploy: supabase functions deploy create-user
// Chame com: POST .../functions/v1/create-user
// Body: { "email", "password", "display_name", "is_admin", "valid_until" } (valid_until: "yyyy-MM-dd")
// Header: Authorization: Bearer <access_token do admin>

import { serve } from "https://deno.land/std@0.168.0/http/server.ts";
import { createClient } from "https://esm.sh/@supabase/supabase-js@2";

const corsHeaders = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, x-client-info, apikey, content-type",
  "Access-Control-Allow-Methods": "POST, OPTIONS",
};
const cors = { ...corsHeaders, "Content-Type": "application/json" };

serve(async (req) => {
  if (req.method === "OPTIONS") {
    return new Response("ok", { status: 200, headers: corsHeaders });
  }

  try {
    const authHeader = req.headers.get("Authorization");
    if (!authHeader) {
      return new Response(JSON.stringify({ error: "Não autorizado" }), { status: 401, headers: cors });
    }

    const supabaseUrl = Deno.env.get("SUPABASE_URL")!;
    const supabaseAnonKey = Deno.env.get("SUPABASE_ANON_KEY")!;
    const supabaseServiceKey = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!;

    const clientUser = createClient(supabaseUrl, supabaseAnonKey, { global: { headers: { Authorization: authHeader } } });
    const { data: { user } } = await clientUser.auth.getUser(authHeader.replace("Bearer ", ""));
    if (!user) {
      return new Response(JSON.stringify({ error: "Token inválido" }), { status: 401, headers: cors });
    }

    const { data: profile } = await clientUser.from("profiles").select("tenant_id, is_admin").eq("id", user.id).single();
    if (!profile?.is_admin || !profile.tenant_id) {
      return new Response(JSON.stringify({ error: "Apenas administradores podem criar usuários" }), { status: 403, headers: cors });
    }

    const body = await req.json();
    const { email, password, display_name, is_admin, valid_until } = body;
    if (!email || !password) {
      return new Response(JSON.stringify({ error: "email e password obrigatórios" }), { status: 400, headers: cors });
    }

    const clientAdmin = createClient(supabaseUrl, supabaseServiceKey);
    const { data: newUser, error: createError } = await clientAdmin.auth.admin.createUser({
      email: email.trim(),
      password: password,
      email_confirm: true,
    });

    if (createError) {
      return new Response(JSON.stringify({ error: createError.message }), { status: 400, headers: cors });
    }
    if (!newUser.user) {
      return new Response(JSON.stringify({ error: "Falha ao criar usuário" }), { status: 500, headers: cors });
    }

    const { error: profileError } = await clientAdmin.from("profiles").insert({
      id: newUser.user.id,
      tenant_id: profile.tenant_id,
      email: email.trim(),
      display_name: display_name || "",
      is_admin: !!is_admin,
      valid_until: valid_until || null,
    });

    if (profileError) {
      await clientAdmin.auth.admin.deleteUser(newUser.user.id);
      return new Response(JSON.stringify({ error: profileError.message }), { status: 400, headers: cors });
    }

    return new Response(JSON.stringify({ id: newUser.user.id }), { status: 200, headers: cors });
  } catch (e) {
    return new Response(JSON.stringify({ error: String(e) }), { status: 500, headers: cors });
  }
});
