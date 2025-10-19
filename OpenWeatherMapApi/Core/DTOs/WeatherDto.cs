using System.ComponentModel.DataAnnotations;

namespace OpenWeatherMapApi.Core.DTOs
{
    public class WeatherDto
    {
        public int Id { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public decimal Temperature { get; set; }
        public decimal FeelsLike { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Humidity { get; set; }
        public decimal WindSpeed { get; set; }
        public string Icon { get; set; } = string.Empty;
        public DateTime ConsultedAt { get; set; }
        public string Date { get; set; } = string.Empty;
    }

    public class CreateWeatherDto
    {
        [Required(ErrorMessage = "El nombre de la ciudad es requerido")]
        [StringLength(100, ErrorMessage = "El nombre de la ciudad no puede exceder 100 caracteres")]
        public string CityName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El país es requerido")]
        [StringLength(10, ErrorMessage = "El país no puede exceder 10 caracteres")]
        public string Country { get; set; } = string.Empty;

        [Required(ErrorMessage = "La temperatura es requerida")]
        [Range(-100, 100, ErrorMessage = "La temperatura debe estar entre -100 y 100 grados")]
        public decimal Temperature { get; set; }

        [Required(ErrorMessage = "La sensación térmica es requerida")]
        [Range(-100, 100, ErrorMessage = "La sensación térmica debe estar entre -100 y 100 grados")]
        public decimal FeelsLike { get; set; }

        [Required(ErrorMessage = "La descripción es requerida")]
        [StringLength(200, ErrorMessage = "La descripción no puede exceder 200 caracteres")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "La humedad es requerida")]
        [Range(0, 100, ErrorMessage = "La humedad debe estar entre 0 y 100%")]
        public int Humidity { get; set; }

        [Required(ErrorMessage = "La velocidad del viento es requerida")]
        [Range(0, 500, ErrorMessage = "La velocidad del viento debe estar entre 0 y 500")]
        public decimal WindSpeed { get; set; }

        [StringLength(10, ErrorMessage = "El icono no puede exceder 10 caracteres")]
        public string Icon { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "La fecha no puede exceder 50 caracteres")]
        public string Date { get; set; } = string.Empty;
    }

    public class WeatherApiResponse
    {
        public string CityName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public decimal Temperature { get; set; }
        public decimal FeelsLike { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Humidity { get; set; }
        public decimal WindSpeed { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
    }
}