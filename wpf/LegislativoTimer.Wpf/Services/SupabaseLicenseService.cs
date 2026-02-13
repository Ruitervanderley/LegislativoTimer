using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using LegislativoTimer.Wpf.Models;

namespace LegislativoTimer.Wpf.Services;

/// <summary>
/// Valida licenças contra o Supabase e mantém cache local.
/// Permite bloquear o app remotamente (is_active = false ou valid_until no passado).
/// </summary>
public sealed class SupabaseLicenseService
{
    private readonly HttpClient _http;
    private readonly string _supabaseUrl;
    private readonly string _supabaseAnonKey;
    private readonly string _licenseCachePath;
    private readonly TimeSpan _offlineGracePeriod;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public SupabaseLicenseService(string supabaseUrl, string supabaseAnonKey, TimeSpan? offlineGracePeriod = null)
    {
        _supabaseUrl = (supabaseUrl ?? "").TrimEnd('/');
        _supabaseAnonKey = supabaseAnonKey ?? "";
        _offlineGracePeriod = offlineGracePeriod ?? TimeSpan.FromDays(7);
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        _http.DefaultRequestHeaders.Add("apikey", _supabaseAnonKey);
        _http.DefaultRequestHeaders.Add("Authorization", "Bearer " + _supabaseAnonKey);
        _http.DefaultRequestHeaders.Add("Accept", "application/json");
        _http.DefaultRequestHeaders.Add("Prefer", "return=representation");

        var configDir = Path.Combine(AppContext.BaseDirectory, "config");
        _licenseCachePath = Path.Combine(configDir, "license.json");
    }

    /// <summary>Indica se o Supabase está configurado (URL e chave não vazios).</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(_supabaseUrl) && !string.IsNullOrWhiteSpace(_supabaseAnonKey);

    /// <summary>Carrega a licença do cache local (sem chamar a API).</summary>
    public LicenseInfo? LoadCachedLicense()
    {
        try
        {
            if (!File.Exists(_licenseCachePath)) return null;
            var json = File.ReadAllText(_licenseCachePath);
            var cached = JsonSerializer.Deserialize<LicenseCacheDto>(json, JsonOptions);
            if (cached == null || string.IsNullOrEmpty(cached.LicenseKey)) return null;
            return new LicenseInfo
            {
                LicenseKey = cached.LicenseKey,
                TenantId = cached.TenantId,
                TenantName = cached.TenantName ?? "",
                LogoUrl = cached.LogoUrl,
                IsActive = cached.IsActive,
                ValidUntil = cached.ValidUntil,
                LastCheckedUtc = cached.LastCheckedUtc
            };
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Valida a chave no Supabase e retorna os dados do tenant. Retorna null se inválida ou erro.</summary>
    public async Task<LicenseInfo?> ValidateAsync(string licenseKey, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(licenseKey))
            return null;

        try
        {
            // Postgrest: GET /rest/v1/tenants?license_key=eq.XXXX
            var url = $"{_supabaseUrl}/rest/v1/tenants?license_key=eq.{Uri.EscapeDataString(licenseKey.Trim())}";
            var response = await _http.GetAsync(url, ct).ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return null;

            var body = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            var list = JsonSerializer.Deserialize<List<TenantRowDto>>(body, JsonOptions);
            var row = list?.FirstOrDefault();
            if (row == null)
                return null;

            var validUntil = row.ValidUntil.HasValue ? DateTime.SpecifyKind(row.ValidUntil.Value, DateTimeKind.Utc) : (DateTime?)null;
            var info = new LicenseInfo
            {
                LicenseKey = (row.LicenseKey ?? licenseKey).Trim(),
                TenantId = row.Id ?? Guid.Empty,
                TenantName = row.Name ?? "",
                LogoUrl = row.LogoUrl,
                IsActive = row.IsActive,
                ValidUntil = validUntil,
                LastCheckedUtc = DateTime.UtcNow
            };
            return info;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Salva a licença no cache local (após validação bem-sucedida).</summary>
    public void SaveCachedLicense(LicenseInfo info)
    {
        try
        {
            var dir = Path.GetDirectoryName(_licenseCachePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            var dto = new LicenseCacheDto
            {
                LicenseKey = info.LicenseKey,
                TenantId = info.TenantId,
                TenantName = info.TenantName,
                LogoUrl = info.LogoUrl,
                IsActive = info.IsActive,
                ValidUntil = info.ValidUntil,
                LastCheckedUtc = info.LastCheckedUtc
            };
            var json = JsonSerializer.Serialize(dto, JsonOptions);
            File.WriteAllText(_licenseCachePath, json);
        }
        catch { /* ignore */ }
    }

    /// <summary>Remove o cache de licença (ex.: para trocar de chave).</summary>
    public void ClearCache()
    {
        try
        {
            if (File.Exists(_licenseCachePath))
                File.Delete(_licenseCachePath);
        }
        catch { /* ignore */ }
    }

    /// <summary>Verifica se a licença atual está válida (cache + graça offline). Se configurado, tenta atualizar em background.</summary>
    public bool IsLicenseValid()
    {
        var cached = LoadCachedLicense();
        if (cached == null) return false;
        if (cached.IsValid(_offlineGracePeriod)) return true;
        return false;
    }

    /// <summary>Revalida com o Supabase. Se ok, atualiza cache e retorna true. Se falhar (rede), mantém cache e usa graça.</summary>
    public async Task<(bool Valid, string? Message)> RevalidateAsync(CancellationToken ct = default)
    {
        var cached = LoadCachedLicense();
        if (cached == null)
            return (false, "Nenhuma licença ativada.");

        var fresh = await ValidateAsync(cached.LicenseKey, ct).ConfigureAwait(false);
        if (fresh != null)
        {
            SaveCachedLicense(fresh);
            if (!fresh.IsActive)
                return (false, "Contrato encerrado. Entre em contato com o fornecedor.");
            if (fresh.ValidUntil.HasValue && fresh.ValidUntil.Value.Date < DateTime.UtcNow.Date)
                return (false, "Licença expirada. Entre em contato com o fornecedor.");
            return (true, null);
        }

        // Falha de rede: usar cache com graça
        if (cached.IsValid(_offlineGracePeriod))
            return (true, null);
        return (false, "Não foi possível validar a licença. Tente novamente mais tarde.");
    }

    private class TenantRowDto
    {
        [JsonPropertyName("id")]
        public Guid? Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("license_key")]
        public string? LicenseKey { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; }

        [JsonPropertyName("valid_until")]
        public DateTime? ValidUntil { get; set; }

        [JsonPropertyName("logo_url")]
        public string? LogoUrl { get; set; }
    }

    private class LicenseCacheDto
    {
        public string LicenseKey { get; set; } = "";
        public Guid TenantId { get; set; }
        public string? TenantName { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ValidUntil { get; set; }
        public DateTime LastCheckedUtc { get; set; }
    }
}
