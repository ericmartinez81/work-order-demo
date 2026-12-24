## New Features Coming Soon

- Work Orders Details

# WorkOrders

A C# / .NET 9 WinForms demo for work-order date-range queries against SQL Server LocalDB (`PracticeDb`).

## Solution structure

- `src/WorkOrders.Core` — data layer: `WorkOrderRepository`, `WorkOrderSummary`, `CustomerWorkOrderSummary`, `ConnectionStringProvider`
- `src/WorkOrders.WinForms` — desktop GUI (`MainForm`) with Excel/CSV export (`GridExport`, ClosedXML)
- `src/WorkOrders` — original console app
- `WorkOrders.sln` — Visual Studio solution
- `schema.sql` — creates `PracticeDb` and sample rows

## Schema

`schema.sql` defines:

- `CustomerStatus` with Active, Inactive, and Suspended Non-Pay
- `Customers` with `AccountNumber`, a status foreign key, and `PastDueBalance numeric(18, 5)`
- `WorkOrders` with `WorkOrderAmount numeric(18, 5)`

Sample customers include Northwind Tools, Contoso Fabrication, Acme Parts (account `1005`, Suspended Non-Pay, work order `1005` Completed, due `2026-12-15`), Harbor Maintenance, a null-name Suspended Non-Pay account, and Europass (account `1006`, Active, zero past-due). Europass has open work order `1007`, which stays a white unflagged row next to the pale yellow flagged rows.

## Features

- Date-range load of work orders and customer summaries
- Amount columns with a **Show 5 decimals - for CA and NY** checkbox on the far right of the top filter bar (two decimals by default, five when checked)
- **Export Work Orders** and **Export Customer Summary** buttons on the same row as each grid's search box, right-aligned
- Excel (`.xlsx`) and CSV (`.csv`) export of the rows currently visible after search, filter, and sort
- Work Orders grid columns, in order: Account Number, Customer Name, Customer Status, Past Due Amount, Work Order No, Work Order Stat, Due Date, Work Order Amt
- Customer Summary amount header: WO Amt in Range
- The work-order Search box filters only the work-order grid. The customer-summary Search box filters only the summary grid. Both match any visible column, using case-insensitive partial text. The summary search also matches the Customer Status column.
- Clicking a column header sorts that grid. A second click on the same header toggles ascending or descending.
- Inner joins from customers to status and work orders
- Work-order grid sorted by account number, then due date
- Customer summary grid sorted by account number
- Parameterized T-SQL queries

## Past-due flag

Open work orders are flagged when the customer has a past-due balance greater than zero. Closed and Completed orders are not flagged. Flagged work-order rows use a pale yellow highlight (`RGB 255, 246, 200`). The same highlight is applied to a customer summary row when any of that customer's loaded open work orders are flagged.

A legend under the grids explains the pale yellow highlight. Hovering a flagged work-order row shows a tooltip with the reason: the customer status when it is Suspended Non-Pay, otherwise `Past-due balance`.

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

Choose a start date and end date, then click **Load**. The upper grid lists work orders; the lower grid lists customer summaries. Use **Show 5 decimals - for CA and NY** on the far right of the filter bar to switch amount formatting.

Each grid has its own Search box. The work-order search filters only the work-order grid, and the customer-summary search filters only the summary grid. Both match any visible column, case-insensitive partial text. The summary search also matches the Customer Status column. Click a column header to sort either grid. Click the same header again to toggle ascending or descending.

After data loads, use **Export Work Orders** or **Export Customer Summary** on the same row as that grid's search box. Each button opens a Save dialog for Excel or CSV. Export writes the rows currently visible after search, filter, and sort. Excel files use styled headers, formatted dates and amounts, and auto-fitted columns. CSV files use RFC-4180 escaping. Export stays disabled until a successful load. If the selected file is open in another program, the app reports that in the status bar and a message box.

## Test cases

- Seeded rows include Acme Parts (Suspended Non-Pay), Northwind (Active), and Contoso (Inactive).
- Searching "IN" matches In Progress and names that contain those letters, such as Northwind.
- Acme Parts does not match "IN" because the name does not contain those letters in sequence.
- Searching "active" currently substring-matches both Active and Inactive.

## Run the console app

```powershell
dotnet run --project src/WorkOrders -- 2026-12-01 2026-12-31
```
