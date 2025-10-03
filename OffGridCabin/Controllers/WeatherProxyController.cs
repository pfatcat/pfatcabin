using Microsoft.AspNetCore.Mvc;
using OffGridCabin.Services;
using OffGridCabin.Models;

namespace OffGridCabin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherProxyController : ControllerBase
{
    private readonly WeatherService _weatherService;
    private readonly ILogger<WeatherProxyController> _logger;

    public WeatherProxyController(WeatherService weatherService, ILogger<WeatherProxyController> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<WeatherData>> GetWeatherData()
    {
        try
        {
            _logger.LogInformation("Weather proxy API called");
            var weatherData = await _weatherService.GetWeatherDataAsync();
            return Ok(weatherData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in weather proxy controller");
            return StatusCode(500, new WeatherData
            {
                IsDataValid = false,
                ErrorMessage = "Server error occurred",
                LastUpdated = DateTime.Now
            });
        }
    }
}
