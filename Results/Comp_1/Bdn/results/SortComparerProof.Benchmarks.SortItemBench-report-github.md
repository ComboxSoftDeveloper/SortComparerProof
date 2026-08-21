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
| Method                | Job    | Toolchain | Length | Mean         | Error       | StdDev      | Ratio | Gen0   | Allocated | Alloc Ratio |
|---------------------- |------- |---------- |------- |-------------:|------------:|------------:|------:|-------:|----------:|------------:|
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **16**     |     **294.5 ns** |     **1.22 ns** |     **1.08 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 16     |     201.7 ns |     0.77 ns |     0.68 ns |  0.68 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 16     |     207.5 ns |     1.99 ns |     1.55 ns |  0.70 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 16     |     295.9 ns |     0.85 ns |     0.75 ns |  1.00 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 16     |     310.8 ns |     1.71 ns |     1.60 ns |  1.00 | 0.0057 |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 16     |     207.7 ns |     0.50 ns |     0.47 ns |  0.67 | 0.0060 |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 16     |     222.0 ns |     0.52 ns |     0.46 ns |  0.71 | 0.0060 |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 16     |     311.0 ns |     0.79 ns |     0.74 ns |  1.00 | 0.0057 |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 16     |     366.2 ns |     1.59 ns |     1.49 ns |  1.00 | 0.0081 |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 16     |     193.1 ns |     0.44 ns |     0.37 ns |  0.53 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 16     |     388.6 ns |     0.83 ns |     0.77 ns |  1.06 | 0.0081 |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 16     |     372.0 ns |     2.38 ns |     2.22 ns |  1.02 | 0.0081 |      88 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **256**    |   **6,942.7 ns** |    **23.11 ns** |    **20.49 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 256    |   6,289.2 ns |    32.28 ns |    30.19 ns |  0.91 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 256    |   6,661.5 ns |    22.64 ns |    20.07 ns |  0.96 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 256    |   7,386.9 ns |    30.56 ns |    28.59 ns |  1.06 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 256    |   6,862.3 ns |    50.57 ns |    47.31 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 256    |   6,252.8 ns |    22.59 ns |    21.13 ns |  0.91 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 256    |   6,665.5 ns |    32.10 ns |    30.02 ns |  0.97 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 256    |   7,357.6 ns |    25.85 ns |    24.18 ns |  1.07 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 256    |  11,000.1 ns |    32.14 ns |    25.09 ns |  1.00 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 256    |   5,638.0 ns |    15.67 ns |    14.66 ns |  0.51 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 256    |  11,754.2 ns |    34.13 ns |    31.92 ns |  1.07 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 256    |  11,509.1 ns |    63.48 ns |    59.38 ns |  1.05 |      - |      88 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **4096**   | **239,200.7 ns** | **1,004.24 ns** |   **939.37 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 4096   | 227,298.8 ns |   521.90 ns |   462.65 ns |  0.95 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 4096   | 251,709.4 ns |   595.13 ns |   556.69 ns |  1.05 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 4096   | 241,446.0 ns |   474.62 ns |   420.74 ns |  1.01 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 4096   | 238,587.8 ns |   426.40 ns |   398.85 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 4096   | 230,229.5 ns |   677.88 ns |   634.09 ns |  0.96 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 4096   | 252,487.2 ns |   590.27 ns |   523.26 ns |  1.06 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 4096   | 236,645.5 ns |   645.75 ns |   604.03 ns |  0.99 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 4096   | 309,354.9 ns | 2,107.09 ns | 1,970.98 ns |  1.00 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 4096   | 206,576.8 ns |   347.51 ns |   325.06 ns |  0.67 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 4096   | 317,192.4 ns |   541.36 ns |   452.06 ns |  1.03 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 4096   | 312,606.5 ns | 3,511.39 ns | 3,284.56 ns |  1.01 |      - |      88 B |        1.00 |
