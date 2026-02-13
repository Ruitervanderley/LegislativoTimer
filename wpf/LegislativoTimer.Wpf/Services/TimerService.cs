using System;
using System.Diagnostics;
using System.Windows.Threading;

namespace LegislativoTimer.Wpf.Services;

/// <summary>
/// Timer de alta precisao usando Stopwatch; o DispatcherTimer apenas dispara o evento Tick.
/// </summary>
public sealed class TimerService : IDisposable
{
    private readonly Stopwatch _stopwatch = new();
    private readonly DispatcherTimer _dispatcherTimer;
    private TimeSpan _duration = TimeSpan.FromMinutes(5);

    public event EventHandler<TimeSpan>? Tick;

    public bool IsRunning => _stopwatch.IsRunning;
    public bool IsPaused { get; private set; }
    public TimeSpan Duration
    {
        get => _duration;
        set => _duration = value < TimeSpan.Zero ? TimeSpan.Zero : value;
    }

    public TimerService()
    {
        _dispatcherTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };
        _dispatcherTimer.Tick += OnDispatcherTick;
    }

    public TimeSpan Remaining
    {
        get
        {
            var elapsed = _stopwatch.Elapsed;
            var remaining = _duration - elapsed;
            return remaining < TimeSpan.Zero ? TimeSpan.Zero : remaining;
        }
    }

    public void Start()
    {
        if (Remaining == TimeSpan.Zero)
            Reset();

        _stopwatch.Start();
        IsPaused = false;
        _dispatcherTimer.Start();
    }

    public void Pause()
    {
        if (!_stopwatch.IsRunning) return;
        _stopwatch.Stop();
        _dispatcherTimer.Stop();
        IsPaused = true;
    }

    public void Stop()
    {
        _stopwatch.Reset();
        IsPaused = false;
        _dispatcherTimer.Stop();
        Tick?.Invoke(this, Remaining);
    }

    public void Reset()
    {
        _stopwatch.Reset();
        IsPaused = false;
        Tick?.Invoke(this, Remaining);
    }

    public void Dispose()
    {
        _dispatcherTimer.Stop();
        _dispatcherTimer.Tick -= OnDispatcherTick;
    }

    private void OnDispatcherTick(object? sender, EventArgs e) => Tick?.Invoke(this, Remaining);
}
