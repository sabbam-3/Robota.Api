namespace Robota.Api.Common.Configurations;

public class SpeechToTextConfiguration
{
    public const string SectionName = "SpeechToText";
    public string Endpoint { get; set; }

    public string ModelName { get; set; }
}