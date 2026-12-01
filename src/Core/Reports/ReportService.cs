using System.Diagnostics;
using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1) Фільтр + сортування (2 ключі) + проєкція в DTO
    public static IReadOnlyList<StockLine> LowOrders(IEnumerable<Order> source, decimal threshold)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source
            .Where(o => o.Total < threshold)
            .OrderBy(o => o.Total)
            .ThenBy(o => o.Id, StringComparer.Ordinal)
            .Select(o => new StockLine(o.Id, o.CustomerId, (int)Math.Round(o.Total), o.Status.ToString()))
            .ToList();
    }

    // 2) Топ-N зі стабільним порядком через власний метод-розширення TopBy
    public static IReadOnlyList<StockLine> TopByTotal(IEnumerable<Order> source, int n)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source
            .TopBy(o => o.Total, n)
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.Id, StringComparer.Ordinal)
            .Select(o => new StockLine(o.Id, o.CustomerId, (int)Math.Round(o.Total), o.Status.ToString()))
            .ToList();
    }

    // 3) Групування за статусом + підрахунок кількості і суми
    public static IReadOnlyList<GroupSummary> ByStatus(IEnumerable<Order> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source
            .GroupBy(o => o.Status.ToString(), StringComparer.OrdinalIgnoreCase)
            .Select(g => new GroupSummary(
                g.Key,
                g.Count(),
                (int)Math.Round(g.Sum(o => o.Total))))
            .OrderByDescending(s => s.TotalQuantity)
            .ThenBy(s => s.Key, StringComparer.Ordinal)
            .ToList();
    }

    // 4) Агрегати з безпечною обробкою порожньої послідовності
    public static (int Items, decimal Total, decimal Average, decimal Max) Totals(IEnumerable<Order> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var list = source.ToList();
        return list.Count == 0
            ? (0, 0m, 0m, 0m)
            : (
                list.Count,
                list.Sum(o => o.Total),
                list.Average(o => o.Total),
                list.Max(o => o.Total)
            );
    }

    // Дод. 1: Join замовлень із їхніми позиціями у зведений DTO
    public static IReadOnlyList<OrderLineSummary> JoinedLines(IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        var orderList = orders.ToList();
        var allLines = orderList.SelectMany(o => o.Lines.Select(l => (OrderId: o.Id, Line: l)));

        return orderList
            .Join(
                allLines,
                order => order.Id,
                entry => entry.OrderId,
                (order, entry) => new OrderLineSummary(
                    order.Id,
                    order.CustomerId,
                    entry.Line.ProductName,
                    entry.Line.Quantity,
                    entry.Line.LineTotal))
            .OrderByDescending(x => x.LineTotal)
            .ThenBy(x => x.OrderId, StringComparer.Ordinal)
            .ToList();
    }

    // Дод. 2: Другий звіт, який використовує власний метод-розширення TopBy
    public static IReadOnlyList<StockLine> TopConfirmedByTotal(IEnumerable<Order> source, int n)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source
            .Where(o => o.Status == OrderStatus.Confirmed)
            .TopBy(o => o.Total, n)
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.Id, StringComparer.Ordinal)
            .Select(o => new StockLine(o.Id, o.CustomerId, (int)Math.Round(o.Total), o.Status.ToString()))
            .ToList();
    }

    // Дод. 3: Групування у синтаксисі запитів (from ... group ... into ...)
    public static IReadOnlyList<GroupSummary> ByStatusQuerySyntax(IEnumerable<Order> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var query =
            from o in source
            group o by o.Status.ToString() into g
            let totalSum = g.Sum(x => x.Total)
            orderby totalSum descending, g.Key ascending
            select new GroupSummary(
                g.Key,
                g.Count(),
                (int)Math.Round(totalSum));

        return query.ToList();
    }

    // Дод. 4: Замір часу на 100 000 записів з проміжними ToList() та без них
    public static (long WithToListMs, long WithoutIntermediateToListMs, int Count) BenchmarkHundredThousand()
    {
        var orders = new List<Order>(100_000);
        for (int i = 1; i <= 100_000; i++)
        {
            var order = Order.Create($"ORD-{i:D6}", $"CUST-{i % 50:D2}");
            order.AddLine($"P-{i % 20:D3}", $"Товар {i % 20}", 250m + (i % 1000), 1 + (i % 3));
            if (i % 2 == 0)
                order.Confirm();
            orders.Add(order);
        }

        var sw1 = Stopwatch.StartNew();
        var filteredList = orders.Where(o => o.Total >= 1000m).ToList();
        var sortedList = filteredList
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.Id, StringComparer.Ordinal)
            .ToList();
        var result1 = sortedList
            .Take(50)
            .Select(o => new StockLine(o.Id, o.CustomerId, (int)Math.Round(o.Total), o.Status.ToString()))
            .ToList();
        sw1.Stop();

        var sw2 = Stopwatch.StartNew();
        var result2 = orders
            .Where(o => o.Total >= 1000m)
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.Id, StringComparer.Ordinal)
            .Take(50)
            .Select(o => new StockLine(o.Id, o.CustomerId, (int)Math.Round(o.Total), o.Status.ToString()))
            .ToList();
        sw2.Stop();

        return (sw1.ElapsedMilliseconds, sw2.ElapsedMilliseconds, result1.Count + result2.Count);
    }
}