using MachineTest.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace MachineTest.Backend.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        // If data already exists, skip seeding
        if (await db.Locations.AnyAsync())
            return;

        var locations = new List<Location>
        {
            new() { Name = "New York", Latitude = 40.7128, Longitude = -74.0060 },
            new() { Name = "London", Latitude = 51.5074, Longitude = -0.1278 },
            new() { Name = "Tokyo", Latitude = 35.6895, Longitude = 139.6917 },
            new() { Name = "Sydney", Latitude = -33.8688, Longitude = 151.2093 },
            new() { Name = "Mumbai", Latitude = 19.0760, Longitude = 72.8777 },
        };

        db.Locations.AddRange(locations);
        await db.SaveChangesAsync();

        var random = new Random();
        var weatherData = new List<Weather>();

        foreach (var loc in locations)
        {
            // Add 3 sample weather records per location
            for (int i = 0; i < 3; i++)
            {
                weatherData.Add(new Weather
                {
                    LocationId = loc.Id,
                    Temperature = Math.Round(random.NextDouble() * 35 + 5, 1), // 5°C–40°C
                    Humidity = Math.Round(random.NextDouble() * 60 + 20, 1),
                    WindSpeed = Math.Round(random.NextDouble() * 15, 1),
                    Precipitation = Math.Round(random.NextDouble() * 10, 1),
                    UpdatedAt = DateTime.UtcNow.AddHours(-i * 6)
                });
            }
        }

        db.Weather.AddRange(weatherData);
        await db.SaveChangesAsync();
    }
}