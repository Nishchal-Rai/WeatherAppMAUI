using Microsoft.Extensions.Logging;
using Lab6.Shared.Services;
using Lab6.Services;
namespace Lab6;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"); });

        builder.Services.AddSingleton<IFormFactor, FormFactor>();

        builder.Services.AddMauiBlazorWebView();

        // 👇 Register HttpClient so WeatherService can call the OpenWeather API
        builder.Services.AddScoped<HttpClient>(sp =>
            new HttpClient { BaseAddress = new Uri("https://api.openweathermap.org/") });

        // 👇 Register your weather service
        builder.Services.AddScoped<IWeatherService, WeatherService>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}