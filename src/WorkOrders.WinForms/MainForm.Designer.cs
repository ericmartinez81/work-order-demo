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
    private Button exportButton = null!;
    private CheckBox sampleDataCheckBox = null!;
    private CheckBox showFiveDecimalsCheckBox = null!;
    private SplitContainer resultsSplit = null!;
    private Label workOrdersHeader = null!;
    private DataGridView workOrdersGrid = null!;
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
        exportButton = new Button();
        sampleDataCheckBox = new CheckBox();
        showFiveDecimalsCheckBox = new CheckBox();
        resultsSplit = new SplitContainer();
        workOrdersHeader = new Label();
        workOrdersGrid = new DataGridView();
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
        rootLayout.Size = new Size(1184, 619);
        rootLayout.TabIndex = 0;

        // filterPanel
        filterPanel.Controls.Add(startDateLabel);
        filterPanel.Controls.Add(startDatePicker);
        filterPanel.Controls.Add(endDateLabel);
        filterPanel.Controls.Add(endDatePicker);
        filterPanel.Controls.Add(loadButton);
        filterPanel.Controls.Add(exportButton);
        filterPanel.Controls.Add(sampleDataCheckBox);
        filterPanel.Controls.Add(showFiveDecimalsCheckBox);
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.Location = new Point(15, 15);
        filterPanel.Name = "filterPanel";
        filterPanel.Size = new Size(1154, 46);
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

        // exportButton
        exportButton.Enabled = false;
        exportButton.Location = new Point(560, 6);
        exportButton.Margin = new Padding(3, 6, 3, 3);
        exportButton.Name = "exportButton";
        exportButton.Size = new Size(96, 28);
        exportButton.TabIndex = 5;
        exportButton.Text = "Export...";
        exportButton.UseVisualStyleBackColor = true;
        exportButton.Click += exportButton_Click;

        // sampleDataCheckBox
        sampleDataCheckBox.AutoSize = true;
        sampleDataCheckBox.Checked = true;
        sampleDataCheckBox.CheckState = CheckState.Checked;
        sampleDataCheckBox.Location = new Point(662, 10);
        sampleDataCheckBox.Margin = new Padding(12, 10, 3, 3);
        sampleDataCheckBox.Name = "sampleDataCheckBox";
        sampleDataCheckBox.Size = new Size(196, 19);
        sampleDataCheckBox.TabIndex = 6;
        sampleDataCheckBox.Text = "Use Sample Data (no SQL Server)";
        sampleDataCheckBox.UseVisualStyleBackColor = true;
        sampleDataCheckBox.CheckedChanged += sampleDataCheckBox_CheckedChanged;

        // showFiveDecimalsCheckBox
        showFiveDecimalsCheckBox.Anchor = AnchorStyles.Left;
        showFiveDecimalsCheckBox.AutoSize = true;
        showFiveDecimalsCheckBox.Location = new Point(873, 10);
        showFiveDecimalsCheckBox.Margin = new Padding(12, 10, 3, 3);
        showFiveDecimalsCheckBox.Name = "showFiveDecimalsCheckBox";
        showFiveDecimalsCheckBox.Size = new Size(118, 19);
        showFiveDecimalsCheckBox.TabIndex = 7;
        showFiveDecimalsCheckBox.Text = "Show 5 decimals";
        showFiveDecimalsCheckBox.UseVisualStyleBackColor = true;
        showFiveDecimalsCheckBox.CheckedChanged += showFiveDecimalsCheckBox_CheckedChanged;

        // resultsSplit
        resultsSplit.Dock = DockStyle.Fill;
        resultsSplit.Location = new Point(15, 67);
        resultsSplit.Name = "resultsSplit";
        resultsSplit.Orientation = Orientation.Horizontal;
        resultsSplit.Panel1.Controls.Add(workOrdersGrid);
        resultsSplit.Panel1.Controls.Add(workOrdersHeader);
        resultsSplit.Panel1.Padding = new Padding(0, 0, 0, 6);
        resultsSplit.Panel2.Controls.Add(customerSummaryGrid);
        resultsSplit.Panel2.Controls.Add(customerSummaryHeader);
        resultsSplit.Panel2.Padding = new Padding(0, 6, 0, 0);
        resultsSplit.Size = new Size(1154, 548);
        resultsSplit.SplitterDistance = 280;
        resultsSplit.TabIndex = 1;

        // workOrdersHeader
        workOrdersHeader.Dock = DockStyle.Top;
        workOrdersHeader.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        workOrdersHeader.Location = new Point(0, 0);
        workOrdersHeader.Name = "workOrdersHeader";
        workOrdersHeader.Padding = new Padding(0, 0, 0, 4);
        workOrdersHeader.Size = new Size(1154, 24);
        workOrdersHeader.TabIndex = 0;
        workOrdersHeader.Text = "Work orders";

        // workOrdersGrid
        ConfigureReadOnlyGrid(workOrdersGrid, "workOrdersGrid");

        // customerSummaryHeader
        customerSummaryHeader.Dock = DockStyle.Top;
        customerSummaryHeader.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        customerSummaryHeader.Location = new Point(0, 6);
        customerSummaryHeader.Name = "customerSummaryHeader";
        customerSummaryHeader.Padding = new Padding(0, 0, 0, 4);
        customerSummaryHeader.Size = new Size(1154, 24);
        customerSummaryHeader.TabIndex = 0;
        customerSummaryHeader.Text = "Customer work-order summaries";

        // customerSummaryGrid
        ConfigureReadOnlyGrid(customerSummaryGrid, "customerSummaryGrid");

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 619);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1184, 22);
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
        ClientSize = new Size(1184, 641);
        Controls.Add(rootLayout);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1100, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Work Orders";
        rootLayout.ResumeLayout(false);
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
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
        grid.Location = new Point(0, 24);
        grid.MultiSelect = false;
        grid.Name = name;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.TabIndex = 1;
    }
}
