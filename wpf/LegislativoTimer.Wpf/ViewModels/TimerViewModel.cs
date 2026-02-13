using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using LegislativoTimer.Wpf.Services;
using System.Windows.Media;
using MediaBrush = System.Windows.Media.Brush;
using MediaColor = System.Windows.Media.Color;
using MediaSolidColorBrush = System.Windows.Media.SolidColorBrush;
using MediaLinearGradientBrush = System.Windows.Media.LinearGradientBrush;
using MediaGradientStop = System.Windows.Media.GradientStop;
using MediaGradientStopCollection = System.Windows.Media.GradientStopCollection;

namespace LegislativoTimer.Wpf.ViewModels;

public sealed class TimerViewModel : BaseViewModel
{
    private readonly TimerService _timerService;
    private readonly AudioService _audioService;
    private readonly DispatcherTimer _clockTimer;

    private double _progress;
    private string _remainingText = "05:00";
    private int _durationMinutes = 5;
    private string _statusText = "Pronto";
    private bool _isDarkTheme = true;
    private bool _isMinimalMode;
    private string _currentDateTimeText = string.Empty;
    private MediaBrush _accentBrush = new MediaSolidColorBrush(MediaColor.FromRgb(46, 204, 113));
    private MediaBrush _backgroundStartBrush = new MediaSolidColorBrush(MediaColor.FromRgb(16, 24, 32));
    private MediaBrush _backgroundEndBrush = new MediaSolidColorBrush(MediaColor.FromRgb(26, 41, 56));
    private MediaBrush _cardBackgroundBrush = new MediaSolidColorBrush(MediaColor.FromRgb(247, 250, 252));
    private MediaBrush _cardBorderBrush = new MediaSolidColorBrush(MediaColor.FromRgb(209, 217, 224));
    private MediaBrush _primaryTextBrush = new MediaSolidColorBrush(MediaColor.FromRgb(23, 35, 47));
    private MediaBrush _secondaryTextBrush = new MediaSolidColorBrush(MediaColor.FromRgb(74, 85, 104));
    private readonly string _logoPath;
    private double _elementScale = 1.0;
    private bool _inLast30Seconds;
    private MediaBrush _progressBarBrush = CreateProgressGradient();
    private MediaBrush _overlayGradientBrush = CreateOverlayGradient(isDark: true);

    public TimerViewModel(TimerService timerService, AudioService audioService, string logoPath)
    {
        _timerService = timerService;
        _audioService = audioService;
        _logoPath = logoPath;

        _timerService.Tick += OnTick;

        StartCommand = new RelayCommand(_ => Start(), _ => true);
        PauseCommand = new RelayCommand(_ => Pause(), _ => _timerService.IsRunning);
        ResetCommand = new RelayCommand(_ => Reset(), _ => true);
        StopCommand = new RelayCommand(_ => Stop(), _ => true);
        BackCommand = new RelayCommand(_ => BackRequested?.Invoke(), _ => true);
        SetPresetMinutesCommand = new RelayCommand(param => SetPresetMinutes(param), _ => true);
        ToggleThemeCommand = new RelayCommand(_ => ToggleTheme(), _ => true);
        ShowShortcutsCommand = new RelayCommand(_ => ShowShortcuts(), _ => true);
        ConfigureTimeCommand = new RelayCommand(_ => ConfigureTimeHint(), _ => true);
        ToggleMinimalModeCommand = new RelayCommand(_ => ToggleMinimalMode(), _ => true);

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (_, _) => CurrentDateTimeText = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");
        _clockTimer.Start();
        CurrentDateTimeText = DateTime.Now.ToString("dd/MM/yyyy - HH:mm:ss");

        LoadPrefs();
        ApplyTheme();
    }

