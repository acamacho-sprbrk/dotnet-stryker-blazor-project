using System.Globalization;

namespace DotnetStrykerOnBlazor.ViewModels;

public class CalculatorViewModel
{
    private double _firstOperand;
    private string? _pendingOperator;
    private bool _isNewEntry = true;

    public string DisplayValue { get; private set; } = "0";
    public string Expression { get; private set; } = string.Empty;
    public bool HasError { get; private set; }

    public void PressDigit(string digit)
    {
        ArgumentNullException.ThrowIfNull(digit);

        if (HasError)
            return;

        if (_isNewEntry)
        {
            DisplayValue = digit;
            _isNewEntry = false;
        }
        else
        {
            DisplayValue = DisplayValue == "0" ? digit : DisplayValue + digit;
        }
    }

    public void PressDecimalPoint()
    {
        if (HasError)
            return;

        if (_isNewEntry)
        {
            DisplayValue = "0.";
            _isNewEntry = false;
            return;
        }

        if (!DisplayValue.Contains('.'))
            DisplayValue += ".";
    }

    public void PressOperator(string op)
    {
        ArgumentNullException.ThrowIfNull(op);

        if (HasError)
            return;

        _firstOperand = double.Parse(DisplayValue, CultureInfo.InvariantCulture);
        _pendingOperator = op;
        Expression = $"{_firstOperand:G} {op}";
        _isNewEntry = true;
    }

    public void PressEquals()
    {
        if (_pendingOperator is null || HasError)
            return;

        var secondOperand = double.Parse(DisplayValue, CultureInfo.InvariantCulture);
        var result = Compute(_firstOperand, _pendingOperator, secondOperand);

        Expression = $"{_firstOperand:G} {_pendingOperator} {secondOperand:G} =";

        if (double.IsNaN(result) || double.IsInfinity(result))
        {
            HasError = true;
            DisplayValue = "Error";
        }
        else
        {
            DisplayValue = result.ToString("G", CultureInfo.InvariantCulture);
        }

        _pendingOperator = null;
        _isNewEntry = true;
    }

    public void PressClear()
    {
        DisplayValue = "0";
        Expression = string.Empty;
        _firstOperand = 0;
        _pendingOperator = null;
        _isNewEntry = true;
        HasError = false;
    }

    public void PressNegate()
    {
        if (HasError || DisplayValue == "0")
            return;

        DisplayValue = DisplayValue.StartsWith('-')
            ? DisplayValue[1..]
            : $"-{DisplayValue}";
    }

    private static double Compute(double left, string op, double right) => op switch
    {
        "+" => left + right,
        "-" => left - right,
        "*" => left * right,
        "/" when right == 0 => double.NaN,
        "/" => left / right,
        _ => right
    };
}

