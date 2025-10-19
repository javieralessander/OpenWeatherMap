using OpenWeatherMapWebService.Models;

namespace OpenWeatherMapWebService.Interface
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetWeatherByCity(string city);
    }
}
