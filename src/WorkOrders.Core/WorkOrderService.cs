namespace WorkOrders;

/// <summary>
/// One service attached to a work order.
/// </summary>
public sealed record WorkOrderService(
    string ServiceCode,
    string TypeName,
    decimal ServiceAmount);
