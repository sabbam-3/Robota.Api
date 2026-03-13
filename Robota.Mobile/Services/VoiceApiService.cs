using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Robota.Shared.Constants;
using Robota.Shared.Responses;

namespace Robota.Mobile.Services;

internal class VoiceApiService : IVoiceApiService
{
    private readonly HttpClient _httpClient;

    public VoiceApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://localhost:7048/api/");
    }

    public async Task<AudioResponse?> SendVoiceChatAsync(byte[] audioData)
    {
        using var content = new MultipartFormDataContent();

        var audioContent = new ByteArrayContent(audioData);
        audioContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");

        content.Add(audioContent, "request", $"recording_{DateTime.Now:yyyyMMddHHmmss}.wav");

        var response = await _httpClient.PostAsync(Endpoints.CreateVoiceChat, content);

        var contentType = response.Content.Headers.ContentType?.MediaType;

        var audioResponse = await response.Content.ReadFromJsonAsync<AudioResponse>();

        return audioResponse;
    }

    public async Task<ChatResponse?> SendVoiceToChatAsync(byte[] audioData)
    {
        using var content = new MultipartFormDataContent();

        var audioContent = new ByteArrayContent(audioData);
        audioContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");

        content.Add(audioContent, "request", $"recording_{DateTime.Now:yyyyMMddHHmmss}.wav");

        var response = await _httpClient.PostAsync(Endpoints.CreateTranscriptionChat, content);

        if (response.IsSuccessStatusCode)
        {
            var voiceResponse = await response.Content.ReadFromJsonAsync<ChatResponse>();
            return voiceResponse;
        }

        return null;
    }

    private bool IsAudioContentType(string? contentType)
    {
        if (string.IsNullOrEmpty(contentType))
            return false;

        return contentType.StartsWith("audio/") ||
               contentType == "application/octet-stream";
    }
}