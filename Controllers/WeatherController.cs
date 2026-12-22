
namespace BrezyWeather.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherController : ControllerBase
{
    private readonly ILogger<WeatherController> _logger;
    private readonly WeatherDbContext weatherContext;

    public WeatherController(ILogger<WeatherController> logger, WeatherDbContext weatherContext)
    {
        _logger = logger;
        weatherContext.Database.EnsureCreated();
        this.weatherContext = weatherContext;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Weather>> GetWeather()
    {
        var weather = weatherContext.Weather;

        if (weather == null)
        {
            return new List<Weather>();
        }

        return weather.ToList();
    }

    [HttpPost]
    public ActionResult<Weather> AddWeather(Weather weather)
    {
        if (weather == null)
        {
            return BadRequest();
        }

        if(weatherContext.Weather == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Weather database not initialized");
        }

        weatherContext.Weather.Add(weather);
        weatherContext.SaveChanges();

        return Ok(weather);
    }

    [HttpGet("{id}")]
    public ActionResult<Weather> GetWeather(int id)
    {
        if(weatherContext.Weather == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Weather database not initialized");
        }

        var weather = weatherContext.Weather.FirstOrDefault(x => x.ID == id);
        if (weather == null)
        {
            return NotFound();
        }

        return weather;
    }

    [HttpPut("{id}")]
    public ActionResult<Weather> UpdateWeather(int id, Weather updated)
    {
        if (weatherContext.Weather == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Weather database not initialized");
        }

        var weather = weatherContext.Weather.FirstOrDefault(x => x.ID == id);
        if (weather == null)
        {
            return NotFound();
        }

        weather.Time = updated.Time;
        weather.Temperature = updated.Temperature;
        weather.Humidity = updated.Humidity;
        weather.AirQuality = updated.AirQuality;
        weatherContext.SaveChanges();

        return Ok(weather);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteWeather(int id)
    {
        if (weatherContext.Weather == null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, "Weather database not initialized");
        }

        var weather = weatherContext.Weather.FirstOrDefault(x => x.ID == id);
        if (weather == null)
        {
            return NotFound();
        }

        weatherContext.Weather.Remove(weather);
        weatherContext.SaveChanges();

        return NoContent();
    }
}
