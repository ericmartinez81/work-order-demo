namespace WorkOrders;

/// <summary>
/// One work order row returned by the date-range query.
/// </summary>
public sealed record WorkOrderSummary(
    int? WorkOrderId,
    string CustomerName,
    string? Status,
    DateTime? DueDate);
