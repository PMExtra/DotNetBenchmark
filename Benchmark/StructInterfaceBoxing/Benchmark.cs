using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmark.StructInterfaceBoxing;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net472)]
[SimpleJob(RuntimeMoniker.Net80)]
public class Benchmark
{
    private static Foo _foo;

    // 0.5~0.6ns
    [Benchmark(Baseline = true)]
    public void DirectCall()
    {
        _foo.Add(1);
    }

    // NET8.0: 1~1.5ns
    // NET472: 2~3ns
    [Benchmark]
    public void InterfaceExtensionCall()
    {
        _foo.Increment();
    }

    // 0~0.03ns ???
    [Benchmark]
    public void GenericExtensionCall()
    {
        _foo.GenericIncrement();
    }
}