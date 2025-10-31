using System.Runtime.CompilerServices;

namespace Benchmark.InterfaceMethodInlining;

public interface IFoo
{
    long BaseAdd(long n);

    long FinalAdd(long n);
}

public class FooBase : IFoo
{
    protected virtual long Value { get; set; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public virtual long BaseAdd(long n)
    {
        return Value += n;
    }

    public virtual long FinalAdd(long n)
    {
        throw new NotImplementedException();
    }
}

public sealed class FooFinal : FooBase
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override long FinalAdd(long n)
    {
        return Value += n;
    }
}

public static class FooExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long BaseIncrement(this IFoo foo)
    {
        return foo.BaseAdd(1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long FinalIncrement(this IFoo foo)
    {
        return foo.FinalAdd(1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long GenericBaseIncrement<TFoo>(this TFoo foo) where TFoo : IFoo
    {
        return foo.BaseAdd(1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long GenericFinalIncrement<TFoo>(this TFoo foo) where TFoo : IFoo
    {
        return foo.FinalAdd(1);
    }
}