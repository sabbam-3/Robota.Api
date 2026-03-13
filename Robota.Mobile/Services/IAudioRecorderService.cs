namespace Robota.Mobile.Services;

public interface IAudioRecorderService
{
    bool IsRecording { get; }
    Task<bool> StartRecordingAsync();
    Task<byte[]?> StopRecordingAsync();
    Task<bool> RequestPermissionsAsync();
}