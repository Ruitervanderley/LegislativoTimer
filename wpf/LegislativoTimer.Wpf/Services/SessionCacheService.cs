using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using LegislativoTimer.Wpf.Models;

namespace LegislativoTimer.Wpf.Services;

/// <summary>Cache local da sessão Auth + perfil para uso offline.</summary>
public sealed class SessionCacheService
{
    private readonly string _cachePath;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public SessionCacheService()
    {
        var dir = Path.Combine(AppContext.BaseDirectory, "config");
        _cachePath = Path.Combine(dir, "auth_session.json");
    }

    public void Save(AuthSession session)
    {
        try
        {
            var dir = Path.GetDirectoryName(_cachePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(session, JsonOptions);
            File.WriteAllText(_cachePath, json);
        }
        catch { /* ignore */ }
    }

    public AuthSession? Load()
    {
        try
        {
            if (!File.Exists(_cachePath)) return null;
            var json = File.ReadAllText(_cachePath);
            return JsonSerializer.Deserialize<AuthSession>(json, JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    public void Clear()
    {
        try
        {
            if (File.Exists(_cachePath))
                File.Delete(_cachePath);
        }
        catch { /* ignore */ }
    }

    /// <summary>True se a sessão em cache ainda vale para uso offline (dentro do prazo).</summary>
    public static bool IsOfflineValid(AuthSession? session)
    {
        if (session == null || session.OfflineValidUntilUtc <= DateTime.UtcNow)
            return false;
        if (session.Profile?.ValidUntil != null && session.Profile.ValidUntil.Value.Date < DateTime.UtcNow.Date)
            return false;
        return true;
    }
}
