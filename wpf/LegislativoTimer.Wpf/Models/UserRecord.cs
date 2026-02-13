using System;

namespace LegislativoTimer.Wpf.Models;

public sealed class UserRecord
{
    public int Id { get; init; }
    /// <summary>Quando from Supabase Auth, id do perfil (Guid). Vazio quando from SQLite.</summary>
    public string? AuthId { get; init; }
    public string Username { get; init; } = string.Empty;
    public bool IsAdmin { get; init; }
    public DateTime? ExpirationDate { get; init; }
}
