using System.Text;
using Cli;
using Core;
using Core.Abstractions;
using Core.Domain;
using Core.Services;
using Core.Storage;

Console.OutputEncoding = Encoding.UTF8;

return args switch
{
    []         => RunStore(useFile: false), // лаба 5: пам'ять (за замовчуванням)
    ["--file"] => RunStore(useFile: true),  // лаба 5: файл data/orders.json
    ["domain"] => DomainDemo.Run(),         // лаба 4
    ["env"]    => EnvironmentDemo.Run(),    // лаба 2
    [var path] => ImportDemo.Run(path),     // лаба 3
    _          => Usage()
};

static int RunStore(bool useFile)
{
    // Composition root: єдине місце, де створюються конкретні класи.
    string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "orders.json");
    IOrderStore store = useFile
        ? new FileOrderStore(dataPath)
        : new InMemoryOrderStore(SampleData.Orders());
    var service = new OrderService(store);

    Console.WriteLine($"Сховище: {store.GetType().Name}");

    Order created = service.CreateOrder("C-003");
    service.AddLine(created.Id, "P-006", "Йогурт полуничний 250г", 32.50m, 2);
    service.AddLine(created.Id, "P-007", "Вода мінеральна 1.5л", 18.00m, 4);
    service.Confirm(created.Id);

    Console.WriteLine("Усі замовлення:");
    foreach (Order o in service.All())
        Console.WriteLine($"  {o}");

    Console.WriteLine($"Знайдено за id (нижній регістр): {service.Find(created.Id.ToLowerInvariant())}");

    Console.WriteLine();
    Console.WriteLine("=== Сценарій відмов ===");
    TryDo("дубль id", () => service.Register(created));
    TryDo("підтвердити неіснуючий id", () => service.Confirm("NO-SUCH"));
    TryDo("додати рядок до підтвердженого", () => service.AddLine(created.Id, "P-008", "Хліб", 22m, 1));
    return 0;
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
    Console.WriteLine("Використання: Cli [--file | domain | env | <файл.csv | файл.json | mixed.csv>]");
    return 1;
}
