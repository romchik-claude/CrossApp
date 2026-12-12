using Core.Dto;

namespace Core.Domain;

public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    public string Id { get; }
    public string CustomerId { get; }
    public DateTimeOffset CreatedAt { get; }
    public bool IsConfirmed { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
    public decimal Total => _lines.Sum(l => l.Total);

    private Order(string id, string customerId, DateTimeOffset createdAt)
    {
        Id = id;
        CustomerId = customerId;
        CreatedAt = createdAt;
    }

    // Новий час створення ставить сервер.
    public static Order Create(string id, string customerId) =>
        Restore(id, customerId, DateTimeOffset.UtcNow);

    private static Order Restore(string id, string customerId, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Номер замовлення обов'язковий", nameof(id));
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("Ідентифікатор клієнта обов'язковий", nameof(customerId));

        return new Order(id.Trim().ToUpperInvariant(), customerId.Trim(), createdAt);
    }

    public void AddLine(string productId, string name, decimal price, int quantity)
    {
        if (IsConfirmed)
            throw new DomainException(
                $"Замовлення {Id} вже підтверджене, рядки додавати не можна");

        OrderLine line = OrderLine.Create(productId, name, price, quantity);
        _lines.Add(line);
    }

    public void Confirm()
    {
        if (IsConfirmed)
            throw new DomainException($"Замовлення {Id} вже підтверджене");
        if (_lines.Count == 0)
            throw new DomainException(
                $"Не можна підтвердити порожнє замовлення {Id}: додайте хоча б один рядок");

        IsConfirmed = true;
    }

    public OrderDto ToDto() =>
        new(Id, CustomerId, IsConfirmed, _lines.Select(l => l.ToDto()).ToList(), CreatedAt);

    public static Order FromDto(OrderDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        ArgumentNullException.ThrowIfNull(dto.Lines);

        Order order = Restore(dto.Id, dto.CustomerId, dto.CreatedAt ?? DateTimeOffset.UtcNow);
        foreach (OrderLineDto l in dto.Lines)
        {
            ArgumentNullException.ThrowIfNull(l);
            order.AddLine(l.ProductId, l.Name, l.Price, l.Quantity);
        }
        if (dto.IsConfirmed)
            order.Confirm();

        return order;
    }

    public override string ToString() =>
        $"{Id} (клієнт {CustomerId}), рядків: {_lines.Count}, сума: {Total:F2} грн, " +
        (IsConfirmed ? "підтверджене" : "чернетка");
}
