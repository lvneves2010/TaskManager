using Microsoft.AspNetCore.Mvc;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Congelante", "Muito frio", "Frio", "Fresco", "Ameno",
            "Morno", "Quente", "Muito quente", "Escaldante", "Tórrido"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            var count = 5; // quantas previsões vamos gerar
            _logger.LogInformation("Gerando {Count} previsões em {Time}", count, DateTime.Now);

            var rng = Random.Shared;
            var result = Enumerable.Range(1, count).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = rng.Next(-10, 41), // entre -10 e 40 graus
                Summary = Summaries[rng.Next(Summaries.Length)]
            })
            .ToArray();

            return result;
        }

        // endpoint extra simples pra testar resposta de texto
        [HttpGet("hello")]
        public ActionResult<string> Hello()
        {
            _logger.LogDebug("Endpoint /hello chamado");
            return Ok("Olá, Leonardo — API rodando!");
        }
    }

    // modelo (se já não existir no projeto, mantenha; se existir, ignore duplicação)
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
        public string? Summary { get; set; }
    }
}
