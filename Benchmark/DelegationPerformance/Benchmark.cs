using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmark.DelegationPerformance;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net472)]
[SimpleJob(RuntimeMoniker.Net80)]
public class Benchmark
{
    private readonly Foo _foo = new();
    private int _result;

    [Benchmark(Baseline = true)]
    public void DirectCall()
    {
        _foo.Increment();
        _foo.Increment();
    }

    [Benchmark]
    public void DirectCallWithRef()
    {
        _foo.Increment(ref _result);
        _foo.Increment();
    }

    [Benchmark]
    public void DelegateCallWithStatic()
    {
        _foo.Increment(StaticDelegate);
    }

    [Benchmark]
    public void DelegateCallWithFoo()
    {
        _foo.Increment(_ => FooDelegate());
    }

    [Benchmark]
    public void DelegateCallWithResult()
    {
        _foo.Increment(ResultDelegate);
    }

    [Benchmark]
    public void ClosureCallWithStatic()
    {
        _foo.Increment(static f => f.Increment());
    }

    [Benchmark]
    public void ClosureCallWithFoo()
    {
        _foo.Increment(_ => _foo.Increment());
    }

    [Benchmark]
    public void ClosureCallWithResult()
    {
        _foo.Increment(f => _result = f.Increment());
    }

    [Benchmark]
    public void ClosureCallWithRef()
    {
        _foo.Increment(f => f.Increment(ref _result));
    }

    private void FooDelegate()
    {
        _foo.Increment();
    }

    private void ResultDelegate(Foo foo)
    {
        _result = _foo.Increment();
    }

    private static void StaticDelegate(Foo foo)
    {
        foo.Increment();
    }
}