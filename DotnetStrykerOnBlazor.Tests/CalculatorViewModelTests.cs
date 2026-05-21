using DotnetStrykerOnBlazor.ViewModels;
using Xunit;

namespace DotnetStrykerOnBlazor.Tests;

public class CalculatorViewModelTests
{
    private static CalculatorViewModel CreateSut() => new();

    // ── Initial state ──────────────────────────────────────────────────────

    [Fact]
    public void InitialState_DisplayValueIsZero()
    {
        var vm = CreateSut();

        Assert.Equal("0", vm.DisplayValue);
    }

    [Fact]
    public void InitialState_ExpressionIsEmpty()
    {
        var vm = CreateSut();

        Assert.Equal(string.Empty, vm.Expression);
    }

    [Fact]
    public void InitialState_HasErrorIsFalse()
    {
        var vm = CreateSut();

        Assert.False(vm.HasError);
    }

    // ── PressDigit ─────────────────────────────────────────────────────────

    [Fact]
    public void PressDigit_NullArgument_ThrowsArgumentNullException()
    {
        var vm = CreateSut();

        Assert.Throws<ArgumentNullException>(() => vm.PressDigit(null!));
    }

    [Fact]
    public void PressDigit_SingleDigit_ReplacesInitialZero()
    {
        var vm = CreateSut();

        vm.PressDigit("5");

        Assert.Equal("5", vm.DisplayValue);
    }

    [Fact]
    public void PressDigit_MultipleDigits_AppendsCorrectly()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressDigit("2");

        vm.PressDigit("3");

