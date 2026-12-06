using Core.Reports;
using Xunit;

namespace Core.Tests;

public sealed class ReportServiceTests
{
    // Тест 3: звіт на кількох наборах вхідних даних.
    [Theory]
    [InlineData(150, 2)] // ORD-A 300 і ORD-C 200
    [InlineData(250, 1)] // лише ORD-A
    [InlineData(500, 0)] // жодного
    public void LargeOrders_CountsOnlyAboveThreshold(int threshold, int expected) =>
        Assert.Equal(expected, ReportService.LargeOrders(TestData.Orders(), threshold).Count);

    // Тест 4: детермінований топ-N.
    [Fact]
    public void TopOrders_IsDeterministic()
    {
        IReadOnlyList<OrderReportLine> top = ReportService.TopOrders(TestData.Orders(), 2);
        Assert.Equal(new[] { "ORD-A", "ORD-C" }, top.Select(l => l.Id));
    }
}
