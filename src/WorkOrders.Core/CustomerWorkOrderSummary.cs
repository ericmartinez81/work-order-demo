namespace WorkOrders;

/// <summary>
/// One customer total returned by the date-range summary query.
/// </summary>
public sealed record CustomerWorkOrderSummary(
    string AccountNumber,
    string CustomerName,
    string CustomerStatus,
    decimal PastDueBalance,
    int WorkOrderCount,
    decimal TotalWorkOrderAmount,
    DateTime EarliestDueDate,
    DateTime LatestDueDate);
