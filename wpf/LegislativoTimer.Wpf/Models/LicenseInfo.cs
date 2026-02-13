namespace LegislativoTimer.Wpf.Models;

/// <summary>Dados do tenant/licença retornados pelo Supabase ou do cache local.</summary>
public sealed class LicenseInfo
{
    public string LicenseKey { get; set; } = string.Empty;
    public Guid TenantId { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ValidUntil { get; set; }
    public DateTime LastCheckedUtc { get; set; }

    /// <summary>Licença válida para uso (ativa, dentro do prazo e dentro do período de graça offline).</summary>
    public bool IsValid(TimeSpan offlineGracePeriod)
    {
        if (!IsActive) return false;
        if (ValidUntil.HasValue && ValidUntil.Value.Date < DateTime.UtcNow.Date) return false;
        if (offlineGracePeriod != TimeSpan.Zero && LastCheckedUtc.Add(offlineGracePeriod) < DateTime.UtcNow)
            return false; // fora do período de graça offline
        return true;
    }
}
