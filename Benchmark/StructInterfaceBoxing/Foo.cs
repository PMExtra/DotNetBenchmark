using System.Runtime.CompilerServices;

namespace Benchmark.StructInterfaceBoxing;

public struct Foo : IFoo
{
    private int _value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int Add(int n)
    {
        return _value += n;
    }
}