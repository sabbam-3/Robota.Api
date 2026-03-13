using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;
using Robota.Mobile.Services;

namespace Robota.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

            builder.Services.AddSingleton(AudioManager.Current);
            builder.Services.AddScoped<IAudioRecorderService, AudioRecorderService>();
            builder.Services.AddScoped<HttpClient>();
            builder.Services.AddScoped<IVoiceApiService, VoiceApiService>();
            builder.Services.AddScoped<IAudioPlayerService, AudioPlayerService>();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
