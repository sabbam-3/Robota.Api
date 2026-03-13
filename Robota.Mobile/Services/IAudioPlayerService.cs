namespace Robota.Mobile.Services;

public interface IAudioPlayerService
{
    Task PlayAudioAsync(byte[] audioData);
    void Stop();
    bool IsPlaying { get; }
}