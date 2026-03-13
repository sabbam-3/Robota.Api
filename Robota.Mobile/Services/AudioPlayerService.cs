using Plugin.Maui.Audio;

namespace Robota.Mobile.Services;

public class AudioPlayerService : IAudioPlayerService
{
    private readonly IAudioManager _audioManager;
    private IAudioPlayer? _audioPlayer;

    public bool IsPlaying => _audioPlayer?.IsPlaying ?? false;

    public AudioPlayerService(IAudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    public async Task PlayAudioAsync(byte[] audioData)
    {
        try
        {
            // Stop any existing playback
            Stop();

            // Create memory stream from audio bytes
            var stream = new MemoryStream(audioData);

            _audioPlayer = _audioManager.CreatePlayer(stream);
            _audioPlayer.Play();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Playback error: {ex.Message}");
        }
    }

    public void Stop()
    {
        if (_audioPlayer != null)
        {
            _audioPlayer.Stop();
            _audioPlayer.Dispose();
            _audioPlayer = null;
        }
    }
}