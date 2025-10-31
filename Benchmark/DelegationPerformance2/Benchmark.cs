using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmark.DelegationPerformance2;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net472)]
[SimpleJob(RuntimeMoniker.Net80)]
public class Benchmark
{
    private readonly Bar _bar = new();
    private readonly Foo _foo = new();

    [Benchmark(Baseline = true)]
    public void Repeat()
    {
        _bar.Repeat(_foo.Add, 5);
    }

    [Benchmark]
    public void RepeatByStruct()
    {
        _bar.RepeatByCallback(new StructCallback(_foo), 5);
    }
}