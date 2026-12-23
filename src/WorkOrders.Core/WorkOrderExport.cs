using System.Globalization;
using System.Text;
using ClosedXML.Excel;

namespace WorkOrders;

/// <summary>
/// Writes the currently loaded work-order grids to Excel or CSV.
/// Excel uses ClosedXML and does not require Microsoft Office.
/// </summary>
public static class WorkOrderExport
{
    public const string ExcelFilter = "Excel Workbook (*.xlsx)|*.xlsx";
    public const string CsvFilter = "CSV File (*.csv)|*.csv";
    public const string SaveDialogFilter = ExcelFilter + "|" + CsvFilter;

    public static string DefaultFileName(DateTime startDate, DateTime endDate, string extension)
    {
        var normalizedExtension = extension.StartsWith('.') ? extension : "." + extension;
        return $"WorkOrders_{startDate:yyyy-MM-dd}_to_{endDate:yyyy-MM-dd}{normalizedExtension}";
    }

    public static void Export(
        string filePath,
        IReadOnlyList<WorkOrderSummary> workOrders,
        IReadOnlyList<CustomerWorkOrderSummary> customerSummaries)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(workOrders);
        ArgumentNullException.ThrowIfNull(customerSummaries);

        var extension = Path.GetExtension(filePath);
        if (extension.Equals(".csv", StringComparison.OrdinalIgnoreCase))
        {
            ExportCsv(filePath, workOrders);
            return;
        }

        if (extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(extension))
        {
            var excelPath = string.IsNullOrEmpty(extension) ? filePath + ".xlsx" : filePath;
            ExportExcel(excelPath, workOrders, customerSummaries);
            return;
        }

