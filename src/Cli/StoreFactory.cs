using Core;
using Core.Abstractions;
using Core.Storage;

namespace Cli;

// Фабрика сховищ: єдине місце, де вибирається реалізація за аргументами (composition root).
internal static class StoreFactory
{
    public sealed record Options(IOrderStore Store, bool Cached, string Label);

    public static Options Create(string[] args) =>
        Create(args, Path.Combine(AppContext.BaseDirectory, "data", "orders.json"));

    public static Options Create(string[] args, string dataPath)
    {
        bool useFile = args.Contains("--file");
        bool useCache = args.Contains("--cache");

        IOrderStore store = useFile
            ? new FileOrderStore(dataPath)
            : new InMemoryOrderStore(SampleData.Orders());

        string label = store.GetType().Name;
        if (useCache)
        {
            var cache = new CachingOrderStore(store);
            label = $"{cache.GetType().Name} (внутрішнє: {label})";
            store = cache;
        }

        return new Options(store, useCache, label);
    }
}
