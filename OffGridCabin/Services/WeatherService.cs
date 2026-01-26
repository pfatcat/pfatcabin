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
            // Try to get real data from Ambient Weather API
            var realData = await GetAmbientWeatherDataAsync();
            return realData; // Return real data or error state, no fallback
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch weather data");
            return new WeatherData
            {
                IsDataValid = false,
                ErrorMessage = "Data unavailable - API connection failed",
                LastUpdated = DateTime.Now,
                InsideTemperature = 0.0,
                OutsideTemperature = 0.0,
                Humidity = 0.0
            };
        }
    }

    private async Task<WeatherData> GetAmbientWeatherDataAsync()
    {
        try
        {
            var url = $"{_config.BaseUrl}?apiKey={_config.ApiKey}&applicationKey={_config.ApplicationKey}";
            _logger.LogInformation("Calling Ambient Weather API: {Url}", url);
            
            var response = await _httpClient.GetAsync(url);
            
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("Ambient Weather API response: {Response}", jsonString);
                
                var devices = JsonSerializer.Deserialize<JsonElement[]>(jsonString);
                
                // Find the device with our target MAC address
                var targetDevice = devices?.FirstOrDefault(device => 
                    device.TryGetProperty("macAddress", out var macAddress) && 
                    macAddress.GetString() == _config.TargetMacAddress);

                if (targetDevice?.ValueKind == JsonValueKind.Object && 
                    targetDevice?.TryGetProperty("lastData", out var lastData) == true)
                {
                    var weatherData = new WeatherData
                    {
                        // Outside temperature from tempf
                        OutsideTemperature = lastData.TryGetProperty("tempf", out var tempf) ? 
                            tempf.GetDouble() : 0,
                        
                        // Inside temperature from tempinf  
                        InsideTemperature = lastData.TryGetProperty("tempinf", out var tempinf) ? 
                            tempinf.GetDouble() : 0,
                        
                        // Outside humidity
                        Humidity = lastData.TryGetProperty("humidity", out var humidity) ? 
                            humidity.GetDouble() : 0,
                        
                        TemperatureUnit = "F", // Ambient Weather returns Fahrenheit
                        
                        // Parse the date from the API (UTC per Ambient Weather)
                        LastUpdated = lastData.TryGetProperty("date", out var date) &&
                            DateTime.TryParse(date.GetString(), null, DateTimeStyles.RoundtripKind, out var parsed)
                            ? parsed
                            : DateTime.UtcNow,
                        
                        IsDataValid = true
                    };

                    _logger.LogInformation("Successfully retrieved weather data - Outside: {OutsideTemp}°F, Inside: {InsideTemp}°F, Humidity: {Humidity}%", 
                        weatherData.OutsideTemperature, weatherData.InsideTemperature, weatherData.Humidity);

                    return weatherData;
                }
                else
                {
                    _logger.LogWarning("Target device with MAC address {MacAddress} not found in API response", _config.TargetMacAddress);
                    return new WeatherData
                    {
                        IsDataValid = false,
                        ErrorMessage = $"Device {_config.TargetMacAddress} not found",
                        LastUpdated = DateTime.Now,
                        InsideTemperature = 0.0,
                        OutsideTemperature = 0.0,
                        Humidity = 0.0
                    };
                }
            }
            else
            {
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    _logger.LogError("Ambient Weather API 401: check ApiKey and ApplicationKey in WeatherConfig.");
                else
                    _logger.LogError("Ambient Weather API returned {StatusCode}: {ReasonPhrase}", 
                        response.StatusCode, response.ReasonPhrase);
                
                return new WeatherData
                {
                    IsDataValid = false,
                    ErrorMessage = $"API Error: {response.StatusCode}",
                    LastUpdated = DateTime.Now,
                    InsideTemperature = 0.0,
                    OutsideTemperature = 0.0,
                    Humidity = 0.0
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception calling Ambient Weather API");
            return new WeatherData
            {
                IsDataValid = false,
                ErrorMessage = "API Connection Failed",
                LastUpdated = DateTime.Now,
                InsideTemperature = 0.0,
                OutsideTemperature = 0.0,
                Humidity = 0.0
            };
        }
    }

}
