using Microsoft.AspNetCore.Mvc;
using OpenWeatherMapWebService.Interface;

namespace OpenWeatherMapWebService.Controllers
{
    [ApiController]
    [Route("Api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        private readonly ILogger<WeatherController> _logger;

        public WeatherController(IWeatherService weatherService, ILogger<WeatherController> logger)
        {
            _weatherService = weatherService;
            _logger = logger;
        }

        [HttpGet("city/{city}")]
        public async Task<IActionResult> GetWeatherByCity(string city)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(city))
                {
                    return BadRequest(new { message = "El nombre de la ciudad es requerido" });
                }

                var weather = await _weatherService.GetWeatherByCity(city);
                return Ok(weather);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el clima para la ciudad: {City}", city);
                return NotFound(new { message = "No se pudo encontrar información del clima para esta ciudad" });
            }
        }
    }
}
