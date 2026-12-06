using Core.Abstractions;
using Core.Domain;
using Core.Events;

namespace Core.Services;

public sealed class OrderService(IOrderStore store, INotificationSink? sink = null)
{
    private readonly IOrderStore _store = store ?? throw new ArgumentNullException(nameof(store));
    private readonly INotificationSink? _sink = sink;

    // Подія: сповіщає підписників після успішної зміни стану.
    public event EventHandler<OrderChangedEventArgs>? Changed;

    private void OnChanged(Order order, OrderChangeKind kind)
    {
        var args = new OrderChangedEventArgs(order.Id, kind, order.Lines.Count, order.Total);
        Changed?.Invoke(this, args);
        _sink?.Notify(args);
    }

    public Order CreateOrder(string customerId)
    {
        var order = Order.Create(Guid.NewGuid().ToString("N")[..8], customerId);
        _store.Add(order);
        OnChanged(order, OrderChangeKind.OrderCreated);
        return order;
    }

    public void Register(Order order)
    {
        _store.Add(order);
        OnChanged(order, OrderChangeKind.OrderCreated);
    }

    public void AddLine(string orderId, string productId, string name, decimal price, int quantity)
    {
        Order order = Get(orderId);
        order.AddLine(productId, name, price, quantity);
        _store.Update(order);
        OnChanged(order, OrderChangeKind.LineAdded);
    }

    public void Confirm(string orderId)
    {
        Order order = Get(orderId);
        order.Confirm();
        _store.Update(order);
        OnChanged(order, OrderChangeKind.OrderConfirmed);
    }

    // Імпорт з відсотками: progress отримує 0..100 після кожного замовлення.
    public async Task<int> ImportAsync(IOrderImporter importer, string path,
        CancellationToken ct = default, IProgress<int>? progress = null)
    {
        ArgumentNullException.ThrowIfNull(importer);
        ct.ThrowIfCancellationRequested();

        IReadOnlyList<Order> items = await importer.LoadAsync(path, ct);
        int added = 0;
        for (int i = 0; i < items.Count; i++)
        {
            ct.ThrowIfCancellationRequested();
            Order item = items[i];
            if (_store.GetById(item.Id) is null)
            {
                _store.Add(item);
                OnChanged(item, OrderChangeKind.OrderCreated);
                added++;
            }
            progress?.Report((i + 1) * 100 / items.Count);
        }
        return added;
    }

    public async Task<int> ImportStreamAsync(IOrderStreamImporter importer, string path,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(importer);
        ct.ThrowIfCancellationRequested();

        int added = 0;
        await foreach (Order item in importer.StreamAsync(path).WithCancellation(ct))
        {
            if (_store.GetById(item.Id) is not null)
                continue;
            _store.Add(item);
            OnChanged(item, OrderChangeKind.OrderCreated);
            added++;
        }
        return added;
    }

    public IReadOnlyList<Order> All() => _store.List();

    public Order? Find(string id) => _store.GetById(id);

    public IReadOnlyList<Order> Find(Func<Order, bool> predicate) => _store.Find(predicate);

    private Order Get(string orderId) =>
        _store.GetById(orderId) ?? throw new InvalidOperationException($"Немає замовлення з id={orderId}.");
}
