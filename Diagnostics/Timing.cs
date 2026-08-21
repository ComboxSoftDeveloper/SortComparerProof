using System.Diagnostics;
using System.Runtime;

using SortComparerProof.Comparers;

namespace SortComparerProof.Diagnostics;

/// <summary>
/// Тот же замер на Stopwatch. Нужен, чтобы главные числа стояли на двух
/// независимых счётчиках, и чтобы снять их в режимах, задаваемых
/// переменными среды.
/// Каждый способ меряется тремя проходами, печатается лучший из них
/// и разброс между ними: на больших массивах один проход занимает
/// миллисекунды, и случайная помеха видна сразу.
/// </summary>
public static class Timing
{
    private const int WarmupRuns = 2_000;
    private const int Passes = 3;
    private const int BudgetMilliseconds = 250;
    private const int MinimumRuns = 200;

    private static readonly int[] Lengths = [16, 256, 4_096];

    public static void Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine($"Серверный сборщик: {GCSettings.IsServerGC}");
        Console.WriteLine();
        Console.WriteLine($"{"Способ",-40}{"16",14}{"256",14}{"4096",14}   наносекунд, лучший из 3");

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

        Items("Item Sort_CachedComparison", Subjects.SortItemsByCachedComparison);
        Items("Item Sort_ClassComparer", Subjects.SortItemsByClassComparer);
        Items("Item Sort_StructComparer", Subjects.SortItemsByStructComparer);

        Search("Search_Comparable", Subjects.SearchByComparable);
        Search("Search_ClassComparer", Subjects.SearchByClassComparer);
        Search("Search_StructComparer", Subjects.SearchByStructComparer);
        Search("Search_BoxedStructComparer", Subjects.SearchByBoxedStructComparer);

        Console.WriteLine();
        Console.WriteLine("В скобках - насколько худший проход отличается от лучшего.");
    }

    private static void Ints(string name, Action<int[], int[]> sort)
    {
        Console.Write($"{name,-40}");

        foreach (int length in Lengths)
        {
            int[] source = Subjects.CreateInts(length);
            int[] work = new int[length];

            Write(() => sort(work, source));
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

            Write(() => sort(work, source));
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

            Write(() => search(sorted, value));
        }

        Console.WriteLine();
    }

    private static void Write(Action action)
    {
        double best = double.MaxValue;
        double worst = 0;

        for (int pass = 0; pass < Passes; pass++)
        {
            double result = Measure(action);

            best = Math.Min(best, result);
            worst = Math.Max(worst, result);
        }

        double spread = best == 0 ? 0 : (worst - best) / best * 100;

        Console.Write($"{$"{best:F1} ({spread:F0}%)",14}");
    }

    /// <summary>
    /// Прогрев, затем повторы, пока не выйдет бюджет. Между самым маленьким
    /// и самым большим массивом разница в три порядка, поэтому число
    /// повторов не фиксируется, но задан минимум.
    /// </summary>
    private static double Measure(Action action)
    {
        for (int i = 0; i < WarmupRuns; i++)
        {
            action();
        }

        Stopwatch stopwatch = Stopwatch.StartNew();

        long runs = 0;
        while (runs < MinimumRuns || stopwatch.ElapsedMilliseconds < BudgetMilliseconds)
        {
            action();
            runs++;
        }

        stopwatch.Stop();

        return stopwatch.Elapsed.TotalMilliseconds * 1_000_000 / runs;
    }
}
