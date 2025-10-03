namespace OffGridCabin.Models;

public class WeatherData
{
    public double InsideTemperature { get; set; }
    public double OutsideTemperature { get; set; }
    public double Humidity { get; set; }
    public string TemperatureUnit { get; set; } = "F"; // F or C
    public DateTime LastUpdated { get; set; }
    public bool IsDataValid { get; set; } = true;
    public string? ErrorMessage { get; set; }
}
