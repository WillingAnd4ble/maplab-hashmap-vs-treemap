using BenchmarkDotNet.Attributes;
using MapLab;

namespace MapLab.Bench;

/// <summary>
/// Experiment 1: is a hashmap faster than linear search, and from what size N?
/// Each benchmark does <see cref="Probes"/> lookups of random existing keys, and
/// BenchmarkDotNet reports the time PER LOOKUP (OperationsPerInvoke).
/// </summary>
[MemoryDiagnoser]
public class LookupBenchmarks
{
    private const int Probes = 1_000;

    [Params(1,2,3,4, 8, 16, 32, 64, 128, 1024, 10000)]
    public int N;

    private LinearMap<int, int> _linear = null!;
    private Dictionary<int, int> _dict = null!;
    private int[] _probeKeys = null!;

    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random(42); // fixed seed, so runs are reproducible

        // Keys 0..N-1 inserted in shuffled order.
        int[] keys = Enumerable.Range(0, N).ToArray();
        rng.Shuffle(keys);

        _linear = new LinearMap<int, int>();
        _dict = new Dictionary<int, int>();
        foreach (int k in keys)
        {
            _linear.Add(k, k * 10);
            _dict.Add(k, k * 10);
        }

        // Keys to look up: random keys that exist.
        _probeKeys = new int[Probes];
        for (int i = 0; i < Probes; i++) _probeKeys[i] = rng.Next(N);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Probes)]
    public int Dictionary()
    {
        int sum = 0; // returned so the JIT can't delete the loop as "unused"
        foreach (int k in _probeKeys)
            if (_dict.TryGetValue(k, out int v)) sum += v;
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Probes)]
    public int Linear()
    {
        int sum = 0;
        foreach (int k in _probeKeys)
            if (_linear.TryGetValue(k, out int v)) sum += v;
        return sum;
    }
}
