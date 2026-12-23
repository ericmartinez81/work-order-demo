using Microsoft.Data.SqlClient;

namespace WorkOrders;

/// <summary>
/// Reads work orders from SQL Server. Dates are passed as parameters so
/// user input is never concatenated into the SQL text.
/// </summary>
public sealed class WorkOrderRepository
{
    private readonly string _connectionString;

    // Reference only: CTE version of the customer work order summary query.
    // WITH CustomerWorkOrders AS
    // (
    //     SELECT
    //         c.CustomerID,
    //         COALESCE(c.CustomerName, N'(no name)') AS CustomerName,
    //         wo.WorkOrderID,
    //         wo.DueDate,
    //         wo.WorkOrderAmount,
    //         ROW_NUMBER() OVER (
    //             PARTITION BY c.CustomerID
    //             ORDER BY wo.DueDate, wo.WorkOrderID) AS RowNum,
    //         COUNT(wo.WorkOrderID) OVER (PARTITION BY c.CustomerID) AS CustomerWorkOrderCount,
    //         SUM(wo.WorkOrderAmount) OVER (PARTITION BY c.CustomerID) AS CustomerTotalAmount
    //     FROM Customers AS c
    //     INNER JOIN WorkOrders AS wo
    //         ON wo.CustomerID = c.CustomerID
    //     WHERE wo.DueDate >= @StartDate
    //         AND wo.DueDate < @EndDateExclusive
    // )
    // SELECT
    //     CustomerID,
    //     CustomerName,
    //     CustomerWorkOrderCount AS WorkOrderCount,
    //     CustomerTotalAmount AS TotalWorkOrderAmount,
    //     MIN(DueDate) AS EarliestDueDate,
    //     MAX(DueDate) AS LatestDueDate
    // FROM CustomerWorkOrders
    // GROUP BY CustomerID, CustomerName, CustomerWorkOrderCount, CustomerTotalAmount
    // ORDER BY CustomerName, CustomerID;

    // The join stays a left outer join, and the date range is in the ON clause.
    // Customers with no work order in that range are preserved, with null
    // work-order columns. TOP (1000) is applied after ORDER BY. A null
    // CustomerName is replaced so the column is never null.
    private const string WorkOrdersBetweenSql = """
        SELECT TOP (1000)
            wo.WorkOrderID,
            COALESCE(c.CustomerName, N'(no name)') AS CustomerName,
            wo.Status,
            wo.DueDate
        FROM Customers AS c
        LEFT OUTER JOIN WorkOrders AS wo
            ON wo.CustomerID = c.CustomerID
            AND wo.DueDate >= @StartDate
            AND wo.DueDate < @EndDateExclusive
        ORDER BY COALESCE(c.CustomerName, N'(no name)'), wo.DueDate, wo.WorkOrderID;
        """;

    // INNER JOIN keeps only customers who have at least one work order in
    // the date range. GROUP BY collapses those rows into one total per customer.
    private const string CustomerWorkOrderSummaryBetweenSql = """
        SELECT
            c.CustomerID,
            COALESCE(c.CustomerName, N'(no name)') AS CustomerName,
            COUNT(*) AS WorkOrderCount,
            SUM(wo.WorkOrderAmount) AS TotalWorkOrderAmount,
            MIN(wo.DueDate) AS EarliestDueDate,
            MAX(wo.DueDate) AS LatestDueDate
        FROM Customers AS c
        INNER JOIN WorkOrders AS wo
            ON wo.CustomerID = c.CustomerID
        WHERE wo.DueDate >= @StartDate
            AND wo.DueDate < @EndDateExclusive
        GROUP BY c.CustomerID, COALESCE(c.CustomerName, N'(no name)')
        ORDER BY COALESCE(c.CustomerName, N'(no name)'), c.CustomerID;
        """;

    public WorkOrderRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException(
                "A SQL Server connection string is required.",
                nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    /// <summary>
    /// Returns up to 1000 work orders whose due date falls on startDate,
    /// endDate, or any day between them, with the customer name joined in.
    /// </summary>
    public List<WorkOrderSummary> GetWorkOrdersBetween(DateTime startDate, DateTime endDate)
    {
        var rangeStart = startDate.Date;
        var rangeEnd = endDate.Date;
        if (rangeEnd < rangeStart)
        {
            throw new ArgumentException("End date must be on or after the start date.");
        }

        // AddDays(1) is the first instant that should be excluded.
        var endExclusive = rangeEnd.AddDays(1);
        var results = new List<WorkOrderSummary>();

        // using disposes the connection even when Open or ExecuteReader throws.
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(WorkOrdersBetweenSql, connection);
        command.Parameters.Add("@StartDate", System.Data.SqlDbType.DateTime2).Value = rangeStart;
        command.Parameters.Add("@EndDateExclusive", System.Data.SqlDbType.DateTime2).Value = endExclusive;

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new WorkOrderSummary(
                WorkOrderId: ReadInt32(reader, "WorkOrderID"),
                CustomerName: ReadString(reader, "CustomerName") ?? "(no name)",
                Status: ReadString(reader, "Status"),
                DueDate: ReadDateTime(reader, "DueDate")));
        }

