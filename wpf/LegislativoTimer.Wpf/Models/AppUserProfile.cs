namespace LegislativoTimer.Wpf.Models;

/// <summary>Perfil do usuário no Supabase (tabela profiles + Auth).</summary>
public sealed class AppUserProfile
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsAdmin { get; set; }
    public DateTime? ValidUntil { get; set; }
}
