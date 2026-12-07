using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class ServiceImportTests
{
    private const string Json =
        "[{\"Id\":\"S-1\",\"CustomerId\":\"C-1\",\"IsConfirmed\":false,\"Lines\":[]}," +
        "{\"Id\":\"S-2\",\"CustomerId\":\"C-2\",\"IsConfirmed\":false,\"Lines\":[]}]";

    private static string WriteTemp(string content)
    {
        string path = Path.Combine(Path.GetTempPath(), $"svc-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, content);
        return path;
    }

    // Потоковий імпорт додає обидва замовлення, повторний запуск нічого не додає (ідемпотентність).
    [Fact]
    public async Task ImportStreamAsync_AddsOrders_AndIsIdempotent()
    {
        string path = WriteTemp(Json);
        try
        {
            var service = new OrderService(new InMemoryOrderStore());
            int first = await service.ImportStreamAsync(new JsonOrderStreamImporter(), path);
            int second = await service.ImportStreamAsync(new JsonOrderStreamImporter(), path);

            Assert.Equal(2, first);
            Assert.Equal(0, second);
        }
        finally
        {
            File.Delete(path);
        }
    }

    // Звичайний імпорт піднімає подію для кожного доданого замовлення.
    [Fact]
    public async Task ImportAsync_RaisesChangedForEachAddedOrder()
    {
        string path = WriteTemp(Json);
        try
        {
            var service = new OrderService(new InMemoryOrderStore());
            int events = 0;
            service.Changed += (_, _) => events++;

            int added = await service.ImportAsync(new JsonOrderImporter(), path);

            Assert.Equal(2, added);
            Assert.Equal(2, events);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