        return results;
    }

    /// <summary>
    /// Asynchronous version of <see cref="GetWorkOrdersBetween"/> for UI callers
    /// that must keep database work off the UI thread.
    /// </summary>
    public async Task<List<WorkOrderSummary>> GetWorkOrdersBetweenAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var (rangeStart, endExclusive) = GetInclusiveDateRange(startDate, endDate);
        var results = new List<WorkOrderSummary>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(WorkOrdersBetweenSql, connection);
        command.Parameters.Add("@StartDate", System.Data.SqlDbType.DateTime2).Value = rangeStart;
        command.Parameters.Add("@EndDateExclusive", System.Data.SqlDbType.DateTime2).Value = endExclusive;

        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            results.Add(new WorkOrderSummary(
                WorkOrderId: ReadInt32(reader, "WorkOrderID"),
                CustomerName: ReadString(reader, "CustomerName") ?? "(no name)",
                Status: ReadString(reader, "Status"),
                DueDate: ReadDateTime(reader, "DueDate")));
        }

        return results;
    }

    /// <summary>
    /// Returns one summary row per customer who has at least one work order
    /// whose due date falls on startDate, endDate, or any day between them.
    /// </summary>
    public List<CustomerWorkOrderSummary> GetCustomerWorkOrderSummaryBetween(
        DateTime startDate,
        DateTime endDate)
    {
        var rangeStart = startDate.Date;
        var rangeEnd = endDate.Date;
        if (rangeEnd < rangeStart)
        {
            throw new ArgumentException("End date must be on or after the start date.");
        }

        // AddDays(1) is the first instant that should be excluded.
        var endExclusive = rangeEnd.AddDays(1);
        var results = new List<CustomerWorkOrderSummary>();

        // using disposes the connection even when Open or ExecuteReader throws.
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(CustomerWorkOrderSummaryBetweenSql, connection);
        command.Parameters.Add("@StartDate", System.Data.SqlDbType.DateTime2).Value = rangeStart;
        command.Parameters.Add("@EndDateExclusive", System.Data.SqlDbType.DateTime2).Value = endExclusive;

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new CustomerWorkOrderSummary(
                CustomerId: reader.GetInt32(reader.GetOrdinal("CustomerID")),
                CustomerName: ReadString(reader, "CustomerName") ?? "(no name)",
                WorkOrderCount: reader.GetInt32(reader.GetOrdinal("WorkOrderCount")),
                TotalWorkOrderAmount: reader.GetDecimal(reader.GetOrdinal("TotalWorkOrderAmount")),
                EarliestDueDate: reader.GetDateTime(reader.GetOrdinal("EarliestDueDate")),
                LatestDueDate: reader.GetDateTime(reader.GetOrdinal("LatestDueDate"))));
        }

        return results;
    }

    /// <summary>
    /// Asynchronous version of <see cref="GetCustomerWorkOrderSummaryBetween"/>
    /// for UI callers that must keep database work off the UI thread.
    /// </summary>
    public async Task<List<CustomerWorkOrderSummary>> GetCustomerWorkOrderSummaryBetweenAsync(
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken = default)
    {
        var (rangeStart, endExclusive) = GetInclusiveDateRange(startDate, endDate);
        var results = new List<CustomerWorkOrderSummary>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(CustomerWorkOrderSummaryBetweenSql, connection);
        command.Parameters.Add("@StartDate", System.Data.SqlDbType.DateTime2).Value = rangeStart;
        command.Parameters.Add("@EndDateExclusive", System.Data.SqlDbType.DateTime2).Value = endExclusive;

        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            results.Add(new CustomerWorkOrderSummary(
                CustomerId: reader.GetInt32(reader.GetOrdinal("CustomerID")),
                CustomerName: ReadString(reader, "CustomerName") ?? "(no name)",
                WorkOrderCount: reader.GetInt32(reader.GetOrdinal("WorkOrderCount")),
                TotalWorkOrderAmount: reader.GetDecimal(reader.GetOrdinal("TotalWorkOrderAmount")),
                EarliestDueDate: reader.GetDateTime(reader.GetOrdinal("EarliestDueDate")),
                LatestDueDate: reader.GetDateTime(reader.GetOrdinal("LatestDueDate"))));
        }

        return results;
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

        // AddDays(1) is the first instant that should be excluded.
        return (rangeStart, rangeEnd.AddDays(1));
    }

    private static int? ReadInt32(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    private static string? ReadString(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static DateTime? ReadDateTime(SqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }
}
