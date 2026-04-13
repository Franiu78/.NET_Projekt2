using API;
using System.Collections.ObjectModel;

namespace Gui;

public partial class MainPage : ContentPage
{
    private const string ApiKey = "177c5157b4839bd6c0e1b7096975c90e";

    private readonly WeatherDbContext _dbContext = new();
    private readonly WeatherRepository _repository;
    private readonly OpenWeatherApiClient _apiClient = new();

    private string? _currentFilterCity;

    public ObservableCollection<CityEntity> Cities { get; } = new();
    public ObservableCollection<WeatherMeasurementEntity> Searches { get; } = new();

    public MainPage()
    {
        InitializeComponent();
        _repository = new WeatherRepository(_dbContext);

        CitiesCollectionView.ItemsSource = Cities;
        SearchesCollectionView.ItemsSource = Searches;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await InitializeAsync();
    }

    /// Inicjalizuje bazę i ładuje wszystkie sekcje ekranu.
    private async Task InitializeAsync()
    {
        await _dbContext.Database.EnsureCreatedAsync();
        await ReloadDashboardAsync(_currentFilterCity);
    }

    /// Pobiera pogodę z API, zapisuje ją do bazy i odświeża widok.
    private async void OnFetchAndSaveClicked(object sender, EventArgs e)
    {
        var city = CityEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(city))
        {
            StatusLabel.Text = "Podaj nazwę miasta.";
            return;
        }

        try
        {
            StatusLabel.Text = "Pobieranie danych...";

            var todo = await _apiClient.GetTodoAsync(city, ApiKey);
            if (todo is null)
            {
                StatusLabel.Text = "Nie udało się pobrać danych pogodowych.";
                return;
            }

            await _repository.SaveMeasurementAsync(todo);
            UpdateCurrentResult(todo);

            _currentFilterCity = city;
            FilterEntry.Text = city;

            await ReloadDashboardAsync(_currentFilterCity);
            StatusLabel.Text = $"Zapisano wynik dla: {todo.CityName}.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Błąd: {ex.Message}";
        }
    }

    /// Odświeża wszystkie listy na ekranie, zachowując bieżący filtr miasta.
    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        _currentFilterCity = FilterEntry.Text?.Trim();
        await ReloadDashboardAsync(_currentFilterCity);
        StatusLabel.Text = "Dane odświeżone.";
    }

    /// Ustawia filtr historii na wybrane miasto.
    private async void OnFilterClicked(object sender, EventArgs e)
    {
        _currentFilterCity = FilterEntry.Text?.Trim();
        await ReloadDashboardAsync(_currentFilterCity);

        StatusLabel.Text = string.IsNullOrWhiteSpace(_currentFilterCity)
            ? "Nie podano miasta do filtrowania." 
            : $"Filtr ustawiony na: {_currentFilterCity}.";
    }

    /// Czyści filtr miasta i pokazuje całą historię.
    private async void OnClearFilterClicked(object sender, EventArgs e)
    {
        _currentFilterCity = null;
        FilterEntry.Text = string.Empty;
        await ReloadDashboardAsync(null);
        StatusLabel.Text = "Filtr wyczyszczony.";
    }

    /// Odświeża listę miast i zapisanych pomiarów na podstawie filtra.
    private async Task ReloadDashboardAsync(string? cityFilter)
    {
        var cities = await _repository.GetCitiesAsync();
        var searches = await _repository.GetMeasurementsAsync(cityFilter);

        Cities.Clear();
        foreach (var city in cities)
        {
            Cities.Add(city);
        }

        Searches.Clear();
        foreach (var search in searches)
        {
            Searches.Add(search);
        }
    }

    /// Uzupełnia panel z aktualnym wynikiem ostatnio pobraną pogodą.
    private void UpdateCurrentResult(Todo todo)
    {
        CurrentCityLabel.Text = todo.CityName;
        CurrentCountryLabel.Text = todo.Country;
        CurrentTemperatureLabel.Text = $"{todo.Temperature:F1} C";
        CurrentWeatherLabel.Text = todo.WeatherDescription;
        CurrentCoordinatesLabel.Text = $"Lon: {todo.Lon:F4}, Lat: {todo.Lat:F4}";
    }
}