using Microsoft.AspNetCore.Mvc;
using OffGridCabin.Services;
using OffGridCabin.Models;

namespace OffGridCabin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SolarProxyController : ControllerBase
{
    private readonly SolarService _solarService;
    private readonly ILogger<SolarProxyController> _logger;

    public SolarProxyController(SolarService solarService, ILogger<SolarProxyController> logger)
    {
        _solarService = solarService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<SolarData>> GetSolarData()
    {
        try
        {
            _logger.LogInformation("Solar proxy API called");
            var solarData = await _solarService.GetSolarDataAsync();
            return Ok(solarData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in solar proxy controller");
            return StatusCode(500, new SolarData
            {
                IsDataValid = false,
                ErrorMessage = "Server error occurred",
                LastUpdated = DateTime.Now
            });
        }
    }
}