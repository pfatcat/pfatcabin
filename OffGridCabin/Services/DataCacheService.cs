using OffGridCabin.Models;

namespace OffGridCabin.Services;

public class DataCacheService
{
    private readonly ILogger<DataCacheService> _logger;
    private WeatherData? _cachedWeatherData;
    private SolarData? _cachedSolarData;
    private DateTime _weatherCacheTime;
    private DateTime _solarCacheTime;
    private readonly TimeSpan _cacheTimeout = TimeSpan.FromMinutes(5);

    public DataCacheService(ILogger<DataCacheService> logger)
    {
        _logger = logger;
    }

    public void CacheWeatherData(WeatherData data)
    {
        _cachedWeatherData = data;
        _weatherCacheTime = DateTime.Now;
        _logger.LogInformation("Weather data cached at {Time}", _weatherCacheTime);
    }

    public void CacheSolarData(SolarData data)
    {
        _cachedSolarData = data;
        _solarCacheTime = DateTime.Now;
        _logger.LogInformation("Solar data cached at {Time}", _solarCacheTime);
    }

    public WeatherData? GetCachedWeatherData()
    {
        if (_cachedWeatherData != null && 
            DateTime.Now - _weatherCacheTime < _cacheTimeout)
        {
            return _cachedWeatherData;
        }
        return null;
    }

    public SolarData? GetCachedSolarData()
    {
        if (_cachedSolarData != null && 
            DateTime.Now - _solarCacheTime < _cacheTimeout)
        {
            return _cachedSolarData;
        }
        return null;
    }

    public bool IsWeatherDataFresh()
    {
        return _cachedWeatherData != null && 
               DateTime.Now - _weatherCacheTime < _cacheTimeout;
    }

    public bool IsSolarDataFresh()
    {
        return _cachedSolarData != null && 
               DateTime.Now - _solarCacheTime < _cacheTimeout;
    }

    public void ClearCache()
    {
        _cachedWeatherData = null;
        _cachedSolarData = null;
        _logger.LogInformation("Data cache cleared");
    }
}
