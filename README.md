# WorkOrders

A C# / .NET 9 WinForms demo for work-order date-range queries against SQL Server LocalDB (`PracticeDb`).

## Solution structure

- `src/WorkOrders.Core` — data layer: `WorkOrderRepository`, `SampleWorkOrderRepository`, `WorkOrderSummary`, `CustomerWorkOrderSummary`, `ConnectionStringProvider`
- `src/WorkOrders.WinForms` — desktop GUI (`MainForm`)
- `src/WorkOrders` — original console app
- `WorkOrders.sln` — Visual Studio solution
- `schema.sql` — creates `PracticeDb` and sample rows

## Schema

`schema.sql` defines:

- `CustomerStatus` with Active, Inactive, and Suspended Non-Pay
- `Customers` with `AccountNumber` and a status foreign key
- `WorkOrders` with `WorkOrderAmount numeric(18, 5)`

## Features

- Date-range load of work orders and customer summaries
- Amount column with a **Show 5 decimals** checkbox (two decimals by default, five when checked)
- Work Order ID header
- Account number, customer status, and work-order status columns
- Inner joins from customers to status and work orders
- Work-order grid sorted by account number, then due date
- Customer summary grid sorted by account number
- Parameterized T-SQL queries
- Built-in sample data so the WinForms app can run with no SQL Server setup
- Excel (`.xlsx`) and CSV export of the currently loaded grids

## Database setup

The console app still queries SQL Server. The WinForms app can use either built-in sample data or SQL Server.

1. Start LocalDB: `(localdb)\MSSQLLocalDB`
2. Run `schema.sql` to create `PracticeDb`
3. Default connection:

   `Server=(localdb)\MSSQLLocalDB;Database=PracticeDb;Trusted_Connection=True;TrustServerCertificate=True;`

4. To use another server, set the `WORKORDERS_CONNECTION` environment variable.

## Run the WinForms app

The desktop screen requires Windows. It defaults to built-in sample data, so SQL Server is optional.

On Windows, with the .NET 9 SDK installed:

1. Open `WorkOrders.sln` in Visual Studio 2022
2. Set `WorkOrders.WinForms` as the startup project
3. Press F5

Or from the repo root:

```powershell
dotnet run --project src/WorkOrders.WinForms
```

Leave **Use Sample Data (no SQL Server)** checked. The form opens on December 2026 and loads both grids from hard-coded rows that match `schema.sql`, plus nearby October 2026, November 2026, and January 2027 dates. Change the start and end date pickers and click **Load** to filter both grids.

To query a real database, uncheck **Use Sample Data (no SQL Server)**. The app then uses `WorkOrderRepository` with the same connection string as the console app. If SQL Server is missing or unreachable, the status bar and a message box explain the problem.

After results load, click **Export...** to save the current filtered rows. The save dialog defaults to `WorkOrders_YYYY-MM-DD_to_YYYY-MM-DD.xlsx`. Excel export writes two worksheets, `Work Orders` and `Customer Summary`. CSV export writes the work-order rows with headers. If the file is open in Excel or cannot be written, the app shows a friendly error and updates the status bar.

## Run the console app

```powershell
dotnet run --project src/WorkOrders -- 2026-12-01 2026-12-31
```
