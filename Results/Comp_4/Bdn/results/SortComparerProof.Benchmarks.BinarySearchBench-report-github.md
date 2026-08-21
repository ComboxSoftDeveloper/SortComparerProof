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
| Method                     | Job    | Toolchain | Length | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |---------- |------- |----------:|----------:|----------:|----------:|------:|--------:|----------:|------------:|
| **Search_Comparable**          | **net100** | **.NET 10.0** | **16**     |  **7.962 ns** | **0.1668 ns** | **0.1560 ns** |  **7.960 ns** |  **1.00** |    **0.03** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 16     |  7.520 ns | 0.1080 ns | 0.1011 ns |  7.533 ns |  0.94 |    0.02 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 16     | 10.905 ns | 0.1400 ns | 0.1310 ns | 10.905 ns |  1.37 |    0.03 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 16     |  9.532 ns | 0.0768 ns | 0.0642 ns |  9.538 ns |  1.20 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 16     |  6.995 ns | 0.1767 ns | 0.3879 ns |  6.934 ns |  1.00 |    0.08 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 16     |  7.996 ns | 0.1898 ns | 0.1949 ns |  7.913 ns |  1.15 |    0.07 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 16     | 23.264 ns | 0.1629 ns | 0.1524 ns | 23.291 ns |  3.34 |    0.18 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 16     | 24.786 ns | 0.1853 ns | 0.1733 ns | 24.730 ns |  3.55 |    0.19 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 16     |  6.516 ns | 0.0948 ns | 0.0887 ns |  6.536 ns |  1.00 |    0.02 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 16     |  7.051 ns | 0.1681 ns | 0.1651 ns |  7.001 ns |  1.08 |    0.03 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 16     | 10.655 ns | 0.0627 ns | 0.0586 ns | 10.666 ns |  1.64 |    0.02 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 16     | 12.023 ns | 0.2174 ns | 0.1927 ns | 11.977 ns |  1.85 |    0.04 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 16     |  7.826 ns | 0.0645 ns | 0.0603 ns |  7.831 ns |  1.00 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 16     |  7.999 ns | 0.1503 ns | 0.1255 ns |  7.972 ns |  1.02 |    0.02 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 16     | 25.997 ns | 0.1612 ns | 0.1429 ns | 26.011 ns |  3.32 |    0.03 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 16     | 23.319 ns | 0.1662 ns | 0.1554 ns | 23.298 ns |  2.98 |    0.03 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **256**    | **11.805 ns** | **0.2810 ns** | **0.8287 ns** | **11.622 ns** |  **1.00** |    **0.10** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 256    | 11.548 ns | 0.2615 ns | 0.3914 ns | 11.470 ns |  0.98 |    0.07 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 256    | 12.376 ns | 0.0879 ns | 0.0779 ns | 12.366 ns |  1.05 |    0.07 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 256    | 11.435 ns | 0.0489 ns | 0.0408 ns | 11.432 ns |  0.97 |    0.07 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 256    | 11.962 ns | 0.2505 ns | 0.4254 ns | 12.017 ns |  1.00 |    0.05 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 256    | 12.807 ns | 0.2940 ns | 0.3268 ns | 12.777 ns |  1.07 |    0.05 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 256    | 41.517 ns | 0.2847 ns | 0.2663 ns | 41.500 ns |  3.47 |    0.12 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 256    | 41.739 ns | 0.1427 ns | 0.1265 ns | 41.743 ns |  3.49 |    0.12 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 256    | 11.273 ns | 0.2507 ns | 0.5344 ns | 11.189 ns |  1.00 |    0.07 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 256    | 11.908 ns | 0.2735 ns | 0.3834 ns | 11.884 ns |  1.06 |    0.06 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 256    | 13.065 ns | 0.0466 ns | 0.0413 ns | 13.067 ns |  1.16 |    0.05 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 256    | 14.331 ns | 0.1425 ns | 0.1263 ns | 14.303 ns |  1.27 |    0.06 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 256    | 13.093 ns | 0.1100 ns | 0.0975 ns | 13.103 ns |  1.00 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 256    | 12.101 ns | 0.0547 ns | 0.0457 ns | 12.118 ns |  0.92 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 256    | 44.726 ns | 0.2111 ns | 0.1762 ns | 44.743 ns |  3.42 |    0.03 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 256    | 38.384 ns | 0.1443 ns | 0.1279 ns | 38.374 ns |  2.93 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **4096**   | **14.108 ns** | **0.3100 ns** | **0.7060 ns** | **13.714 ns** |  **1.00** |    **0.07** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 4096   | 13.902 ns | 0.3119 ns | 0.5381 ns | 13.772 ns |  0.99 |    0.06 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 4096   | 16.314 ns | 0.1037 ns | 0.0970 ns | 16.316 ns |  1.16 |    0.06 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 4096   | 15.826 ns | 0.0570 ns | 0.0505 ns | 15.810 ns |  1.12 |    0.05 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 4096   | 15.098 ns | 0.1189 ns | 0.0993 ns | 15.061 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 4096   | 17.591 ns | 0.3552 ns | 0.4090 ns | 17.495 ns |  1.17 |    0.03 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 4096   | 57.933 ns | 0.4189 ns | 0.3919 ns | 57.871 ns |  3.84 |    0.03 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 4096   | 57.408 ns | 0.3181 ns | 0.2484 ns | 57.415 ns |  3.80 |    0.03 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 4096   | 14.016 ns | 0.1852 ns | 0.1642 ns | 13.977 ns |  1.00 |    0.02 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 4096   | 14.680 ns | 0.3245 ns | 0.5240 ns | 14.516 ns |  1.05 |    0.04 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 4096   | 18.784 ns | 0.1436 ns | 0.1343 ns | 18.723 ns |  1.34 |    0.02 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 4096   | 17.701 ns | 0.1237 ns | 0.1157 ns | 17.646 ns |  1.26 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 18.184 ns | 0.1360 ns | 0.1272 ns | 18.183 ns |  1.00 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 16.614 ns | 0.0794 ns | 0.0663 ns | 16.596 ns |  0.91 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 64.462 ns | 0.5175 ns | 0.4840 ns | 64.477 ns |  3.55 |    0.04 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 54.663 ns | 0.3439 ns | 0.3216 ns | 54.664 ns |  3.01 |    0.03 |         - |          NA |
