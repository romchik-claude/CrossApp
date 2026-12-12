namespace Api.Contracts;

// Вихідний DTO: що бачить клієнт. Доменна сутність Order сюди не потрапляє.
public sealed record OrderResponse(string Id, string Customer, DateTimeOffset CreatedAt,
    bool IsConfirmed, IReadOnlyList<OrderLineResponse> Lines, decimal Total);

public sealed record OrderLineResponse(string ProductId, string Name, decimal Price, int Quantity, decimal Total);

public sealed record OrderTotalResponse(string Id, decimal Total, string Currency);
