# MapLab: HashMap vs TreeMap vs linear search

An experimental answer to interview questions:

1. **Can a hashmap be slower than a linear search?** If so, for which sizes, and why?
2. **When should you pick a TreeMap (sorted, balanced BST) over a HashMap?**

Instead of reciting Big-O, this repo builds each structure by hand in C# and **measures** it with
[BenchmarkDotNet](https://benchmarkdotnet.org/).

> 🚧 Work in progress. Findings are recorded in [experiment_results.md](experiment_results.md) and will be summarised here.

## Layout

```
src/MapLab/              hand-built data structures (LinearMap, MyHashMap, later MyTreeMap)
tests/MapLab.Tests/      xUnit correctness tests
bench/MapLab.Bench/      BenchmarkDotNet experiments
experiment_results.md    findings: predictions, measurements, explanations
```

## How to run

```bash
dotnet build
dotnet test                                                     # correctness
dotnet run --project src/MapLab                                 # small demo
dotnet run -c Release --project bench/MapLab.Bench -- --filter '*Lookup*'   # Experiment 1 (Release!)
dotnet run -c Release --project bench/MapLab.Bench -- --filter '*Hash*'     # Experiment 2
```

## Known limitations and future work

These are deliberate simplifications or open questions, kept visible on purpose.

**Bugs**
- **Negative hashes crash `MyHashMap`.** `BucketIndex` uses `hash % Capacity`, and in C# `-5 % 4 == -1`,
  which is an invalid array index. Negative `int` keys and many `string` keys have negative hashes.
  Fix: map the hash into `0 … Capacity − 1` (e.g. clear the sign bit first), with a failing test for `Add(-5, …)` first.

**Simplifications**
- `MyHashMap.Add` hashes the key twice: the duplicate check (`TryGetValue`) finds the bucket but only returns
  true/false, so `Add` computes the bucket again to insert. `Dictionary` finds the bucket once.
  **Planned improvement:** compute the bucket once in `Add` and reuse it for both the check and the insert
  (guarded by a duplicate-key test first).
- The duplicate check scans the whole chain, so *building* a map with a terrible hash is O(n²) in total.
  The benchmarks only time lookups, so this doesn't affect the results.
- No `Remove`, and no indexer (`map[key] = value`).

**Open questions**
- Only `int` keys and only *existing* keys were measured. Strings (expensive hash) and missing keys
  (linear search must scan everything) should move the crossover. Planned as Experiment 1b.
- At N = 10,000, `MyHash_Terrible` beat `Linear` (3,168 vs 4,156 ns) although both scan the same number of keys.
  Unverified guess: local variable vs field access inside the loop.
