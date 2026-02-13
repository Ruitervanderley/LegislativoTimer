namespace LegislativoTimer.Wpf.ViewModels;

/// <summary>ViewModel exibido durante a verificação inicial de licença.</summary>
public sealed class LoadingViewModel : BaseViewModel
{
    public string Message { get; } = "Verificando licença...";
}
