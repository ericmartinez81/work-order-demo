using Microsoft.Data.SqlClient;
using WorkOrders;

namespace WorkOrders.WinForms;

public partial class MainForm : Form
{
    private readonly SampleWorkOrderRepository _sampleRepository = new();
    private readonly string _connectionString;
    private WorkOrderRepository? _sqlRepository;
    private CancellationTokenSource? _loadCts;
    private bool _startupLoadPending = true;
    private List<WorkOrderSummary> _loadedOrders = [];
    private List<CustomerWorkOrderSummary> _loadedSummaries = [];
    private bool _hasLoadedResults;

    public MainForm()
    {
        InitializeComponent();

        _connectionString = ConnectionStringProvider.Resolve();
        // Default to December 2026 so the built-in sample rows appear immediately.
        startDatePicker.Value = new DateTime(2026, 12, 1);
        endDatePicker.Value = new DateTime(2026, 12, 31);

        ConfigureWorkOrderGrid();
        ConfigureCustomerSummaryGrid();
        SetStatus("Sample data is selected. Loading work orders...");
        Shown += MainForm_Shown;
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        if (!_startupLoadPending)
        {
            return;
        }

        _startupLoadPending = false;
        await LoadWorkOrdersAsync();
    }

    private async void loadButton_Click(object sender, EventArgs e)
    {
        await LoadWorkOrdersAsync();
    }

    private void exportButton_Click(object sender, EventArgs e)
    {
        ExportLoadedResults();
    }

    private async void sampleDataCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        if (_startupLoadPending)
        {
            return;
        }

        await LoadWorkOrdersAsync();
    }

    private async Task LoadWorkOrdersAsync()
    {
        var startDate = startDatePicker.Value.Date;
        var endDate = endDatePicker.Value.Date;
        if (endDate < startDate)
        {
            ShowFriendlyError(
                "Invalid date range",
                "End date must be on or after the start date.");
            return;
        }

        var useSampleData = sampleDataCheckBox.Checked;
        if (!useSampleData && !TryGetSqlRepository(out _, out var configurationError))
        {
            ClearGrids();
            SetStatus("SQL Server connection string is not configured.");
            ShowFriendlyError("Connection string not configured", configurationError);
            return;
        }

        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        var cancellationToken = _loadCts.Token;

        SetBusy(true);
        SetStatus(
            useSampleData
                ? $"Loading sample work orders from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}..."
                : $"Loading work orders from SQL Server for {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}...");

        try
        {
            Task<List<WorkOrderSummary>> ordersTask;
            Task<List<CustomerWorkOrderSummary>> summariesTask;

            if (useSampleData)
            {
                ordersTask = _sampleRepository.GetWorkOrdersBetweenAsync(
                    startDate,
                    endDate,
                    cancellationToken);
                summariesTask = _sampleRepository.GetCustomerWorkOrderSummaryBetweenAsync(
                    startDate,
                    endDate,
                    cancellationToken);
            }
            else
            {
                ordersTask = _sqlRepository!.GetWorkOrdersBetweenAsync(
                    startDate,
                    endDate,
                    cancellationToken);
                summariesTask = _sqlRepository.GetCustomerWorkOrderSummaryBetweenAsync(
                    startDate,
                    endDate,
                    cancellationToken);
            }

            await Task.WhenAll(ordersTask, summariesTask);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            var orders = await ordersTask;
            var summaries = await summariesTask;

            _loadedOrders = orders;
            _loadedSummaries = summaries
                .OrderBy(row => row.AccountNumber)
                .ToList();
            _hasLoadedResults = true;

            workOrdersGrid.DataSource = _loadedOrders;
            customerSummaryGrid.DataSource = _loadedSummaries;

            var billedTotal = summaries.Sum(row => row.TotalWorkOrderAmount);
            var source = useSampleData ? "sample data" : "SQL Server";
            SetStatus(
                $"{orders.Count} work-order row(s), {summaries.Count} customer summary row(s) from {source}. " +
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
                "Leave \"Use Sample Data (no SQL Server)\" checked to browse the built-in demo rows." +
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

    private bool TryGetSqlRepository(out WorkOrderRepository? repository, out string errorMessage)
    {
        repository = _sqlRepository;
        errorMessage = string.Empty;

        if (repository is not null)
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            errorMessage =
                "Set the WORKORDERS_CONNECTION environment variable, or use the default " +
                "LocalDB PracticeDb connection string, then try SQL Server again.";
            return false;
        }

        try
        {
            _sqlRepository = new WorkOrderRepository(_connectionString);
            repository = _sqlRepository;
            return true;
        }
        catch (ArgumentException ex)
        {
            errorMessage = ex.Message;
            return false;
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
        loadButton.Enabled = !busy;
        startDatePicker.Enabled = !busy;
        endDatePicker.Enabled = !busy;
        sampleDataCheckBox.Enabled = !busy;
        showFiveDecimalsCheckBox.Enabled = !busy;
        exportButton.Enabled = !busy && _hasLoadedResults;
        UseWaitCursor = busy;
        loadButton.Text = busy ? "Loading..." : "Load";
    }

    private void SetStatus(string message)
    {
        statusLabel.Text = message;
    }

    private void ClearGrids()
    {
        workOrdersGrid.DataSource = null;
        customerSummaryGrid.DataSource = null;
        _loadedOrders = [];
        _loadedSummaries = [];
        _hasLoadedResults = false;
        exportButton.Enabled = false;
    }

    private void ExportLoadedResults()
    {
        if (!_hasLoadedResults)
        {
            ShowFriendlyError(
                "Nothing to export",
                "Load work orders for a date range before exporting.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export work orders",
            Filter = WorkOrderExport.SaveDialogFilter,
            FilterIndex = 1,
            DefaultExt = "xlsx",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = WorkOrderExport.DefaultFileName(
                startDatePicker.Value.Date,
                endDatePicker.Value.Date,
                ".xlsx")
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            WorkOrderExport.Export(dialog.FileName, _loadedOrders, _loadedSummaries);
            var exportedRows = Path.GetExtension(dialog.FileName)
                .Equals(".csv", StringComparison.OrdinalIgnoreCase)
                ? _loadedOrders.Count
                : _loadedOrders.Count + _loadedSummaries.Count;
            SetStatus($"Exported {exportedRows} row(s) to {dialog.FileName}.");
        }
        catch (IOException ex)
        {
            SetStatus("Export failed because the file could not be written.");
            ShowFriendlyError(
                "Export failed",
                "The file could not be saved. Close it if it is open in Excel or another program, then try again." +
                Environment.NewLine + Environment.NewLine +
                ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            SetStatus("Export failed because access to the file was denied.");
            ShowFriendlyError(
                "Export failed",
                "The application does not have permission to write that file." +
                Environment.NewLine + Environment.NewLine +
                ex.Message);
        }
        catch (Exception ex)
        {
            SetStatus("Export failed.");
            ShowFriendlyError("Export failed", ex.Message);
        }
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