        Assert.Equal("123", vm.DisplayValue);
    }

    [Fact]
    public void PressDigit_ZeroWhenDisplayIsZero_RemainsZero()
    {
        var vm = CreateSut();

        vm.PressDigit("0");

        Assert.Equal("0", vm.DisplayValue);
    }

    [Fact]
    public void PressDigit_AfterOperator_StartsNewEntry()
    {
        var vm = CreateSut();
        vm.PressDigit("5");
        vm.PressOperator("+");

        vm.PressDigit("3");

        Assert.Equal("3", vm.DisplayValue);
    }

    [Fact]
    public void PressDigit_WhenHasError_IsIgnored()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals(); // triggers error

        vm.PressDigit("9");

        Assert.True(vm.HasError);
        Assert.Equal("Error", vm.DisplayValue);
    }

    // ── PressDecimalPoint ──────────────────────────────────────────────────

    [Fact]
    public void PressDecimalPoint_OnFreshEntry_ProducesZeroDot()
    {
        var vm = CreateSut();

        vm.PressDecimalPoint();

        Assert.Equal("0.", vm.DisplayValue);
    }

    [Fact]
    public void PressDecimalPoint_AfterDigits_AppendsDecimalSeparator()
    {
        var vm = CreateSut();
        vm.PressDigit("1");

        vm.PressDecimalPoint();

        Assert.Equal("1.", vm.DisplayValue);
    }

    [Fact]
    public void PressDecimalPoint_WhenAlreadyHasDecimal_IsIgnored()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressDecimalPoint();

        vm.PressDecimalPoint();

        Assert.Equal("1.", vm.DisplayValue);
    }

    [Fact]
    public void PressDecimalPoint_AfterOperator_StartsNewDecimalEntry()
    {
        var vm = CreateSut();
        vm.PressDigit("5");
        vm.PressOperator("+");

        vm.PressDecimalPoint();

        Assert.Equal("0.", vm.DisplayValue);
    }

    [Fact]
    public void PressDecimalPoint_WhenHasError_IsIgnored()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals();

        vm.PressDecimalPoint();

        Assert.Equal("Error", vm.DisplayValue);
    }

    // ── PressOperator ──────────────────────────────────────────────────────

    [Fact]
    public void PressOperator_NullArgument_ThrowsArgumentNullException()
    {
        var vm = CreateSut();

        Assert.Throws<ArgumentNullException>(() => vm.PressOperator(null!));
    }

    [Fact]
    public void PressOperator_SetsExpression()
    {
        var vm = CreateSut();
        vm.PressDigit("5");

        vm.PressOperator("+");

        Assert.Equal("5 +", vm.Expression);
    }

    [Fact]
    public void PressOperator_WhenHasError_IsIgnored()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals(); // triggers error, Expression = "1 / 0 ="
        var expressionBeforeCall = vm.Expression;

        vm.PressOperator("+"); // should be ignored

        Assert.True(vm.HasError);
        Assert.Equal(expressionBeforeCall, vm.Expression); // expression is unchanged
    }

    // ── PressEquals ────────────────────────────────────────────────────────

    [Fact]
    public void PressEquals_WithNoPendingOperator_IsNoOp()
    {
        var vm = CreateSut();
        vm.PressDigit("5");

        vm.PressEquals();

        Assert.Equal("5", vm.DisplayValue);
        Assert.Equal(string.Empty, vm.Expression);
    }

    [Theory]
    [InlineData("5", "+", "3", "8")]
    [InlineData("10", "-", "4", "6")]
    [InlineData("6", "*", "7", "42")]
    [InlineData("15", "/", "3", "5")]
    [InlineData("1", "+", "0", "1")]
    public void PressEquals_BasicArithmetic_ReturnsCorrectResult(
        string first, string op, string second, string expected)
    {
        var vm = CreateSut();
        foreach (var ch in first) vm.PressDigit(ch.ToString());
        vm.PressOperator(op);
        foreach (var ch in second) vm.PressDigit(ch.ToString());

        vm.PressEquals();

        Assert.Equal(expected, vm.DisplayValue);
    }

    [Fact]
    public void PressEquals_DivideByZero_SetsHasError()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");

        vm.PressEquals();

        Assert.True(vm.HasError);
        Assert.Equal("Error", vm.DisplayValue);
    }

    [Fact]
    public void PressEquals_SetsExpressionWithOperandsAndSign()
    {
        var vm = CreateSut();
        vm.PressDigit("4");
        vm.PressOperator("+");
        vm.PressDigit("6");

        vm.PressEquals();

        Assert.Equal("4 + 6 =", vm.Expression);
    }

    [Fact]
    public void PressEquals_WithDecimalOperands_ComputesCorrectly()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressDecimalPoint();
        vm.PressDigit("5");
        vm.PressOperator("+");
        vm.PressDigit("2");
        vm.PressDecimalPoint();
        vm.PressDigit("5");

        vm.PressEquals();

        Assert.Equal("4", vm.DisplayValue);
    }

    [Fact]
    public void PressEquals_WhenHasError_IsIgnored()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals();

        vm.PressEquals(); // second call while in error state

        Assert.True(vm.HasError);
    }

    // ── PressClear ─────────────────────────────────────────────────────────

    [Fact]
    public void PressClear_ResetsDisplayToZero()
    {
        var vm = CreateSut();
        vm.PressDigit("9");

        vm.PressClear();

        Assert.Equal("0", vm.DisplayValue);
    }

    [Fact]
    public void PressClear_ResetsExpression()
    {
        var vm = CreateSut();
        vm.PressDigit("5");
        vm.PressOperator("+");

        vm.PressClear();

        Assert.Equal(string.Empty, vm.Expression);
    }

    [Fact]
    public void PressClear_ClearsErrorState()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals();

        vm.PressClear();

        Assert.False(vm.HasError);
        Assert.Equal("0", vm.DisplayValue);
    }

    [Fact]
    public void PressClear_AllowsNewCalculationAfterError()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals();
        vm.PressClear();

        vm.PressDigit("2");
        vm.PressOperator("+");
        vm.PressDigit("3");
        vm.PressEquals();

        Assert.Equal("5", vm.DisplayValue);
    }

    // ── PressNegate ────────────────────────────────────────────────────────

    [Fact]
    public void PressNegate_PositiveNumber_AddsMinusSign()
    {
        var vm = CreateSut();
        vm.PressDigit("5");

        vm.PressNegate();

        Assert.Equal("-5", vm.DisplayValue);
    }

    [Fact]
    public void PressNegate_NegativeNumber_RemovesMinusSign()
    {
        var vm = CreateSut();
        vm.PressDigit("5");
        vm.PressNegate();

        vm.PressNegate();

        Assert.Equal("5", vm.DisplayValue);
    }

    [Fact]
    public void PressNegate_OnZero_IsNoOp()
    {
        var vm = CreateSut();

        vm.PressNegate();

        Assert.Equal("0", vm.DisplayValue);
    }

    [Fact]
    public void PressNegate_WhenHasError_IsIgnored()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressOperator("/");
        vm.PressDigit("0");
        vm.PressEquals();

        vm.PressNegate();

        Assert.Equal("Error", vm.DisplayValue);
    }

    // ── Full flow ──────────────────────────────────────────────────────────

    [Fact]
    public void FullFlow_SequentialOperations_ProduceCorrectResults()
    {
        // 12 * 3 = 36, then clear, then 100 - 58 = 42
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressDigit("2");
        vm.PressOperator("*");
        vm.PressDigit("3");
        vm.PressEquals();
        Assert.Equal("36", vm.DisplayValue);

        vm.PressClear();
        vm.PressDigit("1");
        vm.PressDigit("0");
        vm.PressDigit("0");
        vm.PressOperator("-");
        vm.PressDigit("5");
        vm.PressDigit("8");
        vm.PressEquals();

        Assert.Equal("42", vm.DisplayValue);
    }

    [Fact]
    public void FullFlow_NegativeOperand_ComputesCorrectly()
    {
        var vm = CreateSut();
        vm.PressDigit("1");
        vm.PressDigit("0");
        vm.PressNegate();  // -10
        vm.PressOperator("+");
        vm.PressDigit("3");

        vm.PressEquals();

        Assert.Equal("-7", vm.DisplayValue);
    }
}

