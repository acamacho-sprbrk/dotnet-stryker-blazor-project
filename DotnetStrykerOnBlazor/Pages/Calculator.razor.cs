using DotnetStrykerOnBlazor.ViewModels;
using Microsoft.AspNetCore.Components;

namespace DotnetStrykerOnBlazor.Pages;

public partial class Calculator
{
    [Inject]
    private CalculatorViewModel ViewModel { get; set; } = null!;
}

