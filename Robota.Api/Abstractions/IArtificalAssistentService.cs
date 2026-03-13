using Robota.Shared.Responses;

namespace Robota.Api.Abstractions;

public interface IArtificalAssistentService
{
    Task<AudioResponse> SynthesizeAsync(string text, CancellationToken cancellationToken = default);
    
    Task<TranscriptionResponse> TranscribeAsync(Stream audioStream, CancellationToken cancellationToken = default);

    Task<string> ChatAsync(string text, CancellationToken cancellationToken = default);

    Task<TranscriptionResponse> TranscribeAndChatAsync(Stream audioStream, CancellationToken cancellationToken);
}