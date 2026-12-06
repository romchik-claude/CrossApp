using Core;
using Core.Domain;
using Core.Reports;
using Core.Services;
using Core.Storage;

namespace Cli;

internal static class ReportsDemo
{
    public static int Run(string command)
    {
        var service = new OrderService(new InMemoryOrderStore(SampleData.ReportOrders()));
        IReadOnlyList<Order> items = service.All();

        switch (command)
        {
            case "report-top":
                Print(ReportService.TopOrders(items, 5));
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
            case "report-sum":
                var t = ReportService.Totals(items);
                Console.WriteLine($"  замовлень: {t.Count}, усього: {t.Sum:F2} грн, середній чек: {t.Average:F2} грн, максимум: {t.Max:F2} грн");
                break;
            case "report-empty":
                ShowEmpty();
                break;
            case "report-lazy":
                DeferredDemo.Run(items);
                break;
            default:
                Console.WriteLine("Звіти: report-top | report-large | report-customers | report-groups | report-sum | report-empty | report-lazy");
                return 1;
        }
        return 0;
    }

    private static void Print(IReadOnlyList<OrderReportLine> lines)
    {
        foreach (OrderReportLine l in lines)
            Console.WriteLine($"  {l.Id,-10} {l.CustomerId,-8} {l.Total,10:F2} грн   рядків: {l.Lines}");
    }

    // Порожнє джерело: жоден звіт не має падати.
    private static void ShowEmpty()
    {
        var empty = Array.Empty<Order>();
        Console.WriteLine($"  топ: {ReportService.TopOrders(empty, 5).Count}, дорожчі: {ReportService.LargeOrders(empty, 150m).Count}, групи: {ReportService.ByStatus(empty).Count}");
        var e = ReportService.Totals(empty);
        Console.WriteLine($"  замовлень: {e.Count}, усього: {e.Sum:F2}, середній: {e.Average:F2}, максимум: {e.Max:F2}");
    }
}
