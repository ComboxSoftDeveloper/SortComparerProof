using System.Text;

using BenchmarkDotNet.Running;

using SortComparerProof;
using SortComparerProof.Benchmarks;
using SortComparerProof.Diagnostics;

Console.OutputEncoding = Encoding.UTF8;

if (args.Contains("allocations"))
{
    Allocations.Print();
    return 0;
}

if (args.Contains("sizes"))
{
    Sizes.Print();
    return 0;
}

if (args.Contains("checks"))
{
    return Checks.Print() ? 0 : 1;
}

if (args.Contains("timing"))
{
    Timing.Print();
    return 0;
}

if (args.Contains("warmup"))
{
    Warmup.Run();
    return 0;
}

Type[] benchmarks =
[
    typeof(SortIntBench),
    typeof(SortItemBench),
    typeof(BinarySearchBench),
];

BenchmarkConfig config = new();

BenchmarkSwitcher switcher = BenchmarkSwitcher.FromTypes(benchmarks);
if (args.Length > 0)
{
    switcher.Run(args, config);
    return 0;
}

switcher.RunAll(config);
return 0;

// Все замеры, сразу четыре рантайма: dotnet run -c Release -f net10.0
// Байты на вызов:     dotnet run -c Release -f net10.0 -- allocations
// Из чего они:        dotnet run -c Release -f net10.0 -- sizes
// Сверка ответов:     dotnet run -c Release -f net10.0 -- checks
// Замер без BDN:      dotnet run -c Release -f net10.0 -- timing
// Прогрев под дизасм: dotnet run -c Release -f net10.0 -- warmup
// Весь прогон:        all.bat
