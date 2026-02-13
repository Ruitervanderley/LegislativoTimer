using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using LegislativoTimer.Wpf.Models;
using Serilog;

namespace LegislativoTimer.Wpf.Services;

/// <summary>Login, refresh e perfil via Supabase Auth + tabela profiles.</summary>
public sealed class SupabaseAuthService
{
    private readonly HttpClient _http;
    private readonly string _supabaseUrl;
    private readonly string _supabaseAnonKey;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public SupabaseAuthService(string supabaseUrl, string supabaseAnonKey)
    {
        _supabaseUrl = (supabaseUrl ?? "").TrimEnd('/');
        _supabaseAnonKey = supabaseAnonKey ?? "";
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_supabaseUrl) && !string.IsNullOrWhiteSpace(_supabaseAnonKey);

    /// <summary>Login com e-mail e senha. Retorna (sessão, null) em sucesso ou (null, mensagem de erro).</summary>
    public async Task<(AuthSession? Session, string? ErrorMessage)> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (null, "Serviço de login não configurado.");

        try
        {
            // Supabase GoTrue: grant_type na URL, email/password no body JSON
            var body = new Dictionary<string, string>
            {
                ["email"] = email.Trim(),
                ["password"] = password
            };
            var jsonBody = JsonSerializer.Serialize(body);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var url = $"{_supabaseUrl}/auth/v1/token?grant_type=password";
            var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            AddAuthHeaders(request, null);

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            var json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var msg = "E-mail ou senha inválidos.";
                try
                {
                    var err = JsonSerializer.Deserialize<JsonElement>(json);
                    if (err.TryGetProperty("error_description", out var desc))
                        msg = desc.GetString() ?? msg;
                    else if (err.TryGetProperty("msg", out var m))
                        msg = m.GetString() ?? msg;
                    else if (err.TryGetProperty("error", out var e))
                    {
                        var errVal = e.GetString() ?? "";
                        if (errVal.Contains("confirm", StringComparison.OrdinalIgnoreCase))
                            msg = "E-mail não confirmado. No Supabase: Authentication > Providers > Email, desative 'Confirm email' ou confirme o e-mail do usuário.";
                    }
                }
                catch { /* ignore */ }
                return (null, msg);
            }

            var tokenResponse = JsonSerializer.Deserialize<TokenResponseDto>(json, JsonOptions);
            if (tokenResponse?.AccessToken == null || tokenResponse.User?.Id == null)
                return (null, "Resposta inválida do servidor.");

            var userId = Guid.TryParse(tokenResponse.User.Id, out var uid) ? uid : Guid.Empty;
            var expiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
            Log.Information("Login OK: UserId={UserId}", userId);
            var profile = await GetProfileAsync(tokenResponse.AccessToken, userId, ct).ConfigureAwait(false);
            if (profile == null)
            {
                Log.Warning("Perfil não encontrado após login para UserId={UserId}", userId);
                return (null, "Perfil não encontrado. No Supabase, execute o INSERT em public.profiles com o User UID deste usuário (Authentication > Users > copie o UID).");
            }

