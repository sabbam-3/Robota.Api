namespace Robota.Api.Configurations;

public class TextToSpeechConfiguration
{
    public const string SectionName = "TextToSpeech";
    public string Endpoint { get; set; }

    public string VoiceName { get; set; }
}