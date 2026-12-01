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

    // 2) Топ-N зі стабільним порядком (основний ключ Total + унікальний ключ Id)
    public static IReadOnlyList<StockLine> TopByTotal(IEnumerable<Order> source, int n)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        return source
            .OrderByDescending(o => o.Total)
            .ThenBy(o => o.Id, StringComparer.Ordinal)
            .Take(n)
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
}
