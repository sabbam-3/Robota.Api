namespace Robota.Api.Common.Configurations;

public class AzureOpenAIConfiguration
{
    public const string SectionName = "AzureOpenAI";
    public  string ApiKey { get; set; }
    public SpeechToTextConfiguration SpeechToText { get; set; }
    public TextToSpeechConfiguration TextToSpeech { get; set; }
    public ChatCompletitionConfiguration ChatCompletition { get; set; }
}