    /// <summary>Carrega preferências salvas (escala, tema, último tempo).</summary>
    private void LoadPrefs()
    {
        var prefs = TimerPrefsService.Load();
        _durationMinutes = Math.Clamp(prefs.DurationMinutes, 1, 180);
        _timerService.Duration = TimeSpan.FromMinutes(_durationMinutes);
        _elementScale = Math.Clamp(prefs.ElementScale, 0.5, 1.5);
        _isDarkTheme = prefs.IsDarkTheme;
        RemainingText = $"{_durationMinutes:00}:00";
        Progress = 0;
        RaisePropertyChanged(nameof(DurationMinutes));
        RaisePropertyChanged(nameof(ElementScale));
    }

    /// <summary>Salva preferências (chamado ao sair do cronômetro ou fechar o app).</summary>
    public void SavePrefs()
    {
        TimerPrefsService.Save(new TimerPrefs
        {
            DurationMinutes = _durationMinutes,
            ElementScale = _elementScale,
            IsDarkTheme = _isDarkTheme
        });
    }

    public MediaBrush OverlayGradientBrush
    {
        get => _overlayGradientBrush;
        private set { _overlayGradientBrush = value; RaisePropertyChanged(); }
    }

    public event Action? BackRequested;

    public ICommand StartCommand { get; }
    public ICommand PauseCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand BackCommand { get; }
    public ICommand SetPresetMinutesCommand { get; }
    public ICommand ToggleThemeCommand { get; }
    public ICommand ShowShortcutsCommand { get; }
    public ICommand ConfigureTimeCommand { get; }
    public ICommand ToggleMinimalModeCommand { get; }

    public double Progress
    {
        get => _progress;
        private set { _progress = value; RaisePropertyChanged(); }
    }

    public string RemainingText
    {
        get => _remainingText;
        private set { _remainingText = value; RaisePropertyChanged(); }
    }

