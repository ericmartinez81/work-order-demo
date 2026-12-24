using System.ComponentModel;
using Microsoft.Data.SqlClient;
using WorkOrders;

namespace WorkOrders.WinForms;

public partial class MainForm : Form
{
    private readonly string _connectionString;
    private readonly WorkOrderRepository? _repository;
    private CancellationTokenSource? _loadCts;
    private List<WorkOrderSummary> _loadedOrders = [];
    private List<CustomerWorkOrderSummary> _loadedSummaries = [];
    private bool _busy;
    private string? _workOrderSortColumn;
    private ListSortDirection _workOrderSortDirection = ListSortDirection.Ascending;
    private string? _summarySortColumn;
    private ListSortDirection _summarySortDirection = ListSortDirection.Ascending;
    private string? _customerAccountFilter;
    private int _summaryClickCount;
    private int _summaryClickRow = -1;
    private long _summaryClickTick;
    private readonly ToolTip _pastDueToolTip = new()
    {
        InitialDelay = 100,
        ReshowDelay = 50,
        AutoPopDelay = 8000,
        ShowAlways = true
    };
    private static readonly Color PastDueHighlight = Color.FromArgb(255, 246, 200);
    private static readonly Color PastDueHighlightSelected = Color.FromArgb(255, 232, 150);

