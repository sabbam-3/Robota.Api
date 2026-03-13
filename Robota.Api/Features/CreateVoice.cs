using Robota.Api.Abstractions;
using Robota.Shared.Constants;
using Robota.Shared.Requests;

namespace Robota.Api.Features;

public static class CreateVoice
{
    public static void MapCreateVoiceEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost(Endpoints.CreateVoice, async (
            CreateVoiceRequest request,
            IArtificalAssistentService assistentService,
            CancellationToken cancellationToken) =>
        {
            var audioResponse = await assistentService.SynthesizeAsync(request.Text, cancellationToken);

            return audioResponse;
        });
    }
}