using System.Runtime.CompilerServices;

namespace Benchmark.StructInterfaceBoxing;

public static class FooExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Increment(this IFoo foo)
    {
        return foo.Add(1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GenericIncrement<T>(this ref T foo) where T : struct, IFoo
    {
        return foo.Add(1);
    }
}