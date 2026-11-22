using Core.Domain;
using Core.Events;
using Core.Services;

namespace Cli;

internal static class EventsDemo
{
    public static int Run()
    {
        // Сховище в пам'яті. Вибір реалізації тільки у StoreFactory.
        StoreFactory.Options opts = StoreFactory.Create([]);
        var service = new OrderService(opts.Store);

        // Крок 3. Перший підписник: консоль і файл журналу.
        string logPath = Path.Combine(AppContext.BaseDirectory, "logs", "app.log");
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        void OnOrderChanged(object? sender, OrderChangedEventArgs e)
        {
            string line = $"{e.At:HH:mm:ss} {e.Kind,-14} {e.OrderId} рядків={e.LinesCount} сума={e.Total:F2}";
            Console.WriteLine(line);
            File.AppendAllText(logPath, line + Environment.NewLine);
        }
        service.Changed += OnOrderChanged;

        // Крок 4. Другий підписник: лямбда, яка замикає локальну змінну changes.
        int changes = 0;
        service.Changed += (_, _) => changes++;

        // Крок 5. Зміни з двома підписниками.
        Console.WriteLine("=== Крок 5: зміни з двома підписниками ===");
        Order order = service.CreateOrder("C-010");
        service.AddLine(order.Id, "P-001", "Яблука Голден 1кг", 45.50m, 3);
        service.AddLine(order.Id, "P-002", "Молоко 2.5% 1л", 28.90m, 2);
        service.Confirm(order.Id);
        Console.WriteLine($"Подій отримано: {changes}");

        // Крок 5. Відписка: журнал мовчить, лічильник рахує далі.
        Console.WriteLine();
        Console.WriteLine("=== Крок 5: після відписки журнал мовчить ===");
        service.Changed -= OnOrderChanged;
        Order draft = service.CreateOrder("C-011");
        service.AddLine(draft.Id, "P-003", "Хліб", 22m, 1);
        Console.WriteLine($"Подій отримано: {changes}");

        // Крок 6. Відмови: подій НЕ має бути.
        Console.WriteLine();
        Console.WriteLine("=== Крок 6: відмови ===");
        int before = changes;
        TryDo("від'ємна кількість", () => service.AddLine(draft.Id, "P-004", "Масло", 89.99m, -1));
        TryDo("неіснуючий номер", () => service.Confirm("NO-SUCH"));
        Console.WriteLine($"Подій після відмов: {changes - before} (очікуємо 0)");

        // Крок 7. Делегат Func у змінній, передаємо в метод пошуку.
        Console.WriteLine();
        Console.WriteLine("=== Крок 7: делегат Func ===");
        Func<Order, bool> bigOrders = o => o.Total >= 100m;
        IReadOnlyList<Order> found = service.Find(bigOrders);
        Console.WriteLine($"Замовлень від 100 грн: {found.Count}");
        foreach (Order o in found)
            Console.WriteLine($"  {o}");

        return 0;
    }

    private static void TryDo(string title, Action action)
    {
        try
        {
            action();
            Console.WriteLine($" {title}: виняток НЕ спрацював, інваріант відсутній!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" {title}: {ex.GetType().Name}, {ex.Message}");
        }
    }
}
