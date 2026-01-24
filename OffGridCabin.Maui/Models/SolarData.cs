namespace OffGridCabin.Models;

public class SolarData
{
    public double BatteryVoltage { get; set; }
    public double PowerGeneration { get; set; }
    public double DailyEnergy { get; set; }
    public string BatteryStatus { get; set; } = "Unknown";
    public DateTime LastUpdated { get; set; }
    public bool IsDataValid { get; set; } = true;
    public string? ErrorMessage { get; set; }
}
