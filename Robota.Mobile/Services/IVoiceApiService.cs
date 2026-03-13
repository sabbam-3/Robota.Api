using Robota.Shared.Responses;

namespace Robota.Mobile.Services;

public interface IVoiceApiService
{
    Task<ChatResponse?> SendVoiceToChatAsync(byte[] audioData);

    Task<AudioResponse?> SendVoiceChatAsync(byte[] audioData);
}