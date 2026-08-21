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
| Method                | Job    | Toolchain | Length | Mean         | Error       | StdDev      | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------- |------- |---------- |------- |-------------:|------------:|------------:|------:|--------:|-------:|----------:|------------:|
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **16**     |     **365.1 ns** |     **3.68 ns** |     **3.26 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 16     |     239.0 ns |     4.25 ns |     3.32 ns |  0.65 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 16     |     311.1 ns |     6.22 ns |     7.41 ns |  0.85 |    0.02 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 16     |     423.0 ns |     8.33 ns |    11.94 ns |  1.16 |    0.03 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 16     |     396.4 ns |     6.27 ns |     5.56 ns |  1.00 |    0.02 | 0.0062 |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 16     |     283.7 ns |     4.62 ns |     4.32 ns |  0.72 |    0.01 | 0.0062 |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 16     |     334.7 ns |     6.44 ns |     6.61 ns |  0.84 |    0.02 | 0.0062 |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 16     |     442.5 ns |     5.79 ns |     5.13 ns |  1.12 |    0.02 | 0.0062 |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 16     |     448.7 ns |     6.19 ns |     5.17 ns |  1.00 |    0.02 | 0.0086 |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 16     |     250.3 ns |     3.71 ns |     3.29 ns |  0.56 |    0.01 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 16     |     509.3 ns |     6.33 ns |     5.29 ns |  1.14 |    0.02 | 0.0086 |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 16     |     528.2 ns |    10.25 ns |     9.59 ns |  1.18 |    0.02 | 0.0086 |      88 B |        1.00 |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **256**    |   **9,518.2 ns** |   **188.97 ns** |   **245.72 ns** |  **1.00** |    **0.04** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 256    |   8,190.1 ns |   162.47 ns |   159.56 ns |  0.86 |    0.03 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 256    |   9,161.0 ns |   127.66 ns |   113.17 ns |  0.96 |    0.03 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 256    |  10,419.7 ns |   150.50 ns |   125.67 ns |  1.10 |    0.03 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 256    |   9,229.9 ns |   180.36 ns |   159.89 ns |  1.00 |    0.02 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 256    |   8,159.4 ns |   112.82 ns |    94.21 ns |  0.88 |    0.02 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 256    |   9,298.3 ns |   139.06 ns |   123.27 ns |  1.01 |    0.02 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 256    |  10,167.7 ns |    52.30 ns |    43.67 ns |  1.10 |    0.02 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 256    |  13,846.1 ns |   171.66 ns |   152.17 ns |  1.00 |    0.02 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 256    |   6,578.4 ns |   123.30 ns |   131.93 ns |  0.48 |    0.01 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 256    |  15,350.6 ns |   288.72 ns |   296.50 ns |  1.11 |    0.02 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 256    |  14,670.6 ns |   129.20 ns |   114.53 ns |  1.06 |    0.01 |      - |      88 B |        1.00 |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **4096**   | **311,266.1 ns** | **2,578.60 ns** | **2,153.24 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 4096   | 298,656.6 ns | 1,909.29 ns | 1,692.54 ns |  0.96 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 4096   | 332,698.3 ns | 4,662.40 ns | 4,133.10 ns |  1.07 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 4096   | 314,284.6 ns | 1,740.81 ns | 1,453.66 ns |  1.01 |    0.01 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 4096   | 314,270.0 ns | 1,579.32 ns | 1,318.81 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 4096   | 307,140.5 ns | 3,912.78 ns | 3,267.35 ns |  0.98 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 4096   | 328,679.6 ns | 2,374.80 ns | 2,105.20 ns |  1.05 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 4096   | 302,734.1 ns | 2,587.93 ns | 2,294.13 ns |  0.96 |    0.01 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |         |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 4096   | 368,297.9 ns | 2,244.49 ns | 1,874.25 ns |  1.00 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 4096   | 273,498.0 ns | 2,408.90 ns | 2,135.42 ns |  0.74 |    0.01 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 4096   | 392,485.3 ns | 1,672.45 ns | 1,396.57 ns |  1.07 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 4096   | 389,507.2 ns | 3,817.18 ns | 3,383.83 ns |  1.06 |    0.01 |      - |      88 B |        1.00 |
