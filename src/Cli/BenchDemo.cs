using System.Diagnostics;
using Core.Domain;
using Core.Reports;

namespace Cli;

internal static class BenchDemo
{
    public static void Run()
    {
        const int count = 100_000;
        List<Order> source = Enumerable.Range(0, count).Select(i =>
        {
            Order o = Order.Create($"B{i:D6}", $"C-{i % 500:D3}");
            o.AddLine("P-1", "Товар", (i % 300) + 1m, 1 + i % 5);
            return o;
        }).ToList();

        // Перший запуск повільніший через JIT, тому кожен варіант виконуємо двічі.
        Measure("без ToList у середині", () => WithoutMiddle(source));
        Measure("з ToList у середині", () => WithMiddle(source));
        Measure("без ToList у середині", () => WithoutMiddle(source));
        Measure("з ToList у середині", () => WithMiddle(source));
    }

    private static IReadOnlyList<OrderReportLine> WithoutMiddle(IEnumerable<Order> source) =>
        source.Where(o => o.Total > 100m)
              .OrderByDescending(o => o.Total).ThenBy(o => o.Id, StringComparer.Ordinal)
              .Take(10)
              .Select(o => new OrderReportLine(o.Id, o.CustomerId, o.Total, o.Lines.Count))
              .ToList();

    private static IReadOnlyList<OrderReportLine> WithMiddle(IEnumerable<Order> source) =>
        source.Where(o => o.Total > 100m)
              .ToList()
              .OrderByDescending(o => o.Total).ThenBy(o => o.Id, StringComparer.Ordinal)
              .Take(10)
              .Select(o => new OrderReportLine(o.Id, o.CustomerId, o.Total, o.Lines.Count))
              .ToList();

    private static void Measure(string title, Func<IReadOnlyList<OrderReportLine>> query)
    {
        var sw = Stopwatch.StartNew();
        IReadOnlyList<OrderReportLine> result = query();
        sw.Stop();
        Console.WriteLine($"{title,-24} {sw.Elapsed.TotalMilliseconds,8:F1} мс, рядків у результаті: {result.Count}");
    }
}