    public int DurationMinutes
    {
        get => _durationMinutes;
        set
        {
            if (value < 1) value = 1;
            if (value > 180) value = 180;
            _durationMinutes = value;
            _timerService.Duration = TimeSpan.FromMinutes(_durationMinutes);
            Reset();
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(SpeechTimeText));
        }
    }

    public string SpeechTimeText => $"Tempo de fala: {DurationMinutes} minutos";
    public string LogoPath => _logoPath;

    /// <summary>Escala dos elementos (0.5 a 1.5) - slider "Tamanho dos elementos".</summary>
    public double ElementScale
    {
        get => _elementScale;
        set
        {
            var v = Math.Clamp(value, 0.5, 1.5);
            if (Math.Abs(_elementScale - v) < 0.01) return;
            _elementScale = v;
            RaisePropertyChanged();
        }
    }

    /// <summary>True nos últimos 30 segundos da contagem (aviso visual).</summary>
    public bool InLast30Seconds
    {
        get => _inLast30Seconds;
        private set { if (_inLast30Seconds == value) return; _inLast30Seconds = value; RaisePropertyChanged(); }
    }

    public string StatusText
    {
        get => _statusText;
        private set { _statusText = value; RaisePropertyChanged(); }
    }

    public string CurrentDateTimeText
    {
        get => _currentDateTimeText;
        private set { _currentDateTimeText = value; RaisePropertyChanged(); }
    }

    public bool IsMinimalMode
    {
        get => _isMinimalMode;
        private set
        {
            _isMinimalMode = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(FullChromeVisibility));
            RaisePropertyChanged(nameof(MinimalExitVisibility));
        }
    }

    public Visibility FullChromeVisibility => IsMinimalMode ? Visibility.Collapsed : Visibility.Visible;
    public Visibility MinimalExitVisibility => IsMinimalMode ? Visibility.Visible : Visibility.Collapsed;

    public MediaBrush AccentBrush
    {
        get => _accentBrush;
        private set { _accentBrush = value; RaisePropertyChanged(); }
    }

    public MediaBrush BackgroundStartBrush
    {
        get => _backgroundStartBrush;
        private set { _backgroundStartBrush = value; RaisePropertyChanged(); }
    }

    public MediaBrush BackgroundEndBrush
    {
        get => _backgroundEndBrush;
        private set { _backgroundEndBrush = value; RaisePropertyChanged(); }
    }

    public MediaBrush CardBackgroundBrush
    {
        get => _cardBackgroundBrush;
        private set { _cardBackgroundBrush = value; RaisePropertyChanged(); }
    }

    public MediaBrush CardBorderBrush
    {
        get => _cardBorderBrush;
        private set { _cardBorderBrush = value; RaisePropertyChanged(); }
    }

    public MediaBrush PrimaryTextBrush
    {
        get => _primaryTextBrush;
        private set { _primaryTextBrush = value; RaisePropertyChanged(); }
    }

    public MediaBrush SecondaryTextBrush
    {
        get => _secondaryTextBrush;
        private set { _secondaryTextBrush = value; RaisePropertyChanged(); }
    }

    /// <summary>Gradiente verde -> amarelo -> vermelho para a barra de progresso.</summary>
    public MediaBrush ProgressBarBrush => _progressBarBrush;

    private static MediaBrush CreateProgressGradient()
    {
        var stops = new MediaGradientStopCollection
        {
            new MediaGradientStop(MediaColor.FromRgb(46, 204, 113), 0.0),
            new MediaGradientStop(MediaColor.FromRgb(243, 156, 18), 0.5),
            new MediaGradientStop(MediaColor.FromRgb(231, 76, 60), 1.0)
        };
        return new MediaLinearGradientBrush(stops, new System.Windows.Point(0, 0), new System.Windows.Point(1, 0));
    }

    private void Start()
    {
        _timerService.Duration = TimeSpan.FromMinutes(DurationMinutes);
        _timerService.Start();
        _audioService.PlayStart(); // Som de início ao iniciar o cronômetro
        StatusText = "Em andamento";
        SetAccentByState(TimerState.Running);
    }

    private void Pause()
    {
        _timerService.Pause();
        StatusText = "Pausado";
        SetAccentByState(TimerState.Paused);
    }

    private void Reset()
    {
        _timerService.Stop();
        _timerService.Duration = TimeSpan.FromMinutes(DurationMinutes);
        RemainingText = $"{DurationMinutes:00}:00";
        Progress = 0;
        InLast30Seconds = false;
        StatusText = "Pronto";
        SetAccentByState(TimerState.Ready);
    }

    private void Stop() => StopInternal(playSound: true);

    private void StopInternal(bool playSound)
    {
        _timerService.Stop();
        InLast30Seconds = false;
        StatusText = "Parado";
        SetAccentByState(TimerState.Stopped);
        if (playSound)
            _audioService.PlayEnd(); // Som de término ao clicar em Parar
    }

    private void OnTick(object? sender, TimeSpan remaining)
    {
        // Ao terminar o tempo, toca som de término e para o cronômetro
        if (remaining <= TimeSpan.Zero && _timerService.IsRunning)
        {
            _audioService.PlayEnd(); // Som de término ao finalizar a contagem
            StopInternal(playSound: false);
        }

        var total = _timerService.Duration.TotalSeconds;
        var left = remaining.TotalSeconds;
        var progress = total <= 0 ? 0 : (total - left) / total;

        RemainingText = $"{(int)remaining.TotalMinutes:00}:{remaining.Seconds:00}";
        Progress = progress;
        InLast30Seconds = remaining.TotalSeconds > 0 && remaining.TotalSeconds <= 30;

        if (_timerService.IsRunning)
        {
            SetAccentByState(TimerState.Running, progress);
        }
    }

    private enum TimerState { Ready, Running, Paused, Stopped }

    private void SetAccentByState(TimerState state, double progress = 0)
    {
        MediaColor color = state switch
        {
            TimerState.Ready => MediaColor.FromRgb(46, 204, 113),
            TimerState.Running => progress < 0.5 ? MediaColor.FromRgb(46, 204, 113)
                : progress < 0.75 ? MediaColor.FromRgb(243, 156, 18)
                : MediaColor.FromRgb(231, 76, 60),
            TimerState.Paused => MediaColor.FromRgb(243, 156, 18),
            TimerState.Stopped => MediaColor.FromRgb(231, 76, 60),
            _ => MediaColor.FromRgb(46, 204, 113)
        };
        AccentBrush = new MediaSolidColorBrush(color);
    }

    private void SetPresetMinutes(object? param)
    {
        if (param == null) return;
        if (int.TryParse(param.ToString(), out var minutes))
        {
            DurationMinutes = minutes;
        }
    }

    private void ToggleTheme()
    {
        _isDarkTheme = !_isDarkTheme;
        ApplyTheme();
        StatusText = _isDarkTheme ? "Tema escuro" : "Tema claro";
    }

    private void ShowShortcuts()
    {
        StatusText = "Atalhos: Enter iniciar, Space pausar, R reset, P parar.";
    }

    private void ConfigureTimeHint()
    {
        StatusText = "Use o campo de minutos ou os botoes 1, 3, 5 e 10.";
    }

    private void ToggleMinimalMode()
    {
        IsMinimalMode = !IsMinimalMode;
        StatusText = IsMinimalMode ? "Modo minimalista ativado" : "Modo minimalista desativado";
    }

    private void ApplyTheme()
    {
        if (_isDarkTheme)
        {
            BackgroundStartBrush = new MediaSolidColorBrush(MediaColor.FromRgb(16, 24, 32));
            BackgroundEndBrush = new MediaSolidColorBrush(MediaColor.FromRgb(26, 41, 56));
            CardBackgroundBrush = new MediaSolidColorBrush(MediaColor.FromRgb(31, 41, 55));
            CardBorderBrush = new MediaSolidColorBrush(MediaColor.FromRgb(71, 85, 105));
            PrimaryTextBrush = new MediaSolidColorBrush(MediaColor.FromRgb(241, 245, 249));
            SecondaryTextBrush = new MediaSolidColorBrush(MediaColor.FromRgb(148, 163, 184));
            OverlayGradientBrush = CreateOverlayGradient(isDark: true);
            return;
        }

        BackgroundStartBrush = new MediaSolidColorBrush(MediaColor.FromRgb(245, 247, 250));
        BackgroundEndBrush = new MediaSolidColorBrush(MediaColor.FromRgb(226, 232, 240));
        CardBackgroundBrush = new MediaSolidColorBrush(MediaColor.FromRgb(247, 250, 252));
        CardBorderBrush = new MediaSolidColorBrush(MediaColor.FromRgb(209, 217, 224));
        PrimaryTextBrush = new MediaSolidColorBrush(MediaColor.FromRgb(23, 35, 47));
        SecondaryTextBrush = new MediaSolidColorBrush(MediaColor.FromRgb(74, 85, 104));
        OverlayGradientBrush = CreateOverlayGradient(isDark: false);
    }

    private static MediaBrush CreateOverlayGradient(bool isDark)
    {
        var brush = new RadialGradientBrush
        {
            GradientOrigin = new System.Windows.Point(0.5, 0.35),
            Center = new System.Windows.Point(0.5, 0.35),
            RadiusX = 1,
            RadiusY = 1
        };
        if (isDark)
        {
            brush.GradientStops.Add(new GradientStop(MediaColor.FromArgb(0x32, 0xF0, 0xF2, 0xF5), 0));
            brush.GradientStops.Add(new GradientStop(MediaColor.FromArgb(0x12, 0xE2, 0xE8, 0xF0), 0.5));
            brush.GradientStops.Add(new GradientStop(MediaColor.FromArgb(0, 0, 0, 0), 1));
        }
        else
        {
            brush.GradientStops.Add(new GradientStop(MediaColor.FromArgb(0x28, 0xFF, 0xFF, 0xFF), 0));
            brush.GradientStops.Add(new GradientStop(MediaColor.FromArgb(0x10, 0xE8, 0xEC, 0xF0), 0.5));
            brush.GradientStops.Add(new GradientStop(MediaColor.FromArgb(0, 0, 0, 0), 1));
        }
        brush.Freeze();
        return brush;
    }
}
