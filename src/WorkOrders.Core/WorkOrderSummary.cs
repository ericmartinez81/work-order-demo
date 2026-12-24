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
    decimal? Amount,
    decimal? PastDueBalance)
{
    public bool HasPastDueBalance => PastDueBalance is > 0m;

    public bool IsOpenWorkOrder =>
        !string.IsNullOrWhiteSpace(Status)
        && !string.Equals(Status, "Closed", StringComparison.OrdinalIgnoreCase)
        && !string.Equals(Status, "Completed", StringComparison.OrdinalIgnoreCase);

    public bool IsPastDueFlagged => HasPastDueBalance && IsOpenWorkOrder;

    public string PastDueReason
    {
        get
        {
            if (!IsPastDueFlagged)
            {
                return string.Empty;
            }

            return IsSuspendNonPay(CustomerStatus)
                ? CustomerStatus ?? "Suspended Non-Pay"
                : "Past-due balance";
        }
    }

    public static bool IsSuspendNonPay(string? customerStatus)
    {
        if (string.IsNullOrWhiteSpace(customerStatus))
        {
            return false;
        }

        return customerStatus.Contains("non-pay", StringComparison.OrdinalIgnoreCase)
            || customerStatus.Contains("non pay", StringComparison.OrdinalIgnoreCase);
    }
}
