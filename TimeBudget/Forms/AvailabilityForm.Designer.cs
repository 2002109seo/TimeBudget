#nullable enable

using System.ComponentModel;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class AvailabilityForm
{
    private IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Panel contentHost = null!;
    private TableLayoutPanel contentLayout = null!;
    private Panel availabilityPanel = null!;
    private TableLayoutPanel availabilityLayout = null!;
    private Label lblAvailabilityTitle = null!;
    private Label lblAvailabilityHint = null!;
    private CheckBox chkWeekdayEnabled = null!;
    private DateTimePicker dtpWeekdayStart = null!;
    private Label lblWeekdayArrow = null!;
    private DateTimePicker dtpWeekdayEnd = null!;
    private CheckBox chkWeekendEnabled = null!;
    private DateTimePicker dtpWeekendStart = null!;
    private Label lblWeekendArrow = null!;
    private DateTimePicker dtpWeekendEnd = null!;
    private Label lblAllocationUnitCaption = null!;
    private Label lblAllocationUnitValue = null!;
    private Label lblAllocationUnitHint = null!;
    private Panel excludedPanel = null!;
    private TableLayoutPanel excludedLayout = null!;
    private Label lblExcludedTitle = null!;
    private Label lblExcludedHint = null!;
    private Label lblExcludedCount = null!;
    private Panel excludedListHost = null!;
    private ListBox listExcludedDates = null!;
    private Label lblExcludedEmpty = null!;
    private Button btnSelectExcludedDates = null!;
    private Panel footerPanel = null!;
    private TableLayoutPanel footerLayout = null!;
    private Label lblFooterHint = null!;
    private FlowLayoutPanel footerButtons = null!;
    private Button btnCancel = null!;
    private Button btnApply = null!;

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
        components = new Container();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        contentHost = new Panel();
        contentLayout = new TableLayoutPanel();
        availabilityPanel = new Panel();
        availabilityLayout = new TableLayoutPanel();
        lblAvailabilityTitle = new Label();
        lblAvailabilityHint = new Label();
        chkWeekdayEnabled = new CheckBox();
        dtpWeekdayStart = new DateTimePicker();
        lblWeekdayArrow = new Label();
        dtpWeekdayEnd = new DateTimePicker();
        chkWeekendEnabled = new CheckBox();
        dtpWeekendStart = new DateTimePicker();
        lblWeekendArrow = new Label();
        dtpWeekendEnd = new DateTimePicker();
        lblAllocationUnitCaption = new Label();
        lblAllocationUnitValue = new Label();
        lblAllocationUnitHint = new Label();
        excludedPanel = new Panel();
        excludedLayout = new TableLayoutPanel();
        lblExcludedTitle = new Label();
        lblExcludedHint = new Label();
        lblExcludedCount = new Label();
        excludedListHost = new Panel();
        listExcludedDates = new ListBox();
        lblExcludedEmpty = new Label();
        btnSelectExcludedDates = new Button();
        footerPanel = new Panel();
        footerLayout = new TableLayoutPanel();
        lblFooterHint = new Label();
        footerButtons = new FlowLayoutPanel();
        btnCancel = new Button();
        btnApply = new Button();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        contentHost.SuspendLayout();
        contentLayout.SuspendLayout();
        availabilityPanel.SuspendLayout();
        availabilityLayout.SuspendLayout();
        excludedPanel.SuspendLayout();
        excludedLayout.SuspendLayout();
        excludedListHost.SuspendLayout();
        footerPanel.SuspendLayout();
        footerLayout.SuspendLayout();
        footerButtons.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(contentHost, 0, 1);
        rootLayout.Controls.Add(footerPanel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        //
        // headerPanel
        //
        headerPanel.BackColor = UiTheme.Surface;
        headerPanel.Controls.Add(lblSubtitle);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Padding = new Padding(28, 18, 28, 12);
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = UiTheme.TitleFont;
        lblTitle.ForeColor = UiTheme.Text;
        lblTitle.Location = new Point(28, 15);
        lblTitle.Text = "가용시간 설정";
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = UiTheme.BodyFont;
        lblSubtitle.ForeColor = UiTheme.Muted;
        lblSubtitle.Location = new Point(30, 56);
        lblSubtitle.Text = "자동 일정이 배치될 수 있는 시간대와 쉬는 날짜를 정합니다.";
        //
        // contentHost
        //
        contentHost.AutoScroll = true;
        contentHost.BackColor = UiTheme.Background;
        contentHost.Controls.Add(contentLayout);
        contentHost.Dock = DockStyle.Fill;
        contentHost.Padding = new Padding(24, 20, 24, 20);
        //
        // contentLayout
        //
        contentLayout.AutoSize = true;
        contentLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        contentLayout.BackColor = UiTheme.Background;
        contentLayout.ColumnCount = 1;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.Controls.Add(availabilityPanel, 0, 0);
        contentLayout.Controls.Add(excludedPanel, 0, 1);
        contentLayout.Dock = DockStyle.Top;
        contentLayout.RowCount = 2;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 252F));
        //
        // availabilityPanel
        //
        availabilityPanel.BackColor = UiTheme.Surface;
        availabilityPanel.BorderStyle = BorderStyle.FixedSingle;
        availabilityPanel.Controls.Add(availabilityLayout);
        availabilityPanel.Dock = DockStyle.Fill;
        availabilityPanel.Margin = new Padding(0, 0, 0, 14);
        availabilityPanel.Padding = new Padding(20, 14, 20, 12);
        //
        // availabilityLayout
        //
        availabilityLayout.ColumnCount = 5;
        availabilityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154F));
        availabilityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        availabilityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        availabilityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        availabilityLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        availabilityLayout.Controls.Add(lblAvailabilityTitle, 0, 0);
        availabilityLayout.Controls.Add(lblAvailabilityHint, 0, 1);
        availabilityLayout.Controls.Add(chkWeekdayEnabled, 0, 2);
        availabilityLayout.Controls.Add(dtpWeekdayStart, 1, 2);
        availabilityLayout.Controls.Add(lblWeekdayArrow, 2, 2);
        availabilityLayout.Controls.Add(dtpWeekdayEnd, 3, 2);
        availabilityLayout.Controls.Add(chkWeekendEnabled, 0, 3);
        availabilityLayout.Controls.Add(dtpWeekendStart, 1, 3);
        availabilityLayout.Controls.Add(lblWeekendArrow, 2, 3);
        availabilityLayout.Controls.Add(dtpWeekendEnd, 3, 3);
        availabilityLayout.Controls.Add(lblAllocationUnitCaption, 0, 4);
        availabilityLayout.Controls.Add(lblAllocationUnitValue, 1, 4);
        availabilityLayout.Controls.Add(lblAllocationUnitHint, 2, 4);
        availabilityLayout.Dock = DockStyle.Fill;
        availabilityLayout.RowCount = 5;
        availabilityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        availabilityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        availabilityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        availabilityLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        availabilityLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        availabilityLayout.SetColumnSpan(lblAvailabilityTitle, 5);
        availabilityLayout.SetColumnSpan(lblAvailabilityHint, 5);
        availabilityLayout.SetColumnSpan(lblAllocationUnitHint, 3);
        //
        // lblAvailabilityTitle
        //
        lblAvailabilityTitle.AutoSize = true;
        lblAvailabilityTitle.Font = UiTheme.HeadingFont;
        lblAvailabilityTitle.ForeColor = UiTheme.Text;
        lblAvailabilityTitle.Text = "기본 가용시간대";
        //
        // lblAvailabilityHint
        //
        lblAvailabilityHint.AutoSize = true;
        lblAvailabilityHint.Font = UiTheme.SmallFont;
        lblAvailabilityHint.ForeColor = UiTheme.Muted;
        lblAvailabilityHint.Text = "자정을 넘지 않는 한 개의 시간대를 평일과 주말에 각각 설정합니다.";
        //
        // chkWeekdayEnabled
        //
        chkWeekdayEnabled.Anchor = AnchorStyles.Left;
        chkWeekdayEnabled.AutoSize = true;
        chkWeekdayEnabled.Checked = true;
        chkWeekdayEnabled.CheckState = CheckState.Checked;
        chkWeekdayEnabled.Font = UiTheme.BodyFont;
        chkWeekdayEnabled.ForeColor = UiTheme.Text;
        chkWeekdayEnabled.Text = "평일 사용";
        chkWeekdayEnabled.CheckedChanged += AvailabilityEnabled_CheckedChanged;
        //
        // dtpWeekdayStart
        //
        dtpWeekdayStart.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpWeekdayStart.CustomFormat = "HH:mm";
        dtpWeekdayStart.Font = UiTheme.BodyFont;
        dtpWeekdayStart.Format = DateTimePickerFormat.Custom;
        dtpWeekdayStart.ShowUpDown = true;
        //
        // lblWeekdayArrow
        //
        lblWeekdayArrow.Dock = DockStyle.Fill;
        lblWeekdayArrow.Font = UiTheme.BodyFont;
        lblWeekdayArrow.ForeColor = UiTheme.Muted;
        lblWeekdayArrow.Text = "~";
        lblWeekdayArrow.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpWeekdayEnd
        //
        dtpWeekdayEnd.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpWeekdayEnd.CustomFormat = "HH:mm";
        dtpWeekdayEnd.Font = UiTheme.BodyFont;
        dtpWeekdayEnd.Format = DateTimePickerFormat.Custom;
        dtpWeekdayEnd.ShowUpDown = true;
        //
        // chkWeekendEnabled
        //
        chkWeekendEnabled.Anchor = AnchorStyles.Left;
        chkWeekendEnabled.AutoSize = true;
        chkWeekendEnabled.Font = UiTheme.BodyFont;
        chkWeekendEnabled.ForeColor = UiTheme.Text;
        chkWeekendEnabled.Text = "주말 사용";
        chkWeekendEnabled.CheckedChanged += AvailabilityEnabled_CheckedChanged;
        //
        // dtpWeekendStart
        //
        dtpWeekendStart.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpWeekendStart.CustomFormat = "HH:mm";
        dtpWeekendStart.Enabled = false;
        dtpWeekendStart.Font = UiTheme.BodyFont;
        dtpWeekendStart.Format = DateTimePickerFormat.Custom;
        dtpWeekendStart.ShowUpDown = true;
        //
        // lblWeekendArrow
        //
        lblWeekendArrow.Dock = DockStyle.Fill;
        lblWeekendArrow.Enabled = false;
        lblWeekendArrow.Font = UiTheme.BodyFont;
        lblWeekendArrow.ForeColor = UiTheme.Muted;
        lblWeekendArrow.Text = "~";
        lblWeekendArrow.TextAlign = ContentAlignment.MiddleCenter;
        //
        // dtpWeekendEnd
        //
        dtpWeekendEnd.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpWeekendEnd.CustomFormat = "HH:mm";
        dtpWeekendEnd.Enabled = false;
        dtpWeekendEnd.Font = UiTheme.BodyFont;
        dtpWeekendEnd.Format = DateTimePickerFormat.Custom;
        dtpWeekendEnd.ShowUpDown = true;
        //
        // lblAllocationUnitCaption
        //
        lblAllocationUnitCaption.Anchor = AnchorStyles.Left;
        lblAllocationUnitCaption.AutoSize = true;
        lblAllocationUnitCaption.Font = UiTheme.BodyFont;
        lblAllocationUnitCaption.ForeColor = UiTheme.Text;
        lblAllocationUnitCaption.Text = "자동배치 단위";
        //
        // lblAllocationUnitValue
        //
        lblAllocationUnitValue.Anchor = AnchorStyles.Left;
        lblAllocationUnitValue.AutoSize = true;
        lblAllocationUnitValue.BackColor = UiTheme.BrandSoft;
        lblAllocationUnitValue.Font = UiTheme.HeadingFont;
        lblAllocationUnitValue.ForeColor = UiTheme.Brand;
        lblAllocationUnitValue.Padding = new Padding(10, 5, 10, 5);
        lblAllocationUnitValue.Text = "30분";
        //
        // lblAllocationUnitHint
        //
        lblAllocationUnitHint.Anchor = AnchorStyles.Left;
        lblAllocationUnitHint.AutoSize = true;
        lblAllocationUnitHint.Font = UiTheme.SmallFont;
        lblAllocationUnitHint.ForeColor = UiTheme.Muted;
        lblAllocationUnitHint.Margin = new Padding(10, 0, 0, 0);
        lblAllocationUnitHint.Text = "팀 검토용 기준안의 기본값";
        //
        // excludedPanel
        //
        excludedPanel.BackColor = UiTheme.Surface;
        excludedPanel.BorderStyle = BorderStyle.FixedSingle;
        excludedPanel.Controls.Add(excludedLayout);
        excludedPanel.Dock = DockStyle.Fill;
        excludedPanel.Margin = new Padding(0);
        excludedPanel.Padding = new Padding(20, 14, 20, 14);
        //
        // excludedLayout
        //
        excludedLayout.ColumnCount = 2;
        excludedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        excludedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        excludedLayout.Controls.Add(lblExcludedTitle, 0, 0);
        excludedLayout.Controls.Add(lblExcludedHint, 0, 1);
        excludedLayout.Controls.Add(lblExcludedCount, 1, 1);
        excludedLayout.Controls.Add(excludedListHost, 0, 2);
        excludedLayout.Controls.Add(btnSelectExcludedDates, 1, 2);
        excludedLayout.Dock = DockStyle.Fill;
        excludedLayout.RowCount = 3;
        excludedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        excludedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        excludedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        excludedLayout.SetColumnSpan(lblExcludedTitle, 2);
        //
        // lblExcludedTitle
        //
        lblExcludedTitle.AutoSize = true;
        lblExcludedTitle.Font = UiTheme.HeadingFont;
        lblExcludedTitle.ForeColor = UiTheme.Text;
        lblExcludedTitle.Text = "제외할 날짜";
        //
        // lblExcludedHint
        //
        lblExcludedHint.AutoSize = true;
        lblExcludedHint.Font = UiTheme.SmallFont;
        lblExcludedHint.ForeColor = UiTheme.Muted;
        lblExcludedHint.Text = "휴일이나 개인 일정이 있는 날은 자동배치 대상에서 제외됩니다.";
        //
        // lblExcludedCount
        //
        lblExcludedCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblExcludedCount.AutoSize = true;
        lblExcludedCount.Font = UiTheme.SmallFont;
        lblExcludedCount.ForeColor = UiTheme.Brand;
        lblExcludedCount.Text = "선택됨 0일";
        //
        // excludedListHost
        //
        excludedListHost.Controls.Add(lblExcludedEmpty);
        excludedListHost.Controls.Add(listExcludedDates);
        excludedListHost.Dock = DockStyle.Fill;
        excludedListHost.Margin = new Padding(0, 4, 14, 0);
        //
        // listExcludedDates
        //
        listExcludedDates.BackColor = UiTheme.SurfaceAlt;
        listExcludedDates.BorderStyle = BorderStyle.FixedSingle;
        listExcludedDates.Dock = DockStyle.Fill;
        listExcludedDates.Font = UiTheme.BodyFont;
        listExcludedDates.ForeColor = UiTheme.Text;
        listExcludedDates.IntegralHeight = false;
        listExcludedDates.SelectionMode = SelectionMode.None;
        //
        // lblExcludedEmpty
        //
        lblExcludedEmpty.BackColor = UiTheme.SurfaceAlt;
        lblExcludedEmpty.Dock = DockStyle.Fill;
        lblExcludedEmpty.Font = UiTheme.BodyFont;
        lblExcludedEmpty.ForeColor = UiTheme.Muted;
        lblExcludedEmpty.Text = "선택한 날짜가 없습니다.";
        lblExcludedEmpty.TextAlign = ContentAlignment.MiddleCenter;
        //
        // btnSelectExcludedDates
        //
        btnSelectExcludedDates.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnSelectExcludedDates.Height = 40;
        btnSelectExcludedDates.Margin = new Padding(0, 4, 0, 0);
        btnSelectExcludedDates.Text = "제외 날짜 선택";
        btnSelectExcludedDates.UseVisualStyleBackColor = false;
        btnSelectExcludedDates.Click += BtnSelectExcludedDates_Click;
        UiTheme.StyleSecondaryButton(btnSelectExcludedDates);
        //
        // footerPanel
        //
        footerPanel.BackColor = UiTheme.Surface;
        footerPanel.Controls.Add(footerLayout);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Padding = new Padding(24, 14, 24, 14);
        //
        // footerLayout
        //
        footerLayout.ColumnCount = 2;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footerLayout.Controls.Add(lblFooterHint, 0, 0);
        footerLayout.Controls.Add(footerButtons, 1, 0);
        footerLayout.Dock = DockStyle.Fill;
        footerLayout.RowCount = 1;
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // lblFooterHint
        //
        lblFooterHint.Anchor = AnchorStyles.Left;
        lblFooterHint.AutoSize = true;
        lblFooterHint.Font = UiTheme.SmallFont;
        lblFooterHint.ForeColor = UiTheme.Muted;
        lblFooterHint.Text = "적용하면 가용시간과 제외 날짜를 함께 저장합니다.";
        //
        // footerButtons
        //
        footerButtons.AutoSize = true;
        footerButtons.Controls.Add(btnCancel);
        footerButtons.Controls.Add(btnApply);
        footerButtons.FlowDirection = FlowDirection.LeftToRight;
        footerButtons.Margin = new Padding(0);
        footerButtons.WrapContents = false;
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Size = new Size(92, 40);
        btnCancel.Text = "취소";
        btnCancel.UseVisualStyleBackColor = false;
        UiTheme.StyleSecondaryButton(btnCancel);
        //
        // btnApply
        //
        btnApply.Margin = new Padding(0);
        btnApply.Size = new Size(104, 40);
        btnApply.Text = "적용";
        btnApply.UseVisualStyleBackColor = false;
        btnApply.Click += BtnApply_Click;
        UiTheme.StylePrimaryButton(btnApply);
        //
        // AvailabilityForm
        //
        AcceptButton = btnApply;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.Background;
        CancelButton = btnCancel;
        ClientSize = new Size(780, 704);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(700, 640);
        Name = "AvailabilityForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "TimeBudget - 가용시간 설정";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        contentHost.ResumeLayout(false);
        contentHost.PerformLayout();
        contentLayout.ResumeLayout(false);
        availabilityPanel.ResumeLayout(false);
        availabilityLayout.ResumeLayout(false);
        availabilityLayout.PerformLayout();
        excludedPanel.ResumeLayout(false);
        excludedLayout.ResumeLayout(false);
        excludedLayout.PerformLayout();
        excludedListHost.ResumeLayout(false);
        footerPanel.ResumeLayout(false);
        footerLayout.ResumeLayout(false);
        footerLayout.PerformLayout();
        footerButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}
