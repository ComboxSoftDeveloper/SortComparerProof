namespace SortComparerProof.Comparers;

/// <summary>
/// Тот же компаратор-структура, но для элемента без IComparable.
/// </summary>
public readonly struct ItemStructComparer : IComparer<Item>
{
    public int Compare(Item? x, Item? y) => x!.Key.CompareTo(y!.Key);
}
