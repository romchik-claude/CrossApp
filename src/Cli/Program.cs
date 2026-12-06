using System.Text;
using Cli;
using Core;
using Core.Domain;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

return args switch
{
    [] or ["--file"] or ["--cache"] or ["--file", "--cache"] or ["--cache", "--file"]
        => RunStore(args),
    ["events"] => EventsDemo.Run(),
    ["sinks"]  => SinksDemo.Run(),
    ["domain"] => DomainDemo.Run(),
    ["env"]    => EnvironmentDemo.Run(),
    ["import", var file] => await ImportCommandAsync(file),
    ["stream", var sfile] => await StreamCommandAsync(sfile),
    _ when args.Any(a => a.StartsWith("report-", StringComparison.Ordinal))
        => ReportsDemo.Run(args.First(a => a.StartsWith("report-", StringComparison.Ordinal))),
    [var path] => ImportDemo.Run(path),
    _          => Usage()
};

static async Task<int> ImportCommandAsync(string path)
{
    using var cts = new CancellationTokenSource();
    ConsoleCancelEventHandler onCancel = (_, e) => { e.Cancel = true; cts.Cancel(); };
    Console.CancelKeyPress += onCancel;
    try
    {
        // Для демонстрації таймауту: cts.CancelAfter(TimeSpan.FromSeconds(2));
        var service = new OrderService(new InMemoryOrderStore());
        int added = await service.ImportAsync(new JsonOrderImporter(), path, cts.Token, new ConsolePercent());
        Console.WriteLine($"Імпортовано замовлень: {added}");
        return 0;
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Імпорт скасовано.");
        return 2;
    }
    catch (DomainException ex)
    {
        Console.WriteLine($"Дані відхилено: {ex.Message}");
        return 1;
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine($"Файл не знайдено: {Path.GetFullPath(path)}");
        return 1;
    }
    finally
    {
        Console.CancelKeyPress -= onCancel;
    }
}

static int RunStore(string[] args)
{
    StoreFactory.Options opts = StoreFactory.Create(args);
    var service = new OrderService(opts.Store);

    Console.WriteLine($"Сховище: {opts.Label}");

    Order created = service.CreateOrder("C-003");
    service.AddLine(created.Id, "P-006", "Йогурт полуничний 250г", 32.50m, 2);
    service.AddLine(created.Id, "P-007", "Вода мінеральна 1.5л", 18.00m, 4);
    service.Confirm(created.Id);

    Console.WriteLine("Усі замовлення:");
    foreach (Order o in service.All())
        Console.WriteLine($"  {o}");

    Console.WriteLine($"Знайдено за id (нижній регістр): {service.Find(created.Id.ToLowerInvariant())}");

    Console.WriteLine();
    Console.WriteLine("=== Пошук за умовою ===");
    PrintFound("клієнт C-001", service.Find(o => o.CustomerId == "C-001"));
    PrintFound("підтверджені", service.Find(o => o.IsConfirmed));
    PrintFound("сума понад 150 грн", service.Find(o => o.Total > 150m));

    Console.WriteLine();
    Console.WriteLine("=== Сценарій відмов ===");
    TryDo("дубль id", () => service.Register(created));
    TryDo("підтвердити неіснуючий id", () => service.Confirm("NO-SUCH"));
    TryDo("додати рядок до підтвердженого", () => service.AddLine(created.Id, "P-008", "Хліб", 22m, 1));
    return 0;
}

static void PrintFound(string title, IReadOnlyList<Order> found)
{
    Console.WriteLine($"{title}: знайдено {found.Count}");
    foreach (Order o in found)
        Console.WriteLine($"  {o}");
}

static void TryDo(string title, Action action)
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

static int Usage()
{
    Console.WriteLine("Використання: Cli [--file] [--cache] | events | sinks | domain | env | import <файл.json> | report-* | <файл>");
    return 1;
}

static async Task<int> StreamCommandAsync(string path)
{
    using var cts = new CancellationTokenSource();
    try
    {
        var service = new OrderService(new InMemoryOrderStore());
        int added = await service.ImportStreamAsync(new JsonOrderStreamImporter(), path, cts.Token);
        Console.WriteLine($"Потоково імпортовано замовлень: {added}");
        return 0;
    }
    catch (DomainException ex)
    {
        Console.WriteLine($"Дані відхилено: {ex.Message}");
        return 1;
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine($"Файл не знайдено: {Path.GetFullPath(path)}");
        return 1;
    }
}