            return (new AuthSession
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken ?? "",
                ExpiresAtUtc = expiresAt,
                UserId = userId,
                OfflineValidUntilUtc = DateTime.UtcNow.AddDays(7),
                Profile = profile
            }, null);
        }
        catch (Exception ex)
        {
            return (null, ex.Message.Length > 80 ? "Erro de conexão. Verifique a internet e o Supabase." : ex.Message);
        }
    }

    /// <summary>Renova o access token usando o refresh token.</summary>
    public async Task<AuthSession?> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(refreshToken))
            return null;

        try
        {
            var body = new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken
            };
            var jsonBody = JsonSerializer.Serialize(body);
            var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var request = new HttpRequestMessage(HttpMethod.Post, $"{_supabaseUrl}/auth/v1/token") { Content = content };
            AddAuthHeaders(request, null);

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            var tokenResponse = JsonSerializer.Deserialize<TokenResponseDto>(json, JsonOptions);
            if (tokenResponse?.AccessToken == null || tokenResponse.User?.Id == null)
                return null;

            var userId = Guid.TryParse(tokenResponse.User.Id, out var uid) ? uid : Guid.Empty;
            var expiresAt = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
            var profile = await GetProfileAsync(tokenResponse.AccessToken, userId, ct).ConfigureAwait(false);
            if (profile == null)
                return null;

            return new AuthSession
            {
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken ?? refreshToken,
                ExpiresAtUtc = expiresAt,
                UserId = userId,
                OfflineValidUntilUtc = DateTime.UtcNow.AddDays(7),
                Profile = profile
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Busca o perfil do usuário via RPC get_my_profile (usa auth.uid() no servidor).</summary>
    public async Task<AppUserProfile?> GetProfileAsync(string accessToken, Guid userId, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(accessToken))
            return null;

        try
        {
            // RPC evita problemas de filtro/RLS: o servidor usa auth.uid() e retorna o perfil
            var url = $"{_supabaseUrl}/rest/v1/rpc/get_my_profile";
            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
            AddAuthHeaders(request, accessToken);
            request.Headers.Add("Accept", "application/json");

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            var json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                Log.Warning("get_my_profile falhou: Status={StatusCode}, Body={Body}", response.StatusCode, json.Length > 500 ? json[..500] + "..." : json);
                return null;
            }
            var list = JsonSerializer.Deserialize<List<ProfileRowDto>>(json, JsonOptions);
            var row = list?.FirstOrDefault();
            if (row == null)
            {
                Log.Warning("get_my_profile retornou 200 mas sem perfil. Body={Body}", json.Length > 500 ? json[..500] + "..." : json);
                return null;
            }

            return new AppUserProfile
            {
                Id = row.Id,
                TenantId = row.TenantId,
                Email = row.Email ?? "",
                DisplayName = row.DisplayName ?? "",
                IsAdmin = row.IsAdmin,
                ValidUntil = row.ValidUntil
            };
        }
        catch (Exception ex)
        {
            Log.Error(ex, "GetProfileAsync exceção");
            return null;
        }
    }

    /// <summary>Lista perfis do tenant (admin). Requer access token de um admin.</summary>
    public async Task<List<AppUserProfile>> ListProfilesAsync(string accessToken, Guid tenantId, CancellationToken ct = default)
    {
        var result = new List<AppUserProfile>();
        if (!IsConfigured || string.IsNullOrWhiteSpace(accessToken))
            return result;

        try
        {
            var url = $"{_supabaseUrl}/rest/v1/profiles?tenant_id=eq.{tenantId}&order=display_name.asc";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            AddAuthHeaders(request, accessToken);
            request.Headers.Add("Accept", "application/json");

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return result;

            var json = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            var list = JsonSerializer.Deserialize<List<ProfileRowDto>>(json, JsonOptions);
            if (list == null) return result;

            foreach (var row in list)
            {
                result.Add(new AppUserProfile
                {
                    Id = row.Id,
                    TenantId = row.TenantId,
                    Email = row.Email ?? "",
                    DisplayName = row.DisplayName ?? "",
                    IsAdmin = row.IsAdmin,
                    ValidUntil = row.ValidUntil
                });
            }
        }
        catch { /* ignore */ }

        return result;
    }

    /// <summary>Atualiza perfil (is_admin, valid_until, display_name). Admin do tenant.</summary>
    public async Task<bool> UpdateProfileAsync(string accessToken, Guid profileId, bool? isAdmin, DateTime? validUntil, string? displayName, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(accessToken))
            return false;

        try
        {
            var updates = new Dictionary<string, object?> { ["updated_at"] = DateTime.UtcNow.ToString("o") };
            if (isAdmin.HasValue) updates["is_admin"] = isAdmin.Value;
            if (validUntil.HasValue) updates["valid_until"] = validUntil.Value.ToString("yyyy-MM-dd");
            if (displayName != null) updates["display_name"] = displayName;

            var body = JsonSerializer.Serialize(updates, JsonOptions);
            var request = new HttpRequestMessage(HttpMethod.Patch, $"{_supabaseUrl}/rest/v1/profiles?id=eq.{profileId}");
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            AddAuthHeaders(request, accessToken);
            request.Headers.Add("Prefer", "return=minimal");

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Chama a Edge Function create-user para criar usuário no Auth + perfil. Retorna (sucesso, mensagem).</summary>
    public async Task<(bool Success, string Message)> CreateUserViaEdgeFunctionAsync(
        string accessToken,
        string email,
        string password,
        string displayName,
        bool isAdmin,
        DateTime? validUntil,
        CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "E-mail e senha obrigatórios.");

        try
        {
            var body = new Dictionary<string, object?>
            {
                ["email"] = email.Trim(),
                ["password"] = password,
                ["display_name"] = string.IsNullOrWhiteSpace(displayName) ? email.Trim() : displayName.Trim(),
                ["is_admin"] = isAdmin,
                ["valid_until"] = validUntil?.ToString("yyyy-MM-dd")
            };
            var json = JsonSerializer.Serialize(body, JsonOptions);
            var request = new HttpRequestMessage(HttpMethod.Post, $"{_supabaseUrl}/functions/v1/create-user") { Content = new StringContent(json, Encoding.UTF8, "application/json") };
            AddAuthHeaders(request, accessToken);

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
                return (true, "Usuário criado com sucesso.");

            try
            {
                var err = JsonSerializer.Deserialize<JsonElement>(responseText);
                if (err.TryGetProperty("error", out var errProp))
                    return (false, errProp.GetString() ?? responseText);
            }
            catch { /* ignore */ }
            return (false, responseText.Length > 200 ? "Erro ao criar usuário." : responseText);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    /// <summary>Chama a Edge Function delete-user para remover usuário do Auth e do perfil.</summary>
    public async Task<(bool Success, string Message)> DeleteUserViaEdgeFunctionAsync(string accessToken, Guid userId, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(accessToken))
            return (false, "Não autorizado.");

        try
        {
            var body = JsonSerializer.Serialize(new { user_id = userId.ToString() }, JsonOptions);
            var request = new HttpRequestMessage(HttpMethod.Post, $"{_supabaseUrl}/functions/v1/delete-user") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            AddAuthHeaders(request, accessToken);

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
                return (true, "Usuário removido com sucesso.");

            try
            {
                var err = JsonSerializer.Deserialize<JsonElement>(responseText);
                if (err.TryGetProperty("error", out var errProp))
                    return (false, errProp.GetString() ?? responseText);
            }
            catch { /* ignore */ }
            return (false, responseText.Length > 200 ? "Erro ao remover usuário." : responseText);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    /// <summary>Chama a Edge Function reset-password para redefinir a senha de um usuário.</summary>
    public async Task<(bool Success, string Message)> ResetPasswordViaEdgeFunctionAsync(string accessToken, Guid userId, string newPassword, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(newPassword))
            return (false, "Nova senha obrigatória.");
        if (newPassword.Length < 6)
            return (false, "Senha deve ter no mínimo 6 caracteres.");

        try
        {
            var body = JsonSerializer.Serialize(new { user_id = userId.ToString(), new_password = newPassword }, JsonOptions);
            var request = new HttpRequestMessage(HttpMethod.Post, $"{_supabaseUrl}/functions/v1/reset-password") { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            AddAuthHeaders(request, accessToken);

            var response = await _http.SendAsync(request, ct).ConfigureAwait(false);
            var responseText = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
                return (true, "Senha atualizada com sucesso.");

            try
            {
                var err = JsonSerializer.Deserialize<JsonElement>(responseText);
                if (err.TryGetProperty("error", out var errProp))
                    return (false, errProp.GetString() ?? responseText);
            }
            catch { /* ignore */ }
            return (false, responseText.Length > 200 ? "Erro ao atualizar senha." : responseText);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    private void AddAuthHeaders(HttpRequestMessage request, string? bearerToken)
    {
        request.Headers.Add("apikey", _supabaseAnonKey);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken ?? _supabaseAnonKey);
    }

    private class TokenResponseDto
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }
        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }
        [JsonPropertyName("user")]
        public TokenUserDto? User { get; set; }
    }

    private class TokenUserDto
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }

    private class ProfileRowDto
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("tenant_id")]
        public Guid TenantId { get; set; }
        [JsonPropertyName("email")]
        public string? Email { get; set; }
        [JsonPropertyName("display_name")]
        public string? DisplayName { get; set; }
        [JsonPropertyName("is_admin")]
        public bool IsAdmin { get; set; }
        [JsonPropertyName("valid_until")]
        public DateTime? ValidUntil { get; set; }
    }
}
