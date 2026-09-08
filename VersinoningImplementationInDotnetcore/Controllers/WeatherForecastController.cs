using Microsoft.AspNetCore.Mvc;

namespace VersinoningImplementationInDotnetcore.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
    }
}
----------------
https://us06web.zoom.us/rec/share/Nbhek6HU5jqCz2x-Ji3BAlLchMeSzERXVkTZzWlDE_SsTfK6i5wb1p_FNn0CJ30F.E0xgIx74zhMY6uWx?from=hub
Passcode: Ds0#5RQ&
    -------------------
    https://us06web.zoom.us/rec/share/UI7QFNOwR7yoYJyiwUZMeDYSl0MBvrj6JmNdpD62WbxkuJWhfhLgEZbsbXTLTziY.oc5-4iqrc2O1twtW?startTime=1788401364000
Passcode: q!hLUJ5C
------------------------
https://us06web.zoom.us/rec/share/pLM4FrhVBsJByQDuByU-MG4il0R81HLOVMTb7mKHBHQgR-X-WfG35gvh-3ZMxw43.C0eZv_Jt9vjsBglk?startTime=1788487682000
Passcode: =1xUGMp&
    ____________________________
    
