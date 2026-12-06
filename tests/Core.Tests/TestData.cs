using Core.Domain;

namespace Core.Tests;

internal static class TestData
{
    // Фіксований набір: суми 300, 120, 200 і 50.
    public static List<Order> Orders()
    {
        Order a = Order.Create("ORD-A", "C-1");
        a.AddLine("P-1", "Товар", 100m, 3);
        a.Confirm();

        Order b = Order.Create("ORD-B", "C-2");
        b.AddLine("P-2", "Товар", 60m, 2);

        Order c = Order.Create("ORD-C", "C-3");
        c.AddLine("P-3", "Товар", 200m, 1);

        Order d = Order.Create("ORD-D", "C-1");
        d.AddLine("P-4", "Товар", 50m, 1);

        return [a, b, c, d];
    }
}
