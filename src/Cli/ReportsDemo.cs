using Core;
using Core.Domain;
using Core.Reports;
using Core.Services;
using Core.Storage;

namespace Cli;

internal static class ReportsDemo
{
    private static readonly CustomerRef[] Customers =
    [
        new("C-001", "Іваненко Олег"),
        new("C-002", "Петренко Марія"),
        new("C-003", "Коваленко Тарас"),
        new("C-004", "Бондар Ірина"),
        new("C-005", "Шевченко Андрій"),
        new("C-006", "Мельник Сергій"),
    ];

    public static int Run(string command)
    {
        var service = new OrderService(new InMemoryOrderStore(SampleData.ReportOrders()));
        IReadOnlyList<Order> items = service.All();

        switch (command)
        {
            case "report-top":
                Print(ReportService.TopOrders(items, 3));
                break;
            case "report-large":
                Print(ReportService.LargeOrders(items, 150m));
                break;
            case "report-customers":
                foreach (GroupSummary g in ReportService.TopCustomers(items, 5))
                    Console.WriteLine($"  {g.Key,-8} замовлень: {g.Count,3}   сума: {g.TotalAmount,10:F2} грн");
                break;
            case "report-groups":
                foreach (GroupSummary g in ReportService.ByStatus(items))
                    Console.WriteLine($"  {g.Key,-14} замовлень: {g.Count,3}   сума: {g.TotalAmount,10:F2} грн");
                break;
            case "report-groups-q":
                foreach (GroupSummary g in ReportService.ByStatusQuery(items))
                    Console.WriteLine($"  {g.Key,-14} замовлень: {g.Count,3}   сума: {g.TotalAmount,10:F2} грн");
                break;
            case "report-sum":
                var t = ReportService.Totals(items);
                Console.WriteLine($"  замовлень: {t.Count}, усього: {t.Sum:F2} грн, середній чек: {t.Average:F2} грн, максимум: {t.Max:F2} грн");
                break;
            case "report-clients":
                foreach (CustomerSummary s in ReportService.CustomersWithOrders(Customers, items))
                    Console.WriteLine($"  {s.Id,-8} {s.Name,-18} замовлень: {s.Orders,3}   сума: {s.Amount,10:F2} грн");
                break;
            case "report-join":
                foreach (OrderWithCustomer o in ReportService.OrdersWithNames(items, Customers))
                    Console.WriteLine($"  {o.OrderId,-10} {o.CustomerName,-18} {o.Total,10:F2} грн");
                break;
            case "report-empty":
                ShowEmpty();
                break;
            case "report-lazy":
                DeferredDemo.Run(items);
                break;
            case "report-bench":
                BenchDemo.Run();
                break;
            default:
                Console.WriteLine("Звіти: report-top | report-large | report-customers | report-groups | report-groups-q | report-sum | report-clients | report-join | report-empty | report-lazy | report-bench");
                return 1;
        }
        return 0;
    }

    private static void Print(IReadOnlyList<OrderReportLine> lines)
    {
        foreach (OrderReportLine l in lines)
            Console.WriteLine($"  {l.Id,-10} {l.CustomerId,-8} {l.Total,10:F2} грн   рядків: {l.Lines}");
    }

    private static void ShowEmpty()
    {
        var empty = Array.Empty<Order>();
        Console.WriteLine($"  топ: {ReportService.TopOrders(empty, 5).Count}, дорожчі: {ReportService.LargeOrders(empty, 150m).Count}, групи: {ReportService.ByStatus(empty).Count}");
        var e = ReportService.Totals(empty);
        Console.WriteLine($"  замовлень: {e.Count}, усього: {e.Sum:F2}, середній: {e.Average:F2}, максимум: {e.Max:F2}");
    }
}
