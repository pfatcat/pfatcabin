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

    public DataCacheService(ILogger<DataCacheService> logger) => _logger = logger;

    public void CacheWeatherData(WeatherData data) { _cachedWeatherData = data; _weatherCacheTime = DateTime.Now; }
    public void CacheSolarData(SolarData data) { _cachedSolarData = data; _solarCacheTime = DateTime.Now; }

    public WeatherData? GetCachedWeatherData() =>
        _cachedWeatherData != null && DateTime.Now - _weatherCacheTime < _cacheTimeout ? _cachedWeatherData : null;

    public SolarData? GetCachedSolarData() =>
        _cachedSolarData != null && DateTime.Now - _solarCacheTime < _cacheTimeout ? _cachedSolarData : null;

    public void ClearCache() { _cachedWeatherData = null; _cachedSolarData = null; }
}
