# MapLab: HashMap vs TreeMap vs linear search

An experimental answer to interview questions:

1. **Can a hashmap be slower than a linear search?** If so, for which sizes, and why?
2. **When should you pick a TreeMap (sorted, balanced BST) over a HashMap?**

Instead of reciting Big-O, this repo builds each structure by hand in C# and **measures** it with
[BenchmarkDotNet](https://benchmarkdotnet.org/).

> 🚧 Work in progress. Findings are recorded in [experiment_results.md](experiment_results.md) and will be summarised here.

## Layout

```
src/MapLab/              hand-built data structures (LinearMap, later MyHashMap, MyTreeMap)
tests/MapLab.Tests/      xUnit correctness tests
bench/MapLab.Bench/      BenchmarkDotNet experiments
experiment_results.md    findings: predictions, measurements, explanations
```

## How to run

```bash
dotnet build
dotnet test                                                     # correctness
dotnet run --project src/MapLab                                 # small demo
dotnet run -c Release --project bench/MapLab.Bench -- --filter '*Lookup*'   # benchmarks (Release!)
```
