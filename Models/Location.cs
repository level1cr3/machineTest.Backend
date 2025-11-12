

// File: WeatherDashboard.Api/Models/Location.cs
using MachineTest.Backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MachineTest.Backend.Models;


public class Location
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public ICollection<Weather> WeatherRecords { get; set; } = new List<Weather>();
}


public class Weather
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int LocationId { get; set; }
    public Location? Location { get; set; }

    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public double WindSpeed { get; set; }
    public double Precipitation { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}



public record LocationCreateDto(string Name, double Latitude, double Longitude);
public record LocationUpdateDto(string Name, double Latitude, double Longitude);
public record LocationReadDto(int Id, string Name, double Latitude, double Longitude, WeatherDto? CurrentWeather);
public record WeatherDto(int Id, double Temperature, double Humidity, double WindSpeed, double Precipitation, DateTime UpdatedAt);



public interface ITokenService
{
    string CreateToken(ApplicationUser user);
}


public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    public TokenService(IConfiguration config) => _config = config;

    public string CreateToken(ApplicationUser user)
    {
        var jwtSection = _config.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSection["Key"]!);
        var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["ExpiryMinutes"] ?? "60")),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}


public interface IWeatherRepository
{
    Task<IEnumerable<Location>> GetAllLocationsWithWeatherAsync();
    Task<Location?> GetLocationWithWeatherAsync(int id);
    Task<Location> CreateLocationAsync(Location loc);
    Task UpdateLocationAsync(Location loc);
    Task DeleteLocationAsync(Location loc);

    Task<IEnumerable<Weather>> GetAllCurrentWeatherAsync();
    Task<Weather?> GetCurrentWeatherByLocationAsync(int locationId);
    Task AddWeatherAsync(Weather weather);
}


public class WeatherRepository : IWeatherRepository
{
    private readonly ApplicationDbContext _db;
    public WeatherRepository(ApplicationDbContext db) => _db = db;

    public async Task<Location> CreateLocationAsync(Location loc)
    {
        _db.Locations.Add(loc);
        await _db.SaveChangesAsync();
        return loc;
    }

    public async Task DeleteLocationAsync(Location loc)
    {
        _db.Locations.Remove(loc);
        await _db.SaveChangesAsync();
    }

    public async Task<IEnumerable<Location>> GetAllLocationsWithWeatherAsync()
    {
        var locations = await _db.Locations
            .Include(l => l.WeatherRecords.OrderByDescending(w => w.UpdatedAt).Take(1))
            .ToListAsync();
        return locations;
    }

    public async Task<Location?> GetLocationWithWeatherAsync(int id)
    {
        return await _db.Locations
            .Where(l => l.Id == id)
            .Include(l => l.WeatherRecords.OrderByDescending(w => w.UpdatedAt).Take(1))
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Weather>> GetAllCurrentWeatherAsync()
    {
        // For each location, get latest weather record
        var latest = await _db.Weather
            .Include(w => w.Location)
            .GroupBy(w => w.LocationId)
            .Select(g => g.OrderByDescending(w => w.UpdatedAt).FirstOrDefault()!)
            .ToListAsync();
        return latest!;
    }

    public async Task<Weather?> GetCurrentWeatherByLocationAsync(int locationId)
    {
        return await _db.Weather
            .Where(w => w.LocationId == locationId)
            .OrderByDescending(w => w.UpdatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task AddWeatherAsync(Weather weather)
    {
        _db.Weather.Add(weather);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateLocationAsync(Location loc)
    {
        _db.Locations.Update(loc);
        await _db.SaveChangesAsync();
    }
}