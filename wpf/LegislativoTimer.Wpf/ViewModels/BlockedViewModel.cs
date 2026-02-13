using System.Windows.Input;

namespace LegislativoTimer.Wpf.ViewModels;

/// <summary>ViewModel da tela exibida quando a licença está bloqueada ou o software venceu.</summary>
public sealed class BlockedViewModel : BaseViewModel
{
    public BlockedViewModel(string message, string? title = null, string? footerText = null)
    {
        Message = message;
        Title = title ?? "Acesso não disponível";
        FooterText = footerText ?? "Entre em contato com o fornecedor do software para renovar ou regularizar sua licença.";
        CloseCommand = new RelayCommand(_ => CloseRequested?.Invoke(), _ => true);
    }

    /// <summary>Título da tela (ex.: "Acesso não disponível" ou "Sistema vencido").</summary>
    public string Title { get; }

    public string Message { get; }

    /// <summary>Texto de rodapé (contato / renovação).</summary>
    public string FooterText { get; }

    public ICommand CloseCommand { get; }

    public event Action? CloseRequested;
}
