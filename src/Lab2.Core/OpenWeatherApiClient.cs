using System.Text.Json;

namespace API;

public class OpenWeatherApiClient
{
    private readonly HttpClient _httpClient = new();

    /// Pobiera dane pogodowe z OpenWeather API i mapuje je do obiektu Todo.
    public async Task<Todo?> GetTodoAsync(string city, string apiKey)
    {
        var encodedCity = Uri.EscapeDataString(city);
        var url = $"https://api.openweathermap.org/data/2.5/weather?q={encodedCity}&units=metric&lang=pl&appid={apiKey}";

        var response = await _httpClient.GetAsync(url);
        var payload = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Blad HTTP {(int)response.StatusCode}: {response.ReasonPhrase}");
            Console.WriteLine(payload);
            return null;
        }

        var weatherResponse = JsonSerializer.Deserialize<WeatherResponse>(
            payload,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (weatherResponse is null)
        {
            return null;
        }

        return new Todo
        {
            Lon = weatherResponse.Coord.Lon,
            Lat = weatherResponse.Coord.Lat,
            CityName = weatherResponse.Name,
            Country = weatherResponse.Sys.Country,
            Temperature = weatherResponse.Main.Temp,
            WeatherDescription = weatherResponse.Weather.Count > 0
                ? weatherResponse.Weather[0].Description
                : "Brak opisu pogody"
        };
    }
}