namespace WorkOrders;

/// <summary>
/// Resolves the SQL Server connection string the same way the console app does:
/// WORKORDERS_CONNECTION when set, otherwise Windows authentication against
/// LocalDB PracticeDb.
/// </summary>
public static class ConnectionStringProvider
{
    public const string EnvironmentVariableName = "WORKORDERS_CONNECTION";

    public const string DefaultConnectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=PracticeDb;Trusted_Connection=True;TrustServerCertificate=True;";

    public static string Resolve()
    {
        var fromEnvironment = Environment.GetEnvironmentVariable(EnvironmentVariableName);
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return fromEnvironment;
        }

        return DefaultConnectionString;
    }

    public static bool IsUsingEnvironmentOverride()
    {
        var fromEnvironment = Environment.GetEnvironmentVariable(EnvironmentVariableName);
        return !string.IsNullOrWhiteSpace(fromEnvironment);
    }
}