        throw new ArgumentException(
            "Export files must use the .xlsx or .csv extension.",
            nameof(filePath));
    }

    public static void ExportExcel(
        string filePath,
        IReadOnlyList<WorkOrderSummary> workOrders,
        IReadOnlyList<CustomerWorkOrderSummary> customerSummaries)
    {
        using var workbook = new XLWorkbook();
        WriteWorkOrdersSheet(workbook, workOrders);
        WriteCustomerSummarySheet(workbook, customerSummaries);
        workbook.SaveAs(filePath);
    }

    public static void ExportCsv(string filePath, IReadOnlyList<WorkOrderSummary> workOrders)
    {
        var csv = BuildWorkOrdersCsv(workOrders);
        File.WriteAllText(filePath, csv, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public static string BuildWorkOrdersCsv(IReadOnlyList<WorkOrderSummary> workOrders)
    {
        var builder = new StringBuilder();
        AppendCsvRow(
            builder,
            "Work Order ID",
            "Account Number",
            "Customer Name",
            "Customer Status",
            "Work Order Status",
            "Due Date",
            "Amount");

        foreach (var order in workOrders)
        {
            AppendCsvRow(
                builder,
                FormatInteger(order.WorkOrderId),
                order.AccountNumber,
                order.CustomerName,
                order.CustomerStatus,
                order.Status,
                FormatDate(order.DueDate),
                FormatAmount(order.Amount));
        }

        return builder.ToString();
    }

    private static void WriteWorkOrdersSheet(XLWorkbook workbook, IReadOnlyList<WorkOrderSummary> workOrders)
    {
        var sheet = workbook.Worksheets.Add("Work Orders");
        string[] headers =
        [
            "Work Order ID",
            "Account Number",
            "Customer Name",
            "Customer Status",
            "Work Order Status",
            "Due Date",
            "Amount"
        ];

        WriteHeaderRow(sheet, headers);

        for (var index = 0; index < workOrders.Count; index++)
        {
            var order = workOrders[index];
            var row = index + 2;
            SetOptionalNumber(sheet.Cell(row, 1), order.WorkOrderId);
            sheet.Cell(row, 2).Value = order.AccountNumber ?? string.Empty;
            sheet.Cell(row, 3).Value = order.CustomerName;
            sheet.Cell(row, 4).Value = order.CustomerStatus ?? string.Empty;
            sheet.Cell(row, 5).Value = order.Status ?? string.Empty;
            SetOptionalDate(sheet.Cell(row, 6), order.DueDate);
            SetOptionalAmount(sheet.Cell(row, 7), order.Amount);
        }

        sheet.Column(6).Style.DateFormat.Format = "yyyy-mm-dd";
        sheet.Column(7).Style.NumberFormat.Format = "#,##0.00000";
        FinishSheet(sheet, headers.Length);
    }

    private static void WriteCustomerSummarySheet(
        XLWorkbook workbook,
        IReadOnlyList<CustomerWorkOrderSummary> customerSummaries)
    {
        var sheet = workbook.Worksheets.Add("Customer Summary");
        string[] headers =
        [
            "Account Number",
            "Customer Name",
            "Work Orders",
            "Total Amount",
            "Earliest Due",
            "Latest Due"
        ];

        WriteHeaderRow(sheet, headers);

        for (var index = 0; index < customerSummaries.Count; index++)
        {
            var summary = customerSummaries[index];
            var row = index + 2;
            sheet.Cell(row, 1).Value = summary.AccountNumber;
            sheet.Cell(row, 2).Value = summary.CustomerName;
            sheet.Cell(row, 3).Value = summary.WorkOrderCount;
            sheet.Cell(row, 4).Value = summary.TotalWorkOrderAmount;
            sheet.Cell(row, 5).Value = summary.EarliestDueDate;
            sheet.Cell(row, 6).Value = summary.LatestDueDate;
        }

        sheet.Column(4).Style.NumberFormat.Format = "#,##0.00000";
        sheet.Column(5).Style.DateFormat.Format = "yyyy-mm-dd";
        sheet.Column(6).Style.DateFormat.Format = "yyyy-mm-dd";
        FinishSheet(sheet, headers.Length);
    }

    private static void WriteHeaderRow(IXLWorksheet sheet, IReadOnlyList<string> headers)
    {
        for (var column = 0; column < headers.Count; column++)
        {
            sheet.Cell(1, column + 1).Value = headers[column];
        }

        var headerRange = sheet.Range(1, 1, 1, headers.Count);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
        sheet.SheetView.FreezeRows(1);
    }

    private static void FinishSheet(IXLWorksheet sheet, int columnCount)
    {
        sheet.Columns(1, columnCount).AdjustToContents();
        sheet.SheetView.FreezeRows(1);
    }

    private static void SetOptionalNumber(IXLCell cell, int? value)
    {
        if (value.HasValue)
        {
            cell.Value = value.Value;
        }
    }

    private static void SetOptionalDate(IXLCell cell, DateTime? value)
    {
        if (value.HasValue)
        {
            cell.Value = value.Value;
        }
    }

    private static void SetOptionalAmount(IXLCell cell, decimal? value)
    {
        if (value.HasValue)
        {
            cell.Value = value.Value;
        }
    }

    private static void AppendCsvRow(StringBuilder builder, params string?[] fields)
    {
        for (var index = 0; index < fields.Length; index++)
        {
            if (index > 0)
            {
                builder.Append(',');
            }

            builder.Append(EscapeCsv(fields[index]));
        }

        builder.Append("\r\n");
    }

    private static string EscapeCsv(string? value)
    {
        var text = value ?? string.Empty;
        var mustQuote = text.Contains(',')
            || text.Contains('"')
            || text.Contains('\r')
            || text.Contains('\n');

        if (!mustQuote)
        {
            return text;
        }

        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    private static string FormatInteger(int? value) =>
        value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

    private static string FormatDate(DateTime? value) =>
        value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string FormatAmount(decimal? value) =>
        value?.ToString("0.00000", CultureInfo.InvariantCulture) ?? string.Empty;
}
