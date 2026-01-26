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
    public double BatteryCapacityWh { get; set; } = 4800.0; // Default: 200Ah @ 24V = 4800Wh
    public double EmptyBatteryVoltage { get; set; } = 25.0; // Voltage when battery is considered empty
    public double BatteryEfficiency { get; set; } = 0.85; // Battery efficiency (0-1), typically 0.80-0.90 for lead-acid
    public double InverterEfficiency { get; set; } = 0.90; // Inverter efficiency (0-1), typically 0.85-0.95
    public double MinUsableCapacityPercent { get; set; } = 20.0; // Minimum usable capacity % (depth of discharge limit)
    public double PeukertExponent { get; set; } = 1.2; // Peukert exponent (1.0-1.5), 1.2 typical for lead-acid
}
