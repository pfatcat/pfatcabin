namespace OffGridCabin.Models;

public class AppConfig
{
    public WeatherConfig WeatherConfig { get; set; } = new();
    public SolarConfig SolarConfig { get; set; } = new();
}

public class WeatherConfig
{
    public string ApiKey { get; set; } = string.Empty;
    public string ApplicationKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public string TargetMacAddress { get; set; } = string.Empty;
}

public class SolarConfig
{
    public string AppId { get; set; } = string.Empty;
    public string AppSecret { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DeviceSerialNumber { get; set; } = string.Empty;
    public string TokenUrl { get; set; } = string.Empty;
    public string CurrentDataUrl { get; set; } = string.Empty;
}
