using BenchmarkDotNet.Attributes;

namespace SortComparerProof.Benchmarks;

/// <summary>
/// Шесть способов отсортировать один и тот же массив целых чисел. Параметр
/// Length - его размер. Copy_Only не сортирует и показывает, сколько
/// занимает восстановление массива, которое есть в каждом способе.
/// Пара Sort_StructComparer и Sort_BoxedStructComparer разделяет два
/// вопроса: сколько уходит на приведение к интерфейсу при вызове
/// и сколько остаётся, когда приведение сделано заранее.
/// </summary>
[MemoryDiagnoser]
public class SortIntBench
{
    [Params(16, 256, 4_096)]
    public int Length { get; set; }

    private int[] _source = null!;
    private int[] _work = null!;

    [GlobalSetup]
    public void Setup()
    {
        _source = Subjects.CreateInts(Length);
        _work = new int[Length];

        Check(nameof(Subjects.SortIntsDefault), Sorted(Subjects.SortIntsDefault));
        
        Check(nameof(Subjects.SortIntsByCachedComparison), Sorted(Subjects.SortIntsByCachedComparison));
        Check(nameof(Subjects.SortIntsByClassComparer), Sorted(Subjects.SortIntsByClassComparer));
        
        Check(nameof(Subjects.SortIntsByStructComparer), Sorted(Subjects.SortIntsByStructComparer));
        Check(nameof(Subjects.SortIntsByBoxedStructComparer), Sorted(Subjects.SortIntsByBoxedStructComparer));
    }

    private bool Sorted(Action<int[], int[]> sort)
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
    public void Copy_Only() => Subjects.CopyInts(_work, _source);

    [Benchmark]
    public void Sort_Default() => Subjects.SortIntsDefault(_work, _source);

    [Benchmark]
    public void Sort_CachedComparison() => Subjects.SortIntsByCachedComparison(_work, _source);

    [Benchmark]
    public void Sort_ClassComparer() => Subjects.SortIntsByClassComparer(_work, _source);

    [Benchmark]
    public void Sort_StructComparer() => Subjects.SortIntsByStructComparer(_work, _source);

    [Benchmark]
    public void Sort_BoxedStructComparer() => Subjects.SortIntsByBoxedStructComparer(_work, _source);
}
