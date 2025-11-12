using MachineTest.Backend.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MachineTest.Backend.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Location> Locations { get; set; } = null!;
    public DbSet<Weather> Weather { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Location>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.HasMany(l => l.WeatherRecords)
                .WithOne(w => w.Location!)
                .HasForeignKey(w => w.LocationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Weather>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}