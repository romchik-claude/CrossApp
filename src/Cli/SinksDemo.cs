using Core.Services;
using Core.Storage;

namespace Cli;

internal static class SinksDemo
{
    public static int Run()
    {
        // Composition root: sink передається сервісу через конструктор.
        string logPath = Path.Combine(AppContext.BaseDirectory, "logs", "sinks.log");
        var sink = new CompositeSink(new ConsoleSink(), new FileSink(logPath));
        var service = new OrderService(new InMemoryOrderStore(), sink);

        Console.WriteLine("=== Підписники через конструктор ===");
        var order = service.CreateOrder("C-020");
        service.AddLine(order.Id, "P-001", "Яблука Голден 1кг", 45.50m, 2);
        service.Confirm(order.Id);
        Console.WriteLine($"Файл журналу: {logPath}");
        return 0;
    }
}
