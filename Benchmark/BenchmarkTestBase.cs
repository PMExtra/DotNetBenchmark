using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using Xunit.Abstractions;

namespace Benchmark;

public abstract class BenchmarkTestBase(ITestOutputHelper output)
{
    public void Report(Summary summary)
    {
        using var writer = new StringWriter();
        var logger = new TextLogger(writer);
        MarkdownExporter.Console.ExportToLog(summary, logger);
        output.WriteLine(writer.ToString());
    }
}