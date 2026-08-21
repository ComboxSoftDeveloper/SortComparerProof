```

BenchmarkDotNet v0.15.8, Windows 10 (10.0.17763.3165/1809/October2018Update/Redstone5)
AMD Ryzen 9 5950X 3.39GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.100-preview.5.26302.115
  [Host] : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  net100 : .NET 10.0.5 (10.0.5, 10.0.526.15411), X64 RyuJIT x86-64-v3
  net110 : .NET 11.0.0 (11.0.0-preview.5.26302.115, 11.0.26.30315), X64 RyuJIT x86-64-v3
  net80  : .NET 8.0.29 (8.0.29, 8.0.2926.32403), X64 RyuJIT x86-64-v3
  net90  : .NET 9.0.18 (9.0.18, 9.0.1826.31522), X64 RyuJIT x86-64-v3


```
| Method                | Job    | Toolchain | Length | Mean         | Error       | StdDev       | Median       | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|---------------------- |------- |---------- |------- |-------------:|------------:|-------------:|-------------:|------:|--------:|-------:|----------:|------------:|
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **16**     |     **321.8 ns** |     **9.32 ns** |     **27.18 ns** |     **313.1 ns** |  **1.01** |    **0.12** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 16     |     246.5 ns |     7.26 ns |     20.48 ns |     239.9 ns |  0.77 |    0.09 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 16     |     244.1 ns |     4.91 ns |     10.88 ns |     241.1 ns |  0.76 |    0.07 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 16     |     327.5 ns |     7.69 ns |     22.19 ns |     325.0 ns |  1.02 |    0.11 |      - |         - |          NA |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 16     |     349.0 ns |     8.48 ns |     24.19 ns |     345.3 ns |  1.00 |    0.10 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 16     |     245.2 ns |     5.57 ns |     15.99 ns |     242.9 ns |  0.71 |    0.07 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 16     |     260.3 ns |     5.95 ns |     17.17 ns |     257.5 ns |  0.75 |    0.07 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 16     |     342.4 ns |     8.81 ns |     25.84 ns |     337.0 ns |  0.99 |    0.10 | 0.0038 |      64 B |        1.00 |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 16     |     421.6 ns |    20.71 ns |     61.05 ns |     405.3 ns |  1.02 |    0.20 | 0.0052 |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 16     |     215.4 ns |     4.29 ns |      8.75 ns |     214.8 ns |  0.52 |    0.07 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 16     |     404.1 ns |     8.19 ns |     23.37 ns |     402.0 ns |  0.98 |    0.14 | 0.0052 |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 16     |     387.1 ns |     9.11 ns |     26.43 ns |     384.6 ns |  0.94 |    0.14 | 0.0052 |      88 B |        1.00 |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **256**    |   **7,637.2 ns** |   **173.99 ns** |    **499.22 ns** |   **7,583.0 ns** |  **1.00** |    **0.09** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 256    |   6,470.1 ns |   128.34 ns |    353.49 ns |   6,347.4 ns |  0.85 |    0.07 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 256    |   7,414.1 ns |   161.69 ns |    463.91 ns |   7,369.7 ns |  0.97 |    0.09 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 256    |   7,718.4 ns |   202.82 ns |    565.37 ns |   7,662.3 ns |  1.01 |    0.10 |      - |         - |          NA |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 256    |   7,469.1 ns |   231.66 ns |    641.92 ns |   7,296.0 ns |  1.01 |    0.12 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 256    |   6,692.9 ns |   165.66 ns |    483.24 ns |   6,547.4 ns |  0.90 |    0.10 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 256    |   7,116.4 ns |   178.61 ns |    512.46 ns |   7,072.8 ns |  0.96 |    0.10 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 256    |   7,872.2 ns |   198.18 ns |    558.97 ns |   7,786.0 ns |  1.06 |    0.11 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 256    |  10,159.4 ns |   327.78 ns |    940.46 ns |   9,838.1 ns |  1.01 |    0.13 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 256    |   5,421.5 ns |   108.01 ns |    243.80 ns |   5,394.3 ns |  0.54 |    0.05 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 256    |  11,130.9 ns |   238.77 ns |    685.09 ns |  11,084.3 ns |  1.10 |    0.12 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 256    |  10,514.0 ns |   212.65 ns |    603.24 ns |  10,438.6 ns |  1.04 |    0.11 |      - |      88 B |        1.00 |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| **Sort_CachedComparison** | **net100** | **.NET 10.0** | **4096**   | **263,544.5 ns** | **5,243.53 ns** | **14,875.03 ns** | **261,665.7 ns** |  **1.00** |    **0.08** |      **-** |         **-** |          **NA** |
| Sort_CachedComparison | net110 | .NET 11.0 | 4096   | 250,331.6 ns | 4,972.69 ns | 13,612.65 ns | 245,732.2 ns |  0.95 |    0.07 |      - |         - |          NA |
| Sort_CachedComparison | net80  | .NET 8.0  | 4096   | 248,451.5 ns | 4,721.13 ns |  3,942.36 ns | 248,200.4 ns |  0.95 |    0.05 |      - |         - |          NA |
| Sort_CachedComparison | net90  | .NET 9.0  | 4096   | 254,383.8 ns | 5,037.77 ns | 11,575.12 ns | 251,085.9 ns |  0.97 |    0.07 |      - |         - |          NA |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| Sort_ClassComparer    | net100 | .NET 10.0 | 4096   | 259,750.0 ns | 5,138.34 ns | 10,950.21 ns | 258,419.5 ns |  1.00 |    0.06 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net110 | .NET 11.0 | 4096   | 252,834.6 ns | 5,931.93 ns | 17,303.72 ns | 247,926.9 ns |  0.98 |    0.08 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net80  | .NET 8.0  | 4096   | 259,563.5 ns | 5,158.59 ns | 14,380.08 ns | 256,134.2 ns |  1.00 |    0.07 |      - |      64 B |        1.00 |
| Sort_ClassComparer    | net90  | .NET 9.0  | 4096   | 254,847.3 ns | 5,092.32 ns | 12,961.57 ns | 251,649.1 ns |  0.98 |    0.06 |      - |      64 B |        1.00 |
|                       |        |           |        |              |             |              |              |       |         |        |           |             |
| Sort_StructComparer   | net100 | .NET 10.0 | 4096   | 341,515.7 ns | 9,665.92 ns | 28,195.95 ns | 336,473.3 ns |  1.01 |    0.11 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net110 | .NET 11.0 | 4096   | 215,799.5 ns | 4,298.79 ns |  5,117.41 ns | 215,036.0 ns |  0.64 |    0.05 |      - |         - |        0.00 |
| Sort_StructComparer   | net80  | .NET 8.0  | 4096   | 323,083.5 ns | 6,402.65 ns | 15,216.58 ns | 318,877.2 ns |  0.95 |    0.09 |      - |      88 B |        1.00 |
| Sort_StructComparer   | net90  | .NET 9.0  | 4096   | 303,562.9 ns | 5,997.31 ns |  8,601.17 ns | 303,033.4 ns |  0.89 |    0.07 |      - |      88 B |        1.00 |
