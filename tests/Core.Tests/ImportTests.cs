using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class ImportTests
{
    // Тест 5: скасування до початку роботи.
    [Fact]
    public async Task ImportAsync_WhenAlreadyCancelled_Throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();
        var service = new OrderService(new InMemoryOrderStore());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ImportAsync(new JsonOrderImporter(), "any.json", cts.Token));
    }

    // Тест 6: поганий запис у файлі дає DomainException. Тимчасовий файл видаляється.
    [Fact]
    public async Task LoadAsync_WithBadRecord_ThrowsDomainException()
    {
        string path = Path.Combine(Path.GetTempPath(), $"bad-{Guid.NewGuid():N}.json");
        try
        {
            await File.WriteAllTextAsync(path,
                "[{\"Id\":\"\",\"CustomerId\":\"C-1\",\"IsConfirmed\":false,\"Lines\":[]}]");
            var importer = new JsonOrderImporter();

            await Assert.ThrowsAsync<DomainException>(() => importer.LoadAsync(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
