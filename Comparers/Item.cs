namespace SortComparerProof.Comparers;

/// <summary>
/// Элемент, который не реализует IComparable. Пара к int: для типов
/// с IComparable рантайм берёт один вспомогательный класс сортировки,
/// для остальных - другой, и замер проходит по обоим.
/// </summary>
public sealed class Item(int key)
{
    public int Key { get; } = key;
}
