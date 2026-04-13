using Microsoft.EntityFrameworkCore;
using System.IO;

namespace API;

public class CityEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Lon { get; set; }
    public double Lat { get; set; }
    public List<WeatherMeasurementEntity> Measurements { get; set; } = [];
}

public class WeatherMeasurementEntity
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public CityEntity City { get; set; } = null!;
    public double Temperature { get; set; }
    public string WeatherDescription { get; set; } = string.Empty;
    public DateTime MeasuredAtUtc { get; set; }
}

public class WeatherDbContext : DbContext
{
    public DbSet<CityEntity> Cities => Set<CityEntity>();
    public DbSet<WeatherMeasurementEntity> WeatherMeasurements => Set<WeatherMeasurementEntity>();

    private static string DatabasePath
    {
        get
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "PlatformyProgramistyczne",
                "Lab2");

            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "weather.db");
        }
    }

    /// Konfiguruje połączenie do bazy SQLite (weather.db).
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DatabasePath}");
    }

    /// Definiuje relacje między encjami: Ciudad ma wiele WeatherMeasurements (1:N z kaskadowym usuwaniem).
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CityEntity>()
            .HasMany(c => c.Measurements)
            .WithOne(m => m.City)
            .HasForeignKey(m => m.CityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}