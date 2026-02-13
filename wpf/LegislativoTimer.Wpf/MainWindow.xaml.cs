using System;
using System.Diagnostics;
using System.Windows;
using LegislativoTimer.Wpf.Services;
using LegislativoTimer.Wpf.ViewModels;

namespace LegislativoTimer.Wpf;

public partial class MainWindow : Window
{
    private readonly TimerService _timerService;
    private readonly AudioService _audioService;
    private readonly TimerViewModel _timerViewModel;
    private readonly DatabaseService _databaseService;
    private readonly SupabaseLicenseService _licenseService;
    private MirrorWindow? _mirrorWindow;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += OnLoaded;

        var baseDir = AppContext.BaseDirectory;
        var startPath = System.IO.Path.Combine(baseDir, "assets", "start_sound.wav");
        var endPath = System.IO.Path.Combine(baseDir, "assets", "end_sound.wav");
        var logoPath = System.IO.Path.Combine(baseDir, "assets", "logo.png");
        var dbPath = System.IO.Path.Combine(baseDir, "database.db");

        _timerService = new TimerService();
        _audioService = new AudioService(startPath, endPath);
        _timerViewModel = new TimerViewModel(_timerService, _audioService, logoPath);
        _databaseService = new DatabaseService(dbPath);

        var supabaseConfig = SupabaseConfig.Load();
        _licenseService = new SupabaseLicenseService(
            supabaseConfig.SupabaseUrl,
            supabaseConfig.SupabaseAnonKey,
            offlineGracePeriod: TimeSpan.FromDays(7));

        var authService = supabaseConfig.SupabaseUrl.Length > 0 && supabaseConfig.SupabaseAnonKey.Length > 0
            ? new SupabaseAuthService(supabaseConfig.SupabaseUrl, supabaseConfig.SupabaseAnonKey)
            : null;
        var sessionCache = new SessionCacheService();

        var mainVm = new MainWindowViewModel(_databaseService, _timerViewModel, logoPath, _licenseService, authService, sessionCache, supabaseConfig.UpdateCheckUrl, supabaseConfig.GetSoftwareExpirationDateUtc());
        mainVm.TimerViewReady += OpenMirrorIfAvailable;
        mainVm.TimerViewHidden += CloseMirrorIfOpen;
        mainVm.CloseAppRequested += () => Close();
        mainVm.CheckForUpdatesResult += OnCheckForUpdatesResult;
        DataContext = mainVm;
    }

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != System.Windows.Input.Key.Escape) return;
        if (DataContext is MainWindowViewModel vm)
        {
            vm.HandleEscape();
            e.Handled = true;
        }
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            var screen = System.Windows.Forms.Screen.PrimaryScreen;
            if (screen != null)
            {
                Left = screen.Bounds.Left;
                Top = screen.Bounds.Top;
                Width = screen.Bounds.Width;
                Height = screen.Bounds.Height;
                WindowState = WindowState.Maximized;
            }
        }
        catch { /* fallback */ }

        if (DataContext is MainWindowViewModel mainVm)
            await mainVm.InitializeLicenseAsync().ConfigureAwait(true);
    }

    protected override void OnClosed(EventArgs e)
    {
        _timerViewModel.SavePrefs();
        _mirrorWindow?.Close();
        base.OnClosed(e);
    }

    private void OpenMirrorIfAvailable(TimerViewModel timerViewModel)
    {
        var screens = System.Windows.Forms.Screen.AllScreens;
        if (screens.Length < 2) return;
        if (_mirrorWindow != null) return;

        var target = screens[1];
        _mirrorWindow = new MirrorWindow(timerViewModel)
        {
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = target.Bounds.Left,
            Top = target.Bounds.Top,
            Width = target.Bounds.Width,
            Height = target.Bounds.Height
        };

        _mirrorWindow.Show();
    }

    private void CloseMirrorIfOpen()
    {
        if (_mirrorWindow == null) return;
        _mirrorWindow.Close();
        _mirrorWindow = null;
    }

    private void OnCheckForUpdatesResult(bool hasUpdate, string? version, string? downloadUrl, string? releaseNotes)
    {
        if (hasUpdate && !string.IsNullOrEmpty(version))
        {
            var msg = $"Nova versão {version} disponível.";
            if (!string.IsNullOrWhiteSpace(releaseNotes))
                msg += "\n\n" + releaseNotes.Trim();
            msg += "\n\nDeseja abrir o link para baixar?";
            var result = System.Windows.MessageBox.Show(msg, "Atualização disponível", MessageBoxButton.YesNo, MessageBoxImage.Information);
            if (result == MessageBoxResult.Yes && !string.IsNullOrWhiteSpace(downloadUrl))
            {
                try { Process.Start(new ProcessStartInfo(downloadUrl) { UseShellExecute = true }); } catch { /* ignore */ }
            }
        }
        else
        {
            System.Windows.MessageBox.Show("Você já está com a versão mais recente.", "Atualização", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
