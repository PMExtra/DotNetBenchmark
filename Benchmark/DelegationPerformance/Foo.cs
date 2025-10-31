namespace Benchmark.DelegationPerformance;

public class Foo
{
    public int Count { get; set; }

    public int Increment()
    {
        return ++Count;
    }

    public int Increment(Action<Foo> doSomething)
    {
        doSomething(this);
        return ++Count;
    }

    public void Increment(ref int result)
    {
        result = ++Count;
    }
}