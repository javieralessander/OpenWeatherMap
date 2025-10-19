using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenWeatherMapApi.Infrastructure.Data;
using OpenWeatherMapApi.Core.DTOs;
using OpenWeatherMapApi.Core.Interfaces;
using OpenWeatherMapApi.Core.Entities;

namespace OpenWeatherMapApi.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherDbContext _context;
        private readonly IWeatherService _weatherService;
        private readonly ILogger<WeatherController> _logger;

        public WeatherController(
            WeatherDbContext context,
            IWeatherService weatherService,
            ILogger<WeatherController> logger)
        {
            _context = context;
            _weatherService = weatherService;
            _logger = logger;
        }

        /// <summary>
        /// Obtiene el clima actual de una ciudad desde el web service y lo guarda en la base de datos
        /// </summary>
        /// <param name="cityName">Nombre de la ciudad</param>
        /// <returns>Datos meteorológicos actuales</returns>
        [HttpGet("current/{cityName}")]
        public async Task<ActionResult<ApiResponse<WeatherDto>>> GetCurrentWeather(string cityName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cityName))
                {
                    return BadRequest(ApiResponse<WeatherDto>.ErrorResult("El nombre de la ciudad es requerido"));
                }

                var weatherData = await _weatherService.GetWeatherByCityAsync(cityName);
                if (weatherData == null)
                {
                    return NotFound(ApiResponse<WeatherDto>.ErrorResult("No se encontraron datos meteorológicos para esta ciudad"));
                }

                // Guardar en la base de datos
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

                var result = new WeatherDto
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

                return Ok(ApiResponse<WeatherDto>.SuccessResult(result, "Datos meteorológicos obtenidos y guardados exitosamente"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener datos meteorológicos para {CityName}", cityName);
                return StatusCode(500, ApiResponse<WeatherDto>.ErrorResult("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene el historial meteorológico con paginación
        /// </summary>
        /// <param name="cityName">Nombre de la ciudad (opcional)</param>
        /// <param name="pageNumber">Número de página</param>
        /// <param name="pageSize">Tamaño de página</param>
        /// <returns>Historial meteorológico paginado</returns>
        [HttpGet("history")]
        public async Task<ActionResult<ApiResponse<PaginatedResponse<WeatherDto>>>> GetWeatherHistory(
            [FromQuery] string? cityName = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0 || pageSize > 100) pageSize = 10;

                var query = _context.Weathers.AsQueryable();

                if (!string.IsNullOrEmpty(cityName))
                {
                    query = query.Where(w => w.CityName.ToLower().Contains(cityName.ToLower()));
                }

                var totalRecords = await query.CountAsync();
                var weatherHistory = await query
                    .OrderByDescending(w => w.ConsultedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(w => new WeatherDto
                    {
                        Id = w.Id,
                        CityName = w.CityName,
                        Country = w.Country,
                        Temperature = w.Temperature,
                        FeelsLike = w.FeelsLike,
                        Description = w.Description,
                        Humidity = w.Humidity,
                        WindSpeed = w.WindSpeed,
                        Icon = w.Icon,
                        Date = w.Date,
                        ConsultedAt = w.ConsultedAt
                    })
                    .ToListAsync();

                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var paginatedResponse = new PaginatedResponse<WeatherDto>
                {
                    Data = weatherHistory,
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    HasPreviousPage = pageNumber > 1,
                    HasNextPage = pageNumber < totalPages
                };

                return Ok(ApiResponse<PaginatedResponse<WeatherDto>>.SuccessResult(paginatedResponse));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el historial meteorológico");
                return StatusCode(500, ApiResponse<PaginatedResponse<WeatherDto>>.ErrorResult("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Crea un registro meteorológico manualmente
        /// </summary>
        /// <param name="createWeatherDto">Datos meteorológicos</param>
        /// <returns>Registro creado</returns>
        [HttpPost]
        public async Task<ActionResult<ApiResponse<WeatherDto>>> CreateWeather(CreateWeatherDto createWeatherDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    return BadRequest(ApiResponse<WeatherDto>.ErrorResult("Datos inválidos", errors));
                }

                var weatherEntity = new Weather
                {
                    CityName = createWeatherDto.CityName,
                    Country = createWeatherDto.Country,
                    Temperature = createWeatherDto.Temperature,
                    FeelsLike = createWeatherDto.FeelsLike,
                    Description = createWeatherDto.Description,
                    Humidity = createWeatherDto.Humidity,
                    WindSpeed = createWeatherDto.WindSpeed,
                    Icon = createWeatherDto.Icon,
                    Date = createWeatherDto.Date,
                    ConsultedAt = DateTime.UtcNow
                };

                _context.Weathers.Add(weatherEntity);
                await _context.SaveChangesAsync();

                var result = new WeatherDto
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

                return CreatedAtAction(nameof(GetWeatherHistory), new { },
                    ApiResponse<WeatherDto>.SuccessResult(result, "Registro meteorológico creado exitosamente"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el registro meteorológico");
                return StatusCode(500, ApiResponse<WeatherDto>.ErrorResult("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Obtiene un registro meteorológico por ID
        /// </summary>
        /// <param name="id">ID del registro</param>
        /// <returns>Registro meteorológico</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<WeatherDto>>> GetWeather(int id)
        {
            try
            {
                var weather = await _context.Weathers.FindAsync(id);
                if (weather == null)
                {
                    return NotFound(ApiResponse<WeatherDto>.ErrorResult("Registro meteorológico no encontrado"));
                }

                var result = new WeatherDto
                {
                    Id = weather.Id,
                    CityName = weather.CityName,
                    Country = weather.Country,
                    Temperature = weather.Temperature,
                    FeelsLike = weather.FeelsLike,
                    Description = weather.Description,
                    Humidity = weather.Humidity,
                    WindSpeed = weather.WindSpeed,
                    Icon = weather.Icon,
                    Date = weather.Date,
                    ConsultedAt = weather.ConsultedAt
                };

                return Ok(ApiResponse<WeatherDto>.SuccessResult(result));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el registro meteorológico con ID {WeatherId}", id);
                return StatusCode(500, ApiResponse<WeatherDto>.ErrorResult("Error interno del servidor"));
            }
        }

        /// <summary>
        /// Elimina un registro meteorológico
        /// </summary>
        /// <param name="id">ID del registro</param>
        /// <returns>Confirmación de eliminación</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object>>> DeleteWeather(int id)
        {
            try
            {
                var weather = await _context.Weathers.FindAsync(id);
                if (weather == null)
                {
                    return NotFound(ApiResponse<object>.ErrorResult("Registro meteorológico no encontrado"));
                }

                _context.Weathers.Remove(weather);
                await _context.SaveChangesAsync();

                return Ok(ApiResponse<object>.SuccessResult(null, "Registro eliminado exitosamente"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el registro meteorológico con ID {WeatherId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("Error interno del servidor"));
            }
        }
    }
}