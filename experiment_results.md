# Experiment results

All runs: BenchmarkDotNet v0.15.8, .NET 10.0.13 (Release, RyuJIT x86-64-v3), Debian 13,
AMD Ryzen 5 3500U (4 cores / 8 threads). Times are **per lookup**: each benchmark looks up
1,000 random existing keys, and `Ratio` is relative to `Dictionary` (below 1.00 = faster than Dictionary).

---

## Experiment 1: Linear search vs `Dictionary`

**Question:** For random lookups of existing `int` keys, from what N is `Dictionary` faster than a linear search?

**Prediction:** crossover at about N = 2, because linear search is O(n) and `Dictionary` is O(1).

**Setup:** [`LookupBenchmarks.cs`](bench/MapLab.Bench/LookupBenchmarks.cs). Keys 0..N-1 inserted in shuffled order.
Linear search = [`LinearMap`](src/MapLab/LinearMap.cs).

### Run 1: generic `.Equals` (boxing bug)

| Method     | N     | Mean          | Ratio     | Allocated |
|----------- |------:|--------------:|----------:|----------:|
| Dictionary | 1     |      3.156 ns |      1.00 |         - |
| Linear     | 1     |      9.003 ns |      2.85 |      24 B |
| Dictionary | 4     |      3.124 ns |      1.00 |         - |
| Linear     | 4     |     29.410 ns |      9.42 |      61 B |
| Dictionary | 8     |      3.177 ns |      1.00 |         - |
| Linear     | 8     |     45.790 ns |     14.42 |     109 B |
| Dictionary | 16    |      3.163 ns |      1.00 |         - |
| Linear     | 16    |     76.043 ns |     24.04 |     206 B |
| Dictionary | 32    |      3.172 ns |      1.00 |         - |
| Linear     | 32    |    142.140 ns |     44.84 |     401 B |
| Dictionary | 64    |      3.166 ns |      1.00 |         - |
| Linear     | 64    |    251.132 ns |     79.36 |     789 B |
| Dictionary | 128   |      3.194 ns |      1.00 |         - |
| Linear     | 128   |    498.461 ns |    156.30 |    1577 B |
| Dictionary | 1024  |      3.152 ns |      1.00 |         - |
| Linear     | 1024  |  3,636.073 ns |  1,154.04 |   12247 B |
| Dictionary | 10000 |      3.490 ns |      1.00 |         - |
| Linear     | 10000 | 37,491.064 ns | 10,745.73 |  120365 B |

The results pinpoint a problem with `_key[i].Equals(key)`: the generic `.Equals(object)` boxes value-type keys
into a heap object on every comparison (~24 B each), making allocations and therefore being slower.
This run exposed the bug, so it was not yet a fair comparison of linear search vs hashing.

### Run 2: fixed with `EqualityComparer<TKey>.Default`

| Method     | N     | Mean         | Ratio    | Allocated |
|----------- |------:|-------------:|---------:|----------:|
| Dictionary | 1     |     3.143 ns |     1.00 |         - |
| Linear     | 1     |     2.103 ns |     0.67 |         - |
| Dictionary | 4     |     3.188 ns |     1.00 |         - |
| Linear     | 4     |     4.606 ns |     1.45 |         - |
| Dictionary | 8     |     3.211 ns |     1.00 |         - |
| Linear     | 8     |     9.614 ns |     3.00 |         - |
| Dictionary | 16    |     3.118 ns |     1.00 |         - |
| Linear     | 16    |    15.483 ns |     4.97 |         - |
| Dictionary | 32    |     3.162 ns |     1.00 |         - |
| Linear     | 32    |    22.673 ns |     7.17 |         - |
| Dictionary | 64    |     3.419 ns |     1.01 |         - |
| Linear     | 64    |    36.338 ns |    10.68 |         - |
| Dictionary | 128   |     3.225 ns |     1.00 |         - |
| Linear     | 128   |    64.816 ns |    20.11 |         - |
| Dictionary | 1024  |     3.909 ns |     1.02 |         - |
| Linear     | 1024  |   335.487 ns |    87.27 |         - |
| Dictionary | 10000 |     3.776 ns |     1.00 |         - |
| Linear     | 10000 | 4,483.012 ns | 1,188.79 |         - |

No allocations anymore, and removing boxing made linear search ~8× faster at N = 10,000.

### Run 3: exact crossover

