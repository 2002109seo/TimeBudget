#nullable enable

using System.ComponentModel;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class TodayScheduleForm
{
    private IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label lblTitle = null!;
    private Label lblCurrentDate = null!;
    private Label lblTodayBadge = null!;
    private TableLayoutPanel summaryLayout = null!;
    private Panel availableCard = null!;
    private TableLayoutPanel availableCardLayout = null!;
    private Label lblAvailableCaption = null!;
    private Label lblAvailableValue = null!;
    private Label lblAvailableHint = null!;
    private Panel autoCard = null!;
    private TableLayoutPanel autoCardLayout = null!;
    private Label lblAutoCaption = null!;
    private Label lblAutoValue = null!;
    private Label lblAutoHint = null!;
    private Panel fixedCard = null!;
    private TableLayoutPanel fixedCardLayout = null!;
    private Label lblFixedCaption = null!;
    private Label lblFixedValue = null!;
    private Label lblFixedHint = null!;
    private Panel timelinePanel = null!;
    private TableLayoutPanel timelineLayout = null!;
    private Label lblTimelineTitle = null!;
    private FlowLayoutPanel legendPanel = null!;
    private Panel autoLegendColor = null!;
    private Label lblAutoLegend = null!;
    private Panel fixedLegendColor = null!;
    private Label lblFixedLegend = null!;
    private Panel scheduleScroll = null!;
    private TableLayoutPanel scheduleList = null!;
    private Label lblScheduleEmpty = null!;
    private Panel footerPanel = null!;
    private TableLayoutPanel footerLayout = null!;
    private Label lblFooterHint = null!;
    private FlowLayoutPanel footerButtons = null!;
    private Button btnClose = null!;
    private Button btnViewMain = null!;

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
        lblTodayBadge = new Label();
        lblCurrentDate = new Label();
        lblTitle = new Label();
        summaryLayout = new TableLayoutPanel();
        availableCard = new Panel();
        availableCardLayout = new TableLayoutPanel();
        lblAvailableCaption = new Label();
        lblAvailableValue = new Label();
        lblAvailableHint = new Label();
        autoCard = new Panel();
        autoCardLayout = new TableLayoutPanel();
        lblAutoCaption = new Label();
        lblAutoValue = new Label();
        lblAutoHint = new Label();
        fixedCard = new Panel();
        fixedCardLayout = new TableLayoutPanel();
        lblFixedCaption = new Label();
        lblFixedValue = new Label();
        lblFixedHint = new Label();
        timelinePanel = new Panel();
        timelineLayout = new TableLayoutPanel();
        lblTimelineTitle = new Label();
        legendPanel = new FlowLayoutPanel();
        autoLegendColor = new Panel();
        lblAutoLegend = new Label();
        fixedLegendColor = new Panel();
        lblFixedLegend = new Label();
        scheduleScroll = new Panel();
        scheduleList = new TableLayoutPanel();
        lblScheduleEmpty = new Label();
        footerPanel = new Panel();
        footerLayout = new TableLayoutPanel();
        lblFooterHint = new Label();
        footerButtons = new FlowLayoutPanel();
        btnClose = new Button();
        btnViewMain = new Button();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        summaryLayout.SuspendLayout();
        availableCard.SuspendLayout();
        availableCardLayout.SuspendLayout();
        autoCard.SuspendLayout();
        autoCardLayout.SuspendLayout();
        fixedCard.SuspendLayout();
        fixedCardLayout.SuspendLayout();
        timelinePanel.SuspendLayout();
        timelineLayout.SuspendLayout();
        legendPanel.SuspendLayout();
        scheduleScroll.SuspendLayout();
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
        rootLayout.Controls.Add(summaryLayout, 0, 1);
        rootLayout.Controls.Add(timelinePanel, 0, 2);
        rootLayout.Controls.Add(footerPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 132F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        //
        // headerPanel
        //
        headerPanel.BackColor = UiTheme.Surface;
        headerPanel.Controls.Add(lblTodayBadge);
        headerPanel.Controls.Add(lblCurrentDate);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Padding = new Padding(28, 18, 28, 14);
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = UiTheme.TitleFont;
        lblTitle.ForeColor = UiTheme.Text;
        lblTitle.Location = new Point(28, 16);
        lblTitle.Text = "오늘의 일정";
        //
        // lblCurrentDate
        //
        lblCurrentDate.AutoSize = true;
        lblCurrentDate.Font = UiTheme.BodyFont;
        lblCurrentDate.ForeColor = UiTheme.Muted;
        lblCurrentDate.Location = new Point(30, 59);
        lblCurrentDate.Text = "오늘 날짜";
        //
        // lblTodayBadge
        //
        lblTodayBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTodayBadge.AutoSize = true;
        lblTodayBadge.BackColor = UiTheme.BrandSoft;
        lblTodayBadge.Font = UiTheme.HeadingFont;
        lblTodayBadge.ForeColor = UiTheme.Brand;
        lblTodayBadge.Location = new Point(690, 28);
        lblTodayBadge.Padding = new Padding(12, 5, 12, 5);
        lblTodayBadge.Text = "TODAY";
        //
        // summaryLayout
        //
        summaryLayout.ColumnCount = 3;
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        summaryLayout.Controls.Add(availableCard, 0, 0);
        summaryLayout.Controls.Add(autoCard, 1, 0);
        summaryLayout.Controls.Add(fixedCard, 2, 0);
        summaryLayout.Dock = DockStyle.Fill;
        summaryLayout.Padding = new Padding(24, 16, 24, 12);
        summaryLayout.RowCount = 1;
        summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // availableCard
        //
        availableCard.BackColor = UiTheme.Surface;
        availableCard.BorderStyle = BorderStyle.FixedSingle;
        availableCard.Controls.Add(availableCardLayout);
        availableCard.Dock = DockStyle.Fill;
        availableCard.Margin = new Padding(0, 0, 8, 0);
        availableCard.Padding = new Padding(16, 10, 16, 10);
        //
        // availableCardLayout
        //
        availableCardLayout.ColumnCount = 1;
        availableCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        availableCardLayout.Controls.Add(lblAvailableCaption, 0, 0);
        availableCardLayout.Controls.Add(lblAvailableValue, 0, 1);
        availableCardLayout.Controls.Add(lblAvailableHint, 0, 2);
        availableCardLayout.Dock = DockStyle.Fill;
        availableCardLayout.RowCount = 3;
        availableCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        availableCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        availableCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
        //
        // lblAvailableCaption
        //
        lblAvailableCaption.Anchor = AnchorStyles.Left;
        lblAvailableCaption.AutoSize = true;
        lblAvailableCaption.Font = UiTheme.SmallFont;
        lblAvailableCaption.ForeColor = UiTheme.Muted;
        lblAvailableCaption.Text = "오늘 가용시간";
        //
        // lblAvailableValue
        //
        lblAvailableValue.Anchor = AnchorStyles.Left;
        lblAvailableValue.AutoSize = true;
        lblAvailableValue.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
        lblAvailableValue.ForeColor = UiTheme.Text;
        lblAvailableValue.Text = string.Empty;
        //
        // lblAvailableHint
        //
        lblAvailableHint.Anchor = AnchorStyles.Left;
        lblAvailableHint.AutoSize = true;
        lblAvailableHint.Font = UiTheme.SmallFont;
        lblAvailableHint.ForeColor = UiTheme.Success;
        lblAvailableHint.Text = string.Empty;
        //
        // autoCard
        //
        autoCard.BackColor = UiTheme.AutoSoft;
        autoCard.BorderStyle = BorderStyle.FixedSingle;
        autoCard.Controls.Add(autoCardLayout);
        autoCard.Dock = DockStyle.Fill;
        autoCard.Margin = new Padding(8, 0, 8, 0);
        autoCard.Padding = new Padding(16, 10, 16, 10);
        //
        // autoCardLayout
        //
        autoCardLayout.ColumnCount = 1;
        autoCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        autoCardLayout.Controls.Add(lblAutoCaption, 0, 0);
        autoCardLayout.Controls.Add(lblAutoValue, 0, 1);
        autoCardLayout.Controls.Add(lblAutoHint, 0, 2);
        autoCardLayout.Dock = DockStyle.Fill;
        autoCardLayout.RowCount = 3;
        autoCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        autoCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        autoCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
        //
        // lblAutoCaption
        //
        lblAutoCaption.Anchor = AnchorStyles.Left;
        lblAutoCaption.AutoSize = true;
        lblAutoCaption.Font = UiTheme.SmallFont;
        lblAutoCaption.ForeColor = UiTheme.Auto;
        lblAutoCaption.Text = "자동 일정";
        //
        // lblAutoValue
        //
        lblAutoValue.Anchor = AnchorStyles.Left;
        lblAutoValue.AutoSize = true;
        lblAutoValue.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
        lblAutoValue.ForeColor = UiTheme.Text;
        lblAutoValue.Text = string.Empty;
        //
        // lblAutoHint
        //
        lblAutoHint.Anchor = AnchorStyles.Left;
        lblAutoHint.AutoSize = true;
        lblAutoHint.Font = UiTheme.SmallFont;
        lblAutoHint.ForeColor = UiTheme.Muted;
        lblAutoHint.Text = string.Empty;
        //
        // fixedCard
        //
        fixedCard.BackColor = UiTheme.FixedSoft;
        fixedCard.BorderStyle = BorderStyle.FixedSingle;
        fixedCard.Controls.Add(fixedCardLayout);
        fixedCard.Dock = DockStyle.Fill;
        fixedCard.Margin = new Padding(8, 0, 0, 0);
        fixedCard.Padding = new Padding(16, 10, 16, 10);
        //
        // fixedCardLayout
        //
        fixedCardLayout.ColumnCount = 1;
        fixedCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fixedCardLayout.Controls.Add(lblFixedCaption, 0, 0);
        fixedCardLayout.Controls.Add(lblFixedValue, 0, 1);
        fixedCardLayout.Controls.Add(lblFixedHint, 0, 2);
        fixedCardLayout.Dock = DockStyle.Fill;
        fixedCardLayout.RowCount = 3;
        fixedCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        fixedCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        fixedCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
        //
        // lblFixedCaption
        //
        lblFixedCaption.Anchor = AnchorStyles.Left;
        lblFixedCaption.AutoSize = true;
        lblFixedCaption.Font = UiTheme.SmallFont;
        lblFixedCaption.ForeColor = UiTheme.Fixed;
        lblFixedCaption.Text = "고정 일정";
        //
        // lblFixedValue
        //
        lblFixedValue.Anchor = AnchorStyles.Left;
        lblFixedValue.AutoSize = true;
        lblFixedValue.Font = new Font("맑은 고딕", 16F, FontStyle.Bold);
        lblFixedValue.ForeColor = UiTheme.Text;
        lblFixedValue.Text = string.Empty;
        //
        // lblFixedHint
        //
        lblFixedHint.Anchor = AnchorStyles.Left;
        lblFixedHint.AutoSize = true;
        lblFixedHint.Font = UiTheme.SmallFont;
        lblFixedHint.ForeColor = UiTheme.Muted;
        lblFixedHint.Text = string.Empty;
        //
        // timelinePanel
        //
        timelinePanel.BackColor = UiTheme.Surface;
        timelinePanel.BorderStyle = BorderStyle.FixedSingle;
        timelinePanel.Controls.Add(timelineLayout);
        timelinePanel.Dock = DockStyle.Fill;
        timelinePanel.Margin = new Padding(24, 0, 24, 18);
        timelinePanel.Padding = new Padding(20, 14, 20, 16);
        //
        // timelineLayout
        //
        timelineLayout.ColumnCount = 2;
        timelineLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        timelineLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        timelineLayout.Controls.Add(lblTimelineTitle, 0, 0);
        timelineLayout.Controls.Add(legendPanel, 1, 0);
        timelineLayout.Controls.Add(scheduleScroll, 0, 1);
        timelineLayout.Dock = DockStyle.Fill;
        timelineLayout.RowCount = 2;
        timelineLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        timelineLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        timelineLayout.SetColumnSpan(scheduleScroll, 2);
        //
        // lblTimelineTitle
        //
        lblTimelineTitle.Anchor = AnchorStyles.Left;
        lblTimelineTitle.AutoSize = true;
        lblTimelineTitle.Font = UiTheme.HeadingFont;
        lblTimelineTitle.ForeColor = UiTheme.Text;
        lblTimelineTitle.Text = "시간표";
        //
        // legendPanel
        //
        legendPanel.Anchor = AnchorStyles.Right;
        legendPanel.AutoSize = true;
        legendPanel.Controls.Add(autoLegendColor);
        legendPanel.Controls.Add(lblAutoLegend);
        legendPanel.Controls.Add(fixedLegendColor);
        legendPanel.Controls.Add(lblFixedLegend);
        legendPanel.FlowDirection = FlowDirection.LeftToRight;
        legendPanel.WrapContents = false;
        //
        // autoLegendColor
        //
        autoLegendColor.BackColor = UiTheme.Auto;
        autoLegendColor.Margin = new Padding(0, 6, 5, 0);
        autoLegendColor.Size = new Size(10, 10);
        //
        // lblAutoLegend
        //
        lblAutoLegend.AutoSize = true;
        lblAutoLegend.Font = UiTheme.SmallFont;
        lblAutoLegend.ForeColor = UiTheme.Muted;
        lblAutoLegend.Margin = new Padding(0, 3, 14, 0);
        lblAutoLegend.Text = "자동";
        //
        // fixedLegendColor
        //
        fixedLegendColor.BackColor = UiTheme.Fixed;
        fixedLegendColor.Margin = new Padding(0, 6, 5, 0);
        fixedLegendColor.Size = new Size(10, 10);
        //
        // lblFixedLegend
        //
        lblFixedLegend.AutoSize = true;
        lblFixedLegend.Font = UiTheme.SmallFont;
        lblFixedLegend.ForeColor = UiTheme.Muted;
        lblFixedLegend.Margin = new Padding(0, 3, 0, 0);
        lblFixedLegend.Text = "고정";
        //
        // scheduleScroll
        //
        scheduleScroll.AutoScroll = true;
        scheduleScroll.BackColor = UiTheme.Surface;
        scheduleScroll.Controls.Add(lblScheduleEmpty);
        scheduleScroll.Controls.Add(scheduleList);
        scheduleScroll.Dock = DockStyle.Fill;
        //
        // scheduleList
        //
        scheduleList.AutoSize = true;
        scheduleList.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        scheduleList.ColumnCount = 1;
        scheduleList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        scheduleList.Dock = DockStyle.Top;
        scheduleList.Padding = new Padding(0, 0, 0, 8);
        scheduleList.RowCount = 0;
        //
        // lblScheduleEmpty
        //
        lblScheduleEmpty.BackColor = UiTheme.Surface;
        lblScheduleEmpty.Dock = DockStyle.Fill;
        lblScheduleEmpty.Font = UiTheme.BodyFont;
        lblScheduleEmpty.ForeColor = UiTheme.Muted;
        lblScheduleEmpty.Text = "표시할 일정이 없습니다.";
        lblScheduleEmpty.TextAlign = ContentAlignment.MiddleCenter;
        //
        // footerPanel
        //
        footerPanel.BackColor = UiTheme.Surface;
        footerPanel.Controls.Add(footerLayout);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Padding = new Padding(24, 12, 24, 12);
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
        lblFooterHint.Text = string.Empty;
        //
        // footerButtons
        //
        footerButtons.AutoSize = true;
        footerButtons.Anchor = AnchorStyles.Right;
        footerButtons.Controls.Add(btnClose);
        footerButtons.Controls.Add(btnViewMain);
        footerButtons.FlowDirection = FlowDirection.LeftToRight;
        footerButtons.Margin = new Padding(0);
        footerButtons.WrapContents = false;
        //
        // btnClose
        //
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Margin = new Padding(0, 0, 8, 0);
        btnClose.Size = new Size(88, 40);
        btnClose.Text = "닫기";
        btnClose.UseVisualStyleBackColor = false;
        UiTheme.StyleSecondaryButton(btnClose);
        //
        // btnViewMain
        //
        btnViewMain.DialogResult = DialogResult.OK;
        btnViewMain.Margin = new Padding(0);
        btnViewMain.Size = new Size(130, 40);
        btnViewMain.Text = "메인 화면 보기";
        btnViewMain.UseVisualStyleBackColor = false;
        UiTheme.StylePrimaryButton(btnViewMain);
        //
        // TodayScheduleForm
        //
        AcceptButton = btnViewMain;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.Background;
        CancelButton = btnClose;
        ClientSize = new Size(820, 650);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(740, 600);
        Name = "TodayScheduleForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "TimeBudget - 오늘의 일정";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        summaryLayout.ResumeLayout(false);
        availableCard.ResumeLayout(false);
        availableCardLayout.ResumeLayout(false);
        availableCardLayout.PerformLayout();
        autoCard.ResumeLayout(false);
        autoCardLayout.ResumeLayout(false);
        autoCardLayout.PerformLayout();
        fixedCard.ResumeLayout(false);
        fixedCardLayout.ResumeLayout(false);
        fixedCardLayout.PerformLayout();
        timelinePanel.ResumeLayout(false);
        timelineLayout.ResumeLayout(false);
        timelineLayout.PerformLayout();
        legendPanel.ResumeLayout(false);
        legendPanel.PerformLayout();
        scheduleScroll.ResumeLayout(false);
        scheduleScroll.PerformLayout();
        footerPanel.ResumeLayout(false);
        footerLayout.ResumeLayout(false);
        footerLayout.PerformLayout();
        footerButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}
