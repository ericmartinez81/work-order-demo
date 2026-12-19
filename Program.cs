using Microsoft.Data.SqlClient;

namespace WorkOrders;

class Program
{
    // Windows auth against a local PracticeDb. Override with the
    // WORKORDERS_CONNECTION environment variable for another server.
    private const string DefaultConnectionString =
        "Server=localhost;Database=PracticeDb;Trusted_Connection=True;TrustServerCertificate=True;";

    static int Main(string[] args)
    {
        if (!TryReadDateRange(args, out var startDate, out var endDate))
        {
            Console.Error.WriteLine("Usage: WorkOrders <start-date> <end-date>");
            Console.Error.WriteLine("Example: WorkOrders 2026-12-01 2026-12-31");
            return 1;
        }

        var connectionString = Environment.GetEnvironmentVariable("WORKORDERS_CONNECTION");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            connectionString = DefaultConnectionString;
        }

        try
        {
            var repository = new WorkOrderRepository(connectionString);
            var orders = repository.GetWorkOrdersBetween(startDate, endDate);
            PrintOrders(orders);
            return 0;
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine(ex.Message);
            return 1;
        }
        catch (SqlException ex)
        {
            // Number is the SQL Server error code (for example 18456 = login failed).
            Console.Error.WriteLine($"Database error {ex.Number}: {ex.Message}");
            return 2;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Unexpected error: {ex.Message}");
            return 3;
        }
    }

    private static bool TryReadDateRange(string[] args, out DateTime startDate, out DateTime endDate)
    {
        startDate = default;
        endDate = default;

        if (args.Length != 2)
        {
            return false;
        }

        return DateTime.TryParse(args[0], out startDate)
            && DateTime.TryParse(args[1], out endDate);
    }

    private static void PrintOrders(IReadOnlyList<WorkOrderSummary> orders)
    {
        if (orders.Count == 0)
        {
            Console.WriteLine("No work orders in that date range.");
            return;
        }

        Console.WriteLine(
            $"{"WorkOrderID",-12} {"CustomerName",-24} {"Status",-16} {"DueDate",-12}");
        Console.WriteLine(new string('-', 68));

        foreach (var order in orders)
        {
            Console.WriteLine(
                $"{order.WorkOrderId,-12} {order.CustomerName,-24} {order.Status,-16} {order.DueDate:yyyy-MM-dd}");
        }

        Console.WriteLine();
        Console.WriteLine($"{orders.Count} row(s).");
    }
}
