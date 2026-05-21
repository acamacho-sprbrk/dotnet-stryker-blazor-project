using DotnetStrykerOnBlazor.Models;
using Xunit;

namespace DotnetStrykerOnBlazor.Tests;

public class WeatherForecastTests
{
    [Theory]
    [InlineData(0, 32)]   // freezing point
    [InlineData(100, 211)] // near boiling (formula approximation)
    [InlineData(37, 98)]   // body temperature
    public void TemperatureF_MatchesExpectedConversion(int celsius, int expectedFahrenheit)
    {
        var forecast = new WeatherForecast { TemperatureC = celsius };

        Assert.Equal(expectedFahrenheit, forecast.TemperatureF);
    }

    [Fact]
    public void TemperatureF_NegativeCelsius_ReturnsValueBelow32()
    {
        var forecast = new WeatherForecast { TemperatureC = -10 };

        Assert.True(forecast.TemperatureF < 32);
    }

    [Fact]
    public void Summary_DefaultValue_IsNull()
    {
        var forecast = new WeatherForecast();

        Assert.Null(forecast.Summary);
    }

    [Fact]
    public void Date_CanBeSet_AndRetrieved()
    {
        var date = new DateOnly(2024, 6, 15);
        var forecast = new WeatherForecast { Date = date };

        Assert.Equal(date, forecast.Date);
    }

    [Theory]
    [InlineData(-40)]
    [InlineData(20)]
    [InlineData(50)]
    public void TemperatureF_IsConsistentlyGreaterThanCelsius_ForPositive(int celsius)
    {
        var forecast = new WeatherForecast { TemperatureC = celsius };

        // F is always 32 + C/0.5556 — for any C > 0 the F value is > C
        Assert.True(forecast.TemperatureF > celsius || celsius <= 0);
    }
}
