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
    private FlowLayoutPanel rightFilterPanel = null!;
    private CheckBox highlightPastDueCheckBox = null!;
    private CheckBox showFiveDecimalsCheckBox = null!;
    private Label searchLabel = null!;
    private TextBox searchTextBox = null!;
    private Button exportWorkOrdersButton = null!;
    private Button exportCustomerSummaryButton = null!;
    private Panel customerSummarySection = null!;
    private TableLayoutPanel workOrderDetailPanel = null!;
    private Label workOrderDetailHeader = null!;
    private TableLayoutPanel workOrderDetailMetaPanel = null!;
    private Label workOrderDetailNumberLabel = null!;
    private Label workOrderDetailAmountLabel = null!;
    private Label workOrderDetailLinesLabel = null!;
    private DataGridView workOrderServicesGrid = null!;
    private Label workOrderServicesTotalLabel = null!;
    private Panel workOrdersSection = null!;
    private TableLayoutPanel workOrdersHeaderPanel = null!;
    private Label workOrdersHeader = null!;
    private Panel workOrdersSearchPanel = null!;
    private DataGridView workOrdersGrid = null!;
    private TableLayoutPanel customerSummaryHeaderPanel = null!;
    private Label customerSummaryHeader = null!;
    private Label pastDueAccountsLabel = null!;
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
        rightFilterPanel = new FlowLayoutPanel();
        highlightPastDueCheckBox = new CheckBox();
        showFiveDecimalsCheckBox = new CheckBox();
        searchLabel = new Label();
        searchTextBox = new TextBox();
        exportWorkOrdersButton = new Button();
        exportCustomerSummaryButton = new Button();
        customerSummarySection = new Panel();
        workOrderDetailPanel = new TableLayoutPanel();
        workOrderDetailHeader = new Label();
        workOrderDetailMetaPanel = new TableLayoutPanel();
        workOrderDetailNumberLabel = new Label();
        workOrderDetailAmountLabel = new Label();
        workOrderDetailLinesLabel = new Label();
        workOrderServicesGrid = new DataGridView();
        workOrderServicesTotalLabel = new Label();
        workOrdersSection = new Panel();
        workOrdersHeaderPanel = new TableLayoutPanel();
        workOrdersHeader = new Label();
        workOrdersSearchPanel = new Panel();
        workOrdersGrid = new DataGridView();
        customerSummaryHeaderPanel = new TableLayoutPanel();
        customerSummaryHeader = new Label();
        pastDueAccountsLabel = new Label();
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
        rightFilterPanel.SuspendLayout();
        customerSummarySection.SuspendLayout();
        workOrderDetailPanel.SuspendLayout();
        workOrderDetailMetaPanel.SuspendLayout();
        workOrdersSection.SuspendLayout();
        workOrdersHeaderPanel.SuspendLayout();
        workOrdersSearchPanel.SuspendLayout();
        customerSummaryHeaderPanel.SuspendLayout();
        customerSummarySearchPanel.SuspendLayout();
        pastDueLegendPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)workOrderServicesGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)workOrdersGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)customerSummaryGrid).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // rootLayout
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(filterPanel, 0, 0);
        rootLayout.Controls.Add(workOrdersSection, 0, 1);
        rootLayout.Controls.Add(workOrderDetailPanel, 0, 2);
        rootLayout.Controls.Add(customerSummarySection, 0, 3);
        rootLayout.Controls.Add(pastDueLegendPanel, 0, 4);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(12, 12, 12, 4);
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        rootLayout.Size = new Size(1144, 870);
        rootLayout.TabIndex = 0;

        // filterPanel
        filterPanel.ColumnCount = 3;
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filterPanel.Controls.Add(leftFilterPanel, 0, 0);
        filterPanel.Controls.Add(rightFilterPanel, 2, 0);
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.Location = new Point(15, 15);
        filterPanel.Name = "filterPanel";
        filterPanel.RowCount = 1;
        filterPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterPanel.Size = new Size(954, 58);
        filterPanel.TabIndex = 0;

        // leftFilterPanel
        leftFilterPanel.AutoSize = true;
        leftFilterPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        leftFilterPanel.Controls.Add(startDateLabel);
        leftFilterPanel.Controls.Add(startDatePicker);
        leftFilterPanel.Controls.Add(endDateLabel);
        leftFilterPanel.Controls.Add(endDatePicker);
        leftFilterPanel.Controls.Add(loadButton);
        leftFilterPanel.Controls.Add(exportWorkOrdersButton);
        leftFilterPanel.Controls.Add(exportCustomerSummaryButton);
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

        // rightFilterPanel
        rightFilterPanel.Anchor = AnchorStyles.Right;
        rightFilterPanel.AutoSize = true;
        rightFilterPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        rightFilterPanel.Controls.Add(highlightPastDueCheckBox);
        rightFilterPanel.Controls.Add(showFiveDecimalsCheckBox);
        rightFilterPanel.FlowDirection = FlowDirection.TopDown;
        rightFilterPanel.Location = new Point(700, 4);
        rightFilterPanel.Margin = new Padding(0);
        rightFilterPanel.Name = "rightFilterPanel";
        rightFilterPanel.Size = new Size(180, 48);
        rightFilterPanel.TabIndex = 5;
        rightFilterPanel.WrapContents = false;

        // highlightPastDueCheckBox
        highlightPastDueCheckBox.Anchor = AnchorStyles.Left;
        highlightPastDueCheckBox.AutoSize = true;
        highlightPastDueCheckBox.Checked = true;
        highlightPastDueCheckBox.CheckState = CheckState.Checked;
        highlightPastDueCheckBox.Location = new Point(3, 6);
        highlightPastDueCheckBox.Margin = new Padding(12, 2, 3, 0);
        highlightPastDueCheckBox.Name = "highlightPastDueCheckBox";
        highlightPastDueCheckBox.Size = new Size(120, 19);
        highlightPastDueCheckBox.TabIndex = 5;
        highlightPastDueCheckBox.Text = "Highlight past due";
        highlightPastDueCheckBox.UseVisualStyleBackColor = true;
        highlightPastDueCheckBox.CheckedChanged += highlightPastDueCheckBox_CheckedChanged;

        // showFiveDecimalsCheckBox
        showFiveDecimalsCheckBox.Anchor = AnchorStyles.Left;
        showFiveDecimalsCheckBox.AutoSize = true;
        showFiveDecimalsCheckBox.Location = new Point(140, 6);
        showFiveDecimalsCheckBox.Margin = new Padding(12, 2, 3, 0);
        showFiveDecimalsCheckBox.Name = "showFiveDecimalsCheckBox";
        showFiveDecimalsCheckBox.Size = new Size(168, 19);
        showFiveDecimalsCheckBox.TabIndex = 6;
        showFiveDecimalsCheckBox.Text = "Show 5 decimals - for CA and NY";
        showFiveDecimalsCheckBox.UseVisualStyleBackColor = true;
        showFiveDecimalsCheckBox.CheckedChanged += showFiveDecimalsCheckBox_CheckedChanged;

        // searchLabel
        searchLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        searchLabel.AutoSize = true;
        searchLabel.Location = new Point(663, 6);
        searchLabel.Margin = new Padding(0);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(45, 15);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "Search";
        searchLabel.TextAlign = ContentAlignment.MiddleLeft;

        // searchTextBox
        searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        searchTextBox.AutoCompleteMode = AutoCompleteMode.None;
        searchTextBox.AutoCompleteSource = AutoCompleteSource.None;
        searchTextBox.Location = new Point(714, 2);
        searchTextBox.Margin = new Padding(0);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = string.Empty;
        searchTextBox.Size = new Size(240, 23);
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += searchTextBox_TextChanged;

        // exportWorkOrdersButton
        exportWorkOrdersButton.Anchor = AnchorStyles.Left;
        exportWorkOrdersButton.Enabled = false;
        exportWorkOrdersButton.Location = new Point(560, 6);
        exportWorkOrdersButton.Margin = new Padding(8, 6, 3, 3);
        exportWorkOrdersButton.Name = "exportWorkOrdersButton";
        exportWorkOrdersButton.Size = new Size(150, 28);
        exportWorkOrdersButton.TabIndex = 2;
        exportWorkOrdersButton.Text = "Export Work Orders";
        exportWorkOrdersButton.UseVisualStyleBackColor = true;
        exportWorkOrdersButton.Click += exportWorkOrdersButton_Click;

        // exportCustomerSummaryButton
        exportCustomerSummaryButton.Anchor = AnchorStyles.Left;
        exportCustomerSummaryButton.Enabled = false;
        exportCustomerSummaryButton.Location = new Point(718, 6);
        exportCustomerSummaryButton.Margin = new Padding(8, 6, 3, 3);
        exportCustomerSummaryButton.Name = "exportCustomerSummaryButton";
        exportCustomerSummaryButton.Size = new Size(180, 28);
        exportCustomerSummaryButton.TabIndex = 1;
        exportCustomerSummaryButton.Text = "Export Customer Summary";
        exportCustomerSummaryButton.UseVisualStyleBackColor = true;
        exportCustomerSummaryButton.Click += exportCustomerSummaryButton_Click;

        // customerSummarySection
        customerSummarySection.Controls.Add(customerSummaryGrid);
        customerSummarySection.Controls.Add(customerSummarySearchPanel);
        customerSummarySection.Controls.Add(customerSummaryHeaderPanel);
        customerSummarySection.Dock = DockStyle.Fill;
        customerSummarySection.Location = new Point(15, 497);
        customerSummarySection.Margin = new Padding(0);
        customerSummarySection.Name = "customerSummarySection";
        customerSummarySection.Padding = new Padding(0, 0, 0, 4);
        customerSummarySection.Size = new Size(954, 245);
        customerSummarySection.TabIndex = 3;

        // workOrderDetailPanel
        workOrderDetailPanel.ColumnCount = 1;
        workOrderDetailPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        workOrderDetailPanel.Controls.Add(workOrderDetailHeader, 0, 0);
        workOrderDetailPanel.Controls.Add(workOrderDetailMetaPanel, 0, 1);
        workOrderDetailPanel.Controls.Add(workOrderServicesGrid, 0, 2);
        workOrderDetailPanel.Controls.Add(workOrderServicesTotalLabel, 0, 3);
        workOrderDetailPanel.Dock = DockStyle.Fill;
        workOrderDetailPanel.Location = new Point(15, 323);
        workOrderDetailPanel.Margin = new Padding(0, 2, 0, 6);
        workOrderDetailPanel.Name = "workOrderDetailPanel";
        workOrderDetailPanel.Padding = new Padding(0);
        workOrderDetailPanel.RowCount = 4;
        workOrderDetailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        workOrderDetailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        workOrderDetailPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        workOrderDetailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        workOrderDetailPanel.Size = new Size(1114, 272);
        workOrderDetailPanel.TabIndex = 2;

        // workOrderDetailHeader
        workOrderDetailHeader.Dock = DockStyle.Fill;
        workOrderDetailHeader.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        workOrderDetailHeader.Location = new Point(0, 0);
        workOrderDetailHeader.Margin = new Padding(0);
        workOrderDetailHeader.Name = "workOrderDetailHeader";
        workOrderDetailHeader.Size = new Size(1114, 28);
        workOrderDetailHeader.TabIndex = 0;
        workOrderDetailHeader.Text = "Work order detail";
        workOrderDetailHeader.TextAlign = ContentAlignment.MiddleLeft;

        // workOrderDetailMetaPanel
        workOrderDetailMetaPanel.ColumnCount = 3;
        workOrderDetailMetaPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        workOrderDetailMetaPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        workOrderDetailMetaPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        workOrderDetailMetaPanel.Controls.Add(workOrderDetailNumberLabel, 0, 0);
        workOrderDetailMetaPanel.Controls.Add(workOrderDetailAmountLabel, 1, 0);
        workOrderDetailMetaPanel.Controls.Add(workOrderDetailLinesLabel, 2, 0);
        workOrderDetailMetaPanel.Dock = DockStyle.Fill;
        workOrderDetailMetaPanel.Location = new Point(0, 28);
        workOrderDetailMetaPanel.Margin = new Padding(0);
        workOrderDetailMetaPanel.Name = "workOrderDetailMetaPanel";
        workOrderDetailMetaPanel.RowCount = 1;
        workOrderDetailMetaPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        workOrderDetailMetaPanel.Size = new Size(1114, 26);
        workOrderDetailMetaPanel.TabIndex = 1;

        // workOrderDetailNumberLabel
        workOrderDetailNumberLabel.Anchor = AnchorStyles.Left;
        workOrderDetailNumberLabel.AutoSize = true;
        workOrderDetailNumberLabel.Location = new Point(0, 5);
        workOrderDetailNumberLabel.Margin = new Padding(0, 0, 24, 0);
        workOrderDetailNumberLabel.Name = "workOrderDetailNumberLabel";
        workOrderDetailNumberLabel.Size = new Size(210, 15);
        workOrderDetailNumberLabel.TabIndex = 0;
        workOrderDetailNumberLabel.Text = "Select a work order to see its services.";
        workOrderDetailNumberLabel.TextAlign = ContentAlignment.MiddleLeft;

        // workOrderDetailAmountLabel
        workOrderDetailAmountLabel.Anchor = AnchorStyles.Left;
        workOrderDetailAmountLabel.AutoSize = true;
        workOrderDetailAmountLabel.Location = new Point(234, 5);
        workOrderDetailAmountLabel.Margin = new Padding(0, 0, 24, 0);
        workOrderDetailAmountLabel.Name = "workOrderDetailAmountLabel";
        workOrderDetailAmountLabel.Size = new Size(0, 15);
        workOrderDetailAmountLabel.TabIndex = 1;
        workOrderDetailAmountLabel.Text = string.Empty;
        workOrderDetailAmountLabel.TextAlign = ContentAlignment.MiddleLeft;

        // workOrderDetailLinesLabel
        workOrderDetailLinesLabel.Anchor = AnchorStyles.Left;
        workOrderDetailLinesLabel.AutoSize = true;
        workOrderDetailLinesLabel.Location = new Point(258, 5);
        workOrderDetailLinesLabel.Margin = new Padding(0);
        workOrderDetailLinesLabel.Name = "workOrderDetailLinesLabel";
        workOrderDetailLinesLabel.Size = new Size(0, 15);
        workOrderDetailLinesLabel.TabIndex = 2;
        workOrderDetailLinesLabel.Text = string.Empty;
        workOrderDetailLinesLabel.TextAlign = ContentAlignment.MiddleLeft;

        // workOrderServicesGrid
        ConfigureReadOnlyGrid(workOrderServicesGrid, "workOrderServicesGrid");
        workOrderServicesGrid.ColumnHeadersHeight = 28;
        workOrderServicesGrid.RowTemplate.Height = 28;
        workOrderServicesGrid.TabIndex = 2;

        // workOrderServicesTotalLabel
        workOrderServicesTotalLabel.Dock = DockStyle.Fill;
        workOrderServicesTotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        workOrderServicesTotalLabel.Location = new Point(0, 244);
        workOrderServicesTotalLabel.Margin = new Padding(0);
        workOrderServicesTotalLabel.Name = "workOrderServicesTotalLabel";
        workOrderServicesTotalLabel.Size = new Size(1114, 28);
        workOrderServicesTotalLabel.TabIndex = 3;
        workOrderServicesTotalLabel.Text = "Total:";
        workOrderServicesTotalLabel.TextAlign = ContentAlignment.MiddleLeft;

        // workOrdersSection
        workOrdersSection.Controls.Add(workOrdersGrid);
        workOrdersSection.Controls.Add(workOrdersSearchPanel);
        workOrdersSection.Controls.Add(workOrdersHeaderPanel);
        workOrdersSection.Dock = DockStyle.Fill;
        workOrdersSection.Location = new Point(15, 67);
        workOrdersSection.Margin = new Padding(0, 0, 0, 6);
        workOrdersSection.Name = "workOrdersSection";
        workOrdersSection.Size = new Size(954, 250);
        workOrdersSection.TabIndex = 1;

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
        workOrdersSearchPanel.Controls.Add(searchTextBox);
        workOrdersSearchPanel.Controls.Add(searchLabel);
        workOrdersSearchPanel.Controls.Add(pastDueAccountsLabel);
        workOrdersSearchPanel.Dock = DockStyle.Top;
        workOrdersSearchPanel.Location = new Point(0, 32);
        workOrdersSearchPanel.Margin = new Padding(0);
        workOrdersSearchPanel.Name = "workOrdersSearchPanel";
        workOrdersSearchPanel.Padding = new Padding(0);
        workOrdersSearchPanel.Size = new Size(954, 28);
        workOrdersSearchPanel.TabIndex = 2;
        workOrdersSearchPanel.Visible = true;

        // workOrdersGrid
        ConfigureReadOnlyGrid(workOrdersGrid, "workOrdersGrid");

        // customerSummaryHeaderPanel
        customerSummaryHeaderPanel.ColumnCount = 3;
        customerSummaryHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        customerSummaryHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        customerSummaryHeaderPanel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        customerSummaryHeaderPanel.Controls.Add(customerSummaryHeader, 0, 0);
        customerSummaryHeaderPanel.Controls.Add(customerSummarySearchLabel, 1, 0);
        customerSummaryHeaderPanel.Controls.Add(customerSummarySearchTextBox, 2, 0);
        customerSummaryHeaderPanel.Dock = DockStyle.Top;
        customerSummaryHeaderPanel.Location = new Point(0, 0);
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

        // pastDueAccountsLabel
        pastDueAccountsLabel.Dock = DockStyle.Fill;
        pastDueAccountsLabel.Location = new Point(0, 0);
        pastDueAccountsLabel.Padding = new Padding(0);
        pastDueAccountsLabel.Margin = new Padding(0);
        pastDueAccountsLabel.Name = "pastDueAccountsLabel";
        pastDueAccountsLabel.Size = new Size(954, 28);
        pastDueAccountsLabel.TabIndex = 1;
        pastDueAccountsLabel.Text = "0 past due accounts";
        pastDueAccountsLabel.TextAlign = ContentAlignment.MiddleLeft;

        // customerSummarySearchPanel
        customerSummarySearchPanel.Dock = DockStyle.None;
        customerSummarySearchPanel.Location = new Point(0, 32);
        customerSummarySearchPanel.Margin = new Padding(0);
        customerSummarySearchPanel.Name = "customerSummarySearchPanel";
        customerSummarySearchPanel.Padding = new Padding(0);
        customerSummarySearchPanel.Size = new Size(954, 32);
        customerSummarySearchPanel.TabIndex = 1;
        customerSummarySearchPanel.Visible = false;

        // customerSummarySearchLabel
        customerSummarySearchLabel.Anchor = AnchorStyles.Right;
        customerSummarySearchLabel.AutoSize = true;
        customerSummarySearchLabel.Location = new Point(663, 8);
        customerSummarySearchLabel.Margin = new Padding(0, 6, 8, 0);
        customerSummarySearchLabel.Name = "customerSummarySearchLabel";
        customerSummarySearchLabel.Size = new Size(45, 15);
        customerSummarySearchLabel.TabIndex = 0;
        customerSummarySearchLabel.Text = "Search";
        customerSummarySearchLabel.TextAlign = ContentAlignment.MiddleLeft;

        // customerSummarySearchTextBox
        customerSummarySearchTextBox.Anchor = AnchorStyles.Right;
        customerSummarySearchTextBox.AutoCompleteMode = AutoCompleteMode.None;
        customerSummarySearchTextBox.AutoCompleteSource = AutoCompleteSource.None;
        customerSummarySearchTextBox.Location = new Point(714, 4);
        customerSummarySearchTextBox.Margin = new Padding(0, 4, 0, 0);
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
        pastDueLegendPanel.Location = new Point(15, 742);
        pastDueLegendPanel.Margin = new Padding(3, 2, 3, 0);
        pastDueLegendPanel.Name = "pastDueLegendPanel";
        pastDueLegendPanel.Size = new Size(954, 24);
        pastDueLegendPanel.TabIndex = 4;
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
        statusStrip.Location = new Point(0, 770);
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
        ClientSize = new Size(1200, 920);
        Controls.Add(rootLayout);
        Controls.Add(statusStrip);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1000, 800);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Work Orders";
        rootLayout.ResumeLayout(false);
        leftFilterPanel.ResumeLayout(false);
        leftFilterPanel.PerformLayout();
        rightFilterPanel.ResumeLayout(false);
        rightFilterPanel.PerformLayout();
        filterPanel.ResumeLayout(false);
        filterPanel.PerformLayout();
        customerSummarySection.ResumeLayout(false);
        workOrderDetailMetaPanel.ResumeLayout(false);
        workOrderDetailMetaPanel.PerformLayout();
        workOrderDetailPanel.ResumeLayout(false);
        workOrdersSection.ResumeLayout(false);
        workOrdersHeaderPanel.ResumeLayout(false);
        workOrdersSearchPanel.ResumeLayout(false);
        workOrdersSearchPanel.PerformLayout();
        customerSummaryHeaderPanel.ResumeLayout(false);
        customerSummarySearchPanel.ResumeLayout(false);
        customerSummarySearchPanel.PerformLayout();
        pastDueLegendPanel.ResumeLayout(false);
        pastDueLegendPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)workOrderServicesGrid).EndInit();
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
