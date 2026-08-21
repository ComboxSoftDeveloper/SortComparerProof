```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.20348.5139)
Intel Xeon W-2255 CPU 3.70GHz, 1 CPU, 20 logical and 10 physical cores
.NET SDK 11.0.100-preview.6.26359.118
  [Host] : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  net100 : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  net110 : .NET 11.0.0 (11.0.0-preview.6.26359.118, 11.0.26.36018), X64 RyuJIT x86-64-v4
  net80  : .NET 8.0.11 (8.0.11, 8.0.1124.51707), X64 RyuJIT x86-64-v4
  net90  : .NET 9.0.4 (9.0.4, 9.0.425.16305), X64 RyuJIT x86-64-v4


```
| Method                   | Job    | Toolchain | Length | Mean           | Error         | StdDev        | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------- |------- |---------- |------- |---------------:|--------------:|--------------:|------:|--------:|-------:|----------:|------------:|
| **Copy_Only**                | **net100** | **.NET 10.0** | **16**     |       **4.645 ns** |     **0.0253 ns** |     **0.0211 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 16     |       4.667 ns |     0.0474 ns |     0.0396 ns |  1.00 |    0.01 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 16     |       6.083 ns |     0.0985 ns |     0.0921 ns |  1.31 |    0.02 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 16     |       6.080 ns |     0.0279 ns |     0.0218 ns |  1.31 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 16     |      73.851 ns |     0.5483 ns |     0.4861 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 16     |      48.718 ns |     1.0026 ns |     1.2680 ns |  0.66 |    0.02 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 16     |      73.249 ns |     0.6863 ns |     0.6084 ns |  0.99 |    0.01 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 16     |      73.176 ns |     0.7871 ns |     0.6978 ns |  0.99 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 16     |      65.261 ns |     0.5464 ns |     0.4843 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 16     |      98.103 ns |     0.6071 ns |     0.5381 ns |  1.50 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 16     |      88.874 ns |     0.6859 ns |     0.6081 ns |  1.36 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 16     |     105.510 ns |     0.9766 ns |     0.8657 ns |  1.62 |    0.02 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 16     |      79.580 ns |     1.4725 ns |     1.3774 ns |  1.00 |    0.02 | 0.0063 |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 16     |      97.055 ns |     1.0998 ns |     0.9750 ns |  1.22 |    0.02 | 0.0063 |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 16     |     106.785 ns |     1.3985 ns |     1.2398 ns |  1.34 |    0.03 | 0.0063 |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 16     |     123.100 ns |     1.7571 ns |     1.5576 ns |  1.55 |    0.03 | 0.0062 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 16     |     208.337 ns |     1.7479 ns |     1.5494 ns |  1.00 |    0.01 | 0.0086 |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 16     |      66.595 ns |     0.8792 ns |     0.7794 ns |  0.32 |    0.00 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 16     |     242.671 ns |     1.5976 ns |     1.4162 ns |  1.16 |    0.01 | 0.0086 |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 16     |     232.555 ns |     2.5923 ns |     2.2980 ns |  1.12 |    0.01 | 0.0086 |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 16     |     215.567 ns |     1.3220 ns |     1.1719 ns |  1.00 |    0.01 | 0.0062 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 16     |     218.485 ns |     1.4030 ns |     1.2438 ns |  1.01 |    0.01 | 0.0062 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 16     |     233.391 ns |     2.3165 ns |     2.0535 ns |  1.08 |    0.01 | 0.0062 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 16     |     227.995 ns |     1.5987 ns |     1.4172 ns |  1.06 |    0.01 | 0.0062 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| **Copy_Only**                | **net100** | **.NET 10.0** | **256**    |      **14.273 ns** |     **0.0982 ns** |     **0.0871 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 256    |      14.400 ns |     0.0936 ns |     0.0782 ns |  1.01 |    0.01 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 256    |      14.867 ns |     0.1864 ns |     0.1653 ns |  1.04 |    0.01 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 256    |      14.531 ns |     0.1793 ns |     0.1590 ns |  1.02 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 256    |   2,055.913 ns |    33.8180 ns |    29.9788 ns |  1.00 |    0.02 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 256    |   1,560.210 ns |    13.1908 ns |    11.0149 ns |  0.76 |    0.01 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 256    |   1,554.101 ns |    12.4505 ns |    10.3968 ns |  0.76 |    0.01 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 256    |   1,544.812 ns |    14.1423 ns |    11.8094 ns |  0.75 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 256    |   3,319.391 ns |    18.1355 ns |    14.1590 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 256    |   2,826.024 ns |    25.7749 ns |    24.1098 ns |  0.85 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 256    |   3,336.229 ns |    59.4813 ns |    55.6388 ns |  1.01 |    0.02 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 256    |   2,615.586 ns |    13.0600 ns |    10.9057 ns |  0.79 |    0.00 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 256    |   2,972.774 ns |    22.9699 ns |    20.3622 ns |  1.00 |    0.01 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 256    |   2,824.577 ns |    15.3049 ns |    13.5674 ns |  0.95 |    0.01 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 256    |   3,302.447 ns |    21.7998 ns |    20.3916 ns |  1.11 |    0.01 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 256    |   2,474.710 ns |    23.9648 ns |    20.0117 ns |  0.83 |    0.01 | 0.0038 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 256    |   8,565.828 ns |   120.5357 ns |   106.8518 ns |  1.00 |    0.02 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 256    |   1,553.435 ns |    16.2411 ns |    13.5621 ns |  0.18 |    0.00 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 256    |   9,306.085 ns |    89.3340 ns |    79.1922 ns |  1.09 |    0.02 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 256    |   9,479.095 ns |   106.5831 ns |    94.4831 ns |  1.11 |    0.02 |      - |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 256    |   8,437.045 ns |    99.9342 ns |    88.5891 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 256    |   8,638.252 ns |    60.5816 ns |    50.5884 ns |  1.02 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 256    |   9,547.895 ns |    45.7716 ns |    35.7354 ns |  1.13 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 256    |   9,504.299 ns |   113.3074 ns |   100.4441 ns |  1.13 |    0.02 |      - |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| **Copy_Only**                | **net100** | **.NET 10.0** | **4096**   |     **272.590 ns** |     **4.4052 ns** |     **4.1207 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 4096   |     253.208 ns |     4.7025 ns |     4.1686 ns |  0.93 |    0.02 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 4096   |     267.001 ns |     3.6518 ns |     3.2372 ns |  0.98 |    0.02 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 4096   |     274.557 ns |     4.7724 ns |     4.4641 ns |  1.01 |    0.02 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 4096   | 153,513.470 ns | 1,052.2473 ns |   932.7898 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 4096   | 142,635.448 ns | 1,106.8733 ns | 1,035.3699 ns |  0.93 |    0.01 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 4096   | 152,751.306 ns | 1,092.3913 ns |   968.3764 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 4096   | 141,577.159 ns | 1,893.6987 ns | 1,678.7145 ns |  0.92 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 4096   | 173,489.226 ns | 1,342.9561 ns | 1,190.4956 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 4096   | 178,294.988 ns | 1,407.0365 ns | 1,247.3012 ns |  1.03 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 4096   | 225,224.681 ns | 2,294.4980 ns | 2,146.2749 ns |  1.30 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 4096   | 183,091.445 ns | 2,675.0221 ns | 2,502.2173 ns |  1.06 |    0.02 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 4096   | 182,568.059 ns | 1,008.4794 ns |   893.9907 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 4096   | 183,417.630 ns | 1,277.5639 ns | 1,132.5271 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 4096   | 227,775.317 ns | 2,440.8816 ns | 2,038.2467 ns |  1.25 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 4096   | 186,380.099 ns | 3,053.8560 ns | 2,856.5788 ns |  1.02 |    0.02 |      - |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 4096   | 265,114.303 ns | 2,537.3221 ns | 2,249.2700 ns |  1.00 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 4096   | 150,059.414 ns |   317.0709 ns |   247.5481 ns |  0.57 |    0.00 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 4096   | 277,371.470 ns | 3,621.1518 ns | 3,210.0568 ns |  1.05 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 4096   | 289,952.233 ns | 4,219.0109 ns | 3,946.4654 ns |  1.09 |    0.02 |      - |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 264,558.207 ns | 2,480.3474 ns | 2,198.7633 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 274,070.047 ns | 2,545.7312 ns | 2,256.7244 ns |  1.04 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 276,823.228 ns | 3,778.8153 ns | 3,349.8213 ns |  1.05 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 297,635.918 ns | 5,302.0781 ns | 4,959.5671 ns |  1.13 |    0.02 |      - |      64 B |        1.00 |
