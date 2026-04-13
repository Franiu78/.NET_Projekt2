using API;

// Główny punkt wejścia aplikacji pogodowej - menu do pobierania danych z API i przechowywania historii w bazie.

var apiKey = "177c5157b4839bd6c0e1b7096975c90e";
var weatherApi = new OpenWeatherApiClient();
using var db = new WeatherDbContext();
await db.Database.EnsureCreatedAsync();
var repository = new WeatherRepository(db);

while (true)
{
	Console.WriteLine();
	Console.WriteLine("=== MENU ===");
	Console.WriteLine("1. Pobierz pogode i zapisz do bazy");
	Console.WriteLine("2. Pokaz historie pomiarow miasta");
	Console.WriteLine("0. Wyjscie");
	Console.Write("Wybor: ");
	var choice = Console.ReadLine();

	if (choice == "0")
	{
		break;
	}

	if (choice == "1")
	{
		Console.Write("Podaj miasto (np. Wroclaw): ");
		var city = Console.ReadLine();
		if (string.IsNullOrWhiteSpace(city))
		{
			Console.WriteLine("Nie podano miasta.");
			continue;
		}

		try
		{
			var todo = await weatherApi.GetTodoAsync(city, apiKey);
			if (todo is null)
			{
				Console.WriteLine("Nie udalo sie pobrac danych pogodowych.");
				continue;
			}

			await repository.SaveMeasurementAsync(todo);

			Console.WriteLine("Zapisano do bazy:");
			Console.WriteLine(todo);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Blad podczas wywolania API: {ex.Message}");
		}

		continue;
	}

	if (choice == "2")
	{
		Console.Write("Podaj miasto do historii: ");
		var city = Console.ReadLine();
		if (string.IsNullOrWhiteSpace(city))
		{
			Console.WriteLine("Nie podano miasta.");
			continue;
		}

		var history = await repository.GetCityHistoryAsync(city);
		if (history.Count == 0)
		{
			Console.WriteLine("Brak zapisanych pomiarow dla tego miasta.");
			continue;
		}

		Console.WriteLine($"Historia pomiarow dla: {history[0].City.Name} ({history[0].City.Country})");
		foreach (var item in history)
		{
			Console.WriteLine($"[{item.MeasuredAtUtc:u}] Temp: {item.Temperature} C, Pogoda: {item.WeatherDescription}");
		}

		continue;
	}

	Console.WriteLine("Nieznana opcja.");
}
