using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;

namespace API;

public class WeatherRepository
{
    private readonly WeatherDbContext _dbContext;

    public WeatherRepository(WeatherDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// Zapisuje nowy pomiar pogody do bazy danych, dodając miasto jeśli go nie ma.
    public async Task SaveMeasurementAsync(Todo todo)
    {
        var normalizedCity = todo.CityName.Trim().ToLower();
        var normalizedCountry = todo.Country.Trim().ToLower();

        var city = await _dbContext.Cities
            .FirstOrDefaultAsync(c =>
                c.Name.ToLower() == normalizedCity &&
                c.Country.ToLower() == normalizedCountry);

        if (city is null)
        {
            city = new CityEntity
            {
                Name = todo.CityName,
                Country = todo.Country,
                Lon = todo.Lon,
                Lat = todo.Lat,
            };
            _dbContext.Cities.Add(city);
            await _dbContext.SaveChangesAsync();
        }

        var measurement = new WeatherMeasurementEntity
        {
            CityId = city.Id,
            Temperature = todo.Temperature,
            WeatherDescription = todo.WeatherDescription,
            MeasuredAtUtc = DateTime.UtcNow,
        };

        _dbContext.WeatherMeasurements.Add(measurement);
        await _dbContext.SaveChangesAsync();
    }

    /// Pobiera wszystkie miasta zapisane w bazie, posortowane alfabetycznie.
    public async Task<List<CityEntity>> GetCitiesAsync()
    {
        return await _dbContext.Cities
            .AsNoTracking()
            .OrderBy(city => city.Name)
            .ToListAsync();
    }

    /// Pobiera wszystkie zapisane pomiary, opcjonalnie tylko dla wybranego miasta.
    public async Task<List<WeatherMeasurementEntity>> GetMeasurementsAsync(string? cityName = null)
    {
        var query = await _dbContext.WeatherMeasurements
            .Include(measurement => measurement.City)
            .AsNoTracking()
            .ToListAsync();

        if (string.IsNullOrWhiteSpace(cityName))
        {
            return query
                .OrderByDescending(measurement => measurement.MeasuredAtUtc)
                .ToList();
        }

        var normalizedCity = NormalizeText(cityName);
        return query
            .Where(measurement => NormalizeText(measurement.City.Name) == normalizedCity)
            .OrderByDescending(measurement => measurement.MeasuredAtUtc)
            .ToList();
    }

    /// Pobiera historię wszystkich pomiarów dla danego miasta, sortując od najnowszych.
    public async Task<List<WeatherMeasurementEntity>> GetCityHistoryAsync(string cityName)
    {
        return await GetMeasurementsAsync(cityName);
    }
/// Normalizuje tekst na potrzeby wyszukiwania: zamienia polskie znaki i ignoruje wielkość liter.
    private static string NormalizeText(string text)
    {
        var preprocessed = text
            .Trim()
            .ToLowerInvariant()
            .Replace('ł', 'l')
            .Replace('ą', 'a')
            .Replace('ć', 'c')
            .Replace('ę', 'e')
            .Replace('ń', 'n')
            .Replace('ó', 'o')
            .Replace('ś', 's')
            .Replace('ż', 'z')
            .Replace('ź', 'z');

        var formD = preprocessed.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(formD.Length);

        foreach (var ch in formD)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(ch);
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
}