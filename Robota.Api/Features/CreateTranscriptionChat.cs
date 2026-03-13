using Robota.Api.Abstractions;
using Robota.Shared.Constants;
using Robota.Shared.Responses;

namespace Robota.Api.Features;

public static class CreateTranscriptionChat
{
    public static void MapCreateTranscriptionChatEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost(Endpoints.CreateTranscriptionChat, async (
            IFormFile request,
            IArtificalAssistentService assistentService) =>
        {
            var aufioFile = request.OpenReadStream();
            var transcription = await assistentService.TranscribeAsync(aufioFile, CancellationToken.None);
            var response = await assistentService.ChatAsync(transcription.Text, CancellationToken.None);

            return Results.Ok(new ChatResponse
            {
                Message = response
            });
        })
        .DisableAntiforgery();
    }
}