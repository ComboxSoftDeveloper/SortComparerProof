namespace SortComparerProof.Comparers;

/// <summary>
/// Тот же компаратор, но без модификатора sealed. Отвечает на возражение
/// "рантайм не подставляет вызов, потому что тип не sealed".
/// </summary>
public class IntUnsealedComparer : IComparer<int>
{
    public static readonly IntUnsealedComparer Instance = new();

    protected IntUnsealedComparer()
    {
    }

    public int Compare(int x, int y) => x.CompareTo(y);
}
