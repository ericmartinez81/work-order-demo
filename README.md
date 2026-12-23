# Work-Order-Demo

A C# / .NET 9 application that queries SQL Server work orders using parameterized T-SQL. The solution includes a shared data library, the original console app, and a Windows Forms desktop screen.

## Features

- Customer work order aggregates with date-range filtering
- `numeric(18, 5)` precision for multi-jurisdiction billing amounts
- Parameterized queries to prevent SQL injection
- Schema defined in `schema.sql`
- WinForms GUI for loading work orders and customer summaries by date range
- Built-in sample data so the WinForms app can run with no SQL Server setup

## Tech Stack

- C# / .NET 9
- SQL Server
- Windows Forms (`net9.0-windows`)
- T-SQL - CTE added in notes to verify expected output

## Solution layout

- `src/WorkOrders.Core` — shared models, `WorkOrderRepository`, `SampleWorkOrderRepository`, and connection-string handling
- `src/WorkOrders` — original console application
- `src/WorkOrders.WinForms` — desktop GUI
- `WorkOrders.sln` — opens all three projects in Visual Studio

## Database setup

The console app still queries SQL Server. The WinForms app can use either built-in sample data or SQL Server.

1. Run `schema.sql` against a local SQL Server instance to create `PracticeDb` and sample rows.
2. By default the console app, and the WinForms app when sample data is turned off, connect with Windows authentication:

   `Server=localhost;Database=PracticeDb;Trusted_Connection=True;TrustServerCertificate=True;`

3. To use another server, set the `WORKORDERS_CONNECTION` environment variable to a SQL Server connection string.

## Run the console app

```bash
dotnet run --project src/WorkOrders -- 2026-12-01 2026-12-31
```

## Run the WinForms app on Windows

The desktop screen requires Windows. It defaults to built-in sample data, so SQL Server is optional.

1. Install the .NET 9 SDK and open `WorkOrders.sln` in Visual Studio, or use the .NET CLI.
2. Start the GUI:

   ```powershell
   dotnet run --project src/WorkOrders.WinForms
   ```

   Or set `WorkOrders.WinForms` as the startup project in Visual Studio and press F5.

3. Leave **Use Sample Data (no SQL Server)** checked. The form opens on December 2026 and loads both grids from hard-coded rows that match `schema.sql`, plus nearby October 2026, November 2026, and January 2027 dates. Change the start and end date pickers and click **Load** to filter both grids.

4. To query a real database, uncheck **Use Sample Data (no SQL Server)**. The app then uses `WorkOrderRepository` with the same connection string as the console app. If SQL Server is missing or unreachable, the status bar and a message box explain the problem.

Built with AI-assisted development using Grok Build and Cursor, with all changes reviewed and committed through Git.