    public MainForm()
    {
        InitializeComponent();
        pastDueLegendSwatch.BackColor = PastDueHighlight;

        _connectionString = ConnectionStringProvider.Resolve();
        startDatePicker.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        endDatePicker.Value = DateTime.Today;

        ConfigureWorkOrderGrid();
        ConfigureCustomerSummaryGrid();
        workOrdersGrid.ColumnHeaderMouseClick += workOrdersGrid_ColumnHeaderMouseClick;
        workOrdersGrid.CellFormatting += workOrdersGrid_CellFormatting;
        workOrdersGrid.CellMouseEnter += workOrdersGrid_CellMouseEnter;
        workOrdersGrid.CellMouseLeave += workOrdersGrid_CellMouseLeave;
        workOrdersGrid.MouseLeave += workOrdersGrid_MouseLeave;
        workOrdersGrid.SelectionChanged += workOrdersGrid_SelectionChanged;
        workOrdersGrid.ShowCellToolTips = false;
        customerSummaryGrid.ColumnHeaderMouseClick += customerSummaryGrid_ColumnHeaderMouseClick;
        customerSummaryGrid.CellClick += customerSummaryGrid_CellClick;
        customerSummaryGrid.CellDoubleClick += customerSummaryGrid_CellDoubleClick;
        customerSummaryGrid.CellFormatting += customerSummaryGrid_CellFormatting;
        ApplyNormalGridColors(customerSummaryGrid);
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

            if (cancellationToken.IsCancellationRequested || !CanUpdateUi)
            {
                return;
            }

            var orders = await ordersTask;
            var summaries = await summariesTask;

            if (!CanUpdateUi)
            {
                return;
            }

            _loadedOrders = orders;
            _loadedSummaries = summaries
                .OrderBy(row => row.AccountNumber)
                .ToList();
            _workOrderSortColumn = null;
            _summarySortColumn = null;
            _customerAccountFilter = null;
            ApplyWorkOrderView();
            ApplyCustomerSummaryView();
            UpdateExportButtons();

            var billedTotal = summaries.Sum(row => row.TotalWorkOrderAmount);
            var flaggedCount = orders.Count(order => order.IsPastDueFlagged);
            SetStatus(
                $"{orders.Count} work-order row(s), {summaries.Count} customer summary row(s). " +
                $"Customer total: {billedTotal.ToString(AmountFormat)}. " +
                $"{flaggedCount} past-due open work order(s).");
        }
        catch (OperationCanceledException)
        {
            SetStatus("Load cancelled.");
        }
        catch (ObjectDisposedException)
        {
            // The form closed while the query was still running.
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
            if (CanUpdateUi)
            {
                SetBusy(false);
            }
        }
    }

    private void ConfigureWorkOrderGrid()
    {
        workOrdersGrid.AutoGenerateColumns = false;
        workOrdersGrid.Columns.Clear();
        workOrdersGrid.Columns.Add(CreateTextColumn("AccountNumber", "Account Number", 120));
        workOrdersGrid.Columns.Add(CreateTextColumn("CustomerName", "Customer Name", 220));
        workOrdersGrid.Columns.Add(CreateTextColumn("CustomerStatus", "Customer Status", 140));
        workOrdersGrid.Columns.Add(CreateTextColumn("PastDueBalance", "Past Due Amount", 140, AmountFormat));
        workOrdersGrid.Columns.Add(CreateTextColumn("WorkOrderId", "Work Order No", 140));
        workOrdersGrid.Columns.Add(CreateTextColumn("Status", "Work Order Stat", 160));
        workOrdersGrid.Columns.Add(CreateTextColumn("DueDate", "Due Date", 120, "yyyy-MM-dd"));
        workOrdersGrid.Columns.Add(CreateTextColumn("Amount", "Work Order Amt", 150, AmountFormat));
    }

    private void ConfigureCustomerSummaryGrid()
    {
        customerSummaryGrid.AutoGenerateColumns = false;
        customerSummaryGrid.Columns.Clear();
        customerSummaryGrid.Columns.Add(CreateTextColumn("AccountNumber", "Account Number", 120));
        customerSummaryGrid.Columns.Add(CreateTextColumn("CustomerName", "Customer Name", 220));
        customerSummaryGrid.Columns.Add(CreateTextColumn("CustomerStatus", "Customer Status", 160));
        customerSummaryGrid.Columns.Add(CreateTextColumn("PastDueBalance", "Past-Due Balance", 140, AmountFormat));
        customerSummaryGrid.Columns.Add(CreateTextColumn("WorkOrderCount", "Work Orders", 120));
        var amountInRangeColumn = CreateTextColumn(
            "TotalWorkOrderAmount",
            "WO Amt in Range",
            200,
            AmountFormat);
        amountInRangeColumn.MinimumWidth = 140;
        customerSummaryGrid.Columns.Add(amountInRangeColumn);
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
            SortMode = DataGridViewColumnSortMode.Programmatic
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
        if (_loadedOrders.Count > 0)
        {
            ApplyWorkOrderView();
        }

        if (_loadedSummaries.Count > 0)
        {
            ApplyCustomerSummaryView();
        }
    }

    private void searchTextBox_TextChanged(object sender, EventArgs e)
    {
        if (!CanUpdateUi)
        {
            return;
        }

        ApplyWorkOrderView();
    }

    private void customerSummarySearchTextBox_TextChanged(object sender, EventArgs e)
    {
        if (!CanUpdateUi)
        {
            return;
        }

        ApplyCustomerSummaryView();
    }

    private void workOrdersGrid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.ColumnIndex < 0)
        {
            return;
        }

        var columnName = workOrdersGrid.Columns[e.ColumnIndex].Name;
        if (string.Equals(_workOrderSortColumn, columnName, StringComparison.Ordinal))
        {
            _workOrderSortDirection = _workOrderSortDirection == ListSortDirection.Ascending
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending;
        }
        else
        {
            _workOrderSortColumn = columnName;
            _workOrderSortDirection = ListSortDirection.Ascending;
        }

        ApplyWorkOrderView();
    }

    private void customerSummaryGrid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.ColumnIndex < 0)
        {
            return;
        }

        var columnName = customerSummaryGrid.Columns[e.ColumnIndex].Name;
        if (string.Equals(_summarySortColumn, columnName, StringComparison.Ordinal))
        {
            _summarySortDirection = _summarySortDirection == ListSortDirection.Ascending
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending;
        }
        else
        {
            _summarySortColumn = columnName;
            _summarySortDirection = ListSortDirection.Ascending;
        }

        ApplyCustomerSummaryView();
    }

    private void customerSummaryGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        if (IsSecondSummaryClick(e.RowIndex))
        {
            SelectSummaryRowOnly(e.RowIndex);
            return;
        }

        ToggleSummaryAccountFilter(e.RowIndex);
    }

    private void customerSummaryGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        SelectSummaryRowOnly(e.RowIndex);
    }

    private bool IsSecondSummaryClick(int rowIndex)
    {
        var now = Environment.TickCount64;
        var isSecond = _summaryClickCount > 0
            && _summaryClickRow == rowIndex
            && now - _summaryClickTick <= SystemInformation.DoubleClickTime;
        _summaryClickCount = isSecond ? 0 : 1;
        _summaryClickRow = rowIndex;
        _summaryClickTick = now;
        return isSecond;
    }

    private void SelectSummaryRowOnly(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= customerSummaryGrid.Rows.Count)
        {
            return;
        }

        customerSummaryGrid.ClearSelection();
        customerSummaryGrid.Rows[rowIndex].Selected = true;
    }

    private void ToggleSummaryAccountFilter(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= customerSummaryGrid.Rows.Count)
        {
            return;
        }

        if (customerSummaryGrid.Rows[rowIndex].DataBoundItem is not CustomerWorkOrderSummary summary)
        {
            return;
        }

        _customerAccountFilter = string.Equals(
            _customerAccountFilter,
            summary.AccountNumber,
            StringComparison.Ordinal)
            ? null
            : summary.AccountNumber;

        ApplyWorkOrderView();
        SyncSummarySelection();
    }

    private void workOrdersGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (!ReferenceEquals(sender, workOrdersGrid) || e.RowIndex < 0 || e.CellStyle is null)
        {
            return;
        }

        var style = new DataGridViewCellStyle(e.CellStyle);
        if (workOrdersGrid.Rows[e.RowIndex].DataBoundItem is WorkOrderSummary order
            && order.IsPastDueFlagged)
        {
            style.BackColor = PastDueHighlight;
            style.SelectionBackColor = PastDueHighlightSelected;
            style.SelectionForeColor = Color.Black;
        }
        else
        {
            style.BackColor = SystemColors.Window;
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
        }

        e.CellStyle = style;
    }

    private void customerSummaryGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (!ReferenceEquals(sender, customerSummaryGrid) || e.RowIndex < 0 || e.CellStyle is null)
        {
            return;
        }

        var style = new DataGridViewCellStyle(e.CellStyle);
        if (customerSummaryGrid.Rows[e.RowIndex].DataBoundItem is CustomerWorkOrderSummary summary
            && CustomerHasFlaggedOpenWorkOrder(summary.AccountNumber))
        {
            style.BackColor = PastDueHighlight;
            style.SelectionBackColor = PastDueHighlightSelected;
            style.SelectionForeColor = Color.Black;
        }
        else
        {
            style.BackColor = SystemColors.Window;
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
        }

        e.CellStyle = style;
    }

    private bool CustomerHasFlaggedOpenWorkOrder(string accountNumber)
    {
        return _loadedOrders.Any(order =>
            order.IsPastDueFlagged
            && string.Equals(order.AccountNumber, accountNumber, StringComparison.Ordinal));
    }

    private void workOrdersGrid_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
        {
            return;
        }

        if (workOrdersGrid.Rows[e.RowIndex].DataBoundItem is not WorkOrderSummary order
            || !order.IsPastDueFlagged)
        {
            _pastDueToolTip.Hide(workOrdersGrid);
            return;
        }

        var cellBounds = workOrdersGrid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
        _pastDueToolTip.Show(
            order.PastDueReason,
            workOrdersGrid,
            cellBounds.Left + 12,
            cellBounds.Bottom + 2,
            _pastDueToolTip.AutoPopDelay);
    }

    private void workOrdersGrid_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
    {
        _pastDueToolTip.Hide(workOrdersGrid);
    }

    private void workOrdersGrid_MouseLeave(object? sender, EventArgs e)
    {
        _pastDueToolTip.Hide(workOrdersGrid);
    }

    private static void ApplyNormalGridColors(DataGridView grid)
    {
        grid.DefaultCellStyle.BackColor = SystemColors.Window;
        grid.DefaultCellStyle.ForeColor = SystemColors.ControlText;
        grid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        grid.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        grid.RowsDefaultCellStyle.BackColor = SystemColors.Window;
        grid.RowsDefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        grid.RowsDefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        grid.AlternatingRowsDefaultCellStyle.BackColor = SystemColors.Window;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
    }

    private void workOrdersGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (!CanUpdateUi || _busy || workOrdersGrid.CurrentRow?.DataBoundItem is not WorkOrderSummary order)
        {
            return;
        }

        if (order.IsPastDueFlagged)
        {
            SetStatus($"Past-due flag: {order.PastDueReason}.");
        }
    }

    private void SyncSummarySelection()
    {
        customerSummaryGrid.ClearSelection();
        if (_customerAccountFilter is null)
        {
            return;
        }

        foreach (DataGridViewRow row in customerSummaryGrid.Rows)
        {
            if (row.DataBoundItem is CustomerWorkOrderSummary summary
                && string.Equals(summary.AccountNumber, _customerAccountFilter, StringComparison.Ordinal))
            {
                row.Selected = true;
                break;
            }
        }
    }

    private bool CanUpdateUi => !IsDisposed && !Disposing && IsHandleCreated;

    private void ApplyWorkOrderView()
    {
        if (!CanUpdateUi)
        {
            return;
        }

        IEnumerable<WorkOrderSummary> rows = _loadedOrders
            .Where(MatchesCustomerFilter)
            .Where(MatchesSearchText);
        rows = SortWorkOrders(rows);
        var visible = rows.ToList();
        workOrdersGrid.DataSource = visible;
        ApplySortGlyphs(workOrdersGrid, _workOrderSortColumn, _workOrderSortDirection);
        UpdateExportButtons();
        UpdateWorkOrderHeader(visible.Count);
        SyncSummarySelection();
    }

    private void ApplyCustomerSummaryView()
    {
        if (!CanUpdateUi)
        {
            return;
        }

        IEnumerable<CustomerWorkOrderSummary> rows = _loadedSummaries.Where(MatchesSummarySearchText);
        rows = SortCustomerSummaries(rows);
        var visible = rows.ToList();
        customerSummaryGrid.DataSource = visible;
        ApplySortGlyphs(customerSummaryGrid, _summarySortColumn, _summarySortDirection);
        UpdateExportButtons();
        UpdateCustomerSummaryHeader(visible.Count);
        SyncSummarySelection();
    }

    private bool MatchesCustomerFilter(WorkOrderSummary order)
    {
        return _customerAccountFilter is null
            || string.Equals(order.AccountNumber, _customerAccountFilter, StringComparison.Ordinal);
    }

    private bool MatchesSearchText(WorkOrderSummary order)
    {
        var search = searchTextBox.Text.Trim();
        if (search.Length == 0)
        {
            return true;
        }

        return VisibleWorkOrderTexts(order)
            .Any(text => text.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    private bool MatchesSummarySearchText(CustomerWorkOrderSummary summary)
    {
        var search = customerSummarySearchTextBox.Text.Trim();
        if (search.Length == 0)
        {
            return true;
        }

        return VisibleSummaryTexts(summary)
            .Any(text => text.Contains(search, StringComparison.OrdinalIgnoreCase));
    }

    private IEnumerable<string> VisibleSummaryTexts(CustomerWorkOrderSummary summary)
    {
        yield return summary.AccountNumber ?? string.Empty;
        yield return summary.CustomerName ?? string.Empty;
        yield return summary.CustomerStatus ?? string.Empty;
        yield return summary.PastDueBalance.ToString(AmountFormat);
        yield return summary.WorkOrderCount.ToString();
        yield return summary.TotalWorkOrderAmount.ToString(AmountFormat);
        yield return summary.EarliestDueDate.ToString("yyyy-MM-dd");
        yield return summary.LatestDueDate.ToString("yyyy-MM-dd");
    }

    private IEnumerable<string> VisibleWorkOrderTexts(WorkOrderSummary order)
    {
        yield return order.AccountNumber ?? string.Empty;
        yield return order.CustomerName ?? string.Empty;
        yield return order.CustomerStatus ?? string.Empty;
        yield return order.PastDueBalance?.ToString(AmountFormat) ?? string.Empty;
        yield return order.WorkOrderId?.ToString() ?? string.Empty;
        yield return order.Status ?? string.Empty;
        yield return order.DueDate?.ToString("yyyy-MM-dd") ?? string.Empty;
        yield return order.Amount?.ToString(AmountFormat) ?? string.Empty;
    }

    private IEnumerable<WorkOrderSummary> SortWorkOrders(IEnumerable<WorkOrderSummary> rows)
    {
        if (string.IsNullOrEmpty(_workOrderSortColumn))
        {
            return rows;
        }

        var ascending = _workOrderSortDirection == ListSortDirection.Ascending;
        return _workOrderSortColumn switch
        {
            "AccountNumber" => Order(rows, row => row.AccountNumber, ascending, StringComparer.OrdinalIgnoreCase),
            "CustomerName" => Order(rows, row => row.CustomerName, ascending, StringComparer.OrdinalIgnoreCase),
            "CustomerStatus" => Order(rows, row => row.CustomerStatus, ascending, StringComparer.OrdinalIgnoreCase),
            "PastDueBalance" => Order(rows, row => row.PastDueBalance, ascending),
            "WorkOrderId" => Order(rows, row => row.WorkOrderId, ascending),
            "Status" => Order(rows, row => row.Status, ascending, StringComparer.OrdinalIgnoreCase),
            "DueDate" => Order(rows, row => row.DueDate, ascending),
            "Amount" => Order(rows, row => row.Amount, ascending),
            _ => rows
        };
    }

    private IEnumerable<CustomerWorkOrderSummary> SortCustomerSummaries(
        IEnumerable<CustomerWorkOrderSummary> rows)
    {
        if (string.IsNullOrEmpty(_summarySortColumn))
        {
            return rows;
        }

        var ascending = _summarySortDirection == ListSortDirection.Ascending;
        return _summarySortColumn switch
        {
            "AccountNumber" => Order(rows, row => row.AccountNumber, ascending, StringComparer.OrdinalIgnoreCase),
            "CustomerName" => Order(rows, row => row.CustomerName, ascending, StringComparer.OrdinalIgnoreCase),
            "CustomerStatus" => Order(rows, row => row.CustomerStatus, ascending, StringComparer.OrdinalIgnoreCase),
            "PastDueBalance" => Order(rows, row => row.PastDueBalance, ascending),
            "WorkOrderCount" => Order(rows, row => row.WorkOrderCount, ascending),
            "TotalWorkOrderAmount" => Order(rows, row => row.TotalWorkOrderAmount, ascending),
            "EarliestDueDate" => Order(rows, row => row.EarliestDueDate, ascending),
            "LatestDueDate" => Order(rows, row => row.LatestDueDate, ascending),
            _ => rows
        };
    }

    private static IEnumerable<TRow> Order<TRow, TKey>(
        IEnumerable<TRow> rows,
        Func<TRow, TKey> keySelector,
        bool ascending,
        IComparer<TKey>? comparer = null)
    {
        return ascending
            ? rows.OrderBy(keySelector, comparer)
            : rows.OrderByDescending(keySelector, comparer);
    }

    private static void ApplySortGlyphs(
        DataGridView grid,
        string? sortColumn,
        ListSortDirection direction)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.HeaderCell.SortGlyphDirection = string.Equals(column.Name, sortColumn, StringComparison.Ordinal)
                ? direction == ListSortDirection.Ascending
                    ? System.Windows.Forms.SortOrder.Ascending
                    : System.Windows.Forms.SortOrder.Descending
                : System.Windows.Forms.SortOrder.None;
        }
    }

    private void UpdateWorkOrderHeader(int visibleCount)
    {
        var flaggedCount = _loadedOrders.Count(order => order.IsPastDueFlagged);
        var header = visibleCount == _loadedOrders.Count
            ? "Work orders"
            : $"Work orders ({visibleCount} of {_loadedOrders.Count})";
        workOrdersHeader.Text = flaggedCount == 0
            ? header
            : $"{header}  ·  {flaggedCount} past-due flag(s)";
    }

    private void UpdateCustomerSummaryHeader(int visibleCount)
    {
        customerSummaryHeader.Text = visibleCount == _loadedSummaries.Count
            ? "Customer work-order summaries"
            : $"Customer work-order summaries ({visibleCount} of {_loadedSummaries.Count})";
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

        if (workOrdersGrid.Columns["PastDueBalance"] is DataGridViewColumn workOrderPastDueColumn)
        {
            workOrderPastDueColumn.DefaultCellStyle.Format = format;
        }

        if (customerSummaryGrid.Columns["TotalWorkOrderAmount"] is DataGridViewColumn totalColumn)
        {
            totalColumn.DefaultCellStyle.Format = format;
        }

        if (customerSummaryGrid.Columns["PastDueBalance"] is DataGridViewColumn summaryPastDueColumn)
        {
            summaryPastDueColumn.DefaultCellStyle.Format = format;
        }

        workOrdersGrid.Refresh();
        customerSummaryGrid.Refresh();
    }

    private void SetBusy(bool busy)
    {
        if (!CanUpdateUi)
        {
            return;
        }

        _busy = busy;
        loadButton.Enabled = !busy;
        startDatePicker.Enabled = !busy;
        endDatePicker.Enabled = !busy;
        showFiveDecimalsCheckBox.Enabled = !busy;
        searchTextBox.Enabled = !busy;
        customerSummarySearchTextBox.Enabled = !busy;
        UpdateExportButtons();
        UseWaitCursor = busy;
        loadButton.Text = busy ? "Loading..." : "Load";
    }

    private void UpdateExportButtons()
    {
        if (!CanUpdateUi)
        {
            return;
        }

        exportWorkOrdersButton.Enabled = !_busy && workOrdersGrid.DataSource is not null;
        exportCustomerSummaryButton.Enabled = !_busy && customerSummaryGrid.DataSource is not null;
    }

    private void SetStatus(string message)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }

        statusLabel.Text = message;
    }

    private void ClearGrids()
    {
        if (!CanUpdateUi)
        {
            return;
        }

        _loadedOrders = [];
        _loadedSummaries = [];
        _customerAccountFilter = null;
        workOrdersGrid.DataSource = null;
        customerSummaryGrid.DataSource = null;
        workOrdersHeader.Text = "Work orders";
        customerSummaryHeader.Text = "Customer work-order summaries";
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
        if (!CanUpdateUi)
        {
            return;
        }

        MessageBox.Show(
            this,
            message,
            title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _loadCts?.Cancel();
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = null;
        _pastDueToolTip.Dispose();
        base.OnFormClosed(e);
    }
}
