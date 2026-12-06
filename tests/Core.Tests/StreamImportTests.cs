using Core.Domain;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class StreamImportTests
{
    [Fact]
    public async Task StreamAsync_ReturnsAllOrders()
    {
        string path = Path.Combine(Path.GetTempPath(), $"stream-{Guid.NewGuid():N}.json");
        try
        {
            await File.WriteAllTextAsync(path,
                "[{\"Id\":\"S-1\",\"CustomerId\":\"C-1\",\"IsConfirmed\":false,\"Lines\":[]}," +
                "{\"Id\":\"S-2\",\"CustomerId\":\"C-2\",\"IsConfirmed\":false,\"Lines\":[]}]");

            var importer = new JsonOrderStreamImporter();
            var ids = new List<string>();
            await foreach (Order o in importer.StreamAsync(path))
                ids.Add(o.Id);

            Assert.Equal(new[] { "S-1", "S-2" }, ids);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public async Task StreamAsync_WhenCancelled_Throws()
    {
        string path = Path.Combine(Path.GetTempPath(), $"stream-{Guid.NewGuid():N}.json");
        try
        {
            await File.WriteAllTextAsync(path,
                "[{\"Id\":\"S-1\",\"CustomerId\":\"C-1\",\"IsConfirmed\":false,\"Lines\":[]}]");
            using var cts = new CancellationTokenSource();
            await cts.CancelAsync();

            var importer = new JsonOrderStreamImporter();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            {
                await foreach (Order _ in importer.StreamAsync(path, cts.Token)) { }
            });
        }
        finally
        {
            File.Delete(path);
        }
    }
}
