namespace DotnetStrykerOnBlazor.ViewModels;

public class CounterViewModel
{
    public int Count { get; private set; }

    public void Increment() => Count++;

    public void Reset() => Count = 0;
}

