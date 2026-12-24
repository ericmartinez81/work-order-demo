using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using WorkOrders;

namespace WorkOrders.WinForms;

internal static class GridExport
{
    public static void ExportWorkOrders(
        string path,
        IReadOnlyList<WorkOrderSummary> rows,
        string amountFormat)
    {
        if (IsExcel(path))
        {
            WriteWorkOrdersWorkbook(path, rows, amountFormat);
            return;
        }

        WriteCsv(path, WorkOrderHeaders, rows.Select(row => WorkOrderCsvValues(row, amountFormat)));
    }

    public static void ExportCustomerSummaries(
        string path,
        IReadOnlyList<CustomerWorkOrderSummary> rows,
        string amountFormat)
    {
        if (IsExcel(path))
        {
            WriteCustomerSummaryWorkbook(path, rows, amountFormat);
            return;
        }

        WriteCsv(path, SummaryHeaders, rows.Select(row => SummaryCsvValues(row, amountFormat)));
    }

    public static bool IsFileInUse(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is IOException io)
            {
                const int sharingViolation = unchecked((int)0x80070020);
                const int lockViolation = unchecked((int)0x80070021);
                if (io.HResult == sharingViolation || io.HResult == lockViolation)
                {
                    return true;
                }

                if (io.Message.Contains("being used by another process", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static readonly string[] WorkOrderHeaders =
    [
        "Account Number",
        "Customer Name",
        "Customer Status",
        "Past Due Amount",
        "Work Order No",
        "Work Order Stat",
        "Due Date",
        "Work Order Amt"
    ];

    private static readonly string[] SummaryHeaders =
    [
        "Account Number",
        "Customer Name",
        "Customer Status",
        "Past-Due Balance",
        "Work Orders",
        "WO Amt in Range",
        "Earliest Due",
        "Latest Due"
    ];

    private static bool IsExcel(string path) =>
        string.Equals(Path.GetExtension(path), ".xlsx", StringComparison.OrdinalIgnoreCase);

    private static void WriteWorkOrdersWorkbook(
        string path,
        IReadOnlyList<WorkOrderSummary> rows,
        string amountFormat)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Work Orders");
        WriteHeaderRow(sheet, WorkOrderHeaders);

        var excelAmountFormat = ToExcelAmountFormat(amountFormat);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var excelRow = i + 2;
            sheet.Cell(excelRow, 1).Value = row.AccountNumber ?? string.Empty;
            sheet.Cell(excelRow, 2).Value = row.CustomerName;
            sheet.Cell(excelRow, 3).Value = row.CustomerStatus ?? string.Empty;
            SetAmountOrBlank(sheet.Cell(excelRow, 4), row.PastDueBalance, excelAmountFormat);
            SetNumberOrBlank(sheet.Cell(excelRow, 5), row.WorkOrderId);
            sheet.Cell(excelRow, 6).Value = row.Status ?? string.Empty;
            SetDateOrBlank(sheet.Cell(excelRow, 7), row.DueDate);
            SetAmountOrBlank(sheet.Cell(excelRow, 8), row.Amount, excelAmountFormat);
        }

        FinishSheet(sheet, WorkOrderHeaders.Length);
        workbook.SaveAs(path);
    }

    private static void WriteCustomerSummaryWorkbook(
        string path,
        IReadOnlyList<CustomerWorkOrderSummary> rows,
        string amountFormat)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Customer Summary");
        WriteHeaderRow(sheet, SummaryHeaders);

        var excelAmountFormat = ToExcelAmountFormat(amountFormat);
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var excelRow = i + 2;
            sheet.Cell(excelRow, 1).Value = row.AccountNumber;
            sheet.Cell(excelRow, 2).Value = row.CustomerName;
            sheet.Cell(excelRow, 3).Value = row.CustomerStatus;
            SetAmountOrBlank(sheet.Cell(excelRow, 4), row.PastDueBalance, excelAmountFormat);
            sheet.Cell(excelRow, 5).Value = row.WorkOrderCount;
            SetAmountOrBlank(sheet.Cell(excelRow, 6), row.TotalWorkOrderAmount, excelAmountFormat);
            SetDateOrBlank(sheet.Cell(excelRow, 7), row.EarliestDueDate);
            SetDateOrBlank(sheet.Cell(excelRow, 8), row.LatestDueDate);
        }

        FinishSheet(sheet, SummaryHeaders.Length);
        workbook.SaveAs(path);
    }

    private static void WriteHeaderRow(IXLWorksheet sheet, IReadOnlyList<string> headers)
    {
        for (var i = 0; i < headers.Count; i++)
        {
            var cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }
    }

    private static void FinishSheet(IXLWorksheet sheet, int columnCount)
    {
        sheet.SheetView.FreezeRows(1);
        sheet.Columns(1, columnCount).AdjustToContents();
    }

    private static void SetNumberOrBlank(IXLCell cell, int? value)
    {
        if (value is null)
        {
            cell.Value = string.Empty;
            return;
        }

        cell.Value = value.Value;
    }

    private static void SetDateOrBlank(IXLCell cell, DateTime? value)
    {
        if (value is null)
        {
            cell.Value = string.Empty;
            return;
        }

        cell.Value = value.Value.Date;
        cell.Style.DateFormat.Format = "yyyy-mm-dd";
    }

    private static void SetAmountOrBlank(IXLCell cell, decimal? value, string excelAmountFormat)
    {
        if (value is null)
        {
            cell.Value = string.Empty;
            return;
        }

        cell.Value = value.Value;
        cell.Style.NumberFormat.Format = excelAmountFormat;
    }

    private static string ToExcelAmountFormat(string amountFormat) =>
        string.Equals(amountFormat, "N5", StringComparison.Ordinal) ? "#,##0.00000" : "#,##0.00";

    private static IEnumerable<string> WorkOrderCsvValues(WorkOrderSummary row, string amountFormat) =>
    [
        row.AccountNumber ?? string.Empty,
        row.CustomerName,
        row.CustomerStatus ?? string.Empty,
        row.PastDueBalance?.ToString(amountFormat, CultureInfo.InvariantCulture) ?? string.Empty,
        row.WorkOrderId?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        row.Status ?? string.Empty,
        row.DueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty,
        row.Amount?.ToString(amountFormat, CultureInfo.InvariantCulture) ?? string.Empty
    ];

    private static IEnumerable<string> SummaryCsvValues(CustomerWorkOrderSummary row, string amountFormat) =>
    [
        row.AccountNumber,
        row.CustomerName,
        row.CustomerStatus,
        row.PastDueBalance.ToString(amountFormat, CultureInfo.InvariantCulture),
        row.WorkOrderCount.ToString(CultureInfo.InvariantCulture),
        row.TotalWorkOrderAmount.ToString(amountFormat, CultureInfo.InvariantCulture),
        row.EarliestDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        row.LatestDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
    ];

    private static void WriteCsv(string path, IReadOnlyList<string> headers, IEnumerable<IEnumerable<string>> rows)
    {
        using var writer = new StreamWriter(path, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.NewLine = "\r\n";
        writer.WriteLine(string.Join(",", headers.Select(EscapeCsv)));
        foreach (var row in rows)
        {
            writer.WriteLine(string.Join(",", row.Select(EscapeCsv)));
        }
    }

    private static string EscapeCsv(string value)
    {
        var mustQuote = value.Contains(',')
            || value.Contains('"')
            || value.Contains('\r')
            || value.Contains('\n');
        if (!mustQuote)
        {
            return value;
        }

        return "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
