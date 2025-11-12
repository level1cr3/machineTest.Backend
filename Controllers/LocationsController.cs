using MachineTest.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MachineTest.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LocationsController : ControllerBase
{
    private readonly IWeatherRepository _repo;
    public LocationsController(IWeatherRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var locations = await _repo.GetAllLocationsWithWeatherAsync();
        var dto = locations.Select(l =>
        {
            var latest = l.WeatherRecords.OrderByDescending(w => w.UpdatedAt).FirstOrDefault();
            WeatherDto? w = latest is null ? null : new WeatherDto(latest.Id, latest.Temperature, latest.Humidity, latest.WindSpeed, latest.Precipitation, latest.UpdatedAt);
            return new LocationReadDto(l.Id, l.Name, l.Latitude, l.Longitude, w);
        });
        return Ok(dto);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var loc = await _repo.GetLocationWithWeatherAsync(id);
        if (loc == null) return NotFound();
        var latest = loc.WeatherRecords.OrderByDescending(w => w.UpdatedAt).FirstOrDefault();
        var w = latest is null ? null : new WeatherDto(latest.Id, latest.Temperature, latest.Humidity, latest.WindSpeed, latest.Precipitation, latest.UpdatedAt);
        return Ok(new LocationReadDto(loc.Id, loc.Name, loc.Latitude, loc.Longitude, w));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LocationCreateDto dto)
    {
        var loc = new Location { Name = dto.Name, Latitude = dto.Latitude, Longitude = dto.Longitude };
        var created = await _repo.CreateLocationAsync(loc);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, new { created.Id, created.Name, created.Latitude, created.Longitude });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] LocationUpdateDto dto)
    {
        var loc = await _repo.GetLocationWithWeatherAsync(id);
        if (loc == null) return NotFound();
        loc.Name = dto.Name;
        loc.Latitude = dto.Latitude;
        loc.Longitude = dto.Longitude;
        await _repo.UpdateLocationAsync(loc);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var loc = await _repo.GetLocationWithWeatherAsync(id);
        if (loc == null) return NotFound();
        await _repo.DeleteLocationAsync(loc);
        return NoContent();
    }
}