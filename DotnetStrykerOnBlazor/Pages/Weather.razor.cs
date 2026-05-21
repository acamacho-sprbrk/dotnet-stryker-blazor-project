using DotnetStrykerOnBlazor.ViewModels;
using Microsoft.AspNetCore.Components;

namespace DotnetStrykerOnBlazor.Pages;

public partial class Weather
{
    [Inject]
    private WeatherViewModel ViewModel { get; set; } = null!;

    protected override async Task OnInitializedAsync()
    {
        await ViewModel.LoadForecastsAsync();
    }
}

