using Core;
using Core.Abstractions;
using Core.Storage;

namespace Cli;

// Фабрика сховищ: єдине місце, де вибирається реалізація за аргументами.
// Живе в Cli, бо знає про конкретні класи і шляхи до файлів (composition root).
internal static class StoreFactory
{
    public sealed record Options(IOrderStore Store, bool Cached, string Label);

    public static Options Create(string[] args)
    {
        bool useFile = args.Contains("--file");
        bool useCache = args.Contains("--cache");

        string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "orders.json");
        IOrderStore store = useFile
            ? new FileOrderStore(dataPath)
            : new InMemoryOrderStore(SampleData.Orders());

        string label = store.GetType().Name;
        if (useCache)
        {
            store = new CachingOrderStore(store);
            label = $"{store.GetType().Name} (внутрішнє: {label.Replace("Caching", "")})";
        }

        return new Options(store, useCache, label);
    }
}
