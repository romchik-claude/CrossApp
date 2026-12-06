using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1) Фільтр + сортування + проєкція: замовлення дорожчі за поріг.
    public static IReadOnlyList<OrderReportLine> LargeOrders(IEnumerable<Order> source, decimal threshold) =>
        source.Where(o => o.Total > threshold)
              .OrderByDescending(o => o.Total).ThenBy(o => o.Id, StringComparer.Ordinal)
              .Select(o => new OrderReportLine(o.Id, o.CustomerId, o.Total, o.Lines.Count))
              .ToList();

    // 2) Топ-N зі стабільним порядком: основний ключ сума, другий ключ номер.
    public static IReadOnlyList<OrderReportLine> TopOrders(IEnumerable<Order> source, int n) =>
        source.OrderByDescending(o => o.Total).ThenBy(o => o.Id, StringComparer.Ordinal)
              .Take(n)
              .Select(o => new OrderReportLine(o.Id, o.CustomerId, o.Total, o.Lines.Count))
              .ToList();

    // 3) Групування з підрахунком і сумою: топ-N клієнтів за сумою.
    public static IReadOnlyList<GroupSummary> TopCustomers(IEnumerable<Order> source, int n) =>
        source.GroupBy(o => o.CustomerId, StringComparer.OrdinalIgnoreCase)
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(o => o.Total)))
              .OrderByDescending(s => s.TotalAmount).ThenBy(s => s.Key, StringComparer.Ordinal)
              .Take(n)
              .ToList();

    // 4) Групування за статусом.
    public static IReadOnlyList<GroupSummary> ByStatus(IEnumerable<Order> source) =>
        source.GroupBy(o => o.IsConfirmed ? "підтверджене" : "чернетка")
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(o => o.Total)))
              .OrderBy(s => s.Key, StringComparer.Ordinal)
              .ToList();

    // 5) Агрегати. Порожню послідовність обробляємо окремо, щоб Average і Max не впали.
    public static (int Count, decimal Sum, decimal Average, decimal Max) Totals(IEnumerable<Order> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0m, 0m, 0m)
            : (list.Count, list.Sum(o => o.Total), list.Average(o => o.Total), list.Max(o => o.Total));
    }
}
