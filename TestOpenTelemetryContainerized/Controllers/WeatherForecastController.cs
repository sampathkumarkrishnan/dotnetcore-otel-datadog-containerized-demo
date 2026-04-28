using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace TestOpenTelemetryContainerized.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            _logger.LogInformation(
                "WeatherForecast GET started. TraceId: {TraceId}, Controller: {Controller}",
                HttpContext.TraceIdentifier,
                nameof(WeatherForecastController));

            var forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();

            _logger.LogWarning(
                "WeatherForecast GET test warning log. Generated {ForecastCount} records.",
                forecasts.Length);

            _logger.LogError(
                "WeatherForecast GET test error log for Datadog validation. TraceId: {TraceId}",
                HttpContext.TraceIdentifier);

            return forecasts;
        }
    }
}
