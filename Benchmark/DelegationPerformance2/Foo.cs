namespace Benchmark.DelegationPerformance2;

public class Foo
{
    public int Value { get; set; }

    public void Add(int n)
    {
        Value += n;
    }
}