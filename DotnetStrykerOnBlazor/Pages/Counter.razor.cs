using DotnetStrykerOnBlazor.ViewModels;
using Microsoft.AspNetCore.Components;

namespace DotnetStrykerOnBlazor.Pages;

public partial class Counter
{
    [Inject]
    private CounterViewModel ViewModel { get; set; } = null!;
}

