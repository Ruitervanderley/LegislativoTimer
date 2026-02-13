using System;
using System.IO;
using System.Media;

namespace LegislativoTimer.Wpf.Services;

public sealed class AudioService
{
    private readonly SoundPlayer _startPlayer;
    private readonly SoundPlayer _endPlayer;

    public AudioService(string startPath, string endPath)
    {
        _startPlayer = CreateLoadedPlayer(startPath);
        _endPlayer = CreateLoadedPlayer(endPath);
    }

    public void PlayStart() => Play(_startPlayer);
    public void PlayEnd() => Play(_endPlayer);

    private static SoundPlayer CreateLoadedPlayer(string path)
    {
        var player = new SoundPlayer();
        try
        {
            if (File.Exists(path))
            {
                player.SoundLocation = path;
                player.Load(); // Carrega na memória; sem isso Play() pode ser interrompido se o player for descartado
            }
        }
        catch (Exception)
        {
            // Arquivo inexistente ou formato não suportado (use WAV PCM); manter silencioso.
        }
        return player;
    }

    private static void Play(SoundPlayer player)
    {
        if (player == null) return;
        try
        {
            player.Play(); // Play() é assíncrono; o player é mantido vivo para o som não ser cortado
        }
        catch (Exception)
        {
            // Arquivo não carregado ou formato inválido; manter silencioso.
        }
    }
}
