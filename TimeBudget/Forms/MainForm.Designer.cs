#nullable enable

using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private TableLayoutPanel headerLayout = null!;
    private Panel brandPanel = null!;
    private Label brandLabel = null!;
    private Label brandCaptionLabel = null!;
    private Label currentDateLabel = null!;
    private Button categoryColorButton = null!;
    private Button availabilityButton = null!;
    private Panel navigationPanel = null!;
    private FlowLayoutPanel navigationFlowPanel = null!;
    private Button homeTabButton = null!;
    private Button schedulesTabButton = null!;
    private Button allocationTabButton = null!;
    private Panel contentHostPanel = null!;
    private ToolTip calendarToolTip = null!;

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
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerLayout = new TableLayoutPanel();
        brandPanel = new Panel();
        brandLabel = new Label();
        brandCaptionLabel = new Label();
        currentDateLabel = new Label();
        categoryColorButton = new Button();
        availabilityButton = new Button();
        navigationPanel = new Panel();
        navigationFlowPanel = new FlowLayoutPanel();
        homeTabButton = new Button();
        schedulesTabButton = new Button();
        allocationTabButton = new Button();
        contentHostPanel = new Panel();
        calendarToolTip = new ToolTip(components);
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        headerLayout.SuspendLayout();
        brandPanel.SuspendLayout();
        navigationPanel.SuspendLayout();
        navigationFlowPanel.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(navigationPanel, 0, 1);
        rootLayout.Controls.Add(contentHostPanel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.TabIndex = 0;
        //
        // headerPanel
        //
        headerPanel.BackColor = UiTheme.Surface;
        headerPanel.Controls.Add(headerLayout);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Margin = new Padding(0);
        headerPanel.Name = "headerPanel";
        headerPanel.Padding = new Padding(28, 0, 28, 0);
        headerPanel.TabIndex = 0;
        //
        // headerLayout
        //
        headerLayout.ColumnCount = 4;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 142F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 158F));
        headerLayout.Controls.Add(brandPanel, 0, 0);
        headerLayout.Controls.Add(currentDateLabel, 1, 0);
        headerLayout.Controls.Add(categoryColorButton, 2, 0);
        headerLayout.Controls.Add(availabilityButton, 3, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.TabIndex = 0;
        //
        // brandPanel
        //
        brandPanel.Controls.Add(brandCaptionLabel);
        brandPanel.Controls.Add(brandLabel);
        brandPanel.Dock = DockStyle.Fill;
        brandPanel.Margin = new Padding(0);
        brandPanel.Name = "brandPanel";
        brandPanel.TabIndex = 0;
        //
        // brandLabel
        //
        brandLabel.AutoSize = true;
        brandLabel.Font = UiTheme.TitleFont;
        brandLabel.ForeColor = UiTheme.Brand;
        brandLabel.Location = new Point(0, 13);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(132, 31);
        brandLabel.TabIndex = 0;
        brandLabel.Text = "TimeBudget";
        //
        // brandCaptionLabel
        //
        brandCaptionLabel.AutoSize = true;
        brandCaptionLabel.Font = UiTheme.SmallFont;
        brandCaptionLabel.ForeColor = UiTheme.Muted;
        brandCaptionLabel.Location = new Point(2, 49);
        brandCaptionLabel.Name = "brandCaptionLabel";
        brandCaptionLabel.Size = new Size(223, 15);
        brandCaptionLabel.TabIndex = 1;
        brandCaptionLabel.Text = "시간을 계획하고, 오늘의 여유를 만드세요";
        //
        // currentDateLabel
        //
        currentDateLabel.Dock = DockStyle.Fill;
        currentDateLabel.Font = UiTheme.BodyFont;
        currentDateLabel.ForeColor = UiTheme.Muted;
        currentDateLabel.Margin = new Padding(6, 0, 18, 0);
        currentDateLabel.Name = "currentDateLabel";
        currentDateLabel.TabIndex = 1;
        currentDateLabel.Text = "오늘";
        currentDateLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // categoryColorButton
        //
        categoryColorButton.Anchor = AnchorStyles.Right;
        categoryColorButton.AutoSize = true;
        categoryColorButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        categoryColorButton.MinimumSize = new Size(132, 40);
        categoryColorButton.Name = "categoryColorButton";
        categoryColorButton.TabIndex = 2;
        categoryColorButton.Text = "⚙  카테고리 설정";
        categoryColorButton.UseVisualStyleBackColor = false;
        categoryColorButton.Click += CategoryColorButton_Click;
        UiTheme.StyleSecondaryButton(categoryColorButton);
        //
        // availabilityButton
        //
        availabilityButton.Anchor = AnchorStyles.Right;
        availabilityButton.AutoSize = true;
        availabilityButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        availabilityButton.MinimumSize = new Size(142, 40);
        availabilityButton.Name = "availabilityButton";
        availabilityButton.TabIndex = 3;
        availabilityButton.Text = "⚙  가용시간 설정";
        availabilityButton.UseVisualStyleBackColor = false;
        availabilityButton.Click += AvailabilityButton_Click;
        UiTheme.StyleSecondaryButton(availabilityButton);
        //
        // navigationPanel
        //
        navigationPanel.BackColor = UiTheme.Surface;
        navigationPanel.Controls.Add(navigationFlowPanel);
        navigationPanel.Dock = DockStyle.Fill;
        navigationPanel.Margin = new Padding(0);
        navigationPanel.Name = "navigationPanel";
        navigationPanel.Padding = new Padding(24, 5, 24, 5);
        navigationPanel.TabIndex = 1;
        navigationPanel.Paint += NavigationPanel_Paint;
        //
        // navigationFlowPanel
        //
        navigationFlowPanel.Controls.Add(homeTabButton);
        navigationFlowPanel.Controls.Add(schedulesTabButton);
        navigationFlowPanel.Controls.Add(allocationTabButton);
        navigationFlowPanel.Dock = DockStyle.Fill;
        navigationFlowPanel.Location = new Point(24, 5);
        navigationFlowPanel.Margin = new Padding(0);
        navigationFlowPanel.Name = "navigationFlowPanel";
        navigationFlowPanel.TabIndex = 0;
        navigationFlowPanel.WrapContents = false;
        //
        // homeTabButton
        //
        homeTabButton.Margin = new Padding(0, 0, 8, 0);
        homeTabButton.Name = "homeTabButton";
        homeTabButton.Size = new Size(190, 45);
        homeTabButton.TabIndex = 0;
        homeTabButton.Text = "홈 · 캘린더";
        homeTabButton.UseVisualStyleBackColor = false;
        homeTabButton.Click += HomeTabButton_Click;
        //
        // schedulesTabButton
        //
        schedulesTabButton.Margin = new Padding(0, 0, 8, 0);
        schedulesTabButton.Name = "schedulesTabButton";
        schedulesTabButton.Size = new Size(190, 45);
        schedulesTabButton.TabIndex = 1;
        schedulesTabButton.Text = "일정 관리";
        schedulesTabButton.UseVisualStyleBackColor = false;
        schedulesTabButton.Click += SchedulesTabButton_Click;
        //
        // allocationTabButton
        //
        allocationTabButton.Margin = new Padding(0);
        allocationTabButton.Name = "allocationTabButton";
        allocationTabButton.Size = new Size(190, 45);
        allocationTabButton.TabIndex = 2;
        allocationTabButton.Text = "자동 배치";
        allocationTabButton.UseVisualStyleBackColor = false;
        allocationTabButton.Click += AllocationTabButton_Click;
        //
        // contentHostPanel
        //
        contentHostPanel.BackColor = UiTheme.Background;
        contentHostPanel.Dock = DockStyle.Fill;
        contentHostPanel.Margin = new Padding(0);
        contentHostPanel.Name = "contentHostPanel";
        contentHostPanel.Padding = new Padding(24, 20, 24, 24);
        contentHostPanel.TabIndex = 2;
        //
        // calendarToolTip
        //
        calendarToolTip.AutoPopDelay = 7000;
        calendarToolTip.InitialDelay = 350;
        calendarToolTip.ReshowDelay = 100;
        calendarToolTip.ShowAlways = true;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.Background;
        ClientSize = new Size(1440, 900);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        MinimumSize = new Size(1100, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TimeBudget";
        Shown += MainForm_Shown;
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        brandPanel.ResumeLayout(false);
        brandPanel.PerformLayout();
        navigationPanel.ResumeLayout(false);
        navigationFlowPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
