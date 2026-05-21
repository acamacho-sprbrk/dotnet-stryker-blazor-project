using System.Net.Http.Json;
using DotnetStrykerOnBlazor.Models;

namespace DotnetStrykerOnBlazor.ViewModels;

public class WeatherViewModel
{
    private readonly HttpClient _httpClient;

    public WeatherForecast[]? Forecasts { get; private set; }

    public bool IsLoading { get; private set; }

    public WeatherViewModel(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }

    public async Task LoadForecastsAsync()
    {
        IsLoading = true;
        Forecasts = await _httpClient.GetFromJsonAsync<WeatherForecast[]>("sample-data/weather.json");
        IsLoading = false;
    }
}

