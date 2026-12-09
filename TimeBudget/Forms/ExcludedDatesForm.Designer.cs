#nullable enable

using System.ComponentModel;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class ExcludedDatesForm
{
    private IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private TableLayoutPanel bodyLayout = null!;
    private Panel calendarCard = null!;
    private TableLayoutPanel calendarLayout = null!;
    private Label lblCalendarTitle = null!;
    private TableLayoutPanel calendarHeader = null!;
    private Button btnPreviousMonth = null!;
    private ComboBox cmbYear = null!;
    private ComboBox cmbMonth = null!;
    private Button btnToday = null!;
    private Button btnNextMonth = null!;
    private TableLayoutPanel calendarGrid = null!;
    private Label lblSelectionHint = null!;
    private Button btnAddSelection = null!;
    private Panel selectedCard = null!;
    private TableLayoutPanel selectedLayout = null!;
    private Label lblSelectedTitle = null!;
    private Label lblSelectedCount = null!;
    private Panel selectedListHost = null!;
    private ListBox listSelectedDates = null!;
    private Label lblEmpty = null!;
    private FlowLayoutPanel selectedButtons = null!;
    private Button btnRemove = null!;
    private Button btnClear = null!;
    private Panel footerPanel = null!;
    private FlowLayoutPanel footerButtons = null!;
    private Button btnCancel = null!;
    private Button btnOk = null!;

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
        bodyLayout = new TableLayoutPanel();
        calendarCard = new Panel();
        calendarLayout = new TableLayoutPanel();
        lblCalendarTitle = new Label();
        calendarHeader = new TableLayoutPanel();
        btnPreviousMonth = new Button();
        cmbYear = new ComboBox();
        cmbMonth = new ComboBox();
        btnToday = new Button();
        btnNextMonth = new Button();
        calendarGrid = new TableLayoutPanel();
        lblSelectionHint = new Label();
        btnAddSelection = new Button();
        selectedCard = new Panel();
        selectedLayout = new TableLayoutPanel();
        lblSelectedTitle = new Label();
        lblSelectedCount = new Label();
        selectedListHost = new Panel();
        listSelectedDates = new ListBox();
        lblEmpty = new Label();
        selectedButtons = new FlowLayoutPanel();
        btnRemove = new Button();
        btnClear = new Button();
        footerPanel = new Panel();
        footerButtons = new FlowLayoutPanel();
        btnCancel = new Button();
        btnOk = new Button();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        bodyLayout.SuspendLayout();
        calendarCard.SuspendLayout();
        calendarLayout.SuspendLayout();
        calendarHeader.SuspendLayout();
        selectedCard.SuspendLayout();
        selectedLayout.SuspendLayout();
        selectedListHost.SuspendLayout();
        selectedButtons.SuspendLayout();
        footerPanel.SuspendLayout();
        footerButtons.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(bodyLayout, 0, 1);
        rootLayout.Controls.Add(footerPanel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        //
        // headerPanel
        //
        headerPanel.BackColor = UiTheme.Surface;
        headerPanel.Controls.Add(lblSubtitle);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Padding = new Padding(24, 16, 24, 12);
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = UiTheme.TitleFont;
        lblTitle.ForeColor = UiTheme.Text;
        lblTitle.Location = new Point(24, 14);
        lblTitle.Text = "제외 날짜 선택";
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = UiTheme.BodyFont;
        lblSubtitle.ForeColor = UiTheme.Muted;
        lblSubtitle.Location = new Point(26, 55);
        lblSubtitle.Text = "첫 날짜와 끝 날짜를 차례로 클릭해 하루 또는 기간을 목록에 추가하세요.";
        //
        // bodyLayout
        //
        bodyLayout.ColumnCount = 2;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        bodyLayout.Controls.Add(calendarCard, 0, 0);
        bodyLayout.Controls.Add(selectedCard, 1, 0);
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Padding = new Padding(20, 18, 20, 18);
        bodyLayout.RowCount = 1;
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // calendarCard
        //
        calendarCard.BackColor = UiTheme.Surface;
        calendarCard.BorderStyle = BorderStyle.FixedSingle;
        calendarCard.Controls.Add(calendarLayout);
        calendarCard.Dock = DockStyle.Fill;
        calendarCard.Margin = new Padding(0, 0, 9, 0);
        calendarCard.Padding = new Padding(16, 12, 16, 14);
        //
        // calendarLayout
        //
        calendarLayout.ColumnCount = 1;
        calendarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        calendarLayout.Controls.Add(lblCalendarTitle, 0, 0);
        calendarLayout.Controls.Add(calendarHeader, 0, 1);
        calendarLayout.Controls.Add(calendarGrid, 0, 2);
        calendarLayout.Controls.Add(lblSelectionHint, 0, 3);
        calendarLayout.Controls.Add(btnAddSelection, 0, 4);
        calendarLayout.Dock = DockStyle.Fill;
        calendarLayout.RowCount = 5;
        calendarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        calendarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        calendarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        calendarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        calendarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        //
        // lblCalendarTitle
        //
        lblCalendarTitle.AutoSize = true;
        lblCalendarTitle.Font = UiTheme.HeadingFont;
        lblCalendarTitle.ForeColor = UiTheme.Text;
        lblCalendarTitle.Text = "월간 달력";
        //
        // calendarHeader
        //
        calendarHeader.ColumnCount = 6;
        calendarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
        calendarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        calendarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
        calendarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
        calendarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        calendarHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
        calendarHeader.Controls.Add(btnPreviousMonth, 0, 0);
        calendarHeader.Controls.Add(cmbYear, 1, 0);
        calendarHeader.Controls.Add(cmbMonth, 2, 0);
        calendarHeader.Controls.Add(btnToday, 3, 0);
        calendarHeader.Controls.Add(btnNextMonth, 5, 0);
        calendarHeader.Dock = DockStyle.Fill;
        calendarHeader.RowCount = 1;
        calendarHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // btnPreviousMonth
        //
        btnPreviousMonth.Dock = DockStyle.Fill;
        btnPreviousMonth.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
        btnPreviousMonth.Margin = new Padding(0, 2, 6, 4);
        btnPreviousMonth.Padding = new Padding(0);
        btnPreviousMonth.Text = "‹";
        btnPreviousMonth.UseVisualStyleBackColor = false;
        btnPreviousMonth.Click += BtnPreviousMonth_Click;
        UiTheme.StyleSecondaryButton(btnPreviousMonth);
        //
        // cmbYear
        //
        cmbYear.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbYear.Font = UiTheme.BodyFont;
        cmbYear.FormattingEnabled = true;
        cmbYear.Margin = new Padding(0, 0, 6, 0);
        cmbYear.SelectedIndexChanged += MonthSelector_SelectedIndexChanged;
        //
        // cmbMonth
        //
        cmbMonth.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMonth.Font = UiTheme.BodyFont;
        cmbMonth.FormattingEnabled = true;
        cmbMonth.Margin = new Padding(0, 0, 6, 0);
        cmbMonth.SelectedIndexChanged += MonthSelector_SelectedIndexChanged;
        //
        // btnToday
        //
        btnToday.Dock = DockStyle.Fill;
        btnToday.Margin = new Padding(0, 2, 6, 4);
        btnToday.Padding = new Padding(0);
        btnToday.Text = "오늘";
        btnToday.UseVisualStyleBackColor = false;
        btnToday.Click += BtnToday_Click;
        UiTheme.StyleSecondaryButton(btnToday);
        //
        // btnNextMonth
        //
        btnNextMonth.Dock = DockStyle.Fill;
        btnNextMonth.Font = new Font("맑은 고딕", 14F, FontStyle.Bold);
        btnNextMonth.Margin = new Padding(6, 2, 0, 4);
        btnNextMonth.Padding = new Padding(0);
        btnNextMonth.Text = "›";
        btnNextMonth.UseVisualStyleBackColor = false;
        btnNextMonth.Click += BtnNextMonth_Click;
        UiTheme.StyleSecondaryButton(btnNextMonth);
        //
        // calendarGrid
        //
        calendarGrid.BackColor = UiTheme.SurfaceAlt;
        calendarGrid.ColumnCount = 7;
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
        calendarGrid.Dock = DockStyle.Fill;
        calendarGrid.Margin = new Padding(0, 4, 0, 5);
        calendarGrid.Padding = new Padding(2);
        calendarGrid.RowCount = 7;
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6667F));
        //
        // lblSelectionHint
        //
        lblSelectionHint.Dock = DockStyle.Fill;
        lblSelectionHint.Font = UiTheme.SmallFont;
        lblSelectionHint.ForeColor = UiTheme.Muted;
        lblSelectionHint.Padding = new Padding(2, 4, 2, 2);
        lblSelectionHint.Text = "날짜를 클릭하세요.";
        lblSelectionHint.TextAlign = ContentAlignment.MiddleLeft;
        //
        // btnAddSelection
        //
        btnAddSelection.Dock = DockStyle.Fill;
        btnAddSelection.Enabled = false;
        btnAddSelection.Margin = new Padding(0, 4, 0, 0);
        btnAddSelection.Text = "선택 날짜 · 기간 추가";
        btnAddSelection.UseVisualStyleBackColor = false;
        btnAddSelection.Click += BtnAddSelection_Click;
        UiTheme.StylePrimaryButton(btnAddSelection);
        //
        // selectedCard
        //
        selectedCard.BackColor = UiTheme.Surface;
        selectedCard.BorderStyle = BorderStyle.FixedSingle;
        selectedCard.Controls.Add(selectedLayout);
        selectedCard.Dock = DockStyle.Fill;
        selectedCard.Margin = new Padding(9, 0, 0, 0);
        selectedCard.Padding = new Padding(16, 12, 16, 14);
        //
        // selectedLayout
        //
        selectedLayout.ColumnCount = 2;
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        selectedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        selectedLayout.Controls.Add(lblSelectedTitle, 0, 0);
        selectedLayout.Controls.Add(lblSelectedCount, 1, 0);
        selectedLayout.Controls.Add(selectedListHost, 0, 1);
        selectedLayout.Controls.Add(selectedButtons, 0, 2);
        selectedLayout.Dock = DockStyle.Fill;
        selectedLayout.RowCount = 3;
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        selectedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        selectedLayout.SetColumnSpan(selectedListHost, 2);
        selectedLayout.SetColumnSpan(selectedButtons, 2);
        //
        // lblSelectedTitle
        //
        lblSelectedTitle.AutoSize = true;
        lblSelectedTitle.Font = UiTheme.HeadingFont;
        lblSelectedTitle.ForeColor = UiTheme.Text;
        lblSelectedTitle.Text = "추가한 제외 날짜";
        //
        // lblSelectedCount
        //
        lblSelectedCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSelectedCount.AutoSize = true;
        lblSelectedCount.Font = UiTheme.SmallFont;
        lblSelectedCount.ForeColor = UiTheme.Brand;
        lblSelectedCount.Text = "총 0일";
        //
        // selectedListHost
        //
        selectedListHost.Controls.Add(lblEmpty);
        selectedListHost.Controls.Add(listSelectedDates);
        selectedListHost.Dock = DockStyle.Fill;
        //
        // listSelectedDates
        //
        listSelectedDates.BackColor = UiTheme.SurfaceAlt;
        listSelectedDates.BorderStyle = BorderStyle.FixedSingle;
        listSelectedDates.Dock = DockStyle.Fill;
        listSelectedDates.Font = UiTheme.BodyFont;
        listSelectedDates.ForeColor = UiTheme.Text;
        listSelectedDates.FormattingEnabled = true;
        listSelectedDates.IntegralHeight = false;
        listSelectedDates.SelectionMode = SelectionMode.MultiExtended;
        listSelectedDates.Format += ListSelectedDates_Format;
        listSelectedDates.SelectedIndexChanged += ListSelectedDates_SelectedIndexChanged;
        //
        // lblEmpty
        //
        lblEmpty.BackColor = UiTheme.SurfaceAlt;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = UiTheme.BodyFont;
        lblEmpty.ForeColor = UiTheme.Muted;
        lblEmpty.Text = "추가한 날짜가 없습니다.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        //
        // selectedButtons
        //
        selectedButtons.Controls.Add(btnRemove);
        selectedButtons.Controls.Add(btnClear);
        selectedButtons.Dock = DockStyle.Fill;
        selectedButtons.FlowDirection = FlowDirection.LeftToRight;
        selectedButtons.Margin = new Padding(0, 6, 0, 0);
        selectedButtons.WrapContents = false;
        //
        // btnRemove
        //
        btnRemove.Enabled = false;
        btnRemove.Margin = new Padding(0, 0, 8, 0);
        btnRemove.Size = new Size(92, 34);
        btnRemove.Text = "선택 삭제";
        btnRemove.UseVisualStyleBackColor = false;
        btnRemove.Click += BtnRemove_Click;
        UiTheme.StyleSecondaryButton(btnRemove);
        //
        // btnClear
        //
        btnClear.Enabled = false;
        btnClear.Margin = new Padding(0);
        btnClear.Size = new Size(88, 34);
        btnClear.Text = "전체 비우기";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += BtnClear_Click;
        UiTheme.StyleSecondaryButton(btnClear);
        //
        // footerPanel
        //
        footerPanel.BackColor = UiTheme.Surface;
        footerPanel.Controls.Add(footerButtons);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Padding = new Padding(20, 12, 20, 12);
        //
        // footerButtons
        //
        footerButtons.AutoSize = true;
        footerButtons.Controls.Add(btnOk);
        footerButtons.Controls.Add(btnCancel);
        footerButtons.Dock = DockStyle.Right;
        footerButtons.FlowDirection = FlowDirection.RightToLeft;
        footerButtons.WrapContents = false;
        //
        // btnOk
        //
        btnOk.DialogResult = DialogResult.OK;
        btnOk.Margin = new Padding(8, 0, 0, 0);
        btnOk.Size = new Size(96, 40);
        btnOk.Text = "확인";
        btnOk.UseVisualStyleBackColor = false;
        UiTheme.StylePrimaryButton(btnOk);
        //
        // btnCancel
        //
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Margin = new Padding(0);
        btnCancel.Size = new Size(88, 40);
        btnCancel.Text = "취소";
        btnCancel.UseVisualStyleBackColor = false;
        UiTheme.StyleSecondaryButton(btnCancel);
        //
        // ExcludedDatesForm
        //
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.Background;
        CancelButton = btnCancel;
        ClientSize = new Size(900, 650);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(800, 600);
        Name = "ExcludedDatesForm";
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "TimeBudget - 제외 날짜 선택";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        bodyLayout.ResumeLayout(false);
        calendarCard.ResumeLayout(false);
        calendarLayout.ResumeLayout(false);
        calendarLayout.PerformLayout();
        calendarHeader.ResumeLayout(false);
        selectedCard.ResumeLayout(false);
        selectedLayout.ResumeLayout(false);
        selectedLayout.PerformLayout();
        selectedListHost.ResumeLayout(false);
        selectedButtons.ResumeLayout(false);
        footerPanel.ResumeLayout(false);
        footerPanel.PerformLayout();
        footerButtons.ResumeLayout(false);
        ResumeLayout(false);
    }
}
