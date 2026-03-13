using System.Reflection;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.CognitiveServices.Speech;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using Robota.Api.Abstractions;
using Robota.Api.Configurations;
using Robota.Api.Services;

namespace Robota.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddConfigurations(configuration)
            .AddApplicationServices()
            .AddAudioClient()
            .AddSpeechSynthesizer()
            .AddChatClient()
            .AddHttpClients();
        
        return services;
    }

    private static IServiceCollection AddConfigurations(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AzureOpenAIConfiguration>(configuration.GetSection(AzureOpenAIConfiguration.SectionName));
        services.Configure<Esp32Configuration>(configuration.GetSection(Esp32Configuration.SectionName));

        return services;
    }

    private static IServiceCollection AddAudioClient(this IServiceCollection services)
    {
        services.AddSingleton(sp =>
        {
            var openAIConfiguration = sp.GetRequiredService<IOptions<AzureOpenAIConfiguration>>().Value;
            var speechToTextConfiguration = openAIConfiguration.SpeechToText;

            var client = new AzureOpenAIClient(
                new Uri(speechToTextConfiguration.Endpoint),
                new AzureKeyCredential(openAIConfiguration.ApiKey));

            return client.GetAudioClient(speechToTextConfiguration.ModelName);
        });

        return services;
    }

    private static IServiceCollection AddSpeechSynthesizer(this IServiceCollection services)
    {
        services.AddSingleton(sp =>
        {
            var openAIConfiguration = sp.GetRequiredService<IOptions<AzureOpenAIConfiguration>>();
            var textToSpeechConfiguration = openAIConfiguration.Value.TextToSpeech;

            var speechConfig = SpeechConfig.FromEndpoint(new Uri(textToSpeechConfiguration.Endpoint), openAIConfiguration.Value.ApiKey);
            speechConfig.SpeechSynthesisVoiceName = textToSpeechConfiguration.VoiceName;
            speechConfig.SetSpeechSynthesisOutputFormat(SpeechSynthesisOutputFormat.Audio16Khz32KBitRateMonoMp3);

            var speechSynthesizer = new SpeechSynthesizer(speechConfig, null);

            return speechSynthesizer;
        });

        return services;
    }

    private static IServiceCollection AddChatClient(this IServiceCollection services)
    {

        services.AddSingleton(sp =>
        {
            var openAIConfiguration = sp.GetRequiredService<IOptions<AzureOpenAIConfiguration>>().Value;
            var chatCompletitionConfiguration = openAIConfiguration.ChatCompletition;
            var client = new AzureOpenAIClient(
                new Uri(chatCompletitionConfiguration.Endpoint),
                new AzureKeyCredential(openAIConfiguration.ApiKey));

            var navigationService = sp.GetRequiredService<INavigationService>();
            MethodInfo[] methods = typeof(INavigationService).GetMethods(BindingFlags.Public | BindingFlags.Instance);
            List<AITool> listOfTools = methods.Select(m => AIFunctionFactory.Create(m, navigationService)).Cast<AITool>().ToList();

            return client.GetChatClient(chatCompletitionConfiguration.ModelName)
            .AsAIAgent(tools: listOfTools);
        });

        return services;
    }

    private static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddTransient<IArtificalAssistentService, ArtificalAssistentService>();
        services.AddTransient<INavigationService, NavigationService>();

        return services;
    }

    private static IServiceCollection AddHttpClients(this IServiceCollection services)
    {
        services.AddHttpClient(nameof(NavigationService), (sp, client) =>
        {
            var esp32Configuration = sp.GetRequiredService<IOptions<Esp32Configuration>>().Value;

            client.BaseAddress = new Uri(esp32Configuration.Uri);
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services;
    }
}