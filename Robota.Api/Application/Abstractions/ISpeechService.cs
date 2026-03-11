namespace Robota.Api.Application.Abstractions;

public interface ISpeechService
{
    Task<Stream> SynthesizeAsync(string text, CancellationToken cancellationToken = default);
    Task<string> TranscribeAsync(Stream audioStream, CancellationToken cancellationToken = default);

    Task<string> ChatAsync(string text, CancellationToken cancellationToken = default);
}