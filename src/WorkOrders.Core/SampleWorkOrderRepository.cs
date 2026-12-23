namespace WorkOrders;

/// <summary>
/// In-memory stand-in for <see cref="WorkOrderRepository"/>. Uses the same
/// customers and work orders as <c>schema.sql</c>, plus nearby dates so the
/// WinForms date pickers can filter both result sets without SQL Server.
/// </summary>
public sealed class SampleWorkOrderRepository
{
    private static readonly SampleCustomer[] Customers =
    [
        new(1, "Northwind Tools"),
        new(2, "Contoso Fabrication"),
        new(3, "Harbor Maintenance"),
        new(4, null)
    ];

    // Amounts keep numeric(18, 5) precision. Rows 1001-1004 match schema.sql.
    private static readonly SampleWorkOrder[] WorkOrders =
    [
        new(1001, 1, "Open", new DateTime(2026, 12, 5), 1250.37500m),
        new(1002, 1, "In Progress", new DateTime(2026, 12, 18), 840.12500m),
        new(1003, 2, "Closed", new DateTime(2026, 11, 20), 495.50000m),
        new(1004, 2, "Open", new DateTime(2026, 12, 22), 2175.06250m),
        new(1005, 3, "Open", new DateTime(2026, 11, 8), 312.25000m),
        new(1006, 3, "In Progress", new DateTime(2026, 12, 11), 1688.44000m),
        new(1007, 4, "Closed", new DateTime(2026, 12, 3), 220.00000m),
        new(1008, 1, "Closed", new DateTime(2026, 12, 29), 975.81250m),
        new(1009, 2, "Open", new DateTime(2027, 1, 7), 640.18750m),
        new(1010, 3, "Closed", new DateTime(2026, 10, 28), 150.06250m)
    ];

    /// <summary>
    /// Returns the same shape as the SQL Server left-join query: customers
    /// with no work order in the date range still appear, with null work-order
    /// columns. Results are capped at 1000 rows.
    /// </summary>
    public List<WorkOrderSummary> GetWorkOrdersBetween(DateTime startDate, DateTime endDate)
    {
        var (rangeStart, endExclusive) = GetInclusiveDateRange(startDate, endDate);

        var rows =
            from customer in Customers
            join workOrder in WorkOrders
                on customer.CustomerId equals workOrder.CustomerId
                into customerOrders
            from workOrder in customerOrders
                .Where(order => order.DueDate >= rangeStart && order.DueDate < endExclusive)
                .DefaultIfEmpty()
            let customerName = DisplayName(customer.CustomerName)
            orderby customerName, workOrder?.DueDate, workOrder?.WorkOrderId
            select new WorkOrderSummary(
                WorkOrderId: workOrder?.WorkOrderId,
                CustomerName: customerName,
                Status: workOrder?.Status,
                DueDate: workOrder?.DueDate);

        return rows.Take(1000).ToList();
    }

    public Task<List<WorkOrderSummary>> GetWorkOrdersBetweenAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetWorkOrdersBetween(startDate, endDate));
    }

    /// <summary>
    /// Returns one summary row per customer who has at least one work order
    /// in the inclusive date range, matching the SQL Server aggregate query.
    /// </summary>
    public List<CustomerWorkOrderSummary> GetCustomerWorkOrderSummaryBetween(
        DateTime startDate,
        DateTime endDate)
    {
        var (rangeStart, endExclusive) = GetInclusiveDateRange(startDate, endDate);

        return (
            from customer in Customers
            join workOrder in WorkOrders
                on customer.CustomerId equals workOrder.CustomerId
            where workOrder.DueDate >= rangeStart && workOrder.DueDate < endExclusive
            group workOrder by customer
            into customerGroup
            let customerName = DisplayName(customerGroup.Key.CustomerName)
            orderby customerName, customerGroup.Key.CustomerId
            select new CustomerWorkOrderSummary(
                CustomerId: customerGroup.Key.CustomerId,
                CustomerName: customerName,
                WorkOrderCount: customerGroup.Count(),
                TotalWorkOrderAmount: customerGroup.Sum(order => order.WorkOrderAmount),
                EarliestDueDate: customerGroup.Min(order => order.DueDate),
                LatestDueDate: customerGroup.Max(order => order.DueDate))
        ).ToList();
    }

    public Task<List<CustomerWorkOrderSummary>> GetCustomerWorkOrderSummaryBetweenAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetCustomerWorkOrderSummaryBetween(startDate, endDate));
    }

    private static (DateTime RangeStart, DateTime EndExclusive) GetInclusiveDateRange(
        DateTime startDate,
        DateTime endDate)
    {
        var rangeStart = startDate.Date;
        var rangeEnd = endDate.Date;
        if (rangeEnd < rangeStart)
        {
            throw new ArgumentException("End date must be on or after the start date.");
        }

        return (rangeStart, rangeEnd.AddDays(1));
    }

    private static string DisplayName(string? customerName) =>
        string.IsNullOrWhiteSpace(customerName) ? "(no name)" : customerName;

    private sealed record SampleCustomer(int CustomerId, string? CustomerName);

    private sealed record SampleWorkOrder(
        int WorkOrderId,
        int CustomerId,
        string Status,
        DateTime DueDate,
        decimal WorkOrderAmount);
}
