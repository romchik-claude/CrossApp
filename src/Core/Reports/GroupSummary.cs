namespace Core.Reports;

// Рядок групи: ключ групи, кількість замовлень і їхня сума.
public sealed record GroupSummary(string Key, int Count, decimal TotalAmount);
