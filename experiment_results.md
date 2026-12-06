### Run 1
// * Summary *
BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
.NET SDK 10.0.402
  [Host]     : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3


| Method     | N     | Mean          | Error       | StdDev        | Median        | Ratio     | RatioSD | Gen0    | Allocated | Alloc Ratio |
|----------- |------ |--------------:|------------:|--------------:|--------------:|----------:|--------:|--------:|----------:|------------:|
| Dictionary | 1     |      3.156 ns |   0.0626 ns |     0.0696 ns |      3.147 ns |      1.00 |    0.03 |       - |         - |          NA |
| Linear     | 1     |      9.003 ns |   0.1738 ns |     0.3777 ns |      8.867 ns |      2.85 |    0.13 |  0.0115 |      24 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 4     |      3.124 ns |   0.0515 ns |     0.0457 ns |      3.131 ns |      1.00 |    0.02 |       - |         - |          NA |
| Linear     | 4     |     29.410 ns |   0.5859 ns |     1.6137 ns |     28.938 ns |      9.42 |    0.53 |  0.0290 |      61 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 8     |      3.177 ns |   0.0523 ns |     0.0464 ns |      3.192 ns |      1.00 |    0.02 |       - |         - |          NA |
| Linear     | 8     |     45.790 ns |   0.8877 ns |     0.9867 ns |     45.964 ns |     14.42 |    0.37 |  0.0520 |     109 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 16    |      3.163 ns |   0.0454 ns |     0.0354 ns |      3.172 ns |      1.00 |    0.02 |       - |         - |          NA |
| Linear     | 16    |     76.043 ns |   1.5119 ns |     2.6079 ns |     75.409 ns |     24.04 |    0.85 |  0.0983 |     206 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 32    |      3.172 ns |   0.0621 ns |     0.0785 ns |      3.160 ns |      1.00 |    0.03 |       - |         - |          NA |
| Linear     | 32    |    142.140 ns |   2.8380 ns |     6.2294 ns |    141.306 ns |     44.84 |    2.22 |  0.1917 |     401 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 64    |      3.166 ns |   0.0618 ns |     0.0607 ns |      3.165 ns |      1.00 |    0.03 |       - |         - |          NA |
| Linear     | 64    |    251.132 ns |   5.0767 ns |    14.8890 ns |    246.591 ns |     79.36 |    4.91 |  0.3770 |     789 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 128   |      3.194 ns |   0.0601 ns |     0.1201 ns |      3.155 ns |      1.00 |    0.05 |       - |         - |          NA |
| Linear     | 128   |    498.461 ns |   9.9305 ns |    19.3687 ns |    498.790 ns |    156.30 |    8.24 |  0.7539 |    1577 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 1024  |      3.152 ns |   0.0627 ns |     0.0616 ns |      3.154 ns |      1.00 |    0.03 |       - |         - |          NA |
| Linear     | 1024  |  3,636.073 ns |  72.5890 ns |   162.3558 ns |  3,587.564 ns |  1,154.04 |   55.56 |  5.8555 |   12247 B |          NA |
|            |       |               |             |               |               |           |         |         |           |             |
| Dictionary | 10000 |      3.490 ns |   0.0629 ns |     0.0646 ns |      3.487 ns |      1.00 |    0.03 |       - |         - |          NA |
| Linear     | 10000 | 37,491.064 ns | 747.9622 ns | 1,957.2868 ns | 36,964.278 ns | 10,745.73 |  589.67 | 57.5385 |  120365 B |          NA |

