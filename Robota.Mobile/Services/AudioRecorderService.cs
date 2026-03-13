using Plugin.Maui.Audio;

namespace Robota.Mobile.Services;

internal class AudioRecorderService(IAudioManager audioManager) : IAudioRecorderService
{
    private IAudioRecorder? _audioRecorder;

    public bool IsRecording => _audioRecorder?.IsRecording ?? false;

    public async Task<bool> RequestPermissionsAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Microphone>();

        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Microphone>();
        }

        return status == PermissionStatus.Granted;
    }

    public async Task<bool> StartRecordingAsync()
    {
        if (IsRecording)
        {
            return false;
        }

        //var hasPermission = await RequestPermissionsAsync();
        //if (!hasPermission)
        //    return false;

        _audioRecorder = audioManager.CreateRecorder();
        await _audioRecorder.StartAsync();

        return true;
    }

    public async Task<byte[]?> StopRecordingAsync()
    {
        if (_audioRecorder == null || !IsRecording)
            return null;

        var recording = await _audioRecorder.StopAsync();

        using var stream = recording.GetAudioStream();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream);

        return memoryStream.ToArray();
    }
}