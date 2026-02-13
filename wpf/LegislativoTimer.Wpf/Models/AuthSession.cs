namespace LegislativoTimer.Wpf.Models;

/// <summary>Sessão Auth (tokens + dados para offline).</summary>
public sealed class AuthSession
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public Guid UserId { get; set; }
    /// <summary>Até quando a sessão em cache vale para uso offline (ex.: 7 dias).</summary>
    public DateTime OfflineValidUntilUtc { get; set; }
    public AppUserProfile Profile { get; set; } = new();
}
