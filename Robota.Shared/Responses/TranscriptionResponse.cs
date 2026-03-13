namespace Robota.Shared.Responses;

public class TranscriptionResponse
{
    public string Text { get; set; } = string.Empty;
    public string DetectedLanguage { get; set; } = string.Empty;
}