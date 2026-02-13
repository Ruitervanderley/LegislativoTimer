using System.Net.Http;
using System.Reflection;
using System.Text.Json;

namespace LegislativoTimer.Wpf.Services;

/// <summary>Verifica se há nova versão disponível via URL que retorna JSON com version, downloadUrl e releaseNotes.</summary>
public sealed class UpdateCheckService
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

    /// <summary>Versão atual do app (AssemblyInformationalVersion ou "1.0.0").</summary>
    public static string GetCurrentVersion()
    {
        var v = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        return string.IsNullOrWhiteSpace(v) ? "1.0.0" : v.Split('+')[0].Trim();
    }

    /// <summary>Retorna (há atualização, versão disponível, URL de download, notas) ou (false, null, null, null) se não houver ou erro.</summary>
    public async Task<(bool HasUpdate, string? LatestVersion, string? DownloadUrl, string? ReleaseNotes)> CheckAsync(string? updateCheckUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(updateCheckUrl)) return (false, null, null, null);
        var current = GetCurrentVersion();
        try
        {
            var json = await _http.GetStringAsync(updateCheckUrl.Trim(), ct).ConfigureAwait(false);
            var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var latest = root.TryGetProperty("version", out var v) ? v.GetString()?.Trim() : null;
            if (string.IsNullOrEmpty(latest)) return (false, null, null, null);
            if (!IsNewerVersion(latest, current)) return (false, null, null, null);
            var url = root.TryGetProperty("downloadUrl", out var u) ? u.GetString()?.Trim() : null;
            var notes = root.TryGetProperty("releaseNotes", out var n) ? n.GetString()?.Trim() : null;
            return (true, latest, url, notes);
        }
        catch
        {
            return (false, null, null, null);
        }
    }

    private static bool IsNewerVersion(string latest, string current)
    {
        var l = ParseVersion(latest);
        var c = ParseVersion(current);
        for (var i = 0; i < 3; i++)
        {
            var lv = i < l.Length ? l[i] : 0;
            var cv = i < c.Length ? c[i] : 0;
            if (lv > cv) return true;
            if (lv < cv) return false;
        }
        return false;
    }

    private static int[] ParseVersion(string v)
    {
        var parts = v.Split('.');
        var arr = new int[3];
        for (var i = 0; i < Math.Min(3, parts.Length); i++)
            int.TryParse(parts[i], out arr[i]);
        return arr;
    }
}