```
The results pinpoint problem with _key[i].Equals(key) showing that .Equals(obj) boxes value-type keys into a heap object during each run making allocationas, thus being slower. The test was unsuccessful.

### RUN 2 
BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 5 3500U with Radeon Vega Mobile Gfx 1.24GHz, 1 CPU, 8 logical and 4 physical cores
.NET SDK 10.0.402
  [Host]     : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3


| Method     | N     | Mean         | Error      | StdDev      | Median       | Ratio    | RatioSD | Allocated | Alloc Ratio |
|----------- |------ |-------------:|-----------:|------------:|-------------:|---------:|--------:|----------:|------------:|
| Dictionary | 1     |     3.143 ns |  0.0550 ns |   0.0633 ns |     3.137 ns |     1.00 |    0.03 |         - |          NA |
| Linear     | 1     |     2.103 ns |  0.0419 ns |   0.0699 ns |     2.089 ns |     0.67 |    0.03 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 4     |     3.188 ns |  0.0627 ns |   0.0816 ns |     3.193 ns |     1.00 |    0.04 |         - |          NA |
| Linear     | 4     |     4.606 ns |  0.0919 ns |   0.1403 ns |     4.543 ns |     1.45 |    0.06 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 8     |     3.211 ns |  0.0551 ns |   0.0612 ns |     3.212 ns |     1.00 |    0.03 |         - |          NA |
| Linear     | 8     |     9.614 ns |  0.1872 ns |   0.2081 ns |     9.565 ns |     3.00 |    0.08 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 16    |     3.118 ns |  0.0609 ns |   0.0702 ns |     3.091 ns |     1.00 |    0.03 |         - |          NA |
| Linear     | 16    |    15.483 ns |  0.3027 ns |   0.4530 ns |    15.449 ns |     4.97 |    0.18 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 32    |     3.162 ns |  0.0612 ns |   0.0729 ns |     3.145 ns |     1.00 |    0.03 |         - |          NA |
| Linear     | 32    |    22.673 ns |  0.4084 ns |   0.5987 ns |    22.578 ns |     7.17 |    0.25 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 64    |     3.419 ns |  0.0891 ns |   0.2543 ns |     3.336 ns |     1.01 |    0.10 |         - |          NA |
| Linear     | 64    |    36.338 ns |  0.7211 ns |   0.9377 ns |    36.275 ns |    10.68 |    0.79 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 128   |     3.225 ns |  0.0637 ns |   0.0709 ns |     3.194 ns |     1.00 |    0.03 |         - |          NA |
| Linear     | 128   |    64.816 ns |  1.2732 ns |   1.6102 ns |    64.126 ns |    20.11 |    0.65 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 1024  |     3.909 ns |  0.1829 ns |   0.5277 ns |     3.888 ns |     1.02 |    0.19 |         - |          NA |
| Linear     | 1024  |   335.487 ns |  6.6349 ns |  11.0854 ns |   333.102 ns |    87.27 |   11.34 |         - |          NA |
|            |       |              |            |             |              |          |         |           |             |
| Dictionary | 10000 |     3.776 ns |  0.0751 ns |   0.1465 ns |     3.720 ns |     1.00 |    0.05 |         - |          NA |
| Linear     | 10000 | 4,483.012 ns | 88.2648 ns | 161.3971 ns | 4,437.408 ns | 1,188.79 |   61.39 |         - |          NA |

``` 
My answer was quiet right for tiny N linear is faster but around 2-4 happens the crossover



`````
### Run 3 Exact crossover

BenchmarkDotNet v0.15.8, Linux Debian GNU/Linux 13 (trixie)
AMD Ryzen 5 3500U with Radeon Vega Mobile Gfx 1.21GHz, 1 CPU, 8 logical and 4 physical cores
.NET SDK 10.0.402
  [Host]     : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3


| Method     | N | Mean     | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------- |-- |---------:|----------:|----------:|------:|--------:|----------:|------------:|
| Dictionary | 1 | 3.112 ns | 0.0416 ns | 0.0389 ns |  1.00 |    0.02 |         - |          NA |
| Linear     | 1 | 2.097 ns | 0.0413 ns | 0.0492 ns |  0.67 |    0.02 |         - |          NA |
|            |   |          |           |           |       |         |           |             |
| Dictionary | 2 | 3.166 ns | 0.0630 ns | 0.0750 ns |  1.00 |    0.03 |         - |          NA |
| Linear     | 2 | 3.144 ns | 0.0624 ns | 0.0583 ns |  0.99 |    0.03 |         - |          NA |
|            |   |          |           |           |       |         |           |             |
| Dictionary | 3 | 3.195 ns | 0.0636 ns | 0.0757 ns |  1.00 |    0.03 |         - |          NA |
| Linear     | 3 | 3.777 ns | 0.0746 ns | 0.0888 ns |  1.18 |    0.04 |         - |          NA |
|            |   |          |           |           |       |         |           |             |
| Dictionary | 4 | 3.323 ns | 0.0663 ns | 0.1308 ns |  1.00 |    0.05 |         - |          NA |
| Linear     | 4 | 4.806 ns | 0.0961 ns | 0.1347 ns |  1.45 |    0.07 |         - |          NA |
