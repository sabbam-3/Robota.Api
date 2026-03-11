namespace Robota.Api.Common.Configurations;

public class TextToSpeechConfiguration
{
    public const string SectionName = "TextToSpeech";
    public string Endpoint { get; set; }

    public string VoiceName { get; set; }
}