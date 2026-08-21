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
| Method                     | Job    | Toolchain | Length | Mean      | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |---------- |------- |----------:|----------:|----------:|------:|--------:|----------:|------------:|
| **Search_Comparable**          | **net100** | **.NET 10.0** | **16**     |  **5.304 ns** | **0.0151 ns** | **0.0141 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 16     |  4.193 ns | 0.0246 ns | 0.0230 ns |  0.79 |    0.00 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 16     |  6.671 ns | 0.0665 ns | 0.0622 ns |  1.26 |    0.01 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 16     |  6.636 ns | 0.0416 ns | 0.0389 ns |  1.25 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 16     |  3.885 ns | 0.0398 ns | 0.0373 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 16     |  5.487 ns | 0.0152 ns | 0.0135 ns |  1.41 |    0.01 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 16     | 12.876 ns | 0.0677 ns | 0.0566 ns |  3.31 |    0.03 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 16     | 16.049 ns | 0.1390 ns | 0.1301 ns |  4.13 |    0.05 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 16     |  4.306 ns | 0.0187 ns | 0.0166 ns |  1.00 |    0.01 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 16     |  4.947 ns | 0.0102 ns | 0.0085 ns |  1.15 |    0.00 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 16     |  7.591 ns | 0.0382 ns | 0.0338 ns |  1.76 |    0.01 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 16     |  7.216 ns | 0.0599 ns | 0.0531 ns |  1.68 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 16     |  6.037 ns | 0.0165 ns | 0.0137 ns |  1.00 |    0.00 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 16     |  6.215 ns | 0.0313 ns | 0.0293 ns |  1.03 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 16     | 15.345 ns | 0.1321 ns | 0.1103 ns |  2.54 |    0.02 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 16     | 15.629 ns | 0.2674 ns | 0.2502 ns |  2.59 |    0.04 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **256**    |  **8.055 ns** | **0.0283 ns** | **0.0236 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 256    |  7.314 ns | 0.0319 ns | 0.0298 ns |  0.91 |    0.00 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 256    |  8.256 ns | 0.0260 ns | 0.0243 ns |  1.02 |    0.00 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 256    |  8.461 ns | 0.1865 ns | 0.1996 ns |  1.05 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 256    |  6.545 ns | 0.0374 ns | 0.0349 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 256    |  6.952 ns | 0.0176 ns | 0.0147 ns |  1.06 |    0.01 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 256    | 24.928 ns | 0.1391 ns | 0.1301 ns |  3.81 |    0.03 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 256    | 27.557 ns | 0.2105 ns | 0.1969 ns |  4.21 |    0.04 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 256    |  6.936 ns | 0.0264 ns | 0.0247 ns |  1.00 |    0.00 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 256    |  7.253 ns | 0.0269 ns | 0.0251 ns |  1.05 |    0.01 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 256    | 10.125 ns | 0.0356 ns | 0.0297 ns |  1.46 |    0.01 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 256    |  9.553 ns | 0.0306 ns | 0.0271 ns |  1.38 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 256    |  8.397 ns | 0.0267 ns | 0.0250 ns |  1.00 |    0.00 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 256    |  8.689 ns | 0.0398 ns | 0.0353 ns |  1.03 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 256    | 27.179 ns | 0.1632 ns | 0.1526 ns |  3.24 |    0.02 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 256    | 25.660 ns | 0.1999 ns | 0.1870 ns |  3.06 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **4096**   | **11.298 ns** | **0.0594 ns** | **0.0556 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 4096   |  9.115 ns | 0.0379 ns | 0.0355 ns |  0.81 |    0.00 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 4096   | 11.242 ns | 0.1723 ns | 0.1612 ns |  1.00 |    0.01 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 4096   | 10.196 ns | 0.1091 ns | 0.1021 ns |  0.90 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 4096   |  9.125 ns | 0.0200 ns | 0.0177 ns |  1.00 |    0.00 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 4096   |  9.692 ns | 0.0249 ns | 0.0233 ns |  1.06 |    0.00 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 4096   | 35.810 ns | 0.0827 ns | 0.0733 ns |  3.92 |    0.01 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 4096   | 38.669 ns | 0.1325 ns | 0.1239 ns |  4.24 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 4096   |  8.944 ns | 0.0436 ns | 0.0408 ns |  1.00 |    0.01 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 4096   |  8.649 ns | 0.0349 ns | 0.0327 ns |  0.97 |    0.01 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 4096   | 14.007 ns | 0.0582 ns | 0.0486 ns |  1.57 |    0.01 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 4096   | 12.772 ns | 0.0375 ns | 0.0351 ns |  1.43 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 12.867 ns | 0.0271 ns | 0.0254 ns |  1.00 |    0.00 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 12.015 ns | 0.0530 ns | 0.0469 ns |  0.93 |    0.00 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 38.124 ns | 0.1792 ns | 0.1676 ns |  2.96 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 36.220 ns | 0.2883 ns | 0.2697 ns |  2.82 |    0.02 |         - |          NA |
