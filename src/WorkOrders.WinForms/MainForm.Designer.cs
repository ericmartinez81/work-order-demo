#nullable disable
namespace WorkOrders.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private TableLayoutPanel rootLayout = null!;
    private FlowLayoutPanel filterPanel = null!;
    private Label startDateLabel = null!;
    private DateTimePicker startDatePicker = null!;
    private Label endDateLabel = null!;
    private DateTimePicker endDatePicker = null!;
    private Button loadButton = null!;
    private CheckBox showFiveDecimalsCheckBox = null!;
    private Button exportWorkOrdersButton = null!;
    private Button exportCustomerSummaryButton = null!;
    private SplitContainer resultsSplit = null!;
    private TableLayoutPanel workOrdersHeaderPanel = null!;
    private Label workOrdersHeader = null!;
    private DataGridView workOrdersGrid = null!;
    private TableLayoutPanel customerSummaryHeaderPanel = null!;
    private Label customerSummaryHeader = null!;
    private DataGridView customerSummaryGrid = null!;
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
        filterPanel = new FlowLayoutPanel();
        startDateLabel = new Label();
        startDatePicker = new DateTimePicker();
        endDateLabel = new Label();
        endDatePicker = new DateTimePicker();
        loadButton = new Button();
        showFiveDecimalsCheckBox = new CheckBox();
        exportWorkOrdersButton = new Button();
        exportCustomerSummaryButton = new Button();
        resultsSplit = new SplitContainer();
        workOrdersHeaderPanel = new TableLayoutPanel();
        workOrdersHeader = new Label();
        workOrdersGrid = new DataGridView();
        customerSummaryHeaderPanel = new TableLayoutPanel();
        customerSummaryHeader = new Label();
        customerSummaryGrid = new DataGridView();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        rootLayout.SuspendLayout();
        filterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)resultsSplit).BeginInit();
        resultsSplit.Panel1.SuspendLayout();
        resultsSplit.Panel2.SuspendLayout();
        resultsSplit.SuspendLayout();
        workOrdersHeaderPanel.SuspendLayout();
        customerSummaryHeaderPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)workOrdersGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)customerSummaryGrid).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // rootLayout
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(filterPanel, 0, 0);
        rootLayout.Controls.Add(resultsSplit, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(12, 12, 12, 4);
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(984, 619);
        rootLayout.TabIndex = 0;

        // filterPanel
        filterPanel.Controls.Add(startDateLabel);
        filterPanel.Controls.Add(startDatePicker);
        filterPanel.Controls.Add(endDateLabel);
        filterPanel.Controls.Add(endDatePicker);
        filterPanel.Controls.Add(loadButton);
        filterPanel.Controls.Add(showFiveDecimalsCheckBox);
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.Location = new Point(15, 15);
        filterPanel.Name = "filterPanel";
        filterPanel.Size = new Size(954, 46);
        filterPanel.TabIndex = 0;
        filterPanel.WrapContents = false;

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
        showFiveDecimalsCheckBox.Anchor = AnchorStyles.Left;
        showFiveDecimalsCheckBox.AutoSize = true;
        showFiveDecimalsCheckBox.Location = new Point(560, 10);
        showFiveDecimalsCheckBox.Margin = new Padding(12, 10, 3, 3);
        showFiveDecimalsCheckBox.Name = "showFiveDecimalsCheckBox";
        showFiveDecimalsCheckBox.Size = new Size(118, 19);
        showFiveDecimalsCheckBox.TabIndex = 5;
        showFiveDecimalsCheckBox.Text = "Show 5 decimals";
        showFiveDecimalsCheckBox.UseVisualStyleBackColor = true;
        showFiveDecimalsCheckBox.CheckedChanged += showFiveDecimalsCheckBox_CheckedChanged;

        // exportWorkOrdersButton
        exportWorkOrdersButton.Anchor = AnchorStyles.Right;
        exportWorkOrdersButton.Enabled = false;
        exportWorkOrdersButton.Location = new Point(804, 2);
        exportWorkOrdersButton.Margin = new Padding(8, 0, 0, 0);
        exportWorkOrdersButton.Name = "exportWorkOrdersButton";
        exportWorkOrdersButton.Size = new Size(150, 28);
        exportWorkOrdersButton.TabIndex = 1;
        exportWorkOrdersButton.Text = "Export Work Orders";
        exportWorkOrdersButton.UseVisualStyleBackColor = true;
        exportWorkOrdersButton.Click += exportWorkOrdersButton_Click;

        // exportCustomerSummaryButton
        exportCustomerSummaryButton.Anchor = AnchorStyles.Right;
        exportCustomerSummaryButton.Enabled = false;
        exportCustomerSummaryButton.Location = new Point(774, 2);
        exportCustomerSummaryButton.Margin = new Padding(8, 0, 0, 0);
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
        resultsSplit.Panel1.Controls.Add(workOrdersHeaderPanel);
        resultsSplit.Panel1.Padding = new Padding(0, 0, 0, 6);
        resultsSplit.Panel2.Controls.Add(customerSummaryGrid);
        resultsSplit.Panel2.Controls.Add(customerSummaryHeaderPanel);
        resultsSplit.Panel2.Padding = new Padding(0, 6, 0, 0);
        resultsSplit.Size = new Size(954, 548);
        resultsSplit.SplitterDistance = 280;
        resultsSplit.TabIndex = 1;

        // workOrdersHeaderPanel
        workOrdersHeaderPanel.ColumnCount = 2;
        workOrdersHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        workOrdersHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        workOrdersHeaderPanel.Controls.Add(workOrdersHeader, 0, 0);
        workOrdersHeaderPanel.Controls.Add(exportWorkOrdersButton, 1, 0);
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
        workOrdersHeader.Size = new Size(796, 28);
        workOrdersHeader.TabIndex = 0;
        workOrdersHeader.Text = "Work orders";
        workOrdersHeader.TextAlign = ContentAlignment.MiddleLeft;

        // workOrdersGrid
        ConfigureReadOnlyGrid(workOrdersGrid, "workOrdersGrid");

        // customerSummaryHeaderPanel
        customerSummaryHeaderPanel.ColumnCount = 2;
        customerSummaryHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        customerSummaryHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        customerSummaryHeaderPanel.Controls.Add(customerSummaryHeader, 0, 0);
        customerSummaryHeaderPanel.Controls.Add(exportCustomerSummaryButton, 1, 0);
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
        customerSummaryHeader.Size = new Size(766, 28);
        customerSummaryHeader.TabIndex = 0;
        customerSummaryHeader.Text = "Customer work-order summaries";
        customerSummaryHeader.TextAlign = ContentAlignment.MiddleLeft;

        // customerSummaryGrid
        ConfigureReadOnlyGrid(customerSummaryGrid, "customerSummaryGrid");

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
        ClientSize = new Size(984, 641);
        Controls.Add(rootLayout);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(800, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Work Orders";
        rootLayout.ResumeLayout(false);
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        workOrdersHeaderPanel.ResumeLayout(false);
        customerSummaryHeaderPanel.ResumeLayout(false);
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
        grid.Location = new Point(0, 32);
        grid.MultiSelect = false;
        grid.Name = name;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.TabIndex = 1;
    }
}
