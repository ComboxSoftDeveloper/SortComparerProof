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
| Method                   | Job    | Toolchain | Length | Mean           | Error         | StdDev        | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------- |------- |---------- |------- |---------------:|--------------:|--------------:|------:|--------:|-------:|----------:|------------:|
| **Copy_Only**                | **net100** | **.NET 10.0** | **16**     |       **4.058 ns** |     **0.0505 ns** |     **0.0472 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 16     |       4.707 ns |     0.0528 ns |     0.0494 ns |  1.16 |    0.02 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 16     |       5.065 ns |     0.0671 ns |     0.0595 ns |  1.25 |    0.02 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 16     |       5.013 ns |     0.0461 ns |     0.0409 ns |  1.24 |    0.02 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 16     |      63.578 ns |     0.7427 ns |     0.6947 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 16     |      62.735 ns |     1.1593 ns |     1.0844 ns |  0.99 |    0.02 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 16     |      67.784 ns |     1.1176 ns |     0.9907 ns |  1.07 |    0.02 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 16     |      69.853 ns |     0.4838 ns |     0.4289 ns |  1.10 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 16     |      92.448 ns |     0.8177 ns |     0.7649 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 16     |      78.570 ns |     0.6664 ns |     0.6233 ns |  0.85 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 16     |     105.270 ns |     0.5187 ns |     0.4331 ns |  1.14 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 16     |      99.712 ns |     1.4084 ns |     1.3174 ns |  1.08 |    0.02 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 16     |     102.674 ns |     0.6318 ns |     0.5601 ns |  1.00 |    0.01 | 0.0050 |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 16     |      93.356 ns |     0.6784 ns |     0.6014 ns |  0.91 |    0.01 | 0.0050 |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 16     |     127.060 ns |     0.8827 ns |     0.8257 ns |  1.24 |    0.01 | 0.0050 |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 16     |     116.657 ns |     1.1497 ns |     1.0754 ns |  1.14 |    0.01 | 0.0050 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 16     |     308.131 ns |     1.9299 ns |     1.7108 ns |  1.00 |    0.01 | 0.0067 |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 16     |      59.124 ns |     0.2937 ns |     0.2748 ns |  0.19 |    0.00 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 16     |     321.639 ns |     2.4636 ns |     2.3045 ns |  1.04 |    0.01 | 0.0067 |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 16     |     309.776 ns |     2.3017 ns |     2.1530 ns |  1.01 |    0.01 | 0.0067 |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 16     |     281.658 ns |     1.2660 ns |     1.0572 ns |  1.00 |    0.01 | 0.0048 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 16     |     289.305 ns |     2.2301 ns |     1.9770 ns |  1.03 |    0.01 | 0.0048 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 16     |     313.346 ns |     3.3091 ns |     2.7632 ns |  1.11 |    0.01 | 0.0048 |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 16     |     309.542 ns |     2.2971 ns |     1.9182 ns |  1.10 |    0.01 | 0.0048 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| **Copy_Only**                | **net100** | **.NET 10.0** | **256**    |      **20.349 ns** |     **0.1425 ns** |     **0.1333 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 256    |      20.436 ns |     0.1508 ns |     0.1411 ns |  1.00 |    0.01 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 256    |      18.633 ns |     0.2209 ns |     0.2066 ns |  0.92 |    0.01 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 256    |      19.131 ns |     0.1580 ns |     0.1319 ns |  0.94 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 256    |   1,919.530 ns |    14.2407 ns |    13.3208 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 256    |   1,852.815 ns |    12.8559 ns |    12.0254 ns |  0.97 |    0.01 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 256    |   1,758.464 ns |    10.0004 ns |     9.3544 ns |  0.92 |    0.01 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 256    |   1,709.007 ns |     9.7405 ns |     8.6347 ns |  0.89 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 256    |   3,103.893 ns |    27.2886 ns |    24.1906 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 256    |   2,792.273 ns |    29.3880 ns |    26.0517 ns |  0.90 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 256    |   4,709.745 ns |    56.1680 ns |    52.5396 ns |  1.52 |    0.02 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 256    |   3,109.009 ns |    22.1074 ns |    18.4607 ns |  1.00 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 256    |   3,184.722 ns |    47.4212 ns |    44.3579 ns |  1.00 |    0.02 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 256    |   3,006.253 ns |    25.8356 ns |    22.9026 ns |  0.94 |    0.01 | 0.0038 |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 256    |   4,673.249 ns |    24.1584 ns |    20.1734 ns |  1.47 |    0.02 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 256    |   3,253.632 ns |    31.1379 ns |    27.6029 ns |  1.02 |    0.02 | 0.0038 |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 256    |   9,865.696 ns |    47.0254 ns |    43.9876 ns |  1.00 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 256    |   1,808.343 ns |     8.4856 ns |     7.5223 ns |  0.18 |    0.00 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 256    |  10,257.351 ns |    87.7884 ns |    82.1173 ns |  1.04 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 256    |  10,225.379 ns |    91.1259 ns |    85.2393 ns |  1.04 |    0.01 |      - |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 256    |   9,841.240 ns |    45.0807 ns |    39.9628 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 256    |  10,053.162 ns |    84.2854 ns |    74.7168 ns |  1.02 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 256    |  10,420.722 ns |    77.7244 ns |    68.9006 ns |  1.06 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 256    |  10,187.586 ns |    82.5597 ns |    77.2264 ns |  1.04 |    0.01 |      - |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| **Copy_Only**                | **net100** | **.NET 10.0** | **4096**   |     **267.626 ns** |     **1.7306 ns** |     **1.6188 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Copy_Only                | net110 | .NET 11.0 | 4096   |     266.830 ns |     1.0161 ns |     0.9007 ns |  1.00 |    0.01 |      - |         - |          NA |
| Copy_Only                | net80  | .NET 8.0  | 4096   |     272.189 ns |     2.5068 ns |     2.3448 ns |  1.02 |    0.01 |      - |         - |          NA |
| Copy_Only                | net90  | .NET 9.0  | 4096   |     270.027 ns |     1.4277 ns |     1.3355 ns |  1.01 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_Default             | net100 | .NET 10.0 | 4096   | 168,007.322 ns | 1,386.9244 ns | 1,082.8193 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net110 | .NET 11.0 | 4096   | 167,408.223 ns |   762.9271 ns |   713.6424 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_Default             | net80  | .NET 8.0  | 4096   | 197,841.079 ns | 1,451.2012 ns | 1,357.4545 ns |  1.18 |    0.01 |      - |         - |          NA |
| Sort_Default             | net90  | .NET 9.0  | 4096   | 173,978.784 ns | 1,610.3238 ns | 1,506.2979 ns |  1.04 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_CachedComparison    | net100 | .NET 10.0 | 4096   | 210,459.987 ns | 2,260.8159 ns | 2,114.7686 ns |  1.00 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net110 | .NET 11.0 | 4096   | 204,070.312 ns | 2,145.1924 ns | 1,901.6572 ns |  0.97 |    0.01 |      - |         - |          NA |
| Sort_CachedComparison    | net80  | .NET 8.0  | 4096   | 264,554.272 ns | 5,202.5018 ns | 4,611.8824 ns |  1.26 |    0.02 |      - |         - |          NA |
| Sort_CachedComparison    | net90  | .NET 9.0  | 4096   | 211,906.073 ns | 2,330.3089 ns | 1,945.9135 ns |  1.01 |    0.01 |      - |         - |          NA |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_ClassComparer       | net100 | .NET 10.0 | 4096   | 211,003.602 ns | 2,401.7654 ns | 2,246.6129 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net110 | .NET 11.0 | 4096   | 200,710.385 ns |   618.4115 ns |   548.2057 ns |  0.95 |    0.01 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net80  | .NET 8.0  | 4096   | 264,580.566 ns | 2,788.6893 ns | 2,472.1004 ns |  1.25 |    0.02 |      - |      64 B |        1.00 |
| Sort_ClassComparer       | net90  | .NET 9.0  | 4096   | 211,752.956 ns | 2,351.8077 ns | 2,084.8162 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_StructComparer      | net100 | .NET 10.0 | 4096   | 362,117.318 ns | 2,160.8312 ns | 2,021.2428 ns |  1.00 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net110 | .NET 11.0 | 4096   | 166,851.458 ns | 1,400.6531 ns | 1,310.1718 ns |  0.46 |    0.00 |      - |         - |        0.00 |
| Sort_StructComparer      | net80  | .NET 8.0  | 4096   | 373,379.019 ns | 1,225.3315 ns | 1,023.2073 ns |  1.03 |    0.01 |      - |      88 B |        1.00 |
| Sort_StructComparer      | net90  | .NET 9.0  | 4096   | 370,594.144 ns | 2,274.7172 ns | 1,899.4919 ns |  1.02 |    0.01 |      - |      88 B |        1.00 |
|                          |        |           |        |                |               |               |       |         |        |           |             |
| Sort_BoxedStructComparer | net100 | .NET 10.0 | 4096   | 371,886.273 ns | 1,859.7472 ns | 1,739.6087 ns |  1.00 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net110 | .NET 11.0 | 4096   | 351,262.488 ns |   786.3208 ns |   613.9076 ns |  0.94 |    0.00 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net80  | .NET 8.0  | 4096   | 375,276.957 ns | 2,075.4237 ns | 1,839.8090 ns |  1.01 |    0.01 |      - |      64 B |        1.00 |
| Sort_BoxedStructComparer | net90  | .NET 9.0  | 4096   | 380,833.963 ns | 2,366.1877 ns | 2,097.5638 ns |  1.02 |    0.01 |      - |      64 B |        1.00 |
