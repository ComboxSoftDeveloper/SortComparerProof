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
| Method                     | Job    | Toolchain | Length | Mean      | Error     | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|--------------------------- |------- |---------- |------- |----------:|----------:|----------:|------:|--------:|----------:|------------:|
| **Search_Comparable**          | **net100** | **.NET 10.0** | **16**     |  **6.583 ns** | **0.1165 ns** | **0.1033 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 16     |  5.582 ns | 0.0966 ns | 0.0856 ns |  0.85 |    0.02 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 16     |  8.006 ns | 0.0886 ns | 0.0786 ns |  1.22 |    0.02 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 16     |  8.276 ns | 0.0524 ns | 0.0437 ns |  1.26 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 16     |  6.714 ns | 0.0526 ns | 0.0466 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 16     |  6.740 ns | 0.0400 ns | 0.0334 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 16     | 16.448 ns | 0.3194 ns | 0.2987 ns |  2.45 |    0.05 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 16     | 17.765 ns | 0.2107 ns | 0.1868 ns |  2.65 |    0.03 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 16     |  6.067 ns | 0.0633 ns | 0.0592 ns |  1.00 |    0.01 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 16     |  6.761 ns | 0.0689 ns | 0.0576 ns |  1.11 |    0.01 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 16     |  9.345 ns | 0.1416 ns | 0.1182 ns |  1.54 |    0.02 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 16     |  8.289 ns | 0.1246 ns | 0.1105 ns |  1.37 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 16     |  8.304 ns | 0.0885 ns | 0.0784 ns |  1.00 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 16     |  7.151 ns | 0.0591 ns | 0.0524 ns |  0.86 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 16     | 18.507 ns | 0.2521 ns | 0.2235 ns |  2.23 |    0.03 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 16     | 16.258 ns | 0.2185 ns | 0.1825 ns |  1.96 |    0.03 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **256**    | **12.240 ns** | **0.1386 ns** | **0.1296 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 256    | 12.132 ns | 0.2265 ns | 0.2119 ns |  0.99 |    0.02 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 256    | 13.888 ns | 0.1616 ns | 0.1433 ns |  1.13 |    0.02 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 256    | 12.025 ns | 0.1718 ns | 0.1434 ns |  0.98 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 256    |  8.078 ns | 0.0721 ns | 0.0602 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 256    |  8.221 ns | 0.0976 ns | 0.0815 ns |  1.02 |    0.01 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 256    | 30.403 ns | 0.3673 ns | 0.3256 ns |  3.76 |    0.05 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 256    | 29.335 ns | 0.2705 ns | 0.2398 ns |  3.63 |    0.04 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 256    | 11.764 ns | 0.1995 ns | 0.1866 ns |  1.00 |    0.02 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 256    | 11.982 ns | 0.1042 ns | 0.0870 ns |  1.02 |    0.02 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 256    | 16.873 ns | 0.1263 ns | 0.1054 ns |  1.43 |    0.02 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 256    |  9.998 ns | 0.0864 ns | 0.0766 ns |  0.85 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 256    | 13.938 ns | 0.1665 ns | 0.1557 ns |  1.00 |    0.02 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 256    | 13.923 ns | 0.2896 ns | 0.2567 ns |  1.00 |    0.02 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 256    | 32.577 ns | 0.6794 ns | 1.6667 ns |  2.34 |    0.12 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 256    | 27.598 ns | 0.2020 ns | 0.1577 ns |  1.98 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| **Search_Comparable**          | **net100** | **.NET 10.0** | **4096**   | **18.094 ns** | **0.1637 ns** | **0.1451 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Search_Comparable          | net110 | .NET 11.0 | 4096   | 17.889 ns | 0.0921 ns | 0.0769 ns |  0.99 |    0.01 |         - |          NA |
| Search_Comparable          | net80  | .NET 8.0  | 4096   | 19.847 ns | 0.1515 ns | 0.1265 ns |  1.10 |    0.01 |         - |          NA |
| Search_Comparable          | net90  | .NET 9.0  | 4096   | 16.492 ns | 0.1142 ns | 0.0954 ns |  0.91 |    0.01 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_ClassComparer       | net100 | .NET 10.0 | 4096   | 11.472 ns | 0.0651 ns | 0.0509 ns |  1.00 |    0.01 |         - |          NA |
| Search_ClassComparer       | net110 | .NET 11.0 | 4096   | 11.409 ns | 0.1749 ns | 0.1551 ns |  0.99 |    0.01 |         - |          NA |
| Search_ClassComparer       | net80  | .NET 8.0  | 4096   | 43.119 ns | 0.3161 ns | 0.2802 ns |  3.76 |    0.03 |         - |          NA |
| Search_ClassComparer       | net90  | .NET 9.0  | 4096   | 42.063 ns | 0.3497 ns | 0.3100 ns |  3.67 |    0.03 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_StructComparer      | net100 | .NET 10.0 | 4096   | 18.132 ns | 0.3419 ns | 0.3198 ns |  1.00 |    0.02 |         - |          NA |
| Search_StructComparer      | net110 | .NET 11.0 | 4096   | 17.363 ns | 0.1269 ns | 0.0991 ns |  0.96 |    0.02 |         - |          NA |
| Search_StructComparer      | net80  | .NET 8.0  | 4096   | 23.383 ns | 0.1471 ns | 0.1148 ns |  1.29 |    0.02 |         - |          NA |
| Search_StructComparer      | net90  | .NET 9.0  | 4096   | 13.366 ns | 0.1826 ns | 0.1619 ns |  0.74 |    0.02 |         - |          NA |
|                            |        |           |        |           |           |           |       |         |           |             |
| Search_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 20.266 ns | 0.2208 ns | 0.1958 ns |  1.00 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 20.376 ns | 0.2390 ns | 0.2119 ns |  1.01 |    0.01 |         - |          NA |
| Search_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 43.348 ns | 0.8092 ns | 0.7174 ns |  2.14 |    0.04 |         - |          NA |
| Search_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 38.363 ns | 0.5985 ns | 0.5598 ns |  1.89 |    0.03 |         - |          NA |
