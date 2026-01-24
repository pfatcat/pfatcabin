using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OffGridCabin.Models;
using OffGridCabin.Services;

namespace OffGridCabin.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Logging.AddDebug();

        // Load appconfig from embedded resource
        var appConfig = LoadAppConfig();
        builder.Services.Configure<AppConfig>(opts =>
        {
            opts.WeatherConfig = appConfig.WeatherConfig;
            opts.SolarConfig = appConfig.SolarConfig;
        });

        builder.Services.AddHttpClient();
        builder.Services.AddScoped<WeatherService>();
        builder.Services.AddScoped<SolarService>();
        builder.Services.AddScoped<DataCacheService>();

        builder.Services.AddBlazorWebView();

        return builder.Build();
    }

    private static AppConfig LoadAppConfig()
    {
        try
        {
            var asm = Assembly.GetExecutingAssembly();
            var name = asm.GetManifestResourceNames().FirstOrDefault(n => n.EndsWith("appconfig.json"));
            if (name != null)
            {
                using var stream = asm.GetManifestResourceStream(name);
                if (stream != null)
                    return JsonSerializer.Deserialize<AppConfig>(stream) ?? new AppConfig();
            }
        }
        catch { }
        return new AppConfig();
    }
}
