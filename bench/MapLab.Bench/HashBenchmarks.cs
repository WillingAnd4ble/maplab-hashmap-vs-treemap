using BenchmarkDotNet.Attributes;
using MapLab;

namespace MapLab.Bench;

/// <summary>
/// Experiment 2: what does the hash function do to lookup speed?
/// Same keys, same lookups. Only the structure / hash function changes.
///   Dictionary        : .NET's hashmap (reference)
///   MyHash_Good       : MyHashMap with the key type's own hash
///   MyHash_Terrible   : MyHashMap with hash = 0 for every key (all in one bucket)
///   Linear            : LinearMap from Experiment 1
/// Run: dotnet run -c Release --project bench/MapLab.Bench -- --filter '*HashBenchmarks*'
/// </summary>
[MemoryDiagnoser]
public class HashBenchmarks
{
    private const int Probes = 1_000;

    [Params(8, 64, 1_024, 10_000)]
    public int N;

    private Dictionary<int, int> _dict = null!;
    private MyHashMap<int, int> _good = null!;
    private MyHashMap<int, int> _terrible = null!;
    private LinearMap<int, int> _linear = null!;
    private int[] _probeKeys = null!;

    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random(42); // fixed seed, so runs are reproducible

        int[] keys = Enumerable.Range(0, N).ToArray();
        rng.Shuffle(keys);

        _dict = new Dictionary<int, int>();
        _good = new MyHashMap<int, int>();
        _terrible = new MyHashMap<int, int>(hash: _ => 0);
        _linear = new LinearMap<int, int>();
        foreach (int k in keys)
        {
            _dict.Add(k, k * 10);
            _good.Add(k, k * 10);
            _terrible.Add(k, k * 10);
            _linear.Add(k, k * 10);
        }

        _probeKeys = new int[Probes];
        for (int i = 0; i < Probes; i++) _probeKeys[i] = rng.Next(N);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Probes)]
    public int Dictionary()
    {
        int sum = 0;
        foreach (int k in _probeKeys)
            if (_dict.TryGetValue(k, out int v)) sum += v;
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Probes)]
    public int MyHash_Good()
    {
        int sum = 0;
        foreach (int k in _probeKeys)
            if (_good.TryGetValue(k, out int v)) sum += v;
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Probes)]
    public int MyHash_Terrible()
    {
        int sum = 0;
        foreach (int k in _probeKeys)
            if (_terrible.TryGetValue(k, out int v)) sum += v;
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
