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
            // Try to get real data from Solarman API
            var realData = await GetSolarmanDataAsync();
            return realData; // Return real data or error state, no fallback
            
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch solar data");
            return new SolarData
            {
                IsDataValid = false,
                ErrorMessage = "Data unavailable - API connection failed",
                LastUpdated = DateTime.Now,
                LoadPower = 0,
                LoadCurrent = 0,
                DailyLoadConsumption = 0
            };
        }
    }

    private async Task<SolarData> GetSolarmanDataAsync()
    {
        try
        {
            // Get access token (refresh if needed)
            var token = await GetAccessTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                return new SolarData
                {
                    IsDataValid = false,
                    ErrorMessage = "Data unavailable - Authentication failed",
                    LastUpdated = DateTime.Now,
                    LoadPower = 0,
                    LoadCurrent = 0,
                    DailyLoadConsumption = 0
                };
            }

            // Get current device data
            var requestBody = new
            {
                deviceSn = _config.DeviceSerialNumber
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"bearer {token}");

            _logger.LogInformation("Calling Solarman current data API for device: {DeviceSn}", _config.DeviceSerialNumber);
            Console.WriteLine($"[SOLAR] Calling Solarman API for device: {_config.DeviceSerialNumber}");

            var response = await _httpClient.PostAsync($"{_config.CurrentDataUrl}?language=en", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("Solarman API response: {Response}", responseJson);

                var apiResponse = JsonSerializer.Deserialize<JsonElement>(responseJson);

                if (apiResponse.TryGetProperty("success", out var success) && success.GetBoolean())
                {
                    var dataList = apiResponse.GetProperty("dataList");
                    var collectionTime = apiResponse.GetProperty("collectionTime").GetInt64();

                    // Extract key values from the dataList
                    var batteryVoltage = GetValueFromDataList(dataList, "B_V1"); // Battery Voltage
                    var batterySoC = GetValueFromDataList(dataList, "B_left_cap1"); // SoC (State of Charge)
                    var pvPower = GetValueFromDataList(dataList, "DP1"); // DC Power PV1
                    var dailyPvGeneration = GetValueFromDataList(dataList, "PVDE"); // Daily PV Power Generation
                    var batteryStatus = GetBatteryStatusFromSoC(batterySoC);
                    var acVoltage = GetValueFromDataList(dataList, "AV1"); // AC Voltage R/U/A
                    var loadCurrent = GetValueFromDataList(dataList, "AC1"); // AC Current R/U/A
                    var dailyLoadConsumption = GetValueFromDataList(dataList, "Etdy_use1"); // Daily Consumption
                    
                    // Try to get direct load power from API, fall back to calculation if not available
                    var calculatedLoadPower = acVoltage * loadCurrent;
                    double loadPower;
                    
                    if (HasKeyInDataList(dataList, "LOAD_POWER_LOC"))
                    {
                        // Field exists in API, use it (even if 0, as that's a valid reading)
                        loadPower = GetValueFromDataList(dataList, "LOAD_POWER_LOC");
                        _logger.LogInformation("Using direct LOAD_POWER_LOC: {LoadPower}W (calculated: {Calculated}W, AV1: {Voltage}V, AC1: {Current}A)", 
                            loadPower, calculatedLoadPower, acVoltage, loadCurrent);
                    }
                    else
                    {
                        // Field doesn't exist, calculate it
                        loadPower = calculatedLoadPower;
                        _logger.LogInformation("LOAD_POWER_LOC not found, using calculated: {LoadPower}W (AV1: {Voltage}V × AC1: {Current}A)", 
                            calculatedLoadPower, acVoltage, loadCurrent);
                    }

                    var solarData = new SolarData
                    {
                        BatteryVoltage = batteryVoltage,
                        BatterySoC = batterySoC,
                        PowerGeneration = pvPower,
                        DailyEnergy = dailyPvGeneration,
                        BatteryStatus = batteryStatus,
                        AcOutputVoltage = acVoltage,
                        LoadCurrent = loadCurrent,
                        LoadPower = loadPower,
                        DailyLoadConsumption = dailyLoadConsumption,
                        LastUpdated = DateTimeOffset.FromUnixTimeSeconds(collectionTime).UtcDateTime,
                        IsDataValid = true,
                        TimeToEmptyHours = CalculateTimeToEmpty(
                            batterySoC, 
                            batteryVoltage, 
                            pvPower, 
                            loadPower, 
                            _config.BatteryCapacityWh, 
                            _config.EmptyBatteryVoltage,
                            _config.BatteryEfficiency,
                            _config.InverterEfficiency,
                            _config.MinUsableCapacityPercent,
                            _config.PeukertExponent)
                    };

                    _logger.LogInformation("Successfully retrieved solar data - Battery: {BatteryV}V ({SoC}%), PV Power: {PvPower}W, Daily: {Daily}kWh", 
                        batteryVoltage, batterySoC, pvPower, dailyPvGeneration);
                    Console.WriteLine($"[SOLAR] Success! Battery: {batteryVoltage}V ({batterySoC}%), PV: {pvPower}W, Daily: {dailyPvGeneration}kWh");

                    return solarData;
                }
                else
                {
                    _logger.LogWarning("Solarman API returned success=false");
                    return new SolarData
                    {
                        IsDataValid = false,
                        ErrorMessage = "Data unavailable - Service error",
                        LastUpdated = DateTime.Now,
                        LoadPower = 0,
                        LoadCurrent = 0,
                        DailyLoadConsumption = 0
                    };
                }
            }
            else
            {
                _logger.LogError("Solarman API returned {StatusCode}: {ReasonPhrase}", 
                    response.StatusCode, response.ReasonPhrase);
                
                return new SolarData
                {
                    IsDataValid = false,
                    ErrorMessage = "Data unavailable - Server error",
                    LastUpdated = DateTime.Now,
                    LoadPower = 0,
                    LoadCurrent = 0,
                    DailyLoadConsumption = 0
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception calling Solarman API");
            return new SolarData
            {
                IsDataValid = false,
                ErrorMessage = "Data unavailable - Connection failed",
                LastUpdated = DateTime.Now,
                LoadPower = 0,
                LoadCurrent = 0,
                DailyLoadConsumption = 0
            };
        }
    }

    private async Task<string?> GetAccessTokenAsync()
    {
        try
        {
            // Check if we have a valid cached token
            if (!string.IsNullOrEmpty(_cachedAccessToken) && DateTime.Now < _tokenExpiryTime)
            {
                return _cachedAccessToken;
            }

            // Request new token
            var requestBody = new
            {
                appSecret = _config.AppSecret,
                email = _config.Email,
                password = _config.Password
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _logger.LogInformation("Requesting new Solarman access token");
            Console.WriteLine("[SOLAR] Requesting new Solarman access token...");

            var response = await _httpClient.PostAsync($"{_config.TokenUrl}?appId={_config.AppId}&language=en", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonSerializer.Deserialize<JsonElement>(responseJson);

                if (tokenResponse.TryGetProperty("success", out var success) && success.GetBoolean())
                {
                    _cachedAccessToken = tokenResponse.GetProperty("access_token").GetString();
                    var expiresIn = tokenResponse.GetProperty("expires_in").GetString();
                    
                    // Parse expires_in and set expiry time (subtract 5 minutes for safety)
                    if (int.TryParse(expiresIn, out var expiresInSeconds))
                    {
                        _tokenExpiryTime = DateTime.Now.AddSeconds(expiresInSeconds - 300);
                    }

                    _logger.LogInformation("Successfully obtained Solarman access token, expires in {ExpiresIn} seconds", expiresIn);
                    Console.WriteLine($"[SOLAR] Successfully obtained access token, expires in {expiresIn} seconds");
                    return _cachedAccessToken;
                }
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                _logger.LogError("Solarman token 401: check AppId, AppSecret, Email, and that Password is the SHA-256 hash of your account password (plaintext returns 401).");
            else
                _logger.LogError("Failed to obtain Solarman access token: {StatusCode}", response.StatusCode);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception getting Solarman access token");
            return null;
        }
    }

    private double GetValueFromDataList(JsonElement dataList, string key)
    {
        foreach (var item in dataList.EnumerateArray())
        {
            if (item.TryGetProperty("key", out var keyProperty) && keyProperty.GetString() == key)
            {
                if (item.TryGetProperty("value", out var valueProperty))
                {
                    var valueString = valueProperty.GetString();
                    if (double.TryParse(valueString, out var value))
                    {
                        return value;
                    }
                }
                break;
            }
        }
        return 0.0;
    }

    private bool HasKeyInDataList(JsonElement dataList, string key)
    {
        foreach (var item in dataList.EnumerateArray())
        {
            if (item.TryGetProperty("key", out var keyProperty) && keyProperty.GetString() == key)
            {
                return true;
            }
        }
        return false;
    }

    private string GetBatteryStatusFromSoC(double soc)
    {
        return soc switch
        {
            >= 70 => "Good",
            >= 40 => "Warning",
            _ => "Critical"
        };
    }


    public string GetBatteryStatusColor(string status)
    {
        return status switch
        {
            "Good" => "success",
            "Warning" => "warning", 
            "Critical" => "danger",
            _ => "secondary"
        };
    }

    /// <summary>
    /// Calculates the approximate time remaining until battery reaches empty voltage.
    /// Uses multiple strategies for improved accuracy: SoC-based capacity, efficiency factors, and Peukert effect.
    /// </summary>
    /// <param name="batterySoC">Current battery State of Charge percentage (0-100)</param>
    /// <param name="currentVoltage">Current battery voltage in volts (fallback if SoC unavailable)</param>
    /// <param name="solarPower">Current solar power generation in watts</param>
    /// <param name="loadPower">Current AC load power consumption in watts</param>
    /// <param name="batteryCapacityWh">Total battery capacity in watt-hours</param>
    /// <param name="emptyVoltage">Voltage considered as empty battery (default 25V)</param>
    /// <param name="batteryEfficiency">Battery efficiency factor (0-1, default 0.85)</param>
    /// <param name="inverterEfficiency">Inverter efficiency factor (0-1, default 0.90)</param>
    /// <param name="minUsableCapacityPercent">Minimum usable capacity percentage (default 20%)</param>
    /// <param name="peukertExponent">Peukert exponent for discharge rate effect (default 1.2)</param>
    /// <returns>Time in hours until empty, or null if load is zero or calculation is invalid</returns>
    public static double? CalculateTimeToEmpty(
        double batterySoC, 
        double currentVoltage, 
        double solarPower, 
        double loadPower, 
        double batteryCapacityWh, 
        double emptyVoltage = 25.0,
        double batteryEfficiency = 0.85,
        double inverterEfficiency = 0.90,
        double minUsableCapacityPercent = 20.0,
        double peukertExponent = 1.2)
    {
        // Only calculate if there's a meaningful load (at least 1W)
        if (loadPower <= 0)
        {
            return null; // No load, cannot estimate
        }

        // Determine current capacity percentage - prefer SoC if available (>0), otherwise use voltage
        double currentCapacityPercent;
        if (batterySoC > 0)
        {
            // Use SoC from API (most accurate)
            currentCapacityPercent = Math.Clamp(batterySoC / 100.0, 0.0, 1.0);
        }
        else
        {
            // Fallback to voltage-based estimation
            const double vMin = 24.9;
            const double vMax = 31.9;
            var clampedVoltage = Math.Clamp(currentVoltage, vMin, vMax);
            currentCapacityPercent = (clampedVoltage - vMin) / (vMax - vMin);
        }

        // Calculate minimum usable capacity (depth of discharge limit)
        var minUsableCapacity = minUsableCapacityPercent / 100.0;
        var usableCapacityPercent = Math.Max(0, currentCapacityPercent - minUsableCapacity);

        // If no usable capacity remaining, return 0
        if (usableCapacityPercent <= 0)
        {
            return 0.0;
        }

        // Calculate remaining usable energy in watt-hours
        var remainingEnergyWh = usableCapacityPercent * batteryCapacityWh * batteryEfficiency;

        // Convert AC load power to DC battery power (accounting for inverter efficiency)
        var batteryLoadPower = loadPower / inverterEfficiency;

        // Apply Peukert effect for high discharge rates
        // Peukert effect: Higher discharge rates reduce effective capacity
        // Calculate C-rate (discharge rate relative to battery capacity)
        var cRate = batteryLoadPower / batteryCapacityWh;
        
        // Apply Peukert correction if discharge rate is significant (>0.1C)
        double effectiveCapacityWh = remainingEnergyWh;
        if (cRate > 0.1)
        {
            // Peukert formula: Effective capacity = Nominal capacity / (C-rate ^ (Peukert - 1))
            var peukertFactor = Math.Pow(cRate, peukertExponent - 1.0);
            effectiveCapacityWh = remainingEnergyWh / peukertFactor;
        }

        // Calculate time to empty based on effective battery load power
        var timeToEmptyHours = effectiveCapacityWh / batteryLoadPower;

        return timeToEmptyHours;
    }
}
