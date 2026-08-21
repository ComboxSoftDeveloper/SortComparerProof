namespace SortComparerProof.Comparers;

/// <summary>
/// Компаратор-структура. Ради него перегрузку с обобщённым TComparer
/// и добавляли: такая структура не попадает в кучу, а её Compare
/// компилятор может подставить в код сортировки.
/// </summary>
public readonly struct IntStructComparer : IComparer<int>
{
    public int Compare(int x, int y) => x.CompareTo(y);
}
