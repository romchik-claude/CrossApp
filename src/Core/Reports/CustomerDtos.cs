namespace Core.Reports;

// Довідник клієнтів для з'єднань Join і GroupJoin.
public sealed record CustomerRef(string Id, string Name);

// Зведений рядок: клієнт, кількість замовлень і сума (GroupJoin).
public sealed record CustomerSummary(string Id, string Name, int Orders, decimal Amount);

// Рядок з'єднання: замовлення з іменем клієнта (Join).
public sealed record OrderWithCustomer(string OrderId, string CustomerName, decimal Total);
