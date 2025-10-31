using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Benchmark.ArrayVsDictionary;

[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net472)]
[SimpleJob(RuntimeMoniker.Net80)]
public class Benchmark
{
    private readonly Random _random = new();

    private (string key, object? value)[] _arrayData = null!;
    private Dictionary<string, object?> _dictData = null!;

    [Params(4, 8, 16, 32)] public int ItemsCount;

    [GlobalSetup]
    public void Setup()
    {
        _arrayData = new (string, object?)[ItemsCount];
        _dictData = new Dictionary<string, object?>(ItemsCount);

        for (var i = 0; i < ItemsCount; i++)
        {
            var key = $"Key{i}";
            object value = i;
            _arrayData[i] = (key, value);
            _dictData[key] = value;
        }
    }

    [Benchmark(Baseline = true)]
    public object? ArrayLookup()
    {
        var key = RandomKey();
        var data = _arrayData;
        for (var i = 0; i < data.Length; i++)
            if (data[i].key == key)
                return data[i].value;
        return null;
    }

    [Benchmark]
    public object? DictionaryLookup()
    {
        return _dictData.TryGetValue(RandomKey(), out var value) ? value : null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private string RandomKey()
    {
        return $"Key{_random.Next(ItemsCount)}";
    }
}