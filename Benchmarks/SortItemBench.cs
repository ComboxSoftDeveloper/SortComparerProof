using BenchmarkDotNet.Attributes;

using SortComparerProof.Comparers;

namespace SortComparerProof.Benchmarks;

/// <summary>
/// То же самое на элементе, который не реализует IComparable. Для таких
/// типов рантайм берёт другой вспомогательный класс сортировки, и замер
/// отвечает на возражение "это только для int".
/// Способа без компаратора здесь нет: без IComparable сравнивать нечем.
/// </summary>
[MemoryDiagnoser]
public class SortItemBench
{
    [Params(16, 256, 4_096)]
    public int Length { get; set; }

    private Item[] _source = null!;
    private Item[] _work = null!;

    [GlobalSetup]
    public void Setup()
    {
        _source = Subjects.CreateItems(Length);
        _work = new Item[Length];

        Check(nameof(Subjects.SortItemsByCachedComparison), Sorted(Subjects.SortItemsByCachedComparison));

        Check(nameof(Subjects.SortItemsByClassComparer), Sorted(Subjects.SortItemsByClassComparer));
        Check(nameof(Subjects.SortItemsByStructComparer), Sorted(Subjects.SortItemsByStructComparer));
    }

    private bool Sorted(Action<Item[], Item[]> sort)
    {
        sort(_work, _source);
        return Subjects.IsSorted(_work);
    }

    private static void Check(string name, bool ok)
    {
        if (!ok)
        {
            throw new InvalidOperationException($"{name}: сверка Setup не сошлась");
        }
    }

    [Benchmark]
    public void Sort_CachedComparison() => Subjects.SortItemsByCachedComparison(_work, _source);

    [Benchmark]
    public void Sort_ClassComparer() => Subjects.SortItemsByClassComparer(_work, _source);

    [Benchmark]
    public void Sort_StructComparer() => Subjects.SortItemsByStructComparer(_work, _source);
}
