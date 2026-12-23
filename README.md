# WorkOrders

A C# / .NET 9 WinForms demo for work-order date-range queries against SQL Server LocalDB (`PracticeDb`).

## Solution structure

- `src/WorkOrders.Core` — data layer: `WorkOrderRepository`, `WorkOrderSummary`, `CustomerWorkOrderSummary`, `ConnectionStringProvider`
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

## Database setup

1. Start LocalDB: `(localdb)\MSSQLLocalDB`
2. Run `schema.sql` to create `PracticeDb`
3. Default connection:

   `Server=(localdb)\MSSQLLocalDB;Database=PracticeDb;Trusted_Connection=True;TrustServerCertificate=True;`

4. To use another server, set the `WORKORDERS_CONNECTION` environment variable.

## Run the WinForms app

On Windows, with the .NET 9 SDK installed:

1. Open `WorkOrders.sln` in Visual Studio 2022
2. Set `WorkOrders.WinForms` as the startup project
3. Press F5

Or from the repo root:

```powershell
dotnet run --project src/WorkOrders.WinForms
```

Choose a start date and end date, then click **Load**. The upper grid lists work orders; the lower grid lists customer summaries.

## Run the console app

```powershell
dotnet run --project src/WorkOrders -- 2026-12-01 2026-12-31
```
