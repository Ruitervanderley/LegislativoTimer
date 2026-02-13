using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LegislativoTimer.Wpf.Services;

/// <summary>Configuração do Supabase (URL e chave anon) para validação de licenças.</summary>
public sealed class SupabaseConfig
{
    [JsonPropertyName("supabaseUrl")]
    public string SupabaseUrl { get; set; } = "";

    [JsonPropertyName("supabaseAnonKey")]
    public string SupabaseAnonKey { get; set; } = "";

    /// <summary>URL de um JSON com versão e link de download para "Verificar atualizações". Ex.: { "version": "1.0.1", "downloadUrl": "https://...", "releaseNotes": "..." }</summary>
    [JsonPropertyName("updateCheckUrl")]
    public string? UpdateCheckUrl { get; set; }

    /// <summary>Data de vencimento do software (yyyy-MM-dd). Após essa data o sistema exibe "Sistema venceu" e bloqueia o uso. Opcional.</summary>
    [JsonPropertyName("softwareExpirationDate")]
    public string? SoftwareExpirationDate { get; set; }

    /// <summary>Retorna a data de vencimento do software (fim do dia em UTC) ou null se não configurada.</summary>
    public DateTime? GetSoftwareExpirationDateUtc()
    {
        if (string.IsNullOrWhiteSpace(SoftwareExpirationDate)) return null;
        var s = SoftwareExpirationDate.Trim();
        if (DateTime.TryParseExact(s, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d))
            return new DateTime(d.Year, d.Month, d.Day, 23, 59, 59, 999, DateTimeKind.Utc);
        if (DateTime.TryParse(s, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d))
            return new DateTime(d.Year, d.Month, d.Day, 23, 59, 59, 999, DateTimeKind.Utc);
        return null;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    /// <summary>Carrega de config/supabase.json e complementa com variáveis de ambiente (env tem prioridade).</summary>
    public static SupabaseConfig Load()
    {
        var config = new SupabaseConfig();
        var path = Path.Combine(AppContext.BaseDirectory, "config", "supabase.json");
        try
        {
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var loaded = JsonSerializer.Deserialize<SupabaseConfig>(json, JsonOptions);
                if (loaded != null)
                {
                    config.SupabaseUrl = loaded.SupabaseUrl ?? "";
                    config.SupabaseAnonKey = loaded.SupabaseAnonKey ?? "";
                    config.UpdateCheckUrl = loaded.UpdateCheckUrl;
                    config.SoftwareExpirationDate = loaded.SoftwareExpirationDate;
                }
            }
        }
        catch { /* ignore */ }

        var urlEnv = Environment.GetEnvironmentVariable("SUPABASE_URL");
        var keyEnv = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY");
        if (!string.IsNullOrWhiteSpace(urlEnv)) config.SupabaseUrl = urlEnv.Trim();
        if (!string.IsNullOrWhiteSpace(keyEnv)) config.SupabaseAnonKey = keyEnv.Trim();

        return config;
    }
}
