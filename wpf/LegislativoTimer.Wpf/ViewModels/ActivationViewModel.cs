using System.Windows.Input;
using LegislativoTimer.Wpf.Services;

namespace LegislativoTimer.Wpf.ViewModels;

public sealed class ActivationViewModel : BaseViewModel
{
    private readonly SupabaseLicenseService _licenseService;
    private string _licenseKey = "";
    private string _errorMessage = "";
    private string _statusMessage = "";
    private bool _isBusy;

    public ActivationViewModel(SupabaseLicenseService licenseService)
    {
        _licenseService = licenseService;
        ActivateCommand = new RelayCommand(_ => _ = ActivateAsync(), _ => !IsBusy && !string.IsNullOrWhiteSpace(LicenseKey));
    }

    public string LicenseKey
    {
        get => _licenseKey;
        set { _licenseKey = value ?? ""; RaisePropertyChanged(); RaisePropertyChanged(nameof(CanActivate)); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set { _errorMessage = value; RaisePropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set { _statusMessage = value; RaisePropertyChanged(); }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set { _isBusy = value; RaisePropertyChanged(); }
    }

    public bool CanActivate => !IsBusy && !string.IsNullOrWhiteSpace(LicenseKey);

    public ICommand ActivateCommand { get; }

    public event Action<Models.LicenseInfo>? ActivationSucceeded;

    private async Task ActivateAsync()
    {
        if (!_licenseService.IsConfigured)
        {
            ErrorMessage = "Serviço de licença não configurado. Adicione config/supabase.json.";
            return;
        }

        ErrorMessage = "";
        StatusMessage = "Validando...";
        IsBusy = true;
        try
        {
            var info = await _licenseService.ValidateAsync(LicenseKey.Trim()).ConfigureAwait(true);
            if (info == null)
            {
                ErrorMessage = "Chave inválida ou não encontrada.";
                StatusMessage = "";
                return;
            }
            if (!info.IsActive)
            {
                ErrorMessage = "Contrato encerrado. Entre em contato com o fornecedor.";
                StatusMessage = "";
                return;
            }
            if (info.ValidUntil.HasValue && info.ValidUntil.Value.Date < DateTime.UtcNow.Date)
            {
                ErrorMessage = "Licença expirada. Entre em contato com o fornecedor.";
                StatusMessage = "";
                return;
            }

            _licenseService.SaveCachedLicense(info);
            StatusMessage = "Ativado com sucesso.";
            ErrorMessage = "";
            ActivationSucceeded?.Invoke(info);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Erro ao validar. Tente novamente.";
            StatusMessage = "";
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
