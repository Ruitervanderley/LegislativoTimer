using System.IO;
using System.Text.Json;
using System.Windows.Input;
using LegislativoTimer.Wpf.Services;

namespace LegislativoTimer.Wpf.ViewModels;

public sealed class LoginViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;
    private readonly SupabaseAuthService? _authService;
    private readonly SessionCacheService? _sessionCache;
    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private string _logoPath = string.Empty;
    private bool _rememberMe;
    private bool _isBusy;
    private static readonly string UserPrefsPath = Path.Combine(AppContext.BaseDirectory, "config", "user_prefs.json");

    public LoginViewModel(DatabaseService databaseService, SupabaseAuthService? authService = null, SessionCacheService? sessionCache = null)
    {
        _databaseService = databaseService;
        _authService = authService;
        _sessionCache = sessionCache;
        LoginCommand = new RelayCommand(_ => _ = LoginAsync(), _ => !IsBusy);
        LoadUserPrefs();
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set { _isBusy = value; RaisePropertyChanged(); }
    }

    private void LoadUserPrefs()
    {
        try
        {
            if (!File.Exists(UserPrefsPath)) return;
            var json = File.ReadAllText(UserPrefsPath);
            var prefs = JsonSerializer.Deserialize<JsonElement>(json);
            if (prefs.TryGetProperty("usuario", out var u)) Username = u.GetString() ?? string.Empty;
            if (prefs.TryGetProperty("senha", out var s)) Password = s.GetString() ?? string.Empty;
            RememberMe = true;
        }
        catch { /* ignore */ }
    }

    private void SaveUserPrefs()
    {
        try
        {
            var dir = Path.GetDirectoryName(UserPrefsPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(new { usuario = Username, senha = Password });
            File.WriteAllText(UserPrefsPath, json);
        }
        catch { /* ignore */ }
    }

    private void ClearUserPrefs()
    {
        try
        {
            if (File.Exists(UserPrefsPath)) File.Delete(UserPrefsPath);
        }
        catch { /* ignore */ }
    }

    public string Username
    {
        get => _username;
        set { _username = value; RaisePropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; RaisePropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set { _errorMessage = value; RaisePropertyChanged(); }
    }

    public string LogoPath
    {
        get => _logoPath;
        set { _logoPath = value ?? string.Empty; RaisePropertyChanged(); }
    }

    public bool RememberMe
    {
        get => _rememberMe;
        set { _rememberMe = value; RaisePropertyChanged(); }
    }

    public ICommand LoginCommand { get; }

    /// <summary>Parâmetros: nome para exibição (email ou usuário), se é admin.</summary>
    public event Action<string, bool>? LoginSucceeded;

    private async Task LoginAsync()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "E-mail e senha obrigatórios.";
            return;
        }

        IsBusy = true;
        try
        {
            if (_authService != null && _authService.IsConfigured && _sessionCache != null)
            {
                // Compatibilidade com sistema antigo: "admin" → admin@camara.org (usuário não vê a mudança)
                var emailParaAuth = Username.Trim();
                if (string.Equals(emailParaAuth, "admin", StringComparison.OrdinalIgnoreCase))
                    emailParaAuth = "admin@camara.org";
                var (session, authError) = await _authService.LoginAsync(emailParaAuth, Password, default).ConfigureAwait(true);
                if (authError != null)
                {
                    ErrorMessage = authError;
                    return;
                }
                if (session != null)
                {
                    if (session.Profile.ValidUntil.HasValue && session.Profile.ValidUntil.Value.Date < DateTime.UtcNow.Date)
                    {
                        ErrorMessage = "Licença do usuário expirada.";
                        return;
                    }
                    _sessionCache.Save(session);
                    ErrorMessage = string.Empty;
                    if (RememberMe) SaveUserPrefs();
                    else ClearUserPrefs();
                    var displayName = string.IsNullOrWhiteSpace(session.Profile.DisplayName) ? session.Profile.Email : session.Profile.DisplayName;
                    LoginSucceeded?.Invoke(displayName, session.Profile.IsAdmin);
                    return;
                }
                ErrorMessage = "E-mail ou senha inválidos.";
                return;
            }

            if (_databaseService.ValidateLogin(Username, Password, out var message))
            {
                ErrorMessage = string.Empty;
                if (RememberMe) SaveUserPrefs();
                else ClearUserPrefs();
                var isAdmin = _databaseService.IsUserAdmin(Username.Trim());
                LoginSucceeded?.Invoke(Username.Trim(), isAdmin);
                return;
            }

            ClearUserPrefs();
            ErrorMessage = message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
