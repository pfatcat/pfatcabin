namespace OffGridCabin.Models;

public class SolarData
{
    public double BatteryVoltage { get; set; }
    public double PowerGeneration { get; set; } // in Watts
    public double DailyEnergy { get; set; } // in kWh
    public string BatteryStatus { get; set; } = "Unknown"; // Good, Warning, Critical
    public DateTime LastUpdated { get; set; }
    public bool IsDataValid { get; set; } = true;
    public string? ErrorMessage { get; set; }
}
