# Work-Order-Demo

A C# / .NET 9 application that queries SQL Server work orders using parameterized T-SQL. The solution includes a shared data library, the original console app, and a Windows Forms desktop screen.

## Features

- Customer work order aggregates with date-range filtering
- `numeric(18, 5)` precision for multi-jurisdiction billing amounts
- Parameterized queries to prevent SQL injection
- Schema defined in `schema.sql`
- WinForms GUI for loading work orders and customer summaries by date range

## Tech Stack

- C# / .NET 9
- SQL Server
- Windows Forms (`net9.0-windows`)
- T-SQL - CTE added in notes to verify expected output

## Solution layout

- `src/WorkOrders.Core` — shared models, `WorkOrderRepository`, and connection-string handling
- `src/WorkOrders` — original console application
- `src/WorkOrders.WinForms` — desktop GUI
- `WorkOrders.sln` — opens all three projects in Visual Studio

## Database setup

1. Run `schema.sql` against a local SQL Server instance to create `PracticeDb` and sample rows.
2. By default both apps connect with Windows authentication:

   `Server=localhost;Database=PracticeDb;Trusted_Connection=True;TrustServerCertificate=True;`

3. To use another server, set the `WORKORDERS_CONNECTION` environment variable to a SQL Server connection string.

## Run the console app

```bash
dotnet run --project src/WorkOrders -- 2026-12-01 2026-12-31
```

## Run the WinForms app on Windows

The desktop screen requires Windows.

1. Install the .NET 9 SDK and open `WorkOrders.sln` in Visual Studio, or use the .NET CLI.
2. Confirm SQL Server is running and `schema.sql` has been applied.
3. Start the GUI:

   ```powershell
   dotnet run --project src/WorkOrders.WinForms
   ```

   Or set `WorkOrders.WinForms` as the startup project in Visual Studio and press F5.

4. Choose a start date and end date (defaults are the first of the current month through today), then click **Load**. The upper grid lists work orders; the lower grid lists customer summaries. Status text at the bottom reports row counts or a friendly error if the database cannot be reached.

Built with AI-assisted development using Grok Build and Cursor, with all changes reviewed and committed through Git.
