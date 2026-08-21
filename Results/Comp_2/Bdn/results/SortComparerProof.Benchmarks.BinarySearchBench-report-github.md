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
| Method                     | Job    | Toolchain | Length | Mean      | Error     | StdDev    | Median    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |---------- |------- |----------:|----------:|----------:|----------:|------:|--------:|----------:|------------:|
| **Search_Comparable**          | **net100** | **.NET 10.0** | **16**     |  **6.165 ns** | **0.2615 ns** | **0.7627 ns** |  **6.239 ns** |  **1.02** |    **0.18** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 16     |  4.738 ns | 0.2435 ns | 0.7063 ns |  4.657 ns |  0.78 |    0.15 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 16     |  5.288 ns | 0.1929 ns | 0.5567 ns |  5.137 ns |  0.87 |    0.14 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 16     |  5.294 ns | 0.1314 ns | 0.3071 ns |  5.237 ns |  0.87 |    0.12 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 16     |  5.255 ns | 0.1685 ns | 0.4779 ns |  5.190 ns |  1.01 |    0.13 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 16     |  5.069 ns | 0.2031 ns | 0.5794 ns |  4.950 ns |  0.97 |    0.14 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 16     | 13.490 ns | 0.4468 ns | 1.2821 ns | 13.047 ns |  2.59 |    0.33 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 16     | 15.095 ns | 0.3702 ns | 1.0620 ns | 14.771 ns |  2.89 |    0.32 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 16     |  5.800 ns | 0.3662 ns | 1.0739 ns |  5.646 ns |  1.03 |    0.27 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 16     |  4.988 ns | 0.1826 ns | 0.5326 ns |  5.077 ns |  0.89 |    0.18 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 16     |  8.628 ns | 0.1967 ns | 0.2757 ns |  8.569 ns |  1.54 |    0.28 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 16     |  8.285 ns | 0.1915 ns | 0.5241 ns |  8.103 ns |  1.48 |    0.28 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 16     |  5.238 ns | 0.2168 ns | 0.6221 ns |  5.079 ns |  1.01 |    0.16 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 16     |  7.410 ns | 0.1767 ns | 0.5070 ns |  7.393 ns |  1.43 |    0.19 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 16     | 14.829 ns | 0.3166 ns | 0.8666 ns | 14.540 ns |  2.87 |    0.36 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 16     | 14.536 ns | 0.4646 ns | 1.3330 ns | 14.089 ns |  2.81 |    0.40 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **256**    |  **8.667 ns** | **0.3041 ns** | **0.8822 ns** |  **8.396 ns** |  **1.01** |    **0.14** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 256    |  7.815 ns | 0.3941 ns | 1.1557 ns |  7.679 ns |  0.91 |    0.16 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 256    |  8.385 ns | 0.1931 ns | 0.5415 ns |  8.299 ns |  0.98 |    0.11 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 256    |  7.044 ns | 0.1622 ns | 0.1803 ns |  6.999 ns |  0.82 |    0.08 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 256    | 10.966 ns | 0.3572 ns | 1.0190 ns | 10.759 ns |  1.01 |    0.13 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 256    |  6.922 ns | 0.1656 ns | 0.3902 ns |  6.793 ns |  0.64 |    0.07 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 256    | 22.901 ns | 0.4787 ns | 1.2011 ns | 22.759 ns |  2.11 |    0.22 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 256    | 26.708 ns | 0.5493 ns | 1.4756 ns | 26.285 ns |  2.46 |    0.26 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 256    | 10.721 ns | 0.3412 ns | 0.9899 ns | 10.715 ns |  1.01 |    0.13 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 256    |  7.157 ns | 0.1758 ns | 0.4986 ns |  7.096 ns |  0.67 |    0.08 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 256    | 11.177 ns | 0.3519 ns | 1.0039 ns | 10.932 ns |  1.05 |    0.14 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 256    |  8.940 ns | 0.2196 ns | 0.4820 ns |  9.043 ns |  0.84 |    0.09 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 256    | 11.918 ns | 0.2638 ns | 0.6714 ns | 11.779 ns |  1.00 |    0.08 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 256    | 10.580 ns | 0.5030 ns | 1.4832 ns | 10.437 ns |  0.89 |    0.13 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 256    | 26.830 ns | 0.5600 ns | 1.5978 ns | 26.545 ns |  2.26 |    0.18 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 256    | 25.375 ns | 0.7703 ns | 2.2226 ns | 24.956 ns |  2.14 |    0.22 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **4096**   | **13.251 ns** | **0.3199 ns** | **0.9128 ns** | **13.070 ns** |  **1.00** |    **0.10** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 4096   | 10.238 ns | 0.2887 ns | 0.8331 ns | 10.047 ns |  0.78 |    0.08 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 4096   | 12.325 ns | 0.4080 ns | 1.1838 ns | 12.199 ns |  0.93 |    0.11 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 4096   |  9.328 ns | 0.2107 ns | 0.5049 ns |  9.205 ns |  0.71 |    0.06 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 4096   | 12.913 ns | 0.2818 ns | 0.7619 ns | 12.859 ns |  1.00 |    0.08 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 4096   |  9.565 ns | 0.2167 ns | 0.3795 ns |  9.485 ns |  0.74 |    0.05 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 4096   | 33.897 ns | 0.6963 ns | 1.8706 ns | 33.421 ns |  2.63 |    0.21 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 4096   | 40.137 ns | 0.9573 ns | 2.7620 ns | 39.400 ns |  3.12 |    0.28 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 4096   | 11.883 ns | 0.3593 ns | 1.0368 ns | 11.647 ns |  1.01 |    0.12 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 4096   | 10.858 ns | 0.2465 ns | 0.6363 ns | 10.846 ns |  0.92 |    0.09 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 4096   | 13.798 ns | 0.3021 ns | 0.7524 ns | 13.597 ns |  1.17 |    0.12 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 4096   | 11.415 ns | 0.2675 ns | 0.4755 ns | 11.398 ns |  0.97 |    0.09 |         - |          NA |
|                            |        |           |        |           |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 15.901 ns | 0.4045 ns | 1.1605 ns | 15.537 ns |  1.01 |    0.10 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 18.715 ns | 0.5540 ns | 1.6248 ns | 18.476 ns |  1.18 |    0.13 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 36.274 ns | 0.7525 ns | 1.6517 ns | 35.796 ns |  2.29 |    0.19 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 36.638 ns | 0.8611 ns | 2.4708 ns | 36.264 ns |  2.32 |    0.22 |         - |          NA |
