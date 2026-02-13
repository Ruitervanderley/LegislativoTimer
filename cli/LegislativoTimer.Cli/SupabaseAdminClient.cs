using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LegislativoTimer.Cli;

/// <summary>Cliente HTTP para Supabase Auth Admin e REST com service_role.</summary>
public sealed class SupabaseAdminClient
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;
    private readonly string _serviceRoleKey;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
    };

    public SupabaseAdminClient(string baseUrl, string serviceRoleKey)
    {
        _baseUrl = baseUrl;
        _serviceRoleKey = serviceRoleKey;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    }

    private void AddServiceRoleHeaders(HttpRequestMessage request)
    {
        request.Headers.Add("apikey", _serviceRoleKey);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _serviceRoleKey);
    }

    /// <summary>Resolve tenant_id a partir da license_key (GET tenants).</summary>
    public async Task<Guid?> GetTenantIdByLicenseKeyAsync(string licenseKey, CancellationToken ct = default)
    {
        var url = $"{_baseUrl}/rest/v1/tenants?license_key=eq.{Uri.EscapeDataString(licenseKey)}&select=id";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        AddServiceRoleHeaders(request);
        request.Headers.Add("Accept", "application/json");
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync(ct);
        var list = JsonSerializer.Deserialize<List<IdRow>>(json, JsonOptions);
        var row = list?.FirstOrDefault();
        return row?.Id;
    }

    /// <summary>Lista perfis do tenant.</summary>
    public async Task<List<ProfileRow>> ListProfilesAsync(Guid tenantId, CancellationToken ct = default)
    {
        var url = $"{_baseUrl}/rest/v1/profiles?tenant_id=eq.{tenantId}&order=display_name.asc&select=id,email,display_name,is_admin,valid_until";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        AddServiceRoleHeaders(request);
        request.Headers.Add("Accept", "application/json");
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"List profiles: {response.StatusCode} - {await response.Content.ReadAsStringAsync(ct)}");
        var json = await response.Content.ReadAsStringAsync(ct);
        var list = JsonSerializer.Deserialize<List<ProfileRow>>(json, JsonOptions);
        return list ?? new List<ProfileRow>();
    }

    /// <summary>Cria usuário no Auth (admin) e insere perfil.</summary>
    public async Task<string> CreateUserAsync(Guid tenantId, string email, string password, string? displayName, bool isAdmin, string? validUntil, CancellationToken ct = default)
    {
        var body = new Dictionary<string, object?>
        {
            ["email"] = email.Trim(),
            ["password"] = password,
            ["email_confirm"] = true
        };
        var jsonBody = JsonSerializer.Serialize(body);
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/auth/v1/admin/users")
        {
            Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
        };
        AddServiceRoleHeaders(request);
        request.Headers.Add("Accept", "application/json");
        var response = await _http.SendAsync(request, ct);
        var responseText = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Criar usuário Auth: {response.StatusCode} - {responseText}");

        var authResponse = JsonSerializer.Deserialize<AuthUserResponse>(responseText, JsonOptions);
        var userId = authResponse?.User?.Id ?? authResponse?.Id;
        if (string.IsNullOrEmpty(userId))
            throw new Exception("Resposta Auth sem user.id. Resposta: " + (responseText.Length > 200 ? responseText[..200] + "..." : responseText));

        var profilePayload = new Dictionary<string, object?>
        {
            ["id"] = userId,
            ["tenant_id"] = tenantId.ToString(),
            ["email"] = email.Trim(),
            ["display_name"] = displayName ?? "",
            ["is_admin"] = isAdmin,
            ["valid_until"] = validUntil
        };
        var profileJson = JsonSerializer.Serialize(profilePayload);
        var profileRequest = new HttpRequestMessage(HttpMethod.Post, $"{_baseUrl}/rest/v1/profiles")
        {
            Content = new StringContent(profileJson, Encoding.UTF8, "application/json")
        };
        AddServiceRoleHeaders(profileRequest);
        profileRequest.Headers.Add("Accept", "application/json");
        profileRequest.Headers.Add("Prefer", "return=minimal");
        var profileResponse = await _http.SendAsync(profileRequest, ct);
        if (!profileResponse.IsSuccessStatusCode)
        {
            await DeleteAuthUserAsync(userId, ct);
            throw new Exception($"Criar perfil: {profileResponse.StatusCode} - {await profileResponse.Content.ReadAsStringAsync(ct)}");
        }
        return userId;
    }

    /// <summary>Atualiza perfil (display_name, is_admin, valid_until) por email no tenant.</summary>
    public async Task UpdateProfileByEmailAsync(Guid tenantId, string email, string? displayName, bool? isAdmin, string? validUntil, CancellationToken ct = default)
    {
        var updates = new Dictionary<string, object?>();
        if (displayName != null) updates["display_name"] = displayName;
        if (isAdmin.HasValue) updates["is_admin"] = isAdmin.Value;
        if (validUntil != null) updates["valid_until"] = string.IsNullOrWhiteSpace(validUntil) ? null : validUntil;
        updates["updated_at"] = DateTime.UtcNow.ToString("o");
        if (updates.Count <= 1)
            return;
        var json = JsonSerializer.Serialize(updates);
        var url = $"{_baseUrl}/rest/v1/profiles?tenant_id=eq.{tenantId}&email=eq.{Uri.EscapeDataString(email.Trim())}";
        var request = new HttpRequestMessage(HttpMethod.Patch, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        AddServiceRoleHeaders(request);
        request.Headers.Add("Prefer", "return=minimal");
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Editar perfil: {response.StatusCode} - {await response.Content.ReadAsStringAsync(ct)}");
    }

    /// <summary>Obtém id do usuário Auth por email (via profiles no tenant).</summary>
    public async Task<string?> GetUserIdByEmailAsync(Guid tenantId, string email, CancellationToken ct = default)
    {
        var url = $"{_baseUrl}/rest/v1/profiles?tenant_id=eq.{tenantId}&email=eq.{Uri.EscapeDataString(email.Trim())}&select=id";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        AddServiceRoleHeaders(request);
        request.Headers.Add("Accept", "application/json");
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync(ct);
        var list = JsonSerializer.Deserialize<List<IdRow>>(json, JsonOptions);
        return list?.FirstOrDefault()?.Id?.ToString();
    }

    /// <summary>Redefine senha do usuário (Auth Admin).</summary>
    public async Task UpdateUserPasswordAsync(string userId, string newPassword, CancellationToken ct = default)
    {
        var body = new Dictionary<string, string> { ["password"] = newPassword };
        var json = JsonSerializer.Serialize(body);
        var request = new HttpRequestMessage(HttpMethod.Put, $"{_baseUrl}/auth/v1/admin/users/{userId}")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        AddServiceRoleHeaders(request);
        request.Headers.Add("Accept", "application/json");
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Redefinir senha: {response.StatusCode} - {await response.Content.ReadAsStringAsync(ct)}");
    }

    /// <summary>Remove usuário do Auth (perfil é removido em cascade).</summary>
    public async Task DeleteUserAsync(string userId, CancellationToken ct = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, $"{_baseUrl}/auth/v1/admin/users/{userId}");
        AddServiceRoleHeaders(request);
        var response = await _http.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Remover usuário: {response.StatusCode} - {await response.Content.ReadAsStringAsync(ct)}");
    }

    private async Task DeleteAuthUserAsync(string userId, CancellationToken ct)
    {
        try
        {
            var req = new HttpRequestMessage(HttpMethod.Delete, $"{_baseUrl}/auth/v1/admin/users/{userId}");
            AddServiceRoleHeaders(req);
            await _http.SendAsync(req, ct);
        }
        catch { /* best effort rollback */ }
    }

    private class IdRow
    {
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }
    }

    private class AuthUserResponse
    {
        [JsonPropertyName("user")]
        public AuthUser? User { get; set; }
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }

    private class AuthUser
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
    }
}

public class ProfileRow
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }
    [JsonPropertyName("is_admin")]
    public bool IsAdmin { get; set; }
    [JsonPropertyName("valid_until")]
    public string? ValidUntil { get; set; }
}
