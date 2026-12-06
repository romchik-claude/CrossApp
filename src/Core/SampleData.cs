using Core.Domain;

namespace Core;

public static class SampleData
{
    // Стартові дані для лаб 5 і 6. Не змінюємо, щоб їхні виводи лишились правильними.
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

    // Дані для звітів лаби 7: 16 замовлень, 5 клієнтів, різні суми і статуси.
    public static IEnumerable<Order> ReportOrders() =>
    [
        Make("ORD-201", "C-001", true,  ("P-001", "Яблука Голден 1кг", 45.50m, 3)),
        Make("ORD-202", "C-002", false, ("P-003", "Хліб білий нарізний", 22.00m, 4)),
        Make("ORD-203", "C-003", true,  ("P-004", "Масло вершкове 200г", 89.99m, 1)),
        Make("ORD-204", "C-001", true,  ("P-005", "Сир твердий Гауда 200г", 185.00m, 1)),
        Make("ORD-205", "C-004", false, ("P-006", "Йогурт полуничний 250г", 32.50m, 2)),
        Make("ORD-206", "C-002", true,  ("P-002", "Молоко 2.5% 1л", 28.90m, 5)),
        Make("ORD-207", "C-005", true,  ("P-007", "Вода мінеральна 1.5л", 18.00m, 3)),
        Make("ORD-208", "C-003", false, ("P-008", "Чай чорний 25 пакетів", 67.00m, 2)),
        Make("ORD-209", "C-004", true,  ("P-009", "Кава мелена 250г", 145.50m, 1)),
        Make("ORD-210", "C-005", true,  ("P-010", "Печиво вівсяне 400г", 38.00m, 4)),
        Make("ORD-211", "C-001", false, ("P-011", "Сік апельсиновий 1л", 60.00m, 2)),
        Make("ORD-212", "C-002", true,  ("P-012", "Шоколад молочний 100г", 75.00m, 1)),
        Make("ORD-213", "C-003", true,  ("P-013", "Сир голландський 1кг", 210.00m, 1),
                                         ("P-014", "Ковбаса варена", 95.00m, 1)),
        Make("ORD-214", "C-004", false, ("P-015", "Чипси 150г", 42.00m, 2)),
        Make("ORD-215", "C-005", true,  ("P-016", "Кава зернова 1кг", 310.00m, 1)),
        Make("ORD-216", "C-001", false, ("P-017", "Вода джерельна 0.5л", 18.00m, 6)),
    ];

    private static Order Make(string id, string customer, bool confirmed,
        params (string Product, string Name, decimal Price, int Qty)[] lines)
    {
        Order order = Order.Create(id, customer);
        foreach (var l in lines)
            order.AddLine(l.Product, l.Name, l.Price, l.Qty);
        if (confirmed)
            order.Confirm();
        return order;
    }
}
