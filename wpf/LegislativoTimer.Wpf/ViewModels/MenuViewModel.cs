using System;
using System.Windows.Input;
using System.Windows.Threading;
using LegislativoTimer.Wpf.Services;

namespace LegislativoTimer.Wpf.ViewModels;

public sealed class MenuViewModel : BaseViewModel
{
    private string _welcomeMessage = string.Empty;
    private string _welcomeTitle = string.Empty;
    private string _logoPath = string.Empty;
    private bool _isAdmin;
    private string _currentDateTimeText = string.Empty;
    private string _validityText = "Validade: --";
    private readonly DispatcherTimer _clockTimer;
    private string? _updateCheckUrl;

    public MenuViewModel()
    {
        OpenTimerCommand = new RelayCommand(_ => OpenTimerRequested?.Invoke(), _ => true);
        OpenUsersCommand = new RelayCommand(_ => OpenUsersRequested?.Invoke(), _ => true);
        OpenSettingsCommand = new RelayCommand(_ => OpenSettingsRequested?.Invoke(), _ => true);
        LogoutCommand = new RelayCommand(_ => LogoutRequested?.Invoke(), _ => true);
        CloseAppCommand = new RelayCommand(_ => CloseAppRequested?.Invoke(), _ => true);
        CheckForUpdatesCommand = new RelayCommand(_ => _ = CheckForUpdatesAsync(), _ => true);
        _clockTimer = new DispatcherTimer(DispatcherPriority.Normal) { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => CurrentDateTimeText = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
        _clockTimer.Start();
        CurrentDateTimeText = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
    }

    public string WelcomeMessage
    {
        get => _welcomeMessage;
        set { _welcomeMessage = value; RaisePropertyChanged(); }
    }

    /// <summary>Nome do tenant/cliente (ex.: Câmara Municipal de X) para identidade do app.</summary>
    public string WelcomeTitle
    {
        get => _welcomeTitle;
        set { _welcomeTitle = value ?? string.Empty; RaisePropertyChanged(); }
    }

    public string LogoPath
    {
        get => _logoPath;
        set { _logoPath = value ?? string.Empty; RaisePropertyChanged(); }
    }

    public string CurrentDateTimeText
    {
        get => _currentDateTimeText;
        private set { _currentDateTimeText = value; RaisePropertyChanged(); }
    }

    public string ValidityText
    {
        get => _validityText;
        set { _validityText = value ?? "Validade: --"; RaisePropertyChanged(); }
    }

    /// <summary>True quando o usuário logado é administrador (pode ver Gerenciar usuários e Configurações).</summary>
    public bool IsAdmin
    {
        get => _isAdmin;
        private set { _isAdmin = value; RaisePropertyChanged(); }
    }

    /// <summary>Define o usuário atual e se é admin; chamado após o login.</summary>
    public void SetCurrentUser(string username, bool isAdmin)
    {
        IsAdmin = isAdmin;
    }

    /// <summary>Configura a URL para verificar atualizações (ex.: JSON no Supabase Storage ou GitHub). Chamar após criar o MenuViewModel.</summary>
    public void SetUpdateCheckUrl(string? url) => _updateCheckUrl = url;

    public ICommand OpenTimerCommand { get; }
    public ICommand OpenUsersCommand { get; }
    public ICommand OpenSettingsCommand { get; }
    public ICommand LogoutCommand { get; }
    public ICommand CloseAppCommand { get; }
    public ICommand CheckForUpdatesCommand { get; }

    private async Task CheckForUpdatesAsync()
    {
        if (string.IsNullOrWhiteSpace(_updateCheckUrl)) { CheckForUpdatesResult?.Invoke(false, null, null, null); return; }
        var service = new UpdateCheckService();
        var (hasUpdate, version, downloadUrl, notes) = await service.CheckAsync(_updateCheckUrl).ConfigureAwait(true);
        CheckForUpdatesResult?.Invoke(hasUpdate, version, downloadUrl, notes);
    }

    /// <summary>hasUpdate, latestVersion, downloadUrl, releaseNotes. Disparado após Verificar atualizações.</summary>
    public event Action<bool, string?, string?, string?>? CheckForUpdatesResult;

    public event Action? OpenTimerRequested;
    public event Action? OpenUsersRequested;
    public event Action? OpenSettingsRequested;
    public event Action? LogoutRequested;
    public event Action? CloseAppRequested;
}
