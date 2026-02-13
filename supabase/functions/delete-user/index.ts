// Edge Function: remover usuário do Auth e do perfil (admin do mesmo tenant)
// Deploy: supabase functions deploy delete-user
// Chame com: POST .../functions/v1/delete-user
// Body: { "user_id": "uuid" }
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
  if (req.method === "OPTIONS") return new Response("ok", { status: 200, headers: corsHeaders });

  try {
    const authHeader = req.headers.get("Authorization");
    if (!authHeader) {
      return new Response(JSON.stringify({ error: "Não autorizado" }), { status: 401, headers: { ...cors, "Content-Type": "application/json" } });
    }

    const supabaseUrl = Deno.env.get("SUPABASE_URL")!;
    const supabaseAnonKey = Deno.env.get("SUPABASE_ANON_KEY")!;
    const supabaseServiceKey = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!;

    const clientUser = createClient(supabaseUrl, supabaseAnonKey, { global: { headers: { Authorization: authHeader } } });
    const { data: { user } } = await clientUser.auth.getUser(authHeader.replace("Bearer ", ""));
    if (!user) {
      return new Response(JSON.stringify({ error: "Token inválido" }), { status: 401, headers: { ...cors, "Content-Type": "application/json" } });
    }

    const { data: adminProfile } = await clientUser.from("profiles").select("tenant_id, is_admin").eq("id", user.id).single();
    if (!adminProfile?.is_admin || !adminProfile.tenant_id) {
      return new Response(JSON.stringify({ error: "Apenas administradores podem remover usuários" }), { status: 403, headers: { ...cors, "Content-Type": "application/json" } });
    }

    const body = await req.json();
    const userId = body?.user_id;
    if (!userId) {
      return new Response(JSON.stringify({ error: "user_id obrigatório" }), { status: 400, headers: { ...cors, "Content-Type": "application/json" } });
    }

    if (userId === user.id) {
      return new Response(JSON.stringify({ error: "Não é possível remover o próprio usuário" }), { status: 400, headers: { ...cors, "Content-Type": "application/json" } });
    }

    const clientAdmin = createClient(supabaseUrl, supabaseServiceKey);
    const { data: targetProfile } = await clientAdmin.from("profiles").select("tenant_id").eq("id", userId).single();
    if (!targetProfile || targetProfile.tenant_id !== adminProfile.tenant_id) {
      return new Response(JSON.stringify({ error: "Usuário não encontrado ou de outro tenant" }), { status: 404, headers: { ...cors, "Content-Type": "application/json" } });
    }

    await clientAdmin.from("profiles").delete().eq("id", userId);
    const { error: deleteAuthError } = await clientAdmin.auth.admin.deleteUser(userId);
    if (deleteAuthError) {
      return new Response(JSON.stringify({ error: deleteAuthError.message }), { status: 400, headers: { ...cors, "Content-Type": "application/json" } });
    }

    return new Response(JSON.stringify({ ok: true }), { status: 200, headers: { ...cors, "Content-Type": "application/json" } });
  } catch (e) {
    return new Response(JSON.stringify({ error: String(e) }), { status: 500, headers: { ...cors, "Content-Type": "application/json" } });
  }
});
