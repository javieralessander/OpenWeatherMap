using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OpenWeatherMapApi.Core.Entities
{
    public class Weather
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CityName { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Country { get; set; } = string.Empty;

        [Column(TypeName = "decimal(5,2)")]
        public decimal Temperature { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal FeelsLike { get; set; }

        [Required]
        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        public int Humidity { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal WindSpeed { get; set; }

        [MaxLength(10)]
        public string Icon { get; set; } = string.Empty;

        public DateTime ConsultedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string Date { get; set; } = string.Empty;
    }
}