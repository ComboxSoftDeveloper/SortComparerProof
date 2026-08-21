namespace SortComparerProof.Comparers;

/// <summary>
/// Компаратор-класс, заведённый один раз на всю программу. Так его и пишут,
/// когда хотят обойтись без лишнего расхода памяти: экземпляр статический,
/// на каждый вызов сортировки передаётся один и тот же.
/// Тип объявлен с модификатором sealed, а влияет ли это на результат,
/// проверяет пара IntUnsealedComparer.
/// </summary>
public sealed class IntClassComparer : IComparer<int>
{
    public static readonly IntClassComparer Instance = new();

    private IntClassComparer()
    {
    }

    public int Compare(int x, int y) => x.CompareTo(y);
}
