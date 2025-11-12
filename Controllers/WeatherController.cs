using MachineTest.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachineTest.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WeatherController : ControllerBase
{
    private readonly IWeatherRepository _repo;
    public WeatherController(IWeatherRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _repo.GetAllCurrentWeatherAsync();
        var dto = list.Select(w => new
        {
            w.LocationId,
            LocationName = w.Location?.Name,
            Temperature = w.Temperature,
            Humidity = w.Humidity,
            WindSpeed = w.WindSpeed,
            Precipitation = w.Precipitation,
            UpdatedAt = w.UpdatedAt
        });
        return Ok(dto);
    }

    [HttpGet("{locationId:int}")]
    public async Task<IActionResult> GetByLocation(int locationId)
    {
        var w = await _repo.GetCurrentWeatherByLocationAsync(locationId);
        if (w == null) return NotFound();
        var dto = new WeatherDto(w.Id, w.Temperature, w.Humidity, w.WindSpeed, w.Precipitation, w.UpdatedAt);
        return Ok(dto);
    }

    // Admin endpoints to add weather data (could be hooked to scheduled job or external ingestion)
    [HttpPost("{locationId:int}")]
    public async Task<IActionResult> AddWeather(int locationId, [FromBody] WeatherCreateRequest req)
    {
        var weather = new Weather
        {
            LocationId = locationId,
            Temperature = req.Temperature,
            Humidity = req.Humidity,
            WindSpeed = req.WindSpeed,
            Precipitation = req.Precipitation,
            UpdatedAt = DateTime.UtcNow
        };

        await _repo.AddWeatherAsync(weather);
        return CreatedAtAction(nameof(GetByLocation), new { locationId }, new WeatherDto(weather.Id, weather.Temperature, weather.Humidity, weather.WindSpeed, weather.Precipitation, weather.UpdatedAt));
    }

    public record WeatherCreateRequest(double Temperature, double Humidity, double WindSpeed, double Precipitation);
}