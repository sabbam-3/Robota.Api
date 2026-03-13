using Robota.Api.Abstractions;
using Robota.Shared.Constants;

namespace Robota.Api.Features;

public static class CreateVoiceChat
{
    public static void MapCreateVoiceChatEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost(Endpoints.CreateVoiceChat, async (
            IFormFile request,
            IArtificalAssistentService assistentService,
            CancellationToken cancellationToken) =>
        {
            var transcriptionStream = request.OpenReadStream();
            var transcription = await assistentService.TranscribeAsync(transcriptionStream, cancellationToken);
            var response = await assistentService.ChatAsync(transcription.Text, cancellationToken);
            var audioResponse = await assistentService.SynthesizeAsync(response, cancellationToken);

            return audioResponse;
        })
        .DisableAntiforgery();
    }
}