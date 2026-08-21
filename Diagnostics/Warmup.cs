using SortComparerProof.Comparers;

namespace SortComparerProof.Diagnostics;

/// <summary>
/// Прогоняет все измеряемые методы и выходит. Нужен для снятия листингов:
/// под DOTNET_JitDisasm рантайм печатает машинный код только тех методов,
/// которые успел собрать.
/// </summary>
public static class Warmup
{
    private const int Length = 256;
    private const int Runs = 5_000;

    public static void Run()
    {
        int[] source = Subjects.CreateInts(Length);
        int[] work = new int[Length];

        List<int> list = new(Subjects.CreateInts(Length));

        Item[] itemSource = Subjects.CreateItems(Length);
        Item[] itemWork = new Item[Length];

        int[] sorted = Subjects.CreateInts(Length);
        Array.Sort(sorted);

        int value = sorted[Length / 2];

        for (int i = 0; i < Runs; i++)
        {
            Subjects.CopyInts(work, source);
            
            Subjects.SortIntsDefault(work, source);
            Subjects.SortIntsByComparerDefault(work, source);
            
            Subjects.SortIntsByCachedComparison(work, source);
            Subjects.SortIntsByInlineComparison(work, source);
            Subjects.SortIntsByClassComparer(work, source);
            Subjects.SortIntsByUnsealedComparer(work, source);
            
            Subjects.SortIntsByStructComparer(work, source);
            Subjects.SortIntsByBoxedStructComparer(work, source);
            Subjects.SortIntsByArraySort(work, source);
            Subjects.SortIntsByListSort(list, source);

            Subjects.SortItemsByCachedComparison(itemWork, itemSource);
            Subjects.SortItemsByClassComparer(itemWork, itemSource);
            Subjects.SortItemsByStructComparer(itemWork, itemSource);

            Subjects.SearchByComparable(sorted, value);
            Subjects.SearchByClassComparer(sorted, value);
            Subjects.SearchByStructComparer(sorted, value);
            Subjects.SearchByBoxedStructComparer(sorted, value);
        }

        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine($"Проверка порядка: {Subjects.IsSorted(work)} {Subjects.IsSorted(itemWork)}");
    }
}
