using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using LegislativoTimer.Wpf.Models;
using LegislativoTimer.Wpf.Services;

namespace LegislativoTimer.Wpf.ViewModels;

public sealed class UsersViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;
    private readonly SupabaseAuthService? _authService;
    private AuthSession? _session;
    private UserRecord? _selectedUser;
    private string _newUsername = string.Empty;
    private string _newPassword = string.Empty;
    private bool _newUserIsAdmin;
    private string _newExpiration = DateTime.Now.AddYears(1).ToString("yyyy-MM-dd");
    private string _resetPassword = string.Empty;
    private string _statusMessage = string.Empty;
    private bool _isOffline;

    public UsersViewModel(DatabaseService databaseService, SupabaseAuthService? authService = null)
    {
        _databaseService = databaseService;
        _authService = authService;
        Users = new ObservableCollection<UserRecord>();

        RefreshCommand = new RelayCommand(_ => _ = RefreshAsync(), _ => true);
        AddUserCommand = new RelayCommand(_ => AddUser(), _ => true);
        DeleteUserCommand = new RelayCommand(_ => DeleteSelectedUser(), _ => SelectedUser != null);
        ResetPasswordCommand = new RelayCommand(_ => ResetSelectedPassword(), _ => SelectedUser != null);
        BackCommand = new RelayCommand(_ => BackRequested?.Invoke(), _ => true);

        _ = RefreshAsync();
    }

    /// <summary>Define a sessão Auth atual (quando usa Supabase). Chamado ao abrir a tela.</summary>
    public void SetSession(AuthSession? session)
    {
        _session = session;
        _ = RefreshAsync();
    }

    public ObservableCollection<UserRecord> Users { get; }

    public UserRecord? SelectedUser
    {
        get => _selectedUser;
        set
        {
            _selectedUser = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(SelectedUserLabel));
        }
    }

    public string SelectedUserLabel => SelectedUser == null ? "Nenhum usuario selecionado" : $"Selecionado: {SelectedUser.Username}";

    public string NewUsername
    {
        get => _newUsername;
        set { _newUsername = value; RaisePropertyChanged(); }
    }

    public string NewPassword
    {
        get => _newPassword;
        set { _newPassword = value; RaisePropertyChanged(); }
    }

    public bool NewUserIsAdmin
    {
        get => _newUserIsAdmin;
        set { _newUserIsAdmin = value; RaisePropertyChanged(); }
    }

    public string NewExpiration
    {
        get => _newExpiration;
        set { _newExpiration = value; RaisePropertyChanged(); }
    }

    public string ResetPassword
    {
        get => _resetPassword;
        set { _resetPassword = value; RaisePropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set { _statusMessage = value; RaisePropertyChanged(); }
    }

    public bool IsOffline
    {
        get => _isOffline;
        private set { _isOffline = value; RaisePropertyChanged(); }
    }

    public ICommand RefreshCommand { get; }
    public ICommand AddUserCommand { get; }
    public ICommand DeleteUserCommand { get; }
    public ICommand ResetPasswordCommand { get; }
    public ICommand BackCommand { get; }

    public event Action? BackRequested;

    private async Task RefreshAsync()
    {
        Users.Clear();
        if (_session != null && _authService != null && _authService.IsConfigured)
        {
            try
            {
                var list = await _authService.ListProfilesAsync(_session.AccessToken, _session.Profile.TenantId, default).ConfigureAwait(true);
                IsOffline = false;
                foreach (var p in list)
                {
                    Users.Add(new UserRecord
                    {
                        Id = 0,
                        AuthId = p.Id.ToString(),
                        Username = string.IsNullOrWhiteSpace(p.DisplayName) ? p.Email : $"{p.DisplayName} ({p.Email})",
                        IsAdmin = p.IsAdmin,
                        ExpirationDate = p.ValidUntil
                    });
                }
            }
            catch
            {
                IsOffline = true;
                StatusMessage = "Offline. Lista da última sincronização.";
            }
            return;
        }

        var users = _databaseService.ListUsers();
        foreach (var user in users)
        {
            Users.Add(user);
        }
    }

    private async void AddUser()
    {
        if (!DateTime.TryParse(NewExpiration, out var expirationDate))
        {
            StatusMessage = "Data invalida. Use formato yyyy-MM-dd.";
            return;
        }

        if (_session != null && _authService != null)
        {
            if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
            {
                StatusMessage = "E-mail e senha obrigatórios.";
                return;
            }
            StatusMessage = "Criando usuário...";
            var (success, msg) = await _authService.CreateUserViaEdgeFunctionAsync(
                _session.AccessToken,
                NewUsername.Trim(),
                NewPassword,
                NewUsername.Trim(),
                NewUserIsAdmin,
                expirationDate,
                default).ConfigureAwait(true);
            if (success)
            {
                StatusMessage = msg;
                NewUsername = string.Empty;
                NewPassword = string.Empty;
                NewUserIsAdmin = false;
                await RefreshAsync().ConfigureAwait(true);
                return;
            }
            StatusMessage = msg;
            return;
        }

        if (_databaseService.CreateUser(NewUsername, NewPassword, NewUserIsAdmin, expirationDate, out var message))
        {
            StatusMessage = "Usuario criado com sucesso.";
            NewUsername = string.Empty;
            NewPassword = string.Empty;
            NewUserIsAdmin = false;
            await RefreshAsync().ConfigureAwait(true);
            return;
        }

        StatusMessage = message;
    }

    private async void DeleteSelectedUser()
    {
        if (SelectedUser == null)
        {
            StatusMessage = "Selecione um usuario.";
            return;
        }

        if (!string.IsNullOrEmpty(SelectedUser.AuthId) && _session != null && _authService != null && Guid.TryParse(SelectedUser.AuthId, out var userId))
        {
            StatusMessage = "Removendo usuário...";
            var (success, msg) = await _authService.DeleteUserViaEdgeFunctionAsync(_session.AccessToken, userId, default).ConfigureAwait(true);
            if (success)
            {
                StatusMessage = msg;
                SelectedUser = null;
                await RefreshAsync().ConfigureAwait(true);
                return;
            }
            StatusMessage = msg;
            return;
        }

        if (!string.IsNullOrEmpty(SelectedUser.AuthId))
        {
            StatusMessage = "Remover usuário: faça o deploy da Edge Function delete-user no Supabase.";
            return;
        }

        if (_databaseService.DeleteUser(SelectedUser.Id, out var message))
        {
            StatusMessage = "Usuario removido com sucesso.";
            SelectedUser = null;
            await RefreshAsync().ConfigureAwait(true);
            return;
        }

        StatusMessage = message;
    }

    private async void ResetSelectedPassword()
    {
        if (SelectedUser == null)
        {
            StatusMessage = "Selecione um usuario.";
            return;
        }

        if (!string.IsNullOrEmpty(SelectedUser.AuthId) && _session != null && _authService != null && Guid.TryParse(SelectedUser.AuthId, out var resetUserId))
        {
            if (string.IsNullOrWhiteSpace(ResetPassword))
            {
                StatusMessage = "Informe a nova senha.";
                return;
            }
            StatusMessage = "Atualizando senha...";
            var (success, msg) = await _authService.ResetPasswordViaEdgeFunctionAsync(_session.AccessToken, resetUserId, ResetPassword, default).ConfigureAwait(true);
            if (success)
            {
                StatusMessage = msg;
                ResetPassword = string.Empty;
                return;
            }
            StatusMessage = msg;
            return;
        }

        if (!string.IsNullOrEmpty(SelectedUser.AuthId))
        {
            StatusMessage = "Redefinir senha: faça o deploy da Edge Function reset-password no Supabase.";
            return;
        }

        if (_databaseService.UpdateUserPassword(SelectedUser.Id, ResetPassword, out var message))
        {
            StatusMessage = "Senha atualizada com sucesso.";
            ResetPassword = string.Empty;
            await Task.CompletedTask.ConfigureAwait(true);
            return;
        }

        StatusMessage = message;
    }

    /// <summary>Atualiza is_admin e/ou valid_until no Supabase (admin do tenant).</summary>
    public async Task<bool> UpdateProfileAsync(Guid profileId, bool? isAdmin, DateTime? validUntil, string? displayName)
    {
        if (_session == null || _authService == null)
            return false;
        return await _authService.UpdateProfileAsync(_session.AccessToken, profileId, isAdmin, validUntil, displayName, default).ConfigureAwait(true);
    }
}
