using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DotnetStrykerOnBlazor;
using DotnetStrykerOnBlazor.ViewModels;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddTransient<CounterViewModel>();
builder.Services.AddTransient<WeatherViewModel>();
builder.Services.AddTransient<CalculatorViewModel>();

await builder.Build().RunAsync();