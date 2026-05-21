using DotnetStrykerOnBlazor.ViewModels;

namespace DotnetStrykerOnBlazor.Tests;

public class CounterViewModelTests
{
    [Fact]
    public void Count_InitialValue_IsZero()
    {
        var vm = new CounterViewModel();

        Assert.Equal(0, vm.Count);
    }

    [Fact]
    public void Increment_IncreasesCountByOne()
    {
        var vm = new CounterViewModel();

        vm.Increment();

        Assert.Equal(1, vm.Count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(10)]
    public void Increment_CalledMultipleTimes_AccumulatesCount(int times)
    {
        var vm = new CounterViewModel();

        for (var i = 0; i < times; i++)
            vm.Increment();

        Assert.Equal(times, vm.Count);
    }

    [Fact]
    public void Reset_AfterIncrements_ResetsCountToZero()
    {
        var vm = new CounterViewModel();
        vm.Increment();
        vm.Increment();

        vm.Reset();

        Assert.Equal(0, vm.Count);
    }

    [Fact]
    public void Reset_WhenCountIsAlreadyZero_RemainsZero()
    {
        var vm = new CounterViewModel();

        vm.Reset();

        Assert.Equal(0, vm.Count);
    }

    [Fact]
    public void Increment_AfterReset_CountsFromZero()
    {
        var vm = new CounterViewModel();
        vm.Increment();
        vm.Increment();
        vm.Reset();

        vm.Increment();

        Assert.Equal(1, vm.Count);
    }

    [Fact]
    public void Reset_CanBeCalledMultipleTimes_AlwaysReturnsZero()
    {
        var vm = new CounterViewModel();
        vm.Increment();

        vm.Reset();
        vm.Reset();

        Assert.Equal(0, vm.Count);
    }

    [Theory]
    [InlineData(5, 2, 2)]
    [InlineData(10, 4, 4)]
    [InlineData(3, 3, 3)]
    public void IncrementThenReset_LeavesExpectedCount(int incrementsBefore, int incrementsAfterReset, int expected)
    {
        var vm = new CounterViewModel();
        for (var i = 0; i < incrementsBefore; i++)
            vm.Increment();

        vm.Reset();

        for (var i = 0; i < incrementsAfterReset; i++)
            vm.Increment();

        Assert.Equal(expected, vm.Count);
    }
}


