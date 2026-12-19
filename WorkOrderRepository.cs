using Microsoft.Data.SqlClient;

namespace WorkOrders;

/// <summary>
/// Reads work orders from SQL Server. Dates are passed as parameters so
/// user input is never concatenated into the SQL text.
/// </summary>
public sealed class WorkOrderRepository
{
    private readonly string _connectionString;

    // The join stays a left outer join, and the date range is in WHERE.
    // A customer with no work order in that range has a null DueDate, so
    // the WHERE comparison drops that row. TOP (1000) is applied after
    // ORDER BY. A null CustomerName is replaced so the column is never null.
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
