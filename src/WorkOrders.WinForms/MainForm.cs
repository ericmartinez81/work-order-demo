using Microsoft.Data.SqlClient;
using WorkOrders;

namespace WorkOrders.WinForms;

public partial class MainForm : Form
{
    private readonly string _connectionString;
    private readonly WorkOrderRepository? _repository;
    private CancellationTokenSource? _loadCts;
    private bool _busy;

    public MainForm()
    {
        InitializeComponent();

        _connectionString = ConnectionStringProvider.Resolve();
        startDatePicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        endDatePicker.Value = DateTime.Today;

        ConfigureWorkOrderGrid();
        ConfigureCustomerSummaryGrid();
        UpdateExportButtons();

        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            _repository = null;
            SetStatus("SQL Server connection string is not configured.");
            loadButton.Enabled = false;
            Shown += (_, _) => ShowFriendlyError(
                "Connection string not configured",
                "Set the WORKORDERS_CONNECTION environment variable, or use the default " +
                "LocalDB PracticeDb connection string, then restart the application.");
            return;
        }

        try
        {
            _repository = new WorkOrderRepository(_connectionString);
            SetStatus(DescribeConnectionSource() + " Choose a date range and click Load.");
        }
        catch (ArgumentException ex)
        {
            _repository = null;
            loadButton.Enabled = false;
            SetStatus("SQL Server connection string is not configured.");
            Shown += (_, _) => ShowFriendlyError("Connection string not configured", ex.Message);
        }
    }

    private async void loadButton_Click(object sender, EventArgs e)
    {
        await LoadWorkOrdersAsync();
    }

    private async Task LoadWorkOrdersAsync()
    {
        if (_repository is null)
        {
            ShowFriendlyError(
                "Connection string not configured",
                "A SQL Server connection string is required before work orders can be loaded.");
            return;
        }

        var startDate = startDatePicker.Value.Date;
        var endDate = endDatePicker.Value.Date;
        if (endDate < startDate)
        {
            ShowFriendlyError(
                "Invalid date range",
                "End date must be on or after the start date.");
            return;
        }

        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        var cancellationToken = _loadCts.Token;

        SetBusy(true);
        SetStatus($"Loading work orders from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}...");

        try
        {
            var ordersTask = _repository.GetWorkOrdersBetweenAsync(startDate, endDate, cancellationToken);
            var summariesTask = _repository.GetCustomerWorkOrderSummaryBetweenAsync(
                startDate,
                endDate,
                cancellationToken);

            await Task.WhenAll(ordersTask, summariesTask);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            var orders = await ordersTask;
            var summaries = await summariesTask;

            workOrdersGrid.DataSource = orders;
            customerSummaryGrid.DataSource = summaries
                .OrderBy(row => row.AccountNumber)
                .ToList();
            UpdateExportButtons();

            var billedTotal = summaries.Sum(row => row.TotalWorkOrderAmount);
            SetStatus(
                $"{orders.Count} work-order row(s), {summaries.Count} customer summary row(s). " +
                $"Customer total: {billedTotal.ToString(AmountFormat)}.");
        }
        catch (OperationCanceledException)
        {
            SetStatus("Load cancelled.");
        }
        catch (ArgumentException ex)
        {
            ClearGrids();
            SetStatus(ex.Message);
            ShowFriendlyError("Invalid date range", ex.Message);
        }
        catch (SqlException ex)
        {
            ClearGrids();
            SetStatus("Could not reach SQL Server.");
            ShowFriendlyError(
                "Database unavailable",
                "The application could not query SQL Server. Confirm that the server is running, " +
                "PracticeDb exists (see schema.sql), and the connection string is correct." +
                Environment.NewLine + Environment.NewLine +
                DescribeConnectionSource() +
                Environment.NewLine + Environment.NewLine +
                $"SQL Server error {ex.Number}: {ex.Message}");
        }
        catch (Exception ex)
        {
            ClearGrids();
            SetStatus("Unexpected error while loading work orders.");
            ShowFriendlyError("Unexpected error", ex.Message);
        }
        finally
        {
            if (!IsDisposed)
            {
                SetBusy(false);
            }
        }
    }

    private void ConfigureWorkOrderGrid()
    {
        workOrdersGrid.AutoGenerateColumns = false;
        workOrdersGrid.Columns.Clear();
        workOrdersGrid.Columns.Add(CreateTextColumn("WorkOrderId", "Work Order ID", 120));
        workOrdersGrid.Columns.Add(CreateTextColumn("AccountNumber", "Account Number", 120));
        workOrdersGrid.Columns.Add(CreateTextColumn("CustomerName", "Customer Name", 220));
        workOrdersGrid.Columns.Add(CreateTextColumn("CustomerStatus", "Customer Status", 140));
        workOrdersGrid.Columns.Add(CreateTextColumn("Status", "Work Order Status", 160));
        workOrdersGrid.Columns.Add(CreateTextColumn("DueDate", "Due Date", 120, "yyyy-MM-dd"));
        workOrdersGrid.Columns.Add(CreateTextColumn("Amount", "Amount", 120, AmountFormat));
    }

    private void ConfigureCustomerSummaryGrid()
    {
        customerSummaryGrid.AutoGenerateColumns = false;
        customerSummaryGrid.Columns.Clear();
        customerSummaryGrid.Columns.Add(CreateTextColumn("AccountNumber", "Account Number", 120));
        customerSummaryGrid.Columns.Add(CreateTextColumn("CustomerName", "Customer Name", 220));
        customerSummaryGrid.Columns.Add(CreateTextColumn("WorkOrderCount", "Work Orders", 120));
        customerSummaryGrid.Columns.Add(CreateTextColumn(
            "TotalWorkOrderAmount",
            "Total Amount",
            140,
            AmountFormat));
        customerSummaryGrid.Columns.Add(CreateTextColumn(
            "EarliestDueDate",
            "Earliest Due",
            120,
            "yyyy-MM-dd"));
        customerSummaryGrid.Columns.Add(CreateTextColumn(
            "LatestDueDate",
            "Latest Due",
            120,
            "yyyy-MM-dd"));
    }

    private static DataGridViewTextBoxColumn CreateTextColumn(
        string dataPropertyName,
        string headerText,
        int width,
        string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = dataPropertyName,
            HeaderText = headerText,
            Name = dataPropertyName,
            ReadOnly = true,
            Width = width,
            SortMode = DataGridViewColumnSortMode.Automatic
        };

        if (!string.IsNullOrEmpty(format))
        {
            column.DefaultCellStyle.Format = format;
        }

        column.DefaultCellStyle.NullValue = string.Empty;
        return column;
    }

    private string AmountFormat => showFiveDecimalsCheckBox.Checked ? "N5" : "N2";

    private void showFiveDecimalsCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        ApplyAmountFormats();
    }

    private void exportWorkOrdersButton_Click(object sender, EventArgs e)
    {
        ExportGrid(
            "Export work orders",
            "work-orders",
            path => GridExport.ExportWorkOrders(path, GetBoundRows<WorkOrderSummary>(workOrdersGrid), AmountFormat));
    }

    private void exportCustomerSummaryButton_Click(object sender, EventArgs e)
    {
        ExportGrid(
            "Export customer summary",
            "customer-summary",
            path => GridExport.ExportCustomerSummaries(
                path,
                GetBoundRows<CustomerWorkOrderSummary>(customerSummaryGrid),
                AmountFormat));
    }

    private void ExportGrid(string dialogTitle, string defaultFileName, Action<string> export)
    {
        using var dialog = new SaveFileDialog
        {
            Title = dialogTitle,
            Filter = "Excel workbook (*.xlsx)|*.xlsx|CSV file (*.csv)|*.csv",
            DefaultExt = "xlsx",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = defaultFileName
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            export(dialog.FileName);
            SetStatus($"Exported to {dialog.FileName}.");
        }
        catch (Exception ex) when (GridExport.IsFileInUse(ex))
        {
            SetStatus("The export file is in use.");
            ShowFriendlyError(
                "File in use",
                "The selected file is open in another program. Close it and try exporting again.");
        }
        catch (UnauthorizedAccessException)
        {
            SetStatus("The export file could not be written.");
            ShowFriendlyError(
                "Export failed",
                "The application could not write to the selected file. Choose a different folder or file name.");
        }
        catch (IOException ex)
        {
            SetStatus("The export file could not be written.");
            ShowFriendlyError("Export failed", ex.Message);
        }
        catch (Exception ex)
        {
            SetStatus("Unexpected error while exporting.");
            ShowFriendlyError("Export failed", ex.Message);
        }
    }

    private static List<T> GetBoundRows<T>(DataGridView grid)
    {
        var rows = new List<T>();
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            if (row.DataBoundItem is T item)
            {
                rows.Add(item);
            }
        }

        return rows;
    }

    private void ApplyAmountFormats()
    {
        var format = AmountFormat;
        if (workOrdersGrid.Columns["Amount"] is DataGridViewColumn amountColumn)
        {
            amountColumn.DefaultCellStyle.Format = format;
        }

        if (customerSummaryGrid.Columns["TotalWorkOrderAmount"] is DataGridViewColumn totalColumn)
        {
            totalColumn.DefaultCellStyle.Format = format;
        }

        workOrdersGrid.Refresh();
        customerSummaryGrid.Refresh();
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        loadButton.Enabled = !busy;
        startDatePicker.Enabled = !busy;
        endDatePicker.Enabled = !busy;
        showFiveDecimalsCheckBox.Enabled = !busy;
        UpdateExportButtons();
        UseWaitCursor = busy;
        loadButton.Text = busy ? "Loading..." : "Load";
    }

    private void UpdateExportButtons()
    {
        exportWorkOrdersButton.Enabled = !_busy && workOrdersGrid.DataSource is not null;
        exportCustomerSummaryButton.Enabled = !_busy && customerSummaryGrid.DataSource is not null;
    }

    private void SetStatus(string message)
    {
        statusLabel.Text = message;
    }

    private void ClearGrids()
    {
        workOrdersGrid.DataSource = null;
        customerSummaryGrid.DataSource = null;
        UpdateExportButtons();
    }

    private string DescribeConnectionSource()
    {
        return ConnectionStringProvider.IsUsingEnvironmentOverride()
            ? "Using the WORKORDERS_CONNECTION environment variable."
            : "Using the default LocalDB PracticeDb connection.";
    }

    private void ShowFriendlyError(string title, string message)
    {
        MessageBox.Show(
            this,
            message,
            title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        base.OnFormClosed(e);
    }
}
