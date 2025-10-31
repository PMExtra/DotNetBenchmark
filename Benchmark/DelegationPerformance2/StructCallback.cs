namespace Benchmark.DelegationPerformance2;

public readonly struct StructCallback(Foo foo) : ICallback
{
    public void DoSomething(int n)
    {
        foo.Add(n);
    }
}