```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.20348.5386)
Intel Xeon Silver 4314 CPU 2.40GHz, 2 CPU, 64 logical and 32 physical cores
.NET SDK 11.0.100-preview.5.26302.115
  [Host] : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  net100 : .NET 10.0.1 (10.0.1, 10.0.125.57005), X64 RyuJIT x86-64-v4
  net110 : .NET 11.0.0 (11.0.0-preview.5.26302.115, 11.0.26.30315), X64 RyuJIT x86-64-v4
  net80  : .NET 8.0.16 (8.0.16, 8.0.1625.21506), X64 RyuJIT x86-64-v4
  net90  : .NET 9.0.5 (9.0.5, 9.0.525.21509), X64 RyuJIT x86-64-v4


```
| Method                | Job    | Toolchain | Length | Mean         | Error       | StdDev      | Ratio | Gen0   | Allocated | Alloc Ratio |
|---------------------- |------- |---------- |------- |-------------:|------------:|------------:|------:|-------:|----------:|------------:|
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **16**     |     **419.7 ns** |     **3.50 ns** |     **3.10 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 16     |     311.8 ns |     2.37 ns |     2.21 ns |  0.74 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 16     |     282.3 ns |     2.56 ns |     2.00 ns |  0.67 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 16     |     407.8 ns |     3.30 ns |     3.08 ns |  0.97 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 16     |     405.9 ns |     2.21 ns |     1.96 ns |  1.00 | 0.0048 |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 16     |     328.2 ns |     3.40 ns |     3.01 ns |  0.81 | 0.0048 |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 16     |     301.3 ns |     2.14 ns |     1.79 ns |  0.74 | 0.0048 |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 16     |     428.6 ns |     4.53 ns |     4.02 ns |  1.06 | 0.0048 |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 16     |     502.1 ns |     2.34 ns |     2.07 ns |  1.00 | 0.0067 |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 16     |     301.5 ns |     2.64 ns |     2.06 ns |  0.60 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 16     |     531.8 ns |     1.94 ns |     1.72 ns |  1.06 | 0.0067 |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 16     |     498.8 ns |     2.75 ns |     2.30 ns |  0.99 | 0.0067 |      88 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **256**    |  **10,011.0 ns** |    **94.35 ns** |    **83.64 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 256    |   8,937.1 ns |    88.72 ns |    82.99 ns |  0.89 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 256    |   8,716.7 ns |    84.10 ns |    70.23 ns |  0.87 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 256    |   9,844.8 ns |    52.72 ns |    46.74 ns |  0.98 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 256    |   9,849.7 ns |    63.80 ns |    56.56 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 256    |   9,202.3 ns |    79.68 ns |    70.64 ns |  0.93 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 256    |   8,884.3 ns |    49.27 ns |    46.09 ns |  0.90 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 256    |   9,709.7 ns |   111.88 ns |   104.65 ns |  0.99 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 256    |  15,431.4 ns |   153.62 ns |   128.28 ns |  1.00 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 256    |   7,373.6 ns |    35.84 ns |    33.53 ns |  0.48 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 256    |  16,258.8 ns |   104.87 ns |    92.96 ns |  1.05 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 256    |  16,174.6 ns |   104.82 ns |    92.92 ns |  1.05 |      - |      88 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **4096**   | **397,976.0 ns** | **2,250.29 ns** | **1,994.82 ns** |  **1.00** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 4096   | 409,518.7 ns | 3,155.71 ns | 2,951.85 ns |  1.03 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 4096   | 413,701.9 ns | 3,438.98 ns | 3,216.82 ns |  1.04 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 4096   | 394,966.3 ns | 1,677.74 ns | 1,487.28 ns |  0.99 |      - |         - |          NA |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 4096   | 379,743.3 ns | 2,711.66 ns | 2,403.82 ns |  1.00 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 4096   | 384,792.1 ns | 2,192.13 ns | 2,050.52 ns |  1.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 4096   | 422,697.4 ns | 3,109.07 ns | 2,908.23 ns |  1.11 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 4096   | 389,785.8 ns | 2,396.44 ns | 2,241.64 ns |  1.03 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |             |       |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 4096   | 540,190.7 ns | 4,035.72 ns | 3,775.01 ns |  1.00 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 4096   | 334,046.8 ns | 1,673.38 ns | 1,483.41 ns |  0.62 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 4096   | 511,689.1 ns | 1,872.63 ns | 1,563.73 ns |  0.95 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 4096   | 527,483.6 ns | 4,157.39 ns | 3,685.42 ns |  0.98 |      - |      88 B |        1.00 |
