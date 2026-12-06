using Core.Domain;

namespace Cli;

internal static class DeferredDemo
{
    public static void Run(IReadOnlyList<Order> items)
    {
        var source = items.ToList();                          // локальний список
        var query = source.Where(o => o.Total > 150m);        // запит побудовано, ще не виконано
        Console.WriteLine($"Замовлень понад 150 грн до змін: {query.Count()}");

        Order extra = Order.Create("ORD-TMP1", "C-099");
        extra.AddLine("P-099", "Тестовий товар", 200m, 1);
        source.Add(extra);                                    // змінюємо джерело
        Console.WriteLine($"Замовлень понад 150 грн після змін: {query.Count()}");

        var snapshot = query.ToList();                        // фіксуємо результат
        source.Clear();
        Console.WriteLine($"У знімку лишилось: {snapshot.Count}");
    }
}
