namespace API;

/// Model do deserializacji głównej odpowiedzi OpenWeather API.
public class WeatherResponse
{
    public CoordInfo Coord { get; set; } = new();
    public List<WeatherInfo> Weather { get; set; } = [];
    public MainInfo Main { get; set; } = new();
    public SysInfo Sys { get; set; } = new();
    public string Name { get; set; } = string.Empty;
}

/// Współrzędne geograficzne (długość i szerokość geograficzna).
public class CoordInfo
{
    public double Lon { get; set; }
    public double Lat { get; set; }
}

/// Główne parametry pogodowe (temperatura, wilgotność, etc).
public class MainInfo
{
    public double Temp { get; set; }
}

/// Informacja o kraju.
public class SysInfo
{
    public string Country { get; set; } = string.Empty;
}

/// Opis warunku pogodowego (np. bezchmurnie, zachmurzenie).
public class WeatherInfo
{
    public string Description { get; set; } = string.Empty;
}

/// Model do przechowywania i wyświetlania danych pogodowych z wybranym miastem.
public class Todo
{
    public double Lon { get; set; }
    public double Lat { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public string WeatherDescription { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"Miasto: {CityName} ({Country})\n" +
               $"Wspolrzedne: lon={Lon}, lat={Lat}\n" +
               $"Temperatura: {Temperature} C\n" +
               $"Pogoda: {WeatherDescription}";
    }
}