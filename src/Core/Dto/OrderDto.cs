namespace Core.Dto;

// Формат замовлення для файлів і API. CreatedAt необов'язковий: старі файли його не мають.
public sealed record OrderDto(string Id, string CustomerId, bool IsConfirmed,
    IReadOnlyList<OrderLineDto> Lines, DateTimeOffset? CreatedAt = null);
