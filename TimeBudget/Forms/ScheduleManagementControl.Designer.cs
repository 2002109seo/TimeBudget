#nullable enable

using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class ScheduleManagementControl
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private TableLayoutPanel headerLayout = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblLastUpdated = null!;
    private Button btnRefresh = null!;
    private Panel automaticPanel = null!;
    private TableLayoutPanel automaticLayout = null!;
    private TableLayoutPanel automaticHeaderLayout = null!;
    private Label lblAutomaticTitle = null!;
    private Label lblAutomaticCount = null!;
    private FlowLayoutPanel automaticButtons = null!;
    private Button btnAddAutomatic = null!;
    private Button btnEditAutomatic = null!;
    private Button btnCancelAutomatic = null!;
    private DataGridView automaticSchedulesGrid = null!;
    private Panel fixedPanel = null!;
    private TableLayoutPanel fixedLayout = null!;
    private TableLayoutPanel fixedHeaderLayout = null!;
    private Label lblFixedTitle = null!;
    private Label lblFixedCount = null!;
    private FlowLayoutPanel fixedButtons = null!;
    private Button btnAddFixed = null!;
    private Button btnEditFixed = null!;
    private Button btnCancelFixed = null!;
    private DataGridView fixedSchedulesGrid = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerLayout = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblLastUpdated = new Label();
        btnRefresh = new Button();
        automaticPanel = new Panel();
        automaticLayout = new TableLayoutPanel();
        automaticHeaderLayout = new TableLayoutPanel();
        lblAutomaticTitle = new Label();
        lblAutomaticCount = new Label();
        automaticButtons = new FlowLayoutPanel();
        btnAddAutomatic = new Button();
        btnEditAutomatic = new Button();
        btnCancelAutomatic = new Button();
        automaticSchedulesGrid = new DataGridView();
        fixedPanel = new Panel();
        fixedLayout = new TableLayoutPanel();
        fixedHeaderLayout = new TableLayoutPanel();
        lblFixedTitle = new Label();
        lblFixedCount = new Label();
        fixedButtons = new FlowLayoutPanel();
        btnAddFixed = new Button();
        btnEditFixed = new Button();
        btnCancelFixed = new Button();
        fixedSchedulesGrid = new DataGridView();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        headerLayout.SuspendLayout();
        automaticPanel.SuspendLayout();
        automaticLayout.SuspendLayout();
        automaticHeaderLayout.SuspendLayout();
        automaticButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)automaticSchedulesGrid).BeginInit();
        fixedPanel.SuspendLayout();
        fixedLayout.SuspendLayout();
        fixedHeaderLayout.SuspendLayout();
        fixedButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)fixedSchedulesGrid).BeginInit();
        SuspendLayout();

        // rootLayout
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(automaticPanel, 0, 1);
        rootLayout.Controls.Add(fixedPanel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(18);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        // headerPanel
        headerPanel.BorderStyle = BorderStyle.FixedSingle;
        headerPanel.Controls.Add(headerLayout);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Margin = new Padding(0, 0, 0, 12);
        headerPanel.Name = "headerPanel";
        headerPanel.Padding = new Padding(18, 10, 18, 10);

        // headerLayout
        headerLayout.ColumnCount = 3;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        headerLayout.Controls.Add(lblTitle, 0, 0);
        headerLayout.Controls.Add(lblSubtitle, 0, 1);
        headerLayout.Controls.Add(lblLastUpdated, 1, 0);
        headerLayout.Controls.Add(btnRefresh, 2, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 2;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        headerLayout.SetRowSpan(lblLastUpdated, 2);
        headerLayout.SetRowSpan(btnRefresh, 2);

        // lblTitle
        lblTitle.Anchor = AnchorStyles.Left;
        lblTitle.AutoSize = true;
        lblTitle.Font = UiTheme.HeadingFont;
        lblTitle.ForeColor = UiTheme.Text;
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "일정 관리";

        // lblSubtitle
        lblSubtitle.Anchor = AnchorStyles.Left;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = UiTheme.SmallFont;
        lblSubtitle.ForeColor = UiTheme.Muted;
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "자동 일정과 고정 일정을 조회하고 관리합니다.";

        // lblLastUpdated
        lblLastUpdated.Anchor = AnchorStyles.Right;
        lblLastUpdated.AutoSize = true;
        lblLastUpdated.Font = UiTheme.SmallFont;
        lblLastUpdated.ForeColor = UiTheme.Muted;
        lblLastUpdated.Name = "lblLastUpdated";
        lblLastUpdated.Text = "조회 전";

        // btnRefresh
        btnRefresh.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnRefresh.Margin = new Padding(10, 6, 0, 6);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 36);
        btnRefresh.TabIndex = 0;
        btnRefresh.Text = "새로고침";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += BtnRefresh_Click;

        ConfigureSection(
            automaticPanel,
            automaticLayout,
            automaticHeaderLayout,
            lblAutomaticTitle,
            lblAutomaticCount,
            automaticButtons,
            btnAddAutomatic,
            btnEditAutomatic,
            btnCancelAutomatic,
            automaticSchedulesGrid,
            "automatic",
            "자동 일정",
            UiTheme.Auto);
        automaticPanel.Margin = new Padding(0, 0, 0, 6);
        btnAddAutomatic.Click += BtnAddAutomatic_Click;
        btnEditAutomatic.Click += BtnEditAutomatic_Click;
        btnCancelAutomatic.Click += BtnCancelAutomatic_Click;

        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticTitleColumn", "일정명", 130F));
        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticCategoryColumn", "카테고리", 80F));
        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticStartColumn", "시작 가능일", 86F));
        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticDeadlineColumn", "마감일", 86F));
        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticDurationColumn", "예상 시간", 80F));
        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticPriorityColumn", "우선순위", 65F));
        automaticSchedulesGrid.Columns.Add(
            CreateColumn("automaticStatusColumn", "상태", 65F));
        automaticSchedulesGrid.CellClick += ScheduleGrid_CellClick;
        automaticSchedulesGrid.CellDoubleClick += AutomaticSchedulesGrid_CellDoubleClick;
        automaticSchedulesGrid.SelectionChanged += ScheduleGrid_SelectionChanged;

        ConfigureSection(
            fixedPanel,
            fixedLayout,
            fixedHeaderLayout,
            lblFixedTitle,
            lblFixedCount,
            fixedButtons,
            btnAddFixed,
            btnEditFixed,
            btnCancelFixed,
            fixedSchedulesGrid,
            "fixed",
            "고정 일정",
            UiTheme.Fixed);
        fixedPanel.Margin = new Padding(0, 6, 0, 0);
        btnAddFixed.Click += BtnAddFixed_Click;
        btnEditFixed.Click += BtnEditFixed_Click;
        btnCancelFixed.Click += BtnCancelFixed_Click;

        fixedSchedulesGrid.Columns.Add(
            CreateColumn("fixedTitleColumn", "일정명", 130F));
        fixedSchedulesGrid.Columns.Add(
            CreateColumn("fixedCategoryColumn", "카테고리", 80F));
        fixedSchedulesGrid.Columns.Add(
            CreateColumn("fixedDateColumn", "날짜", 86F));
        fixedSchedulesGrid.Columns.Add(
            CreateColumn("fixedTimeColumn", "시간", 100F));
        fixedSchedulesGrid.Columns.Add(
            CreateColumn("fixedMemoColumn", "메모", 120F));
        fixedSchedulesGrid.Columns.Add(
            CreateColumn("fixedStatusColumn", "상태", 65F));
        fixedSchedulesGrid.CellClick += ScheduleGrid_CellClick;
        fixedSchedulesGrid.CellDoubleClick += FixedSchedulesGrid_CellDoubleClick;
        fixedSchedulesGrid.SelectionChanged += ScheduleGrid_SelectionChanged;

        // ScheduleManagementControl
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        MinimumSize = new Size(720, 540);
        Name = "ScheduleManagementControl";
        Size = new Size(1050, 720);
        Load += ScheduleManagementControl_Load;
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        automaticPanel.ResumeLayout(false);
        automaticLayout.ResumeLayout(false);
        automaticHeaderLayout.ResumeLayout(false);
        automaticHeaderLayout.PerformLayout();
        automaticButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)automaticSchedulesGrid).EndInit();
        fixedPanel.ResumeLayout(false);
        fixedLayout.ResumeLayout(false);
        fixedHeaderLayout.ResumeLayout(false);
        fixedHeaderLayout.PerformLayout();
        fixedButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)fixedSchedulesGrid).EndInit();
        ResumeLayout(false);
    }

    private static void ConfigureSection(
        Panel panel,
        TableLayoutPanel layout,
        TableLayoutPanel header,
        Label title,
        Label count,
        FlowLayoutPanel buttons,
        Button addButton,
        Button editButton,
        Button cancelButton,
        DataGridView grid,
        string namePrefix,
        string titleText,
        Color accent)
    {
        panel.BorderStyle = BorderStyle.FixedSingle;
        panel.Controls.Add(layout);
        panel.Dock = DockStyle.Fill;
        panel.Name = $"{namePrefix}Panel";
        panel.Padding = new Padding(16, 10, 16, 14);

        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        layout.Dock = DockStyle.Fill;
        layout.Margin = new Padding(0);
        layout.Name = $"{namePrefix}Layout";
        layout.RowCount = 2;
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        header.ColumnCount = 3;
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(title, 0, 0);
        header.Controls.Add(count, 1, 0);
        header.Controls.Add(buttons, 2, 0);
        header.Dock = DockStyle.Fill;
        header.Margin = new Padding(0);
        header.Name = $"{namePrefix}HeaderLayout";
        header.RowCount = 1;
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        title.Anchor = AnchorStyles.Left;
        title.AutoSize = true;
        title.Font = UiTheme.HeadingFont;
        title.ForeColor = accent;
        title.Name = $"lbl{namePrefix}Title";
        title.Text = titleText;

        count.Anchor = AnchorStyles.Left;
        count.AutoSize = true;
        count.Font = UiTheme.SmallFont;
        count.ForeColor = UiTheme.Muted;
        count.Margin = new Padding(10, 0, 0, 0);
        count.Name = $"lbl{namePrefix}Count";
        count.Text = "0개";

        buttons.Anchor = AnchorStyles.Right;
        buttons.AutoSize = true;
        buttons.Controls.Add(addButton);
        buttons.Controls.Add(editButton);
        buttons.Controls.Add(cancelButton);
        buttons.FlowDirection = FlowDirection.LeftToRight;
        buttons.Margin = new Padding(0);
        buttons.Name = $"{namePrefix}Buttons";
        buttons.WrapContents = false;

        ConfigureActionButton(addButton, $"btnAdd{namePrefix}", "+ 추가");
        ConfigureActionButton(editButton, $"btnEdit{namePrefix}", "수정");
        ConfigureActionButton(cancelButton, $"btnCancel{namePrefix}", "취소");

        grid.Dock = DockStyle.Fill;
        grid.Margin = new Padding(0);
        grid.Name = $"{namePrefix}SchedulesGrid";
        grid.TabIndex = 1;
    }

    private static void ConfigureActionButton(Button button, string name, string text)
    {
        button.Margin = new Padding(6, 2, 0, 2);
        button.Name = name;
        button.Size = new Size(76, 34);
        button.Text = text;
        button.UseVisualStyleBackColor = false;
    }

    private static DataGridViewTextBoxColumn CreateColumn(
        string name,
        string headerText,
        float fillWeight)
    {
        return new DataGridViewTextBoxColumn
        {
            FillWeight = fillWeight,
            HeaderText = headerText,
            Name = name,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
    }
}
