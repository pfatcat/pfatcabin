using OffGridCabin.Models;
using System.Text.Json;
using System.Text;
using Microsoft.Extensions.Options;

namespace OffGridCabin.Services;

public class SolarService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SolarService> _logger;
    private readonly SolarConfig _config;
    private string? _cachedAccessToken;
    private DateTime _tokenExpiryTime;

    public SolarService(HttpClient httpClient, ILogger<SolarService> logger, IOptions<AppConfig> options)
    {
        _httpClient = httpClient;
        _logger = logger;
        _config = options.Value.SolarConfig;
    }

    public async Task<SolarData> GetSolarDataAsync()
    {
        try
        {
            return await GetSolarmanDataAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch solar data");
            return new SolarData { IsDataValid = false, ErrorMessage = "API connection failed", LastUpdated = DateTime.Now };
        }
    }

    private async Task<SolarData> GetSolarmanDataAsync()
    {
        var token = await GetAccessTokenAsync();
        if (string.IsNullOrEmpty(token))
            return new SolarData { IsDataValid = false, ErrorMessage = "Authentication failed", LastUpdated = DateTime.Now };

        var json = JsonSerializer.Serialize(new { deviceSn = _config.DeviceSerialNumber });
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"bearer {token}");

        var response = await _httpClient.PostAsync($"{_config.CurrentDataUrl}?language=en", content);
        if (!response.IsSuccessStatusCode)
            return new SolarData { IsDataValid = false, ErrorMessage = "Server error", LastUpdated = DateTime.Now };

        var responseJson = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<JsonElement>(responseJson);
        if (apiResponse.TryGetProperty("success", out var success) && success.GetBoolean())
        {
            var dataList = apiResponse.GetProperty("dataList");
            var collectionTime = apiResponse.GetProperty("collectionTime").GetInt64();
            return new SolarData
            {
                BatteryVoltage = GetValueFromDataList(dataList, "B_V1"),
                PowerGeneration = GetValueFromDataList(dataList, "DP1"),
                DailyEnergy = GetValueFromDataList(dataList, "PVDE"),
                BatteryStatus = GetBatteryStatusFromSoC(GetValueFromDataList(dataList, "B_left_cap1")),
                LastUpdated = DateTimeOffset.FromUnixTimeSeconds(collectionTime).UtcDateTime,
                IsDataValid = true
            };
        }
        return new SolarData { IsDataValid = false, ErrorMessage = "Service error", LastUpdated = DateTime.Now };
    }

    private async Task<string?> GetAccessTokenAsync()
    {
        if (!string.IsNullOrEmpty(_cachedAccessToken) && DateTime.Now < _tokenExpiryTime)
            return _cachedAccessToken;

        var json = JsonSerializer.Serialize(new { appSecret = _config.AppSecret, email = _config.Email, password = _config.Password });
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{_config.TokenUrl}?appId={_config.AppId}&language=en", content);
        if (!response.IsSuccessStatusCode) return null;

        var tr = JsonSerializer.Deserialize<JsonElement>(await response.Content.ReadAsStringAsync());
        if (tr.TryGetProperty("success", out var s) && s.GetBoolean())
        {
            _cachedAccessToken = tr.GetProperty("access_token").GetString();
            if (int.TryParse(tr.GetProperty("expires_in").GetString(), out var sec))
                _tokenExpiryTime = DateTime.Now.AddSeconds(sec - 300);
            return _cachedAccessToken;
        }
        return null;
    }

    private static double GetValueFromDataList(JsonElement dataList, string key)
    {
        foreach (var item in dataList.EnumerateArray())
        {
            if (item.TryGetProperty("key", out var k) && k.GetString() == key &&
                item.TryGetProperty("value", out var v) && double.TryParse(v.GetString(), out var val))
                return val;
        }
        return 0.0;
    }

    private static string GetBatteryStatusFromSoC(double soc) => soc >= 70 ? "Good" : soc >= 40 ? "Warning" : "Critical";
}
