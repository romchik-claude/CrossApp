using Core.Domain;

namespace Core.Abstractions;

// Потоковий контракт: замовлення віддаються по одному, без проміжного списку.
public interface IOrderStreamImporter
{
    IAsyncEnumerable<Order> StreamAsync(string path, CancellationToken ct = default);
}
