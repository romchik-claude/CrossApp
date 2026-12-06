using Core.Domain;
using Core.Events;
using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class OrderServiceTests
{
    // Тест 1: інваріант. Відмова не змінює стан замовлення.
    [Fact]
    public void AddLine_WithNegativeQuantity_Throws_AndKeepsState()
    {
        var service = new OrderService(new InMemoryOrderStore());
        Order order = service.CreateOrder("C-1");

        Assert.Throws<ArgumentException>(() => service.AddLine(order.Id, "P-1", "Товар", 10m, -5));
        Assert.Empty(service.Find(order.Id)!.Lines);
    }

    // Тест 2: подія піднімається рівно один раз.
    [Fact]
    public void CreateOrder_RaisesChangedExactlyOnce()
    {
        var service = new OrderService(new InMemoryOrderStore());
        var events = new List<OrderChangedEventArgs>();
        service.Changed += (_, e) => events.Add(e);

        service.CreateOrder("C-1");

        Assert.Single(events);
        Assert.Equal(OrderChangeKind.OrderCreated, events[0].Kind);
    }
}
