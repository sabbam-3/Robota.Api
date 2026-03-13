namespace Robota.Api.Configurations;

public class ChatCompletitionConfiguration
{
    public const string SectionName = "ChatCompletition";
    public string Endpoint { get; set; }

    public string ModelName { get; set; }
}