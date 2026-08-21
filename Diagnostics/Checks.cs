using SortComparerProof.Comparers;

namespace SortComparerProof.Diagnostics;

/// <summary>
/// Сверка: все способы обязаны вернуть один и тот же порядок, а все способы
/// поиска - один и тот же номер. Останавливает прогон при расхождении,
/// иначе замер сравнивал бы методы, которые делают разную работу.
/// </summary>
public static class Checks
{
    private static readonly int[] Lengths = [16, 256, 4_096];

    public static bool Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine();
        Console.WriteLine($"{"Способ",-40}{"Элементов",10}{"Отсортирован",14}{"Совпал с эталоном",20}");

        bool passed = true;

        foreach (int length in Lengths)
        {
            int[] source = Subjects.CreateInts(length);

            int[] expected = new int[length];
            Subjects.SortIntsDefault(expected, source);

            passed &= Ints("Sort_Default", length, source, expected, Subjects.SortIntsDefault);
            
            passed &= Ints("Sort_ComparerDefault", length, source, expected, Subjects.SortIntsByComparerDefault);
            passed &= Ints("Sort_CachedComparison", length, source, expected, Subjects.SortIntsByCachedComparison);
            passed &= Ints("Sort_InlineComparison", length, source, expected, Subjects.SortIntsByInlineComparison);
            passed &= Ints("Sort_ClassComparer", length, source, expected, Subjects.SortIntsByClassComparer);
            
            passed &= Ints("Sort_UnsealedComparer", length, source, expected, Subjects.SortIntsByUnsealedComparer);
            passed &= Ints("Sort_StructComparer", length, source, expected, Subjects.SortIntsByStructComparer);
            passed &= Ints("Sort_BoxedStructComparer", length, source, expected, Subjects.SortIntsByBoxedStructComparer);
            passed &= Ints("ArraySort_ClassComparer", length, source, expected, Subjects.SortIntsByArraySort);

            List<int> list = new(Subjects.CreateInts(length));
            Subjects.SortIntsByListSort(list, source);
            
            passed &= Row("ListSort_ClassComparer", length, Subjects.IsSorted([.. list]), list.SequenceEqual(expected));

            Item[] itemSource = Subjects.CreateItems(length);

            Item[] itemExpected = new Item[length];
            Subjects.SortItemsByCachedComparison(itemExpected, itemSource);

            passed &= Items("Item Sort_CachedComparison", length, itemSource, itemExpected, Subjects.SortItemsByCachedComparison);
            
            passed &= Items("Item Sort_ClassComparer", length, itemSource, itemExpected, Subjects.SortItemsByClassComparer);
            passed &= Items("Item Sort_StructComparer", length, itemSource, itemExpected, Subjects.SortItemsByStructComparer);

            passed &= Searches(length);
        }

        Console.WriteLine();
        Console.WriteLine(passed ? "Сверка прошла." : "Сверка не прошла.");

        return passed;
    }

    private static bool Ints(string name, int length, int[] source, int[] expected, Action<int[], int[]> sort)
    {
        int[] work = new int[length];
        sort(work, source);

        return Row(name, length, Subjects.IsSorted(work), work.SequenceEqual(expected));
    }

    private static bool Items(string name, int length, Item[] source, Item[] expected, Action<Item[], Item[]> sort)
    {
        Item[] work = new Item[length];
        sort(work, source);

        bool same = true;
        for (int i = 0; i < length; i++)
        {
            if (work[i].Key != expected[i].Key)
            {
                same = false;
                break;
            }
        }

        return Row(name, length, Subjects.IsSorted(work), same);
    }

    /// <summary>
    /// Все четыре способа поиска ищут одно значение в одном массиве,
    /// поэтому обязаны вернуть один номер.
    /// </summary>
    private static bool Searches(int length)
    {
        int[] sorted = Subjects.CreateInts(length);
        Array.Sort(sorted);

        int value = sorted[length / 2];
        int expected = Subjects.SearchByComparable(sorted, value);

        bool passed = Row("Search_Comparable", length, expected >= 0, true);
        passed &= Row("Search_ClassComparer", length, true, Subjects.SearchByClassComparer(sorted, value) == expected);
        
        passed &= Row("Search_StructComparer", length, true, Subjects.SearchByStructComparer(sorted, value) == expected);
        passed &= Row("Search_BoxedStructComparer", length, true, Subjects.SearchByBoxedStructComparer(sorted, value) == expected);

        return passed;
    }

    private static bool Row(string name, int length, bool ordered, bool same)
    {
        Console.WriteLine($"{name,-40}{length,10}{(ordered ? "да" : "НЕТ"),14}{(same ? "да" : "НЕТ"),20}");
        return ordered && same;
    }
}
