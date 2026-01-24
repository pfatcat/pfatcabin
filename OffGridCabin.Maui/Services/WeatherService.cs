using OffGridCabin.Models;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace OffGridCabin.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherService> _logger;
    private readonly WeatherConfig _config;

    public WeatherService(HttpClient httpClient, ILogger<WeatherService> logger, IOptions<AppConfig> options)
    {
        _httpClient = httpClient;
        _logger = logger;
        _config = options.Value.WeatherConfig;
    }

    public async Task<WeatherData> GetWeatherDataAsync()
    {
        try
        {
            var realData = await GetAmbientWeatherDataAsync();
            if (realData.IsDataValid)
                return realData;
            _logger.LogWarning("Ambient Weather API failed, using simulated data");
            return await SimulateWeatherDataAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch weather data, falling back to simulation");
            return await SimulateWeatherDataAsync();
        }
    }

    private async Task<WeatherData> GetAmbientWeatherDataAsync()
    {
        try
        {
            var url = $"{_config.BaseUrl}?apiKey={_config.ApiKey}&applicationKey={_config.ApplicationKey}";
            var response = await _httpClient.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var devices = JsonSerializer.Deserialize<JsonElement[]>(jsonString);
                var targetDevice = devices?.FirstOrDefault(d =>
                    d.TryGetProperty("macAddress", out var m) && m.GetString() == _config.TargetMacAddress);

                if (targetDevice?.TryGetProperty("lastData", out var lastData) == true)
                {
                    return new WeatherData
                    {
                        OutsideTemperature = lastData.TryGetProperty("tempf", out var t) ? t.GetDouble() : 0,
                        InsideTemperature = lastData.TryGetProperty("tempinf", out var ti) ? ti.GetDouble() : 0,
                        Humidity = lastData.TryGetProperty("humidity", out var h) ? h.GetDouble() : 0,
                        TemperatureUnit = "F",
                        LastUpdated = lastData.TryGetProperty("date", out var d) &&
                            DateTime.TryParse(d.GetString(), null, DateTimeStyles.RoundtripKind, out var p) ? p : DateTime.UtcNow,
                        IsDataValid = true
                    };
                }
                return new WeatherData { IsDataValid = false, ErrorMessage = "Device not found", LastUpdated = DateTime.Now };
            }
            return new WeatherData { IsDataValid = false, ErrorMessage = $"API Error: {response.StatusCode}", LastUpdated = DateTime.Now };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception calling Ambient Weather API");
            return new WeatherData { IsDataValid = false, ErrorMessage = "API Connection Failed", LastUpdated = DateTime.Now };
        }
    }

    private async Task<WeatherData> SimulateWeatherDataAsync()
    {
        await Task.Delay(300);
        var r = new Random();
        return new WeatherData
        {
            InsideTemperature = 68 + r.NextDouble() * 8,
            OutsideTemperature = 45 + r.NextDouble() * 20,
            Humidity = 40 + r.NextDouble() * 30,
            TemperatureUnit = "F",
            LastUpdated = DateTime.Now,
            IsDataValid = true,
            ErrorMessage = "Using simulated data"
        };
    }
}
