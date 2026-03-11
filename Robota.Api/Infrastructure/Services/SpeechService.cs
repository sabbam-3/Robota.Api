using Microsoft.Agents.AI;
using Microsoft.CognitiveServices.Speech;
using OpenAI.Audio;
using OpenAI.Chat;
using Robota.Api.Application.Abstractions;

namespace Robota.Api.Infrastructure.Services;

public class SpeechService(
    SpeechSynthesizer synthesizer,
    AudioClient audioClient,
    ChatClientAgent aiAgent) : ISpeechService
{
    public async Task<string> ChatAsync(string text, CancellationToken cancellationToken = default)
    {
        List<ChatMessage> messages = new()
        {
            new SystemChatMessage("you are helpful assistant"),
            new UserChatMessage(text)
        };

        // Get completion
        ChatCompletion completion = await aiAgent.RunAsync(messages);

        return completion.Content[0].Text;
    }

    public async Task<Stream> SynthesizeAsync(string text, CancellationToken cancellationToken = default)
    {
        var result = await synthesizer.SpeakTextAsync(text);

        if (result.Reason == ResultReason.SynthesizingAudioCompleted)
        {
            return new MemoryStream(result.AudioData);
        }
        else if (result.Reason == ResultReason.Canceled)
        {
            var cancellation = SpeechSynthesisCancellationDetails.FromResult(result);
            throw new InvalidOperationException(
                $"Speech synthesis canceled: {cancellation.Reason}, Error: {cancellation.ErrorDetails}");
        }

        throw new InvalidOperationException($"Speech synthesis failed: {result.Reason}");
    }

    public async Task<string> TranscribeAsync(Stream audioStream, CancellationToken cancellationToken)
    {
        if (audioStream.CanSeek)
        {
            audioStream.Position = 0;
        }

        using var memoryStream = new MemoryStream();
        await audioStream.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;

        var result = await audioClient.TranscribeAudioAsync(
            memoryStream,
            "audio.wav",
            cancellationToken: cancellationToken
        );

        return result.Value.Text;
    }
}