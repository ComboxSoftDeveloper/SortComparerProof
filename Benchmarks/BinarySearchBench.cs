using BenchmarkDotNet.Attributes;

namespace SortComparerProof.Benchmarks;

/// <summary>
/// Двоичный поиск. У него такая же сигнатура с обобщённым параметром,
/// что и у сортировки. Поиск массив не меняет, поэтому копирования
/// перед вызовом нет.
/// Искомое значение лежит в массиве, поэтому все способы возвращают
/// один и тот же номер.
/// </summary>
[MemoryDiagnoser]
public class BinarySearchBench
{
    [Params(16, 256, 4_096)]
    public int Length { get; set; }

    private int[] _sorted = null!;
    private int _value;

    [GlobalSetup]
    public void Setup()
    {
        _sorted = Subjects.CreateInts(Length);
        Array.Sort(_sorted);

        _value = _sorted[Length / 2];

        int expected = Subjects.SearchByComparable(_sorted, _value);

        Check(nameof(Subjects.SearchByClassComparer), Subjects.SearchByClassComparer(_sorted, _value) == expected);
        Check(nameof(Subjects.SearchByStructComparer), Subjects.SearchByStructComparer(_sorted, _value) == expected);
        
        Check(nameof(Subjects.SearchByBoxedStructComparer), Subjects.SearchByBoxedStructComparer(_sorted, _value) == expected);
        Check("значение найдено", expected >= 0);
    }

    private static void Check(string name, bool ok)
    {
        if (!ok)
        {
            throw new InvalidOperationException($"{name}: сверка Setup не сошлась");
        }
    }

    [Benchmark]
    public int Search_Comparable() => Subjects.SearchByComparable(_sorted, _value);

    [Benchmark]
    public int Search_ClassComparer() => Subjects.SearchByClassComparer(_sorted, _value);

    [Benchmark]
    public int Search_StructComparer() => Subjects.SearchByStructComparer(_sorted, _value);

    [Benchmark]
    public int Search_BoxedStructComparer() => Subjects.SearchByBoxedStructComparer(_sorted, _value);
}
