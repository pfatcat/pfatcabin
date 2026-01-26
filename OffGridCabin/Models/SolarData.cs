namespace OffGridCabin.Models;

public class SolarData
{
    public double BatteryVoltage { get; set; }
    public double BatterySoC { get; set; } // State of Charge percentage (0-100)
    public double PowerGeneration { get; set; } // in Watts
    public double DailyEnergy { get; set; } // in kWh
    public string BatteryStatus { get; set; } = "Unknown"; // Good, Warning, Critical
    public double AcOutputVoltage { get; set; } // in V (AV1)
    public double LoadCurrent { get; set; }   // in A (AC1)
    public double LoadPower { get; set; }     // in W (V × I)
    public double DailyLoadConsumption { get; set; } // in kWh (Etdy_use1)
    public DateTime LastUpdated { get; set; }
    public bool IsDataValid { get; set; } = true;
    public string? ErrorMessage { get; set; }
    public double? TimeToEmptyHours { get; set; } // Hours until battery reaches empty voltage (null if charging or invalid)
}
