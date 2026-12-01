using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IEnumerable<Order> Orders()
    {
        static Order Make(
            string id,
            string customerId,
            OrderStatus status,
            params (string pid, string name, decimal price, int qty)[] lines)
        {
            var order = Order.Create(id, customerId);
            foreach (var (pid, name, price, qty) in lines)
                order.AddLine(pid, name, price, qty);

            if (status == OrderStatus.Confirmed)
                order.Confirm();
            else if (status == OrderStatus.Cancelled)
                order.Cancel();

            return order;
        }

        return
        [
            Make("ORD-001", "CUST-01", OrderStatus.Confirmed, ("P-001", "Ноутбук Apple MacBook Air", 39999.00m, 1)),
            Make("ORD-002", "CUST-02", OrderStatus.Draft,     ("P-002", "Миша бездротова", 1200.50m, 2)),
            Make("ORD-003", "CUST-03", OrderStatus.Confirmed, ("P-003", "Монітор 27 дюймів", 14500.00m, 1), ("P-005", "Кабель USB-C", 450.00m, 2)),
            Make("ORD-004", "CUST-01", OrderStatus.Confirmed, ("P-004", "Клавіатура механічна", 3200.00m, 1)),
            Make("ORD-005", "CUST-04", OrderStatus.Draft,     ("P-005", "Кабель USB-C", 450.00m, 2)),
            Make("ORD-006", "CUST-02", OrderStatus.Confirmed, ("P-006", "Навушники бездротові", 5800.00m, 1)),
            Make("ORD-007", "CUST-05", OrderStatus.Cancelled, ("P-007", "Чохол для ноутбука", 850.00m, 1)),
            Make("ORD-008", "CUST-03", OrderStatus.Confirmed, ("P-008", "Зарядний пристрій 65W", 1900.00m, 2)),
            Make("ORD-009", "CUST-04", OrderStatus.Draft,     ("P-009", "Підставка для ноутбука", 1100.00m, 1)),
            Make("ORD-010", "CUST-01", OrderStatus.Confirmed, ("P-010", "Зовнішній SSD 1TB", 4200.00m, 2)),
            Make("ORD-011", "CUST-05", OrderStatus.Confirmed, ("P-001", "Ноутбук Apple MacBook Air", 39999.00m, 1), ("P-002", "Миша бездротова", 1200.50m, 1)),
            Make("ORD-012", "CUST-02", OrderStatus.Cancelled, ("P-003", "Монітор 27 дюймів", 14500.00m, 1)),
            Make("ORD-013", "CUST-06", OrderStatus.Confirmed, ("P-004", "Клавіатура механічна", 3200.00m, 2)),
            Make("ORD-014", "CUST-06", OrderStatus.Draft,     ("P-006", "Навушники бездротові", 5800.00m, 1), ("P-007", "Чохол для ноутбука", 850.00m, 1)),
            Make("ORD-015", "CUST-04", OrderStatus.Confirmed, ("P-008", "Зарядний пристрій 65W", 1900.00m, 1)),
            Make("ORD-016", "CUST-03", OrderStatus.Cancelled, ("P-010", "Зовнішній SSD 1TB", 4200.00m, 1))
        ];
    }
}