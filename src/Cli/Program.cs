using Cli;
using Core.Abstractions;
using Core.Domain;
using Core.Reports;
using Core.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IOrderStore store = StoreFactory.Create(args);
var service = new OrderService(store);

var items = service.All();
var command = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "report-top";

switch (command)
{
    case "report-top":
        Console.WriteLine("=== Топ-5 замовлень за сумою ===");
        Print(ReportService.TopByTotal(items, 5));
        break;

    case "report-low":
        Console.WriteLine("=== Замовлення на суму менше 2000 грн ===");
        Print(ReportService.LowOrders(items, 2000m));
        break;

    case "report-groups":
        Console.WriteLine("=== Підсумки за статусами замовлень ===");
        foreach (var g in ReportService.ByStatus(items))
        {
            Console.WriteLine($"  {g.Key,-12} позицій: {g.Count,3}   сумарно: {g.TotalQuantity,8}");
        }
        break;

    case "report-sum":
        var t = ReportService.Totals(items);
        Console.WriteLine($"Позицій: {t.Items}, всього: {t.Total:F2} грн, середнє: {t.Average:F2} грн, макс: {t.Max:F2} грн");
        break;

    case "demo-deferred":
        RunDeferredDemo(service);
        break;

    case "report-bench":
        var bench = ReportService.BenchmarkHundredThousand();
        Console.WriteLine($"100 000 записів | З проміжними ToList(): {bench.WithToListMs} мс | Без зайвих ToList(): {bench.WithoutIntermediateToListMs} мс");
        break;

    default:
        Console.WriteLine("Доступні команди: report-top | report-low | report-groups | report-sum | demo-deferred");
        break;
}

static void Print(IReadOnlyList<StockLine> lines)
{
    foreach (var l in lines)
    {
        Console.WriteLine($"  {l.Sku,-10} {l.Name,-10} {l.Quantity,8}   [{l.Unit}]");
    }
}

static void RunDeferredDemo(OrderService service)
{
    Console.WriteLine("=== Демонстрація відкладеного виконання LINQ ===");
    var source = service.All().ToList();

    var query = source.Where(o => o.Total < 2000m);

    Console.WriteLine($"Малих замовлень (< 2000 грн) до змін: {query.Count()}");

    var extra = Order.Create("ORD-999", "CUST-99");
    extra.AddLine("P-005", "Кабель USB-C", 450.00m, 1);
    source.Add(extra);

    Console.WriteLine($"Малих замовлень (< 2000 грн) після змін: {query.Count()}");

    var snapshot = query.ToList();
    source.Clear();

    Console.WriteLine($"У матеріалізованому знімку лишилось: {snapshot.Count}");
}