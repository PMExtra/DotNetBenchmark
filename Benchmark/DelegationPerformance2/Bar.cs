namespace Benchmark.DelegationPerformance2;

public class Bar
{
    public int Step { get; set; }

    public void Repeat(Action<int> doSomething, int count)
    {
        for (var i = 0; i < count; i++) doSomething(Step);
    }

    public void RepeatByCallback<TCallback>(TCallback callback, int count) where TCallback : struct, ICallback
    {
        for (var i = 0; i < count; i++) callback.DoSomething(Step);
    }
}