| Method     | N | Mean     | Ratio |
|----------- |--:|---------:|------:|
| Dictionary | 1 | 3.112 ns |  1.00 |
| Linear     | 1 | 2.097 ns |  0.67 |
| Dictionary | 2 | 3.166 ns |  1.00 |
| Linear     | 2 | 3.144 ns |  0.99 |
| Dictionary | 3 | 3.195 ns |  1.00 |
| Linear     | 3 | 3.777 ns |  1.18 |
| Dictionary | 4 | 3.323 ns |  1.00 |
| Linear     | 4 | 4.806 ns |  1.45 |

### Explanation

My prediction was right: for tiny N linear search is faster, and the crossover happens at N = 2 (run 3: 3.144 ns vs 3.166 ns).

Because when looking up, the dictionary loses time on hashing the search key in order to find the bucket where the item
is placed. That is a fee it pays on each lookup: if it looks up many times, it pays it for each search.

But the fee does not grow with the size of the dataset, in my tests it is almost constant at 3.2 ns. Collisions would add
extra key comparisons on top of that.

Whereas for linear search there is no initial cost, but the time for lookup grows with the items placed in the structure:
it compares the key of each element (about 1.8 ns per comparison) until it finds the specific one. So their difference
is in sizes: dictionary is very good for consistency, but for maps with up to two elements linear search is faster.

---

## Experiment 2: My own hashmap, good hash vs terrible hash

**Question:** What does the hash function do to lookup speed? What happens when every key lands in one bucket?

**Setup:** [`HashBenchmarks.cs`](bench/MapLab.Bench/HashBenchmarks.cs). [`MyHashMap`](src/MapLab/MyHashMap.cs) is a
hand-built hashmap with separate chaining that doubles its buckets when the load factor goes above 0.75.
`MyHash_Good` uses the key's own hash, `MyHash_Terrible` uses `hash = 0` for every key.

**Prediction:** MyHash_Terrible would be comparable to Linear but better, because the load factor would limit how bad it gets.

### Run 1

| Method          | N     | Mean         | Ratio    | Allocated |
|---------------- |------:|-------------:|---------:|----------:|
| Dictionary      | 8     |     3.374 ns |     1.00 |         - |
| MyHash_Good     | 8     |     4.589 ns |     1.36 |         - |
| MyHash_Terrible | 8     |    14.566 ns |     4.32 |         - |
| Linear          | 8     |     9.118 ns |     2.71 |         - |
| Dictionary      | 64    |     3.506 ns |     1.00 |         - |
| MyHash_Good     | 64    |     4.607 ns |     1.32 |         - |
| MyHash_Terrible | 64    |    41.369 ns |    11.82 |         - |
| Linear          | 64    |    28.870 ns |     8.25 |         - |
| Dictionary      | 1024  |     3.166 ns |     1.00 |         - |
| MyHash_Good     | 1024  |     4.814 ns |     1.52 |         - |
| MyHash_Terrible | 1024  |   346.389 ns |   109.48 |         - |
| Linear          | 1024  |   314.000 ns |    99.24 |         - |
| Dictionary      | 10000 |     3.449 ns |     1.00 |         - |
| MyHash_Good     | 10000 |     6.922 ns |     2.01 |         - |
| MyHash_Terrible | 10000 | 3,167.917 ns |   918.57 |         - |
| Linear          | 10000 | 4,155.782 ns | 1,205.01 |         - |

### Explanation
My prediction was wrong. I expected the load factor to limit the terrible hash, but MyHash_Terrible grew from ~14 ns at N = 8 to ~3168 ns at N = 10 000, so it is O(N).

Resizing did not help because with terrible hash = 0 every key goes to bucket 0, since 0 % 16 = 0, 0 % 32 = 0 .... The map doubles its buckets, but all the new buckets stay empty. So the hashmap turned into a linear search.

At small N, MyHash_Terrible was even slower than Linear (~14 vs ~9 ns at N = 8), because it does the same scan as linear search but also pays for calling the hash function and jumping to the bucket on every lookup.

With a good hash, MyHashMap stayed almost flat (~4.5 to ~7 ns) so it is O(1), only about 1.3–2× slower than Dictionary. The lesson: a hashmap is only O(1) if the hash function spreads the keys across many buckets without overwhelming number of collisions.

One open question: at N = 10 000 the terrible scenario was faster than Linear (3168 vs 4156 ns). My guess is that it is related to MyHashMap reading a local variable in its loop, whilst LinearMap re-reads the field _key on every step, but I haven't verified it. 