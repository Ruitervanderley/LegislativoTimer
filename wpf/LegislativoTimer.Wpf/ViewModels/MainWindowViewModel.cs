using System;
using LegislativoTimer.Wpf.Models;
using LegislativoTimer.Wpf.Services;

namespace LegislativoTimer.Wpf.ViewModels;

public sealed class MainWindowViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;
    private readonly SupabaseLicenseService _licenseService;
    private readonly SupabaseAuthService? _authService;
    private readonly SessionCacheService? _sessionCache;
    private readonly LoginViewModel _loginViewModel;
    private readonly MenuViewModel _menuViewModel;
    private readonly TimerViewModel _timerViewModel;
    private readonly UsersViewModel _usersViewModel;
    private readonly ActivationViewModel _activationViewModel;
    private readonly LoadingViewModel _loadingViewModel;
    private readonly DateTime? _softwareExpirationDateUtc;
    private BaseViewModel _currentViewModel;
    private bool _currentUserIsAdmin;
    private AuthSession? _currentSession;

    public MainWindowViewModel(
        DatabaseService databaseService,
        TimerViewModel timerViewModel,
        string logoPath,
        SupabaseLicenseService licenseService,
        SupabaseAuthService? authService = null,
        SessionCacheService? sessionCache = null,
        string? updateCheckUrl = null,
        DateTime? softwareExpirationDateUtc = null)
    {
        _databaseService = databaseService;
        _licenseService = licenseService;
        _authService = authService;
        _sessionCache = sessionCache;
        _loginViewModel = new LoginViewModel(databaseService, authService, sessionCache);
        _menuViewModel = new MenuViewModel();
        _menuViewModel.SetUpdateCheckUrl(updateCheckUrl);
        _timerViewModel = timerViewModel;
        _usersViewModel = new UsersViewModel(databaseService, _authService);
        _activationViewModel = new ActivationViewModel(licenseService);
        _loadingViewModel = new LoadingViewModel();
        _softwareExpirationDateUtc = softwareExpirationDateUtc;

        _loginViewModel.LogoPath = logoPath ?? string.Empty;
        _menuViewModel.LogoPath = logoPath ?? string.Empty;
        _currentViewModel = _loadingViewModel;

        _loginViewModel.LoginSucceeded += OnLoginSucceeded;
        _menuViewModel.OpenTimerRequested += ShowTimer;
        _menuViewModel.OpenUsersRequested += ShowUsers;
        _menuViewModel.OpenSettingsRequested += ShowSettings;
        _menuViewModel.LogoutRequested += Logout;
        _menuViewModel.CloseAppRequested += OnCloseAppRequested;
        _menuViewModel.CheckForUpdatesResult += (has, ver, url, notes) => CheckForUpdatesResult?.Invoke(has, ver, url, notes);
        _timerViewModel.BackRequested += ShowMenu;
        _usersViewModel.BackRequested += ShowMenu;
        _activationViewModel.ActivationSucceeded += OnActivationSucceeded;
    }

    public BaseViewModel CurrentViewModel
    {
        get => _currentViewModel;
        private set { _currentViewModel = value; RaisePropertyChanged(); }
    }

    public event Action<TimerViewModel>? TimerViewReady;
    public event Action? TimerViewHidden;
    public event Action? CloseAppRequested;
    /// <summary>hasUpdate, latestVersion, downloadUrl, releaseNotes. Disparado após Verificar atualizações.</summary>
    public event Action<bool, string?, string?, string?>? CheckForUpdatesResult;

    /// <summary>Verifica a licença e exibe Ativação, Bloqueio ou Login. Chamar uma vez após o Loaded da janela.</summary>
    public async Task InitializeLicenseAsync()
    {
        // Vencimento do software (contrato): se configurado e já passou a data, bloqueia antes de qualquer outra checagem
        if (_softwareExpirationDateUtc.HasValue && DateTime.UtcNow > _softwareExpirationDateUtc.Value)
        {
            var dataExibicao = _softwareExpirationDateUtc.Value.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
            var blocked = new BlockedViewModel(
                $"O período de uso do sistema encerrou em {dataExibicao}. O contrato de prestação de serviços com o fornecedor do software não está mais vigente.",
                title: "Sistema vencido",
                footerText: "Para continuar utilizando o software, entre em contato com o fornecedor para renovação do contrato.");
            blocked.CloseRequested += OnCloseAppRequested;
            CurrentViewModel = blocked;
            return;
        }

        var cached = _licenseService.LoadCachedLicense();

        if (cached == null)
        {
            CurrentViewModel = _activationViewModel;
            return;
        }

        if (!_licenseService.IsConfigured)
        {
            // Sem config Supabase: aceita cache (modo offline/desenvolvimento)
            CurrentViewModel = _loginViewModel;
            return;
        }

        var (valid, message) = await _licenseService.RevalidateAsync().ConfigureAwait(true);
        if (!valid)
        {
            var blocked = new BlockedViewModel(message ?? "Licença inválida ou expirada.");
            blocked.CloseRequested += OnCloseAppRequested;
            CurrentViewModel = blocked;
            return;
        }

        ApplyTenantToUi(cached);
        if (await TryRestoreSessionAsync().ConfigureAwait(true))
            return;
        CurrentViewModel = _loginViewModel;
    }

    private void OnActivationSucceeded(Models.LicenseInfo info)
    {
        ApplyTenantToUi(info);
        CurrentViewModel = _loginViewModel;
    }

    private void ApplyTenantToUi(Models.LicenseInfo info)
    {
        if (!string.IsNullOrWhiteSpace(info.TenantName))
            _menuViewModel.WelcomeTitle = info.TenantName;
        // Logo remoto (info.LogoUrl) pode ser usado no futuro para sobrescrever o logo local
    }

    private void OnLoginSucceeded(string displayName, bool isAdmin)
    {
        _currentUserIsAdmin = isAdmin;
        _currentSession = _sessionCache?.Load();
        _menuViewModel.SetCurrentUser(displayName, isAdmin);
        _menuViewModel.WelcomeMessage = $"Bem-vindo, {displayName}";
        _menuViewModel.ValidityText = _currentSession?.Profile != null && _currentSession.Profile.ValidUntil.HasValue
            ? $"Validade: {_currentSession.Profile.ValidUntil:dd/MM/yyyy}"
            : _databaseService.GetUserExpirationDisplay(displayName);
        if (string.IsNullOrEmpty(_menuViewModel.ValidityText) || _menuViewModel.ValidityText == "Validade: --")
            _menuViewModel.ValidityText = "Validade: Sem restrição";
        ShowMenu();
    }

    /// <summary>Tenta restaurar sessão do cache ou refresh. Retorna true se entrou no menu.</summary>
    private async Task<bool> TryRestoreSessionAsync()
    {
        if (_sessionCache == null || _authService == null || !_authService.IsConfigured)
            return false;

        var cached = _sessionCache.Load();
        if (SessionCacheService.IsOfflineValid(cached))
        {
            _currentSession = cached;
            _currentUserIsAdmin = cached!.Profile.IsAdmin;
            var name = string.IsNullOrWhiteSpace(cached.Profile.DisplayName) ? cached.Profile.Email : cached.Profile.DisplayName;
            _menuViewModel.SetCurrentUser(name, cached.Profile.IsAdmin);
            _menuViewModel.WelcomeMessage = $"Bem-vindo, {name}";
            _menuViewModel.ValidityText = cached.Profile.ValidUntil.HasValue ? $"Validade: {cached.Profile.ValidUntil:dd/MM/yyyy}" : "Validade: Sem restrição";
            CurrentViewModel = _menuViewModel;
            return true;
        }

        if (cached?.RefreshToken != null)
        {
            var refreshed = await _authService.RefreshAsync(cached.RefreshToken, default).ConfigureAwait(true);
            if (refreshed != null)
            {
                _sessionCache.Save(refreshed);
                _currentSession = refreshed;
                _currentUserIsAdmin = refreshed.Profile.IsAdmin;
                var name = string.IsNullOrWhiteSpace(refreshed.Profile.DisplayName) ? refreshed.Profile.Email : refreshed.Profile.DisplayName;
                _menuViewModel.SetCurrentUser(name, refreshed.Profile.IsAdmin);
                _menuViewModel.WelcomeMessage = $"Bem-vindo, {name}";
                _menuViewModel.ValidityText = refreshed.Profile.ValidUntil.HasValue ? $"Validade: {refreshed.Profile.ValidUntil:dd/MM/yyyy}" : "Validade: Sem restrição";
                CurrentViewModel = _menuViewModel;
                return true;
            }
        }

        return false;
    }

    private void ShowMenu()
    {
        _timerViewModel.SavePrefs();
        TimerViewHidden?.Invoke();
        CurrentViewModel = _menuViewModel;
    }

    private void ShowTimer()
    {
        CurrentViewModel = _timerViewModel;
        TimerViewReady?.Invoke(_timerViewModel);
    }

    private void ShowUsers()
    {
        if (!_currentUserIsAdmin)
            return;
        _usersViewModel.SetSession(_currentSession);
        TimerViewHidden?.Invoke();
        CurrentViewModel = _usersViewModel;
    }

    private void ShowSettings()
    {
        if (!_currentUserIsAdmin)
            return;
        System.Windows.MessageBox.Show(
            "Configurações (tema padrão, tempo padrão, sons) estarão disponíveis em uma próxima versão.",
            "Configurações",
            System.Windows.MessageBoxButton.OK,
            System.Windows.MessageBoxImage.Information);
    }

    private void Logout()
    {
        _currentSession = null;
        _sessionCache?.Clear();
        TimerViewHidden?.Invoke();
        CurrentViewModel = _loginViewModel;
    }

    private void OnCloseAppRequested()
    {
        CloseAppRequested?.Invoke();
    }

    /// <summary>Trata a tecla ESC: volta uma tela ou fecha o app na tela de login/ativação/bloqueio.</summary>
    public void HandleEscape()
    {
        if (_currentViewModel == _timerViewModel)
        {
            ShowMenu();
            return;
        }
        if (_currentViewModel == _menuViewModel)
        {
            Logout();
            return;
        }
        if (_currentViewModel == _loginViewModel ||
            _currentViewModel == _activationViewModel ||
            _currentViewModel is BlockedViewModel)
            CloseAppRequested?.Invoke();
    }
}
