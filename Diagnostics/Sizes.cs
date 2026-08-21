using SortComparerProof.Comparers;

namespace SortComparerProof.Diagnostics;

/// <summary>
/// Сколько байт занимают объекты, из которых складывается число в отчёте
/// allocations. Отчёт нужен затем, чтобы разница объяснялась арифметикой,
/// а не догадкой: если байты на вызов сходятся с суммой делегата
/// и приведения к интерфейсу, гадать о причине не приходится.
/// Каждое число снимается тем же счётчиком рантайма, что и в allocations.
/// </summary>
public static class Sizes
{
    private const int WarmupRuns = 500;
    private const int Runs = 2_000;

    private static object? _sink;

    public static void Print()
    {
        Console.WriteLine($"Runtime: {Environment.Version}");
        Console.WriteLine();
        Console.WriteLine($"{"Что создаётся",-48}{"Байт",10}");

        Row("Делегат Comparison<int> от метода класса", static () => _sink = new Comparison<int>(IntClassComparer.Instance.Compare));
        
        Row("Делегат Comparison<int> от метода структуры", static () => _sink = new Comparison<int>(default(IntStructComparer).Compare));
        Row("Приведение IntStructComparer к интерфейсу", static () => _sink = default(IntStructComparer));
        
        Row("Делегат Comparison<Item> от метода класса", static () => _sink = new Comparison<Item>(ItemClassComparer.Instance.Compare!));
        Row("Приведение ItemStructComparer к интерфейсу", static () => _sink = default(ItemStructComparer));

        Console.WriteLine();
        Console.WriteLine($"Контрольная ссылка: {_sink is not null}");
    }

    private static void Row(string what, Action action)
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

        Console.WriteLine($"{what,-48}{(after - before) / (double)Runs,10:F0}");
    }
}
