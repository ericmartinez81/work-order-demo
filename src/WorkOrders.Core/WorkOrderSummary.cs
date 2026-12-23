namespace WorkOrders;

/// <summary>
/// One work order row returned by the date-range query.
/// </summary>
public sealed record WorkOrderSummary(
    int? WorkOrderId,
    string? AccountNumber,
    string CustomerName,
    string? CustomerStatus,
    string? Status,
    DateTime? DueDate,
    decimal? Amount);
