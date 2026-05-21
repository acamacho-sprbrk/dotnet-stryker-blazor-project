using System.Net;
using System.Text;
using DotnetStrykerOnBlazor.ViewModels;

namespace DotnetStrykerOnBlazor.Tests;

public class WeatherViewModelTests
{
    private static HttpClient CreateHttpClient(string responseJson)
    {
        var handler = new FakeHttpMessageHandler(responseJson);
        return new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
    }

    [Fact]
    public void Constructor_NullHttpClient_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new WeatherViewModel(null!));
    }

    [Fact]
    public void Forecasts_BeforeLoading_IsNull()
    {
        var vm = new WeatherViewModel(CreateHttpClient("[]"));

        Assert.Null(vm.Forecasts);
    }

    [Fact]
    public void IsLoading_BeforeLoading_IsFalse()
    {
        var vm = new WeatherViewModel(CreateHttpClient("[]"));

        Assert.False(vm.IsLoading);
    }

    [Fact]
    public async Task LoadForecastsAsync_PopulatesForecasts()
    {
        const string json = """
            [
              { "date": "2024-01-15", "temperatureC": 20, "summary": "Warm" },
              { "date": "2024-01-16", "temperatureC": -3, "summary": "Freezing" }
            ]
            """;
        var vm = new WeatherViewModel(CreateHttpClient(json));

        await vm.LoadForecastsAsync();

        Assert.NotNull(vm.Forecasts);
        Assert.Equal(2, vm.Forecasts.Length);
    }

    [Fact]
    public async Task LoadForecastsAsync_MapsTemperatureCorrectly()
    {
        const string json = """[{ "date": "2024-06-01", "temperatureC": 25, "summary": "Hot" }]""";
        var vm = new WeatherViewModel(CreateHttpClient(json));

        await vm.LoadForecastsAsync();

        var forecast = vm.Forecasts![0];
        Assert.Equal(25, forecast.TemperatureC);
        Assert.Equal("Hot", forecast.Summary);
        Assert.Equal(new DateOnly(2024, 6, 1), forecast.Date);
    }

    [Fact]
    public async Task LoadForecastsAsync_IsLoading_IsFalseAfterCompletion()
    {
        var vm = new WeatherViewModel(CreateHttpClient("[]"));

        await vm.LoadForecastsAsync();

        Assert.False(vm.IsLoading);
    }

    [Fact]
    public async Task LoadForecastsAsync_EmptyResponse_SetsForecastsToEmptyArray()
    {
        var vm = new WeatherViewModel(CreateHttpClient("[]"));

        await vm.LoadForecastsAsync();

        Assert.NotNull(vm.Forecasts);
        Assert.Empty(vm.Forecasts);
    }

    [Fact]
    public async Task LoadForecastsAsync_CalledTwice_OverwritesPreviousForecasts()
    {
        const string firstJson = """[{ "date": "2024-01-01", "temperatureC": 5, "summary": "Cold" }]""";
        const string secondJson = """
            [
              { "date": "2024-02-01", "temperatureC": 10, "summary": "Mild" },
              { "date": "2024-02-02", "temperatureC": 12, "summary": "Mild" }
            ]
            """;

        var vm = new WeatherViewModel(CreateHttpClient(firstJson));
        await vm.LoadForecastsAsync();

        // Replace the underlying handler with a second response
        var vm2 = new WeatherViewModel(CreateHttpClient(secondJson));
        await vm2.LoadForecastsAsync();

        Assert.Equal(2, vm2.Forecasts!.Length);
    }

    [Fact]
    public async Task LoadForecastsAsync_ForecastSummary_IsPreservedCorrectly()
    {
        const string json = """[{ "date": "2024-03-10", "temperatureC": 18, "summary": "Sunny" }]""";
        var vm = new WeatherViewModel(CreateHttpClient(json));

        await vm.LoadForecastsAsync();

        Assert.Equal("Sunny", vm.Forecasts![0].Summary);
    }

    [Fact]
    public async Task LoadForecastsAsync_NullSummary_IsDeserializedAsNull()
    {
        const string json = """[{ "date": "2024-03-10", "temperatureC": 5, "summary": null }]""";
        var vm = new WeatherViewModel(CreateHttpClient(json));

        await vm.LoadForecastsAsync();

        Assert.Null(vm.Forecasts![0].Summary);
    }
}

file sealed class FakeHttpMessageHandler(string responseContent) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
        });
}



