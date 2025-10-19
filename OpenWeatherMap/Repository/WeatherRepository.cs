using OpenWeatherMapWebService.Interface;
using OpenWeatherMapWebService.Models;
using System.Text.Json;

namespace OpenWeatherMapWebService.Repository
{
    public class WeatherRepository :  IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";

        public WeatherRepository(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiKey = _configuration["OpenWeatherMap:ApiKey"];
        }

        public async Task<WeatherResponse> GetWeatherByCity(string city)
        {
            try
            {
                var url = $"{BaseUrl}?q={city}&appid={_apiKey}&units=metric&lang=es";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Error al obtener datos del clima: {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var weatherData = JsonSerializer.Deserialize<OpenWeatherMapResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return MapToWeatherResponse(weatherData);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar la solicitud: {ex.Message}");
            }
        }

        private WeatherResponse MapToWeatherResponse(OpenWeatherMapResponse data)
        {
            // Convertir a hora local de República Dominicana (UTC-4)
            var dominicanTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                DateTime.UtcNow,
                "Atlantic Standard Time");

            return new WeatherResponse
            {
                CityName = data.Name,
                Country = data.Sys.Country,
                Temperature = Math.Round(data.Main.Temp, 1),
                FeelsLike = Math.Round(data.Main.Feels_Like, 1),
                Description = data.Weather.FirstOrDefault()?.Description ?? "Sin descripción",
                Humidity = data.Main.Humidity,
                WindSpeed = data.Wind.Speed,
                Icon = data.Weather.FirstOrDefault()?.Icon ?? "",
                Date = dominicanTime.ToString("dd-MM-yyyy hh:mm tt",
                    new System.Globalization.CultureInfo("es-DO"))
                    .Replace("AM", "a. m.")
                    .Replace("PM", "p. m.")
            };
        }
    }
}
