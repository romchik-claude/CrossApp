namespace Core.Configuration;

// Налаштування застосунку. Значення за замовчуванням діють, якщо ключ не заданий.
public sealed class AppOptions
{
    public string EnvironmentName { get; init; } = "Development";
    public StorageOptions Storage { get; init; } = new();
    public OrdersOptions Orders { get; init; } = new();
    public LoggingOptions Logging { get; init; } = new();
}

public sealed class StorageOptions
{
    public string DataPath { get; init; } = "data";
    public string FileName { get; init; } = "orders.json";

    // Повний шлях до файлу. Відносний DataPath рахується від baseDir, а не від поточної папки.
    // Каталог тут не створюється: це робить сховище під час запису.
    public string ResolveFullPath(string baseDir)
    {
        string root = Path.IsPathRooted(DataPath) ? DataPath : Path.Combine(baseDir, DataPath);
        return Path.GetFullPath(Path.Combine(root, FileName));
    }
}

public sealed class OrdersOptions
{
    public string Currency { get; init; } = "UAH";
}

public sealed class LoggingOptions
{
    public string MinimumLevel { get; init; } = "Information";
}
