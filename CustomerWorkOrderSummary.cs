namespace WorkOrders;

/// <summary>
/// One customer total returned by the date-range summary query.
/// </summary>
public sealed record CustomerWorkOrderSummary(
    int CustomerId,
    string CustomerName,
    int WorkOrderCount,
    decimal TotalWorkOrderAmount,
    DateTime EarliestDueDate,
    DateTime LatestDueDate);
