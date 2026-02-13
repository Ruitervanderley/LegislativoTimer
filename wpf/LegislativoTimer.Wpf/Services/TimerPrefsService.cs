using System;
using System.IO;
using System.Text.Json;

namespace LegislativoTimer.Wpf.Services;

/// <summary>Persiste e carrega preferências do cronômetro (escala, tema, último tempo).</summary>
public static class TimerPrefsService
{
    private static string GetPath()
    {
        var dir = Path.Combine(AppContext.BaseDirectory, "config");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        return Path.Combine(dir, "timer_prefs.json");
    }

    public static TimerPrefs Load()
    {
        try
        {
            var path = GetPath();
            if (!File.Exists(path)) return new TimerPrefs();
            var json = File.ReadAllText(path);
            var prefs = JsonSerializer.Deserialize<TimerPrefs>(json);
            return prefs ?? new TimerPrefs();
        }
        catch
        {
            return new TimerPrefs();
        }
    }

    public static void Save(TimerPrefs prefs)
    {
        try
        {
            var path = GetPath();
            var json = JsonSerializer.Serialize(prefs, new JsonSerializerOptions { WriteIndented = false });
            File.WriteAllText(path, json);
        }
        catch { /* silencioso */ }
    }
}

public sealed class TimerPrefs
{
    public int DurationMinutes { get; set; } = 5;
    public double ElementScale { get; set; } = 1.0;
    public bool IsDarkTheme { get; set; } = true;
}
