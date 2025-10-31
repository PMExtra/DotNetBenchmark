using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

#pragma warning disable CA1822
#pragma warning disable CA1859
#pragma warning disable IDE0090

namespace Benchmark.InterfaceMethodInlining;

[SimpleJob(RuntimeMoniker.Net472)]
[SimpleJob(RuntimeMoniker.Net80)]
public class Benchmark
{
    private readonly FooBase _baseFoo = new FooFinal();
    private readonly FooFinal _finalFoo = new FooFinal();
    private readonly IFoo _iFoo = new FooFinal();

    [Benchmark(Baseline = true)]
    public void FinalAddByFinalClass()
    {
        _finalFoo.FinalAdd(1);
    }

    [Benchmark]
    public void FinalAddByBaseClass()
    {
        _baseFoo.FinalAdd(1);
    }

    [Benchmark]
    public void FinalAddByInterface()
    {
        _iFoo.FinalAdd(1);
    }

    [Benchmark]
    public void FinalAddByExtension()
    {
        _finalFoo.FinalIncrement();
    }

    [Benchmark]
    public void FinalAddByGenericExtension()
    {
        _finalFoo.GenericFinalIncrement();
    }

    [Benchmark]
    public void BaseAddByFinalClass()
    {
        _finalFoo.BaseAdd(1);
    }

    [Benchmark]
    public void BaseAddByBaseClass()
    {
        _baseFoo.BaseAdd(1);
    }

    [Benchmark]
    public void BaseAddByInterface()
    {
        _iFoo.BaseAdd(1);
    }

    [Benchmark]
    public void BaseAddByExtension()
    {
        _finalFoo.BaseIncrement();
    }

    [Benchmark]
    public void BaseAddByGenericExtension()
    {
        _finalFoo.GenericBaseIncrement();
    }
}