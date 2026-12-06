using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    public static IReadOnlyList<OrderReportLine> LargeOrders(IEnumerable<Order> source, decimal threshold) =>
        source.Where(o => o.Total > threshold)
              .OrderByDescending(o => o.Total).ThenBy(o => o.Id, StringComparer.Ordinal)
              .Select(o => new OrderReportLine(o.Id, o.CustomerId, o.Total, o.Lines.Count))
              .ToList();

    public static IReadOnlyList<OrderReportLine> TopOrders(IEnumerable<Order> source, int n) =>
        source.TopBy(o => o.Total, o => o.Id, n)
              .Select(o => new OrderReportLine(o.Id, o.CustomerId, o.Total, o.Lines.Count))
              .ToList();

    public static IReadOnlyList<GroupSummary> TopCustomers(IEnumerable<Order> source, int n) =>
        source.GroupBy(o => o.CustomerId, StringComparer.OrdinalIgnoreCase)
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(o => o.Total)))
              .TopBy(s => s.TotalAmount, s => s.Key, n);

    public static IReadOnlyList<GroupSummary> ByStatus(IEnumerable<Order> source) =>
        source.GroupBy(o => o.IsConfirmed ? "підтверджене" : "чернетка")
              .Select(g => new GroupSummary(g.Key, g.Count(), g.Sum(o => o.Total)))
              .OrderBy(s => s.Key, StringComparer.Ordinal)
              .ToList();

    // Той самий результат, що ByStatus, але в синтаксисі запитів.
    public static IReadOnlyList<GroupSummary> ByStatusQuery(IEnumerable<Order> source) =>
        (from o in source
         group o by (o.IsConfirmed ? "підтверджене" : "чернетка") into g
         orderby g.Key
         select new GroupSummary(g.Key, g.Count(), g.Sum(o => o.Total))).ToList();

    public static (int Count, decimal Sum, decimal Average, decimal Max) Totals(IEnumerable<Order> source)
    {
        var list = source.ToList();
        return list.Count == 0
            ? (0, 0m, 0m, 0m)
            : (list.Count, list.Sum(o => o.Total), list.Average(o => o.Total), list.Max(o => o.Total));
    }

    // GroupJoin: кожен клієнт з кількістю і сумою замовлень, навіть без замовлень.
    public static IReadOnlyList<CustomerSummary> CustomersWithOrders(IEnumerable<CustomerRef> customers,
        IEnumerable<Order> orders) =>
        customers.GroupJoin(orders, c => c.Id, o => o.CustomerId,
                (c, os) => new CustomerSummary(c.Id, c.Name, os.Count(), os.Sum(o => o.Total)))
                 .OrderByDescending(s => s.Amount).ThenBy(s => s.Id, StringComparer.Ordinal)
                 .ToList();

    // Join: кожне замовлення з іменем клієнта (замовлення без клієнта відкидаються).
    public static IReadOnlyList<OrderWithCustomer> OrdersWithNames(IEnumerable<Order> orders,
        IEnumerable<CustomerRef> customers) =>
        orders.Join(customers, o => o.CustomerId, c => c.Id,
                (o, c) => new OrderWithCustomer(o.Id, c.Name, o.Total))
              .OrderByDescending(x => x.Total).ThenBy(x => x.OrderId, StringComparer.Ordinal)
              .ToList();
}
