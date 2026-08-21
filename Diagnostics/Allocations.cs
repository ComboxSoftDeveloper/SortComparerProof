using SortComparerProof.Comparers;

namespace SortComparerProof.Diagnostics;

/// <summary>
/// Сколько байт кучи уходит на один вызов. Счётчик рантайма суммирует всё,
/// что запросил поток, и не важно, освободил сборщик мусора эту память
/// или ещё нет.
/// Размер массива меняется, а число байт - нет: значит, память уходит
/// на сам вызов, а не на элементы и не на сравнения.
/// Здесь снимаются и те способы, которых нет в замерах времени: компаратор
/// без sealed, лямбда при вызове, Array.Sort и List.Sort. Все они отвечают
/// на возражения, а по времени повторяют уже измеренное.
/// </summary>
public static class Allocations
{
    private const int WarmupRuns = 500;
    private const int Runs = 2_000;

    private static readonly int[] Lengths = [16, 256, 4_096];

    public static void Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine();
        Console.WriteLine($"{"Способ",-40}{"16",10}{"256",10}{"4096",10}   байт на вызов");

        Ints("Copy_Only", Subjects.CopyInts);
        Ints("Sort_Default", Subjects.SortIntsDefault);
        
        Ints("Sort_ComparerDefault", Subjects.SortIntsByComparerDefault);
        Ints("Sort_CachedComparison", Subjects.SortIntsByCachedComparison);
        Ints("Sort_InlineComparison", Subjects.SortIntsByInlineComparison);
        Ints("Sort_ClassComparer", Subjects.SortIntsByClassComparer);
        
        Ints("Sort_UnsealedComparer", Subjects.SortIntsByUnsealedComparer);
        Ints("Sort_StructComparer", Subjects.SortIntsByStructComparer);
        Ints("Sort_BoxedStructComparer", Subjects.SortIntsByBoxedStructComparer);
        Ints("ArraySort_ClassComparer", Subjects.SortIntsByArraySort);
        
        ListRow("ListSort_ClassComparer");

        Items("Item Sort_CachedComparison", Subjects.SortItemsByCachedComparison);
        Items("Item Sort_ClassComparer", Subjects.SortItemsByClassComparer);
        Items("Item Sort_StructComparer", Subjects.SortItemsByStructComparer);

        Search("Search_Comparable", Subjects.SearchByComparable);
        Search("Search_ClassComparer", Subjects.SearchByClassComparer);
        Search("Search_StructComparer", Subjects.SearchByStructComparer);
        Search("Search_BoxedStructComparer", Subjects.SearchByBoxedStructComparer);
    }

    private static void Ints(string name, Action<int[], int[]> sort)
    {
        Console.Write($"{name,-40}");

        foreach (int length in Lengths)
        {
            int[] source = Subjects.CreateInts(length);
            int[] work = new int[length];

            Console.Write($"{Measure(() => sort(work, source)),10:F0}");
        }

        Console.WriteLine();
    }

    private static void Items(string name, Action<Item[], Item[]> sort)
    {
        Console.Write($"{name,-40}");

        foreach (int length in Lengths)
        {
            Item[] source = Subjects.CreateItems(length);
            Item[] work = new Item[length];

            Console.Write($"{Measure(() => sort(work, source)),10:F0}");
        }

        Console.WriteLine();
    }

    private static void Search(string name, Func<int[], int, int> search)
    {
        Console.Write($"{name,-40}");

        foreach (int length in Lengths)
        {
            int[] sorted = Subjects.CreateInts(length);
            Array.Sort(sorted);

            int value = sorted[length / 2];
            Console.Write($"{Measure(() => search(sorted, value)),10:F0}");
        }

        Console.WriteLine();
    }

    private static void ListRow(string name)
    {
        Console.Write($"{name,-40}");

        foreach (int length in Lengths)
        {
            int[] source = Subjects.CreateInts(length);
            List<int> work = new(Subjects.CreateInts(length));

            Console.Write($"{Measure(() => Subjects.SortIntsByListSort(work, source)),10:F0}");
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Прогрев нужен, чтобы в счёт не попала память, которую рантайм запрашивает
    /// один раз при первом вызове.
    /// </summary>
    private static double Measure(Action action)
    {
        for (int i = 0; i < WarmupRuns; i++)
        {
            action();
        }

        long before = GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < Runs; i++)
        {
            action();
        }

        long after = GC.GetAllocatedBytesForCurrentThread();

        return (after - before) / (double)Runs;
    }
}
