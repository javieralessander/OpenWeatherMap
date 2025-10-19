using OpenWeatherMapApi.Core.DTOs;

namespace OpenWeatherMapApi.Core.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherApiResponse?> GetWeatherByCityAsync(string cityName);
        Task<WeatherApiResponse?> GetWeatherByCoordinatesAsync(decimal latitude, decimal longitude);
        Task<WeatherDto> SaveWeatherAsync(WeatherApiResponse weatherData);
    }
}