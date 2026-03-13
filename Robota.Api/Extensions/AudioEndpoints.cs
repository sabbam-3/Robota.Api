using Robota.Api.Features;

namespace Robota.Api.Extensions;

internal static class AudioEndpoints
{
    public static void MapAudioEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapCreateVoiceEndpoint();
        app.MapCreateTranscriptionEndpoint();
        app.MapCreateVoiceChatEndpoint();
        app.MapCreateTranscriptionChatEndpoint();
    }
}