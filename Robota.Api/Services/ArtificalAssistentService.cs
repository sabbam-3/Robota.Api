using Microsoft.Agents.AI;
using Microsoft.CognitiveServices.Speech;
using OpenAI.Audio;
using OpenAI.Chat;
using Robota.Api.Abstractions;
using Robota.Shared.Responses;

namespace Robota.Api.Services;

internal sealed class ArtificalAssistentService(
    SpeechSynthesizer synthesizer,
    AudioClient audioClient,
    ChatClientAgent aiAgent) : IArtificalAssistentService
{
    public async Task<string> ChatAsync(string text, CancellationToken cancellationToken = default)
    {
        List<ChatMessage> messages = new()
        {
            new SystemChatMessage("you are helpful assistant"),
            new UserChatMessage(text)
        };

        ChatCompletion completion = await aiAgent.RunAsync(messages);

        return completion.Content[0].Text;
    }

    public async Task<AudioResponse> SynthesizeAsync(string text, CancellationToken cancellationToken = default)
    {
        var result = await synthesizer.SpeakTextAsync(text);

        if (result.Reason == ResultReason.SynthesizingAudioCompleted)
        {
            return new AudioResponse
            {
                Data = result.AudioData,
                ContentType = "audio/wav"
            };
        }
        else if (result.Reason == ResultReason.Canceled)
        {
            var cancellation = SpeechSynthesisCancellationDetails.FromResult(result);
            throw new InvalidOperationException(
                $"Speech synthesis canceled: {cancellation.Reason}, Error: {cancellation.ErrorDetails}");
        }

        throw new InvalidOperationException($"Speech synthesis failed: {result.Reason}");
    }

    public async Task<TranscriptionResponse> TranscribeAsync(Stream audioStream, CancellationToken cancellationToken)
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

        return new TranscriptionResponse
        {
            Text = result.Value.Text,
            DetectedLanguage = result.Value.Language
        };
    }

    public async Task<TranscriptionResponse> TranscribeAndChatAsync(Stream audioStream, CancellationToken cancellationToken)
    {
        var transcription = await TranscribeAsync(audioStream, cancellationToken);
        string response = await ChatAsync(transcription.Text, cancellationToken);

        return new TranscriptionResponse
        {
            Text = response,
            DetectedLanguage = transcription.DetectedLanguage
        };
    }
}