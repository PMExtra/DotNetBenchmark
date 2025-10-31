using System.Runtime.CompilerServices;

namespace Benchmark.StructInterfaceBoxing;

public interface IFoo
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    int Add(int n);
}