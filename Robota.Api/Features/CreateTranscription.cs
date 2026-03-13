using Robota.Api.Abstractions;
using Robota.Shared.Constants;

namespace Robota.Api.Features;

public static class CreateTranscription
{
    public static void MapCreateTranscriptionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost(Endpoints.CreateTranscription, async (
            IFormFile request,
            IArtificalAssistentService assistentService,
            CancellationToken cancellationToken) =>
        {
            var audioStream = request.OpenReadStream();
            var transcription = await assistentService.TranscribeAsync(audioStream, cancellationToken);

            return Results.Ok(transcription);
        })
        .DisableAntiforgery();
    }
}