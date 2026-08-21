namespace SortComparerProof.Comparers;

/// <summary>
/// Тот же компаратор-класс, но для элемента без IComparable.
/// </summary>
public sealed class ItemClassComparer : IComparer<Item>
{
    public static readonly ItemClassComparer Instance = new();

    private ItemClassComparer()
    {
    }

    public int Compare(Item? x, Item? y) => x!.Key.CompareTo(y!.Key);
}
