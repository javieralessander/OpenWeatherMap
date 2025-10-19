namespace OpenWeatherMapWebService.Models
{
    public class WeatherResponse
    {
        public string CityName { get; set; }
        public string Country { get; set; }
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public string Description { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public string Icon { get; set; }
        public string Date { get; set; }
    }
}
