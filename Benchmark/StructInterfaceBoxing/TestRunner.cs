using BenchmarkDotNet.Running;
using Xunit.Abstractions;

namespace Benchmark.StructInterfaceBoxing;

public class TestRunner(ITestOutputHelper output) : BenchmarkTestBase(output)
{
    [Fact]
    public void RunBenchmark()
    {
        Report(BenchmarkRunner.Run<Benchmark>());
    }
}