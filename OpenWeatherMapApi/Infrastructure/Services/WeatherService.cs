using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OpenWeatherMapApi.Infrastructure.Data;
using OpenWeatherMapApi.Core.DTOs;
using OpenWeatherMapApi.Core.Entities;
using OpenWeatherMapApi.Core.Interfaces;

namespace OpenWeatherMapApi.Infrastructure.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly WeatherDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(
            HttpClient httpClient,
            WeatherDbContext context,
            IConfiguration configuration,
            ILogger<WeatherService> logger)
        {
            _httpClient = httpClient;
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<WeatherApiResponse?> GetWeatherByCityAsync(string cityName)
        {
            try
            {
                // First try to consume the internal OpenWeatherMap service
                var internalServiceUrl = _configuration["OpenWeatherMap:InternalServiceUrl"];
                if (!string.IsNullOrEmpty(internalServiceUrl))
                {
                    var internalUrl = $"{internalServiceUrl}/Api/Weather/city/{cityName}";
                    var internalResponse = await _httpClient.GetAsync(internalUrl);

                    if (internalResponse.IsSuccessStatusCode)
                    {
                        var internalContent = await internalResponse.Content.ReadAsStringAsync();
                        var internalWeatherData = JsonSerializer.Deserialize<WeatherApiResponse>(internalContent, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                        if (internalWeatherData != null)
                        {
                            _logger.LogInformation("Weather data obtained from internal service for city: {CityName}", cityName);
                            return internalWeatherData;
                        }
                    }
                }

                // Fallback to external OpenWeatherMap API
                var apiKey = _configuration["OpenWeatherMap:ApiKey"];
                var baseUrl = _configuration["OpenWeatherMap:BaseUrl"];

                if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_API_KEY_HERE")
                {
                    _logger.LogWarning("OpenWeatherMap API key not configured");
                    return null;
                }

                var url = $"{baseUrl}/weather?q={cityName}&appid={apiKey}&units=metric";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var weatherData = JsonSerializer.Deserialize<WeatherApiResponse>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    _logger.LogInformation("Weather data obtained from external API for city: {CityName}", cityName);
                    return weatherData;
                }
                else
                {
                    _logger.LogError("Error calling external OpenWeatherMap API: {StatusCode}", response.StatusCode);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting weather data for city: {CityName}", cityName);
                return null;
            }
        }

        public async Task<WeatherApiResponse?> GetWeatherByCoordinatesAsync(decimal latitude, decimal longitude)
        {
            try
            {
                var apiKey = _configuration["OpenWeatherMap:ApiKey"];
                var baseUrl = _configuration["OpenWeatherMap:BaseUrl"];

                if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_API_KEY_HERE")
                {
                    _logger.LogWarning("OpenWeatherMap API key not configured");
                    return null;
                }

                var url = $"{baseUrl}/weather?lat={latitude}&lon={longitude}&appid={apiKey}&units=metric";
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var weatherData = JsonSerializer.Deserialize<WeatherApiResponse>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    _logger.LogInformation("Weather data obtained for coordinates: {Latitude}, {Longitude}", latitude, longitude);
                    return weatherData;
                }
                else
                {
                    _logger.LogError("Error calling OpenWeatherMap API: {StatusCode}", response.StatusCode);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting weather data for coordinates: {Latitude}, {Longitude}", latitude, longitude);
                return null;
            }
        }

        public async Task<WeatherDto> SaveWeatherAsync(WeatherApiResponse weatherData)
        {
            try
            {
                var weatherEntity = new Weather
                {
                    CityName = weatherData.CityName,
                    Country = weatherData.Country,
                    Temperature = weatherData.Temperature,
                    FeelsLike = weatherData.FeelsLike,
                    Description = weatherData.Description,
                    Humidity = weatherData.Humidity,
                    WindSpeed = weatherData.WindSpeed,
                    Icon = weatherData.Icon,
                    Date = weatherData.Date,
                    ConsultedAt = DateTime.UtcNow
                };

                _context.Weathers.Add(weatherEntity);
                await _context.SaveChangesAsync();

                return new WeatherDto
                {
                    Id = weatherEntity.Id,
                    CityName = weatherEntity.CityName,
                    Country = weatherEntity.Country,
                    Temperature = weatherEntity.Temperature,
                    FeelsLike = weatherEntity.FeelsLike,
                    Description = weatherEntity.Description,
                    Humidity = weatherEntity.Humidity,
                    WindSpeed = weatherEntity.WindSpeed,
                    Icon = weatherEntity.Icon,
                    Date = weatherEntity.Date,
                    ConsultedAt = weatherEntity.ConsultedAt
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving weather data for city: {CityName}", weatherData.CityName);
                throw;
            }
        }
    }
}