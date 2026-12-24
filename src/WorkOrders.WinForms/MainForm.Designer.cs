#nullable disable
namespace WorkOrders.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel filterPanel = null!;
    private FlowLayoutPanel leftFilterPanel = null!;
    private Label startDateLabel = null!;
    private DateTimePicker startDatePicker = null!;
    private Label endDateLabel = null!;
    private DateTimePicker endDatePicker = null!;
    private Button loadButton = null!;
    private CheckBox showFiveDecimalsCheckBox = null!;
    private Label searchLabel = null!;
    private TextBox searchTextBox = null!;
    private Button exportWorkOrdersButton = null!;
    private Button exportCustomerSummaryButton = null!;
    private SplitContainer resultsSplit = null!;
    private TableLayoutPanel workOrdersHeaderPanel = null!;
    private Label workOrdersHeader = null!;
    private Panel workOrdersSearchPanel = null!;
    private DataGridView workOrdersGrid = null!;
    private TableLayoutPanel customerSummaryHeaderPanel = null!;
    private Label customerSummaryHeader = null!;
    private Panel customerSummarySearchPanel = null!;
    private Label customerSummarySearchLabel = null!;
    private TextBox customerSummarySearchTextBox = null!;
    private DataGridView customerSummaryGrid = null!;
    private FlowLayoutPanel pastDueLegendPanel = null!;
    private Panel pastDueLegendSwatch = null!;
    private Label pastDueLegendLabel = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        filterPanel = new TableLayoutPanel();
        leftFilterPanel = new FlowLayoutPanel();
        startDateLabel = new Label();
        startDatePicker = new DateTimePicker();
        endDateLabel = new Label();
        endDatePicker = new DateTimePicker();
        loadButton = new Button();
        showFiveDecimalsCheckBox = new CheckBox();
        searchLabel = new Label();
        searchTextBox = new TextBox();
        exportWorkOrdersButton = new Button();
        exportCustomerSummaryButton = new Button();
        resultsSplit = new SplitContainer();
        workOrdersHeaderPanel = new TableLayoutPanel();
        workOrdersHeader = new Label();
        workOrdersSearchPanel = new Panel();
        workOrdersGrid = new DataGridView();
        customerSummaryHeaderPanel = new TableLayoutPanel();
        customerSummaryHeader = new Label();
        customerSummarySearchPanel = new Panel();
        customerSummarySearchLabel = new Label();
        customerSummarySearchTextBox = new TextBox();
        customerSummaryGrid = new DataGridView();
        pastDueLegendPanel = new FlowLayoutPanel();
        pastDueLegendSwatch = new Panel();
        pastDueLegendLabel = new Label();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        rootLayout.SuspendLayout();
        filterPanel.SuspendLayout();
        leftFilterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)resultsSplit).BeginInit();
        resultsSplit.Panel1.SuspendLayout();
        resultsSplit.Panel2.SuspendLayout();
        resultsSplit.SuspendLayout();
        workOrdersHeaderPanel.SuspendLayout();
        workOrdersSearchPanel.SuspendLayout();
        customerSummaryHeaderPanel.SuspendLayout();
        customerSummarySearchPanel.SuspendLayout();
        pastDueLegendPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)workOrdersGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)customerSummaryGrid).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // rootLayout
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(filterPanel, 0, 0);
        rootLayout.Controls.Add(resultsSplit, 0, 1);
        rootLayout.Controls.Add(pastDueLegendPanel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(12, 12, 12, 4);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        rootLayout.Size = new Size(984, 619);
        rootLayout.TabIndex = 0;

        // filterPanel
        filterPanel.ColumnCount = 3;
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filterPanel.Controls.Add(leftFilterPanel, 0, 0);
        filterPanel.Controls.Add(showFiveDecimalsCheckBox, 2, 0);
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.Location = new Point(15, 15);
        filterPanel.Name = "filterPanel";
        filterPanel.RowCount = 1;
        filterPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterPanel.Size = new Size(954, 46);
        filterPanel.TabIndex = 0;

        // leftFilterPanel
        leftFilterPanel.AutoSize = true;
        leftFilterPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        leftFilterPanel.Controls.Add(startDateLabel);
        leftFilterPanel.Controls.Add(startDatePicker);
        leftFilterPanel.Controls.Add(endDateLabel);
        leftFilterPanel.Controls.Add(endDatePicker);
        leftFilterPanel.Controls.Add(loadButton);
        leftFilterPanel.Dock = DockStyle.Fill;
        leftFilterPanel.Location = new Point(0, 0);
        leftFilterPanel.Margin = new Padding(0);
        leftFilterPanel.Name = "leftFilterPanel";
        leftFilterPanel.Size = new Size(560, 46);
        leftFilterPanel.TabIndex = 0;
        leftFilterPanel.WrapContents = false;

        // startDateLabel
        startDateLabel.Anchor = AnchorStyles.Left;
        startDateLabel.AutoSize = true;
        startDateLabel.Location = new Point(3, 12);
        startDateLabel.Margin = new Padding(3, 10, 8, 3);
        startDateLabel.Name = "startDateLabel";
        startDateLabel.Size = new Size(61, 15);
        startDateLabel.TabIndex = 0;
        startDateLabel.Text = "Start date";

        // startDatePicker
        startDatePicker.Format = DateTimePickerFormat.Short;
        startDatePicker.Location = new Point(75, 8);
        startDatePicker.Margin = new Padding(3, 8, 16, 3);
        startDatePicker.Name = "startDatePicker";
        startDatePicker.Size = new Size(140, 23);
        startDatePicker.TabIndex = 1;

        // endDateLabel
        endDateLabel.Anchor = AnchorStyles.Left;
        endDateLabel.AutoSize = true;
        endDateLabel.Location = new Point(234, 12);
        endDateLabel.Margin = new Padding(3, 10, 8, 3);
        endDateLabel.Name = "endDateLabel";
        endDateLabel.Size = new Size(54, 15);
        endDateLabel.TabIndex = 2;
        endDateLabel.Text = "End date";

        // endDatePicker
        endDatePicker.Format = DateTimePickerFormat.Short;
        endDatePicker.Location = new Point(299, 8);
        endDatePicker.Margin = new Padding(3, 8, 16, 3);
        endDatePicker.Name = "endDatePicker";
        endDatePicker.Size = new Size(140, 23);
        endDatePicker.TabIndex = 3;

        // loadButton
        loadButton.Location = new Point(458, 6);
        loadButton.Margin = new Padding(3, 6, 3, 3);
        loadButton.Name = "loadButton";
        loadButton.Size = new Size(96, 28);
        loadButton.TabIndex = 4;
        loadButton.Text = "Load";
        loadButton.UseVisualStyleBackColor = true;
        loadButton.Click += loadButton_Click;

        // showFiveDecimalsCheckBox
        showFiveDecimalsCheckBox.Anchor = AnchorStyles.Right;
        showFiveDecimalsCheckBox.AutoSize = true;
        showFiveDecimalsCheckBox.Location = new Point(760, 13);
        showFiveDecimalsCheckBox.Margin = new Padding(12, 10, 3, 3);
        showFiveDecimalsCheckBox.Name = "showFiveDecimalsCheckBox";
        showFiveDecimalsCheckBox.Size = new Size(168, 19);
        showFiveDecimalsCheckBox.TabIndex = 5;
        showFiveDecimalsCheckBox.Text = "Show 5 decimals - for CA and NY";
        showFiveDecimalsCheckBox.UseVisualStyleBackColor = true;
        showFiveDecimalsCheckBox.CheckedChanged += showFiveDecimalsCheckBox_CheckedChanged;

        // searchLabel
        searchLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        searchLabel.AutoSize = true;
        searchLabel.Location = new Point(0, 8);
        searchLabel.Margin = new Padding(0);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(45, 15);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "Search";
        searchLabel.TextAlign = ContentAlignment.MiddleLeft;

        // searchTextBox
        searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        searchTextBox.AutoCompleteMode = AutoCompleteMode.None;
        searchTextBox.AutoCompleteSource = AutoCompleteSource.None;
        searchTextBox.Location = new Point(57, 4);
        searchTextBox.Margin = new Padding(0);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = string.Empty;
        searchTextBox.Size = new Size(240, 23);
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += searchTextBox_TextChanged;

        // exportWorkOrdersButton
        exportWorkOrdersButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        exportWorkOrdersButton.Enabled = false;
        exportWorkOrdersButton.Location = new Point(804, 2);
        exportWorkOrdersButton.Margin = new Padding(0);
        exportWorkOrdersButton.Name = "exportWorkOrdersButton";
        exportWorkOrdersButton.Size = new Size(150, 28);
        exportWorkOrdersButton.TabIndex = 2;
        exportWorkOrdersButton.Text = "Export Work Orders";
        exportWorkOrdersButton.UseVisualStyleBackColor = true;
        exportWorkOrdersButton.Click += exportWorkOrdersButton_Click;

        // exportCustomerSummaryButton
        exportCustomerSummaryButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        exportCustomerSummaryButton.Enabled = false;
        exportCustomerSummaryButton.Location = new Point(774, 2);
        exportCustomerSummaryButton.Margin = new Padding(0);
        exportCustomerSummaryButton.Name = "exportCustomerSummaryButton";
        exportCustomerSummaryButton.Size = new Size(180, 28);
        exportCustomerSummaryButton.TabIndex = 1;
        exportCustomerSummaryButton.Text = "Export Customer Summary";
        exportCustomerSummaryButton.UseVisualStyleBackColor = true;
        exportCustomerSummaryButton.Click += exportCustomerSummaryButton_Click;

        // resultsSplit
        resultsSplit.Dock = DockStyle.Fill;
        resultsSplit.Location = new Point(15, 67);
        resultsSplit.Name = "resultsSplit";
        resultsSplit.Orientation = Orientation.Horizontal;
        resultsSplit.Panel1.Controls.Add(workOrdersGrid);
        resultsSplit.Panel1.Controls.Add(workOrdersSearchPanel);
        resultsSplit.Panel1.Controls.Add(workOrdersHeaderPanel);
        resultsSplit.Panel1.Padding = new Padding(0, 0, 0, 6);
        resultsSplit.Panel2.Controls.Add(customerSummaryGrid);
        resultsSplit.Panel2.Controls.Add(customerSummarySearchPanel);
        resultsSplit.Panel2.Controls.Add(customerSummaryHeaderPanel);
        resultsSplit.Panel2.Padding = new Padding(0, 6, 0, 0);
        resultsSplit.Size = new Size(954, 548);
        resultsSplit.SplitterDistance = 312;
        resultsSplit.TabIndex = 1;

        // workOrdersHeaderPanel
        workOrdersHeaderPanel.ColumnCount = 1;
        workOrdersHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        workOrdersHeaderPanel.Controls.Add(workOrdersHeader, 0, 0);
        workOrdersHeaderPanel.Dock = DockStyle.Top;
        workOrdersHeaderPanel.Location = new Point(0, 0);
        workOrdersHeaderPanel.Margin = new Padding(0);
        workOrdersHeaderPanel.Name = "workOrdersHeaderPanel";
        workOrdersHeaderPanel.Padding = new Padding(0, 0, 0, 4);
        workOrdersHeaderPanel.RowCount = 1;
        workOrdersHeaderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        workOrdersHeaderPanel.Size = new Size(954, 32);
        workOrdersHeaderPanel.TabIndex = 0;

        // workOrdersHeader
        workOrdersHeader.Dock = DockStyle.Fill;
        workOrdersHeader.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        workOrdersHeader.Location = new Point(0, 0);
        workOrdersHeader.Margin = new Padding(0);
        workOrdersHeader.Name = "workOrdersHeader";
        workOrdersHeader.Size = new Size(954, 28);
        workOrdersHeader.TabIndex = 0;
        workOrdersHeader.Text = "Work orders";
        workOrdersHeader.TextAlign = ContentAlignment.MiddleLeft;

        // workOrdersSearchPanel
        workOrdersSearchPanel.Controls.Add(searchLabel);
        workOrdersSearchPanel.Controls.Add(searchTextBox);
        workOrdersSearchPanel.Controls.Add(exportWorkOrdersButton);
        workOrdersSearchPanel.Dock = DockStyle.Top;
        workOrdersSearchPanel.Location = new Point(0, 32);
        workOrdersSearchPanel.Margin = new Padding(0);
        workOrdersSearchPanel.Name = "workOrdersSearchPanel";
        workOrdersSearchPanel.Padding = new Padding(0);
        workOrdersSearchPanel.Size = new Size(954, 32);
        workOrdersSearchPanel.TabIndex = 1;

        // workOrdersGrid
        ConfigureReadOnlyGrid(workOrdersGrid, "workOrdersGrid");

        // customerSummaryHeaderPanel
        customerSummaryHeaderPanel.ColumnCount = 1;
        customerSummaryHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        customerSummaryHeaderPanel.Controls.Add(customerSummaryHeader, 0, 0);
        customerSummaryHeaderPanel.Dock = DockStyle.Top;
        customerSummaryHeaderPanel.Location = new Point(0, 6);
        customerSummaryHeaderPanel.Margin = new Padding(0);
        customerSummaryHeaderPanel.Name = "customerSummaryHeaderPanel";
        customerSummaryHeaderPanel.Padding = new Padding(0, 0, 0, 4);
        customerSummaryHeaderPanel.RowCount = 1;
        customerSummaryHeaderPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        customerSummaryHeaderPanel.Size = new Size(954, 32);
        customerSummaryHeaderPanel.TabIndex = 0;

        // customerSummaryHeader
        customerSummaryHeader.Dock = DockStyle.Fill;
        customerSummaryHeader.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        customerSummaryHeader.Location = new Point(0, 0);
        customerSummaryHeader.Margin = new Padding(0);
        customerSummaryHeader.Name = "customerSummaryHeader";
        customerSummaryHeader.Size = new Size(954, 28);
        customerSummaryHeader.TabIndex = 0;
        customerSummaryHeader.Text = "Customer work-order summaries";
        customerSummaryHeader.TextAlign = ContentAlignment.MiddleLeft;

        // customerSummarySearchPanel
        customerSummarySearchPanel.Controls.Add(customerSummarySearchLabel);
        customerSummarySearchPanel.Controls.Add(customerSummarySearchTextBox);
        customerSummarySearchPanel.Controls.Add(exportCustomerSummaryButton);
        customerSummarySearchPanel.Dock = DockStyle.Top;
        customerSummarySearchPanel.Location = new Point(0, 38);
        customerSummarySearchPanel.Margin = new Padding(0);
        customerSummarySearchPanel.Name = "customerSummarySearchPanel";
        customerSummarySearchPanel.Padding = new Padding(0);
        customerSummarySearchPanel.Size = new Size(954, 32);
        customerSummarySearchPanel.TabIndex = 1;

        // customerSummarySearchLabel
        customerSummarySearchLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        customerSummarySearchLabel.AutoSize = true;
        customerSummarySearchLabel.Location = new Point(0, 8);
        customerSummarySearchLabel.Margin = new Padding(0);
        customerSummarySearchLabel.Name = "customerSummarySearchLabel";
        customerSummarySearchLabel.Size = new Size(45, 15);
        customerSummarySearchLabel.TabIndex = 0;
        customerSummarySearchLabel.Text = "Search";
        customerSummarySearchLabel.TextAlign = ContentAlignment.MiddleLeft;

        // customerSummarySearchTextBox
        customerSummarySearchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        customerSummarySearchTextBox.AutoCompleteMode = AutoCompleteMode.None;
        customerSummarySearchTextBox.AutoCompleteSource = AutoCompleteSource.None;
        customerSummarySearchTextBox.Location = new Point(57, 4);
        customerSummarySearchTextBox.Margin = new Padding(0);
        customerSummarySearchTextBox.Name = "customerSummarySearchTextBox";
        customerSummarySearchTextBox.PlaceholderText = string.Empty;
        customerSummarySearchTextBox.Size = new Size(240, 23);
        customerSummarySearchTextBox.TabIndex = 1;
        customerSummarySearchTextBox.TextChanged += customerSummarySearchTextBox_TextChanged;

        // customerSummaryGrid
        ConfigureReadOnlyGrid(customerSummaryGrid, "customerSummaryGrid");

        // pastDueLegendPanel
        pastDueLegendPanel.Controls.Add(pastDueLegendSwatch);
        pastDueLegendPanel.Controls.Add(pastDueLegendLabel);
        pastDueLegendPanel.Dock = DockStyle.Fill;
        pastDueLegendPanel.Location = new Point(15, 615);
        pastDueLegendPanel.Margin = new Padding(3, 2, 3, 0);
        pastDueLegendPanel.Name = "pastDueLegendPanel";
        pastDueLegendPanel.Size = new Size(954, 24);
        pastDueLegendPanel.TabIndex = 2;
        pastDueLegendPanel.WrapContents = false;

        // pastDueLegendSwatch
        pastDueLegendSwatch.BackColor = Color.FromArgb(255, 246, 200);
        pastDueLegendSwatch.BorderStyle = BorderStyle.FixedSingle;
        pastDueLegendSwatch.Location = new Point(3, 4);
        pastDueLegendSwatch.Margin = new Padding(3, 4, 8, 3);
        pastDueLegendSwatch.Name = "pastDueLegendSwatch";
        pastDueLegendSwatch.Size = new Size(16, 16);
        pastDueLegendSwatch.TabIndex = 0;

        // pastDueLegendLabel
        pastDueLegendLabel.Anchor = AnchorStyles.Left;
        pastDueLegendLabel.AutoSize = true;
        pastDueLegendLabel.Location = new Point(30, 5);
        pastDueLegendLabel.Margin = new Padding(3, 5, 3, 3);
        pastDueLegendLabel.Name = "pastDueLegendLabel";
        pastDueLegendLabel.Size = new Size(430, 15);
        pastDueLegendLabel.TabIndex = 1;
        pastDueLegendLabel.Text = "Pale yellow highlight on both grids: open work order, or customer with a flagged open work order, for past-due balance or suspend non-pay.";
        pastDueLegendLabel.TextAlign = ContentAlignment.MiddleLeft;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 619);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(984, 22);
        statusStrip.TabIndex = 1;
        statusStrip.Text = "statusStrip";

        // statusLabel
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(39, 17);
        statusLabel.Spring = true;
        statusLabel.Text = "Ready";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;

        // MainForm
        AcceptButton = loadButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 669);
        Controls.Add(rootLayout);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(860, 548);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Work Orders";
        rootLayout.ResumeLayout(false);
        leftFilterPanel.ResumeLayout(false);
        leftFilterPanel.PerformLayout();
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        workOrdersHeaderPanel.ResumeLayout(false);
        workOrdersSearchPanel.ResumeLayout(false);
        workOrdersSearchPanel.PerformLayout();
        customerSummaryHeaderPanel.ResumeLayout(false);
        customerSummarySearchPanel.ResumeLayout(false);
        customerSummarySearchPanel.PerformLayout();
        pastDueLegendPanel.ResumeLayout(false);
        pastDueLegendPanel.PerformLayout();
        resultsSplit.Panel1.ResumeLayout(false);
        resultsSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)resultsSplit).EndInit();
        resultsSplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)workOrdersGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)customerSummaryGrid).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void ConfigureReadOnlyGrid(DataGridView grid, string name)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.BorderStyle = BorderStyle.Fixed3D;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(0, 64);
        grid.MultiSelect = false;
        grid.Name = name;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.TabIndex = 1;
    }
}
