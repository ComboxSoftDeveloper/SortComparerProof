using System.Runtime.CompilerServices;

using SortComparerProof.Comparers;

namespace SortComparerProof;

/// <summary>
/// Все измеряемые методы. Перед сортировкой массив восстанавливается из
/// эталонного, иначе второй замер получил бы на вход уже отсортированные
/// данные. Копирование одинаковое у всех способов, а сколько занимает оно
/// само, показывает CopyInts.
/// Двоичный поиск массив не меняет, поэтому копирования там нет.
/// </summary>
public static class Subjects
{
    /// <summary>
    /// Кешированный делегат сравнения. Так делают, когда замечают лишний
    /// расход памяти: делегат создаётся один раз, а не на каждом вызове.
    /// </summary>
    public static readonly Comparison<int> IntComparison = static (x, y) => x.CompareTo(y);

    public static readonly Comparison<Item> ItemComparison = static (x, y) => x.Key.CompareTo(y.Key);

    /// <summary>
    /// Структура, заранее записанная в переменную типа интерфейса. Приведение
    /// к интерфейсу делается один раз здесь, а не на каждом вызове.
    /// </summary>
    public static readonly IComparer<int> BoxedStructComparer = default(IntStructComparer);

    /// <summary>
    /// Значение элемента по его номеру. Порядок заведомо не отсортирован
    /// и повторяется от прогона к прогону.
    /// </summary>
    public static int Value(int index) => (int)((uint)index * 2654435761u % 1_000_003u);

    public static int[] CreateInts(int count)
    {
        int[] items = new int[count];
        for (int i = 0; i < count; i++)
        {
            items[i] = Value(i);
        }

        return items;
    }

    public static Item[] CreateItems(int count)
    {
        Item[] items = new Item[count];
        for (int i = 0; i < count; i++)
        {
            items[i] = new Item(Value(i));
        }

        return items;
    }

    // Сортировка целых чисел. int реализует IComparable, поэтому рантайм
    // берёт для него отдельный вспомогательный класс сортировки.

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void CopyInts(int[] work, int[] source) => Array.Copy(source, work, work.Length);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsDefault(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByComparerDefault(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(Comparer<int>.Default);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByCachedComparison(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(IntComparison);
    }

    /// <summary>
    /// Лямбда написана при вызове и ничего не захватывает. Отвечает
    /// на возражение "делегат создаётся из-за лямбды".
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByInlineComparison(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(static (x, y) => x.CompareTo(y));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByClassComparer(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(IntClassComparer.Instance);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByUnsealedComparer(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(IntUnsealedComparer.Instance);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByStructComparer(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(default(IntStructComparer));
    }

    /// <summary>
    /// Та же структура, но заранее приведённая к интерфейсу. Разница
    /// с предыдущим методом показывает, сколько уходит на приведение
    /// при вызове.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByBoxedStructComparer(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(BoxedStructComparer);
    }

    /// <summary>
    /// Тот же компаратор, но через Array.Sort. Отвечает на возражение
    /// "дело в Span".
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByArraySort(int[] work, int[] source)
    {
        Array.Copy(source, work, work.Length);
        Array.Sort(work, IntClassComparer.Instance);
    }

    /// <summary>
    /// Тот же компаратор, но через List.Sort. Отвечает на то же возражение
    /// с другой стороны.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortIntsByListSort(List<int> work, int[] source)
    {
        for (int i = 0; i < source.Length; i++)
        {
            work[i] = source[i];
        }

        work.Sort(IntClassComparer.Instance);
    }

    // Сортировка элементов без IComparable.

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortItemsByCachedComparison(Item[] work, Item[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(ItemComparison);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortItemsByClassComparer(Item[] work, Item[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(ItemClassComparer.Instance);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void SortItemsByStructComparer(Item[] work, Item[] source)
    {
        Array.Copy(source, work, work.Length);
        work.AsSpan().Sort(default(ItemStructComparer));
    }

    // Двоичный поиск. У него такая же сигнатура с обобщённым параметром,
    // что и у сортировки.

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int SearchByComparable(int[] sorted, int value) => sorted.AsSpan().BinarySearch(value);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int SearchByClassComparer(int[] sorted, int value) => sorted.AsSpan().BinarySearch(value, IntClassComparer.Instance);

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int SearchByStructComparer(int[] sorted, int value) => sorted.AsSpan().BinarySearch(value, default(IntStructComparer));

    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int SearchByBoxedStructComparer(int[] sorted, int value) => sorted.AsSpan().BinarySearch(value, BoxedStructComparer);

    /// <summary>
    /// Проверка, что массив отсортирован по возрастанию.
    /// </summary>
    public static bool IsSorted(int[] items)
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (items[i - 1] > items[i])
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsSorted(Item[] items)
    {
        for (int i = 1; i < items.Length; i++)
        {
            if (items[i - 1].Key > items[i].Key)
            {
                return false;
            }
        }

        return true;
    }
}
