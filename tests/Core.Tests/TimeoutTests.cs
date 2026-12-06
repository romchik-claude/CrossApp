using System.Runtime.CompilerServices;
using Core.Abstractions;
using Core.Domain;
using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class TimeoutTests
{
    // Імпортер, який чекає скасування і нічого не віддає. Потрібен, щоб довести таймаут.
    private sealed class HangingImporter : IOrderStreamImporter
    {
        public async IAsyncEnumerable<Order> StreamAsync(string path,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.Delay(Timeout.Infinite, ct);
            yield break;
        }
    }

    [Fact]
    public async Task LinkedToken_TimeoutFires_UserTokenDoesNot()
    {
        using var userCts = new CancellationTokenSource();
        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(userCts.Token, timeoutCts.Token);
        var service = new OrderService(new InMemoryOrderStore());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.ImportStreamAsync(new HangingImporter(), "any.json", linked.Token));

        Assert.True(timeoutCts.IsCancellationRequested);
        Assert.False(userCts.IsCancellationRequested);
    }
}
