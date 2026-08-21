```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.19045.6466/22H2/2022Update)
Intel Core i9-10900KF CPU 3.70GHz, 1 CPU, 20 logical and 10 physical cores
.NET SDK 11.0.100-preview.5.26302.115
  [Host] : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  net100 : .NET 10.0.11 (10.0.11, 10.0.1126.37416), X64 RyuJIT x86-64-v3
  net110 : .NET 11.0.0 (11.0.0-preview.5.26302.115, 11.0.26.30315), X64 RyuJIT x86-64-v3
  net80  : .NET 8.0.30 (8.0.30, 8.0.3026.36720), X64 RyuJIT x86-64-v3
  net90  : .NET 9.0.19 (9.0.19, 9.0.1926.36724), X64 RyuJIT x86-64-v3


```
| Method                   | Job    | Toolchain | Length | Mean           | Error         | StdDev        | Ratio | Gen0   | Allocated | Alloc Ratio |
|------------------------- |------- |---------- |------- |---------------:|--------------:|--------------:|------:|-------:|----------:|------------:|
| **Copy_Only**                | **net100** | **.NET 10.0** | **16**     |       **2.886 ns** |     **0.0050 ns** |     **0.0039 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 16     |       2.909 ns |     0.0126 ns |     0.0117 ns |  1.01 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 16     |       3.182 ns |     0.0102 ns |     0.0095 ns |  1.10 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 16     |       3.200 ns |     0.0120 ns |     0.0107 ns |  1.11 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 16     |      43.849 ns |     0.2920 ns |     0.2731 ns |  1.00 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 16     |      41.642 ns |     0.2124 ns |     0.1883 ns |  0.95 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 16     |      42.718 ns |     0.3980 ns |     0.3723 ns |  0.97 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 16     |      42.320 ns |     0.1200 ns |     0.1064 ns |  0.97 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 16     |      54.383 ns |     0.1165 ns |     0.1033 ns |  1.00 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 16     |      55.866 ns |     0.2305 ns |     0.2156 ns |  1.03 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 16     |      65.797 ns |     0.3005 ns |     0.2811 ns |  1.21 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 16     |      65.733 ns |     0.1441 ns |     0.1348 ns |  1.21 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 16     |      64.473 ns |     0.2506 ns |     0.2345 ns |  1.00 | 0.0061 |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 16     |      64.997 ns |     0.7567 ns |     0.6708 ns |  1.01 | 0.0061 |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 16     |      76.165 ns |     0.2936 ns |     0.2452 ns |  1.18 | 0.0061 |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 16     |      69.531 ns |     0.1990 ns |     0.1861 ns |  1.08 | 0.0061 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 16     |     169.054 ns |     0.5852 ns |     0.5188 ns |  1.00 | 0.0083 |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 16     |      38.803 ns |     0.1985 ns |     0.1760 ns |  0.23 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 16     |     200.341 ns |     0.6032 ns |     0.5037 ns |  1.19 | 0.0083 |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 16     |     190.732 ns |     0.4093 ns |     0.3829 ns |  1.13 | 0.0083 |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 16     |     170.569 ns |     1.4610 ns |     1.3666 ns |  1.00 | 0.0060 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 16     |     177.747 ns |     0.8700 ns |     0.7265 ns |  1.04 | 0.0060 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 16     |     192.655 ns |     0.6189 ns |     0.5487 ns |  1.13 | 0.0060 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 16     |     187.574 ns |     0.6605 ns |     0.6179 ns |  1.10 | 0.0060 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| **Copy_Only**                | **net100** | **.NET 10.0** | **256**    |      **12.184 ns** |     **0.0218 ns** |     **0.0193 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 256    |      12.006 ns |     0.0466 ns |     0.0413 ns |  0.99 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 256    |      11.757 ns |     0.0293 ns |     0.0260 ns |  0.96 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 256    |      10.495 ns |     0.0236 ns |     0.0209 ns |  0.86 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 256    |   1,147.268 ns |     4.7750 ns |     4.4665 ns |  1.00 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 256    |   1,185.008 ns |     4.9413 ns |     4.6221 ns |  1.03 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 256    |   1,043.185 ns |    12.6008 ns |    11.7868 ns |  0.91 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 256    |   1,091.071 ns |     9.2101 ns |     8.6152 ns |  0.95 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 256    |   1,739.630 ns |     6.9472 ns |     6.4985 ns |  1.00 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 256    |   1,699.227 ns |     4.3567 ns |     3.8621 ns |  0.98 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 256    |   2,525.457 ns |     9.1115 ns |     8.0771 ns |  1.45 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 256    |   1,977.133 ns |     9.8284 ns |     9.1935 ns |  1.14 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 256    |   1,807.314 ns |     4.7738 ns |     4.4655 ns |  1.00 | 0.0057 |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 256    |   1,773.720 ns |     8.6263 ns |     7.2034 ns |  0.98 | 0.0057 |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 256    |   2,548.294 ns |     5.4839 ns |     4.8613 ns |  1.41 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 256    |   2,019.941 ns |     6.5121 ns |     5.7728 ns |  1.12 | 0.0038 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 256    |   6,737.682 ns |    28.1338 ns |    26.3164 ns |  1.00 | 0.0076 |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 256    |   1,073.000 ns |    20.2319 ns |    22.4877 ns |  0.16 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 256    |   7,855.904 ns |    22.9573 ns |    20.3511 ns |  1.17 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 256    |   7,733.203 ns |    15.5997 ns |    14.5920 ns |  1.15 |      - |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 256    |   6,626.389 ns |    26.7670 ns |    25.0378 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 256    |   6,608.012 ns |    23.9243 ns |    18.6785 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 256    |   7,743.736 ns |    34.5534 ns |    32.3213 ns |  1.17 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 256    |   7,748.154 ns |    19.6445 ns |    16.4040 ns |  1.17 |      - |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| **Copy_Only**                | **net100** | **.NET 10.0** | **4096**   |     **241.399 ns** |     **0.6754 ns** |     **0.6318 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 4096   |     238.549 ns |     1.9304 ns |     1.8057 ns |  0.99 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 4096   |     239.134 ns |     1.5305 ns |     1.3567 ns |  0.99 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 4096   |     237.619 ns |     0.9268 ns |     0.8669 ns |  0.98 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 4096   | 116,246.375 ns |   202.9343 ns |   189.8249 ns |  1.00 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 4096   | 114,432.358 ns |   275.0468 ns |   257.2789 ns |  0.98 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 4096   | 112,255.982 ns |   244.1885 ns |   216.4668 ns |  0.97 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 4096   | 112,851.198 ns |   283.3458 ns |   265.0418 ns |  0.97 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 4096   | 132,531.339 ns |   318.2144 ns |   282.0888 ns |  1.00 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 4096   | 129,094.503 ns |   351.7311 ns |   293.7114 ns |  0.97 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 4096   | 168,047.337 ns |   619.5574 ns |   549.2215 ns |  1.27 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 4096   | 138,057.804 ns |   304.0170 ns |   284.3777 ns |  1.04 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 4096   | 132,699.520 ns |   404.4816 ns |   358.5624 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 4096   | 129,734.403 ns |   420.8648 ns |   373.0857 ns |  0.98 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 4096   | 167,912.181 ns |   456.6456 ns |   427.1466 ns |  1.27 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 4096   | 137,768.837 ns |   216.7889 ns |   192.1777 ns |  1.04 |      - |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 4096   | 222,296.172 ns |   740.7483 ns |   692.8964 ns |  1.00 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 4096   | 114,993.127 ns |   449.7225 ns |   398.6673 ns |  0.52 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 4096   | 226,450.684 ns |   746.6360 ns |   698.4038 ns |  1.02 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 4096   | 223,841.120 ns | 1,164.7789 ns | 1,089.5349 ns |  1.01 |      - |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 214,133.897 ns |   325.5030 ns |   288.5499 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 214,391.567 ns |   592.0414 ns |   553.7959 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 225,557.500 ns |   591.3923 ns |   553.1887 ns |  1.05 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 221,960.793 ns |   466.9069 ns |   436.7450 ns |  1.04 |      - |      64 B |        1.00 |
