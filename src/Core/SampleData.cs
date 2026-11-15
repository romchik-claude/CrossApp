using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IEnumerable<Order> Orders()
    {
        Order a = Order.Create("ORD-100", "C-001");
        a.AddLine("P-001", "Яблука Голден 1кг", 45.50m, 3);
        a.AddLine("P-002", "Молоко 2.5% 1л", 28.90m, 2);
        a.Confirm();

        Order b = Order.Create("ORD-101", "C-002");
        b.AddLine("P-003", "Хліб білий нарізний", 22.00m, 4);

        Order c = Order.Create("ORD-102", "C-001");
        c.AddLine("P-004", "Масло вершкове 200г", 89.99m, 1);
        c.AddLine("P-005", "Сир твердий Гауда 200г", 185.00m, 1);
        c.Confirm();

        return [a, b, c];
    }
}
