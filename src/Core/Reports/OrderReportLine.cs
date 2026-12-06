namespace Core.Reports;

// Рядок звіту про замовлення: DTO, а не сутність Order.
public sealed record OrderReportLine(string Id, string CustomerId, decimal Total, int Lines);
