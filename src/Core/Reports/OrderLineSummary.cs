namespace Core.Reports;

public sealed record OrderLineSummary(
    string OrderId,
    string CustomerId,
    string ProductName,
    int Quantity,
    decimal LineTotal);