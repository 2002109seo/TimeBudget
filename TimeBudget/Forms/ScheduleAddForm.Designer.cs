#nullable enable

using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class ScheduleAddForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel rootLayout = null!;
    private Panel scrollPanel = null!;
    private TableLayoutPanel contentLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Button btnCategorySettings = null!;
    private Panel pnlTypeCard = null!;
    private TableLayoutPanel typeLayout = null!;
    private Label lblTypeSection = null!;
    private TableLayoutPanel typeOptionsLayout = null!;
    private RadioButton rdoAutomatic = null!;
    private RadioButton rdoFixed = null!;
    private Label lblTypeDescription = null!;
    private Panel pnlCommonCard = null!;
    private TableLayoutPanel commonLayout = null!;
    private Label lblCommonSection = null!;
    private Label lblTitleField = null!;
    private TextBox txtTitle = null!;
    private Label lblCategoryField = null!;
    private ComboBox cboCategory = null!;
    private Label lblMemoField = null!;
    private TextBox txtMemo = null!;
    private Panel pnlAutomaticFields = null!;
    private TableLayoutPanel automaticLayout = null!;
    private Label lblAutomaticSection = null!;
    private Label lblAutomaticBadge = null!;
    private Label lblAutoStartDate = null!;
    private DateTimePicker dtpAutoStartDate = null!;
    private Label lblAutoDeadline = null!;
    private DateTimePicker dtpAutoDeadline = null!;
    private Label lblExpectedDuration = null!;
    private TableLayoutPanel durationLayout = null!;
    private NumericUpDown nudExpectedHours = null!;
    private Label lblHoursUnit = null!;
    private NumericUpDown nudExpectedMinutes = null!;
    private Label lblMinutesUnit = null!;
    private Label lblPriority = null!;
    private ComboBox cboPriority = null!;
    private Label lblAllowedDays = null!;
    private TableLayoutPanel allowedDaysLayout = null!;
    private CheckBox chkWeekdayAllowed = null!;
    private CheckBox chkWeekendAllowed = null!;
    private Label lblAutomaticNote = null!;
    private Panel pnlFixedFields = null!;
    private TableLayoutPanel fixedLayout = null!;
    private Label lblFixedSection = null!;
    private Label lblFixedBadge = null!;
    private Label lblFixedDate = null!;
    private DateTimePicker dtpFixedDate = null!;
    private Label lblFixedStartTime = null!;
    private DateTimePicker dtpFixedStartTime = null!;
    private Label lblFixedEndTime = null!;
    private DateTimePicker dtpFixedEndTime = null!;
    private Label lblFixedNote = null!;
    private Panel footerPanel = null!;
    private FlowLayoutPanel footerButtons = null!;
    private Button btnAdd = null!;
    private Button btnCancel = null!;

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
        scrollPanel = new Panel();
        contentLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        btnCategorySettings = new Button();
        pnlTypeCard = new Panel();
        typeLayout = new TableLayoutPanel();
        lblTypeSection = new Label();
        typeOptionsLayout = new TableLayoutPanel();
        rdoAutomatic = new RadioButton();
        rdoFixed = new RadioButton();
        lblTypeDescription = new Label();
        pnlCommonCard = new Panel();
        commonLayout = new TableLayoutPanel();
        lblCommonSection = new Label();
        lblTitleField = new Label();
        txtTitle = new TextBox();
        lblCategoryField = new Label();
        cboCategory = new ComboBox();
        lblMemoField = new Label();
        txtMemo = new TextBox();
        pnlAutomaticFields = new Panel();
        automaticLayout = new TableLayoutPanel();
        lblAutomaticSection = new Label();
        lblAutomaticBadge = new Label();
        lblAutoStartDate = new Label();
        dtpAutoStartDate = new DateTimePicker();
        lblAutoDeadline = new Label();
        dtpAutoDeadline = new DateTimePicker();
        lblExpectedDuration = new Label();
        durationLayout = new TableLayoutPanel();
        nudExpectedHours = new NumericUpDown();
        lblHoursUnit = new Label();
        nudExpectedMinutes = new NumericUpDown();
        lblMinutesUnit = new Label();
        lblPriority = new Label();
        cboPriority = new ComboBox();
        lblAllowedDays = new Label();
        allowedDaysLayout = new TableLayoutPanel();
        chkWeekdayAllowed = new CheckBox();
        chkWeekendAllowed = new CheckBox();
        lblAutomaticNote = new Label();
        pnlFixedFields = new Panel();
        fixedLayout = new TableLayoutPanel();
        lblFixedSection = new Label();
        lblFixedBadge = new Label();
        lblFixedDate = new Label();
        dtpFixedDate = new DateTimePicker();
        lblFixedStartTime = new Label();
        dtpFixedStartTime = new DateTimePicker();
        lblFixedEndTime = new Label();
        dtpFixedEndTime = new DateTimePicker();
        lblFixedNote = new Label();
        footerPanel = new Panel();
        footerButtons = new FlowLayoutPanel();
        btnAdd = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)nudExpectedHours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudExpectedMinutes).BeginInit();
        SuspendLayout();

        // rootLayout
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(scrollPanel, 0, 0);
        rootLayout.Controls.Add(footerPanel, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.TabIndex = 0;

        // scrollPanel
        scrollPanel.AutoScroll = true;
        scrollPanel.BackColor = UiTheme.Background;
        scrollPanel.Controls.Add(contentLayout);
        scrollPanel.Dock = DockStyle.Fill;
        scrollPanel.Margin = new Padding(0);
        scrollPanel.Name = "scrollPanel";
        scrollPanel.Padding = new Padding(24, 20, 24, 20);
        scrollPanel.TabIndex = 0;

        // contentLayout
        contentLayout.AutoSize = true;
        contentLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        contentLayout.BackColor = UiTheme.Background;
        contentLayout.ColumnCount = 1;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        contentLayout.Controls.Add(headerLayout, 0, 0);
        contentLayout.Controls.Add(pnlTypeCard, 0, 1);
        contentLayout.Controls.Add(pnlCommonCard, 0, 2);
        contentLayout.Controls.Add(pnlAutomaticFields, 0, 3);
        contentLayout.Controls.Add(pnlFixedFields, 0, 4);
        contentLayout.Dock = DockStyle.Top;
        contentLayout.Margin = new Padding(0);
        contentLayout.Name = "contentLayout";
        contentLayout.RowCount = 5;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        contentLayout.TabIndex = 0;

        // headerLayout
        headerLayout.AutoSize = true;
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        headerLayout.Controls.Add(lblTitle, 0, 0);
        headerLayout.Controls.Add(lblSubtitle, 0, 1);
        headerLayout.Controls.Add(btnCategorySettings, 1, 0);
        headerLayout.SetRowSpan(btnCategorySettings, 2);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0, 0, 0, 16);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 2;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerLayout.TabIndex = 0;

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = UiTheme.TitleFont;
        lblTitle.ForeColor = UiTheme.Text;
        lblTitle.Margin = new Padding(0, 0, 0, 5);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "일정 추가";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = UiTheme.BodyFont;
        lblSubtitle.ForeColor = UiTheme.Muted;
        lblSubtitle.Margin = new Padding(1, 0, 0, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Text = "일정 유형과 필요한 정보를 입력하세요.";

        // btnCategorySettings
        btnCategorySettings.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        btnCategorySettings.Font = UiTheme.BodyFont;
        btnCategorySettings.Margin = new Padding(10, 0, 0, 0);
        btnCategorySettings.Name = "btnCategorySettings";
        btnCategorySettings.Size = new Size(122, 38);
        btnCategorySettings.TabIndex = 0;
        btnCategorySettings.Text = "카테고리 설정";
        btnCategorySettings.UseVisualStyleBackColor = false;
        btnCategorySettings.Click += BtnCategorySettings_Click;

        // pnlTypeCard
        pnlTypeCard.AutoSize = true;
        pnlTypeCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlTypeCard.BackColor = UiTheme.Surface;
        pnlTypeCard.BorderStyle = BorderStyle.FixedSingle;
        pnlTypeCard.Controls.Add(typeLayout);
        pnlTypeCard.Dock = DockStyle.Fill;
        pnlTypeCard.Margin = new Padding(0, 0, 0, 12);
        pnlTypeCard.Name = "pnlTypeCard";
        pnlTypeCard.Padding = new Padding(18, 15, 18, 15);
        pnlTypeCard.TabIndex = 1;

        // typeLayout
        typeLayout.AutoSize = true;
        typeLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        typeLayout.ColumnCount = 1;
        typeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        typeLayout.Controls.Add(lblTypeSection, 0, 0);
        typeLayout.Controls.Add(typeOptionsLayout, 0, 1);
        typeLayout.Controls.Add(lblTypeDescription, 0, 2);
        typeLayout.Dock = DockStyle.Top;
        typeLayout.Margin = new Padding(0);
        typeLayout.Name = "typeLayout";
        typeLayout.RowCount = 3;
        typeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        typeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        typeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        typeLayout.TabIndex = 0;

        // lblTypeSection
        lblTypeSection.AutoSize = true;
        lblTypeSection.Font = UiTheme.HeadingFont;
        lblTypeSection.ForeColor = UiTheme.Text;
        lblTypeSection.Margin = new Padding(0, 0, 0, 10);
        lblTypeSection.Name = "lblTypeSection";
        lblTypeSection.Text = "일정 유형";

        // typeOptionsLayout
        typeOptionsLayout.AutoSize = true;
        typeOptionsLayout.ColumnCount = 2;
        typeOptionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        typeOptionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        typeOptionsLayout.Controls.Add(rdoAutomatic, 0, 0);
        typeOptionsLayout.Controls.Add(rdoFixed, 1, 0);
        typeOptionsLayout.Dock = DockStyle.Fill;
        typeOptionsLayout.Margin = new Padding(0, 0, 0, 8);
        typeOptionsLayout.Name = "typeOptionsLayout";
        typeOptionsLayout.RowCount = 1;
        typeOptionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        typeOptionsLayout.TabIndex = 1;

        // rdoAutomatic
        rdoAutomatic.Appearance = Appearance.Button;
        rdoAutomatic.BackColor = UiTheme.AutoSoft;
        rdoAutomatic.Checked = true;
        rdoAutomatic.Dock = DockStyle.Fill;
        rdoAutomatic.FlatStyle = FlatStyle.Flat;
        rdoAutomatic.Font = UiTheme.HeadingFont;
        rdoAutomatic.ForeColor = UiTheme.Auto;
        rdoAutomatic.Margin = new Padding(0, 0, 5, 0);
        rdoAutomatic.Name = "rdoAutomatic";
        rdoAutomatic.TabIndex = 0;
        rdoAutomatic.TabStop = true;
        rdoAutomatic.Text = "자동 일정";
        rdoAutomatic.TextAlign = ContentAlignment.MiddleCenter;
        rdoAutomatic.UseVisualStyleBackColor = false;
        rdoAutomatic.CheckedChanged += ScheduleType_CheckedChanged;

        // rdoFixed
        rdoFixed.Appearance = Appearance.Button;
        rdoFixed.BackColor = UiTheme.SurfaceAlt;
        rdoFixed.Dock = DockStyle.Fill;
        rdoFixed.FlatStyle = FlatStyle.Flat;
        rdoFixed.Font = UiTheme.HeadingFont;
        rdoFixed.ForeColor = UiTheme.Muted;
        rdoFixed.Margin = new Padding(5, 0, 0, 0);
        rdoFixed.Name = "rdoFixed";
        rdoFixed.TabIndex = 1;
        rdoFixed.Text = "고정 일정";
        rdoFixed.TextAlign = ContentAlignment.MiddleCenter;
        rdoFixed.UseVisualStyleBackColor = false;
        rdoFixed.CheckedChanged += ScheduleType_CheckedChanged;

        // lblTypeDescription
        lblTypeDescription.AutoSize = true;
        lblTypeDescription.Font = UiTheme.SmallFont;
        lblTypeDescription.ForeColor = UiTheme.Auto;
        lblTypeDescription.Margin = new Padding(1, 0, 0, 0);
        lblTypeDescription.Name = "lblTypeDescription";
        lblTypeDescription.Text = "할 일과 조건을 입력하면 이후 자동배치 기능에서 시간을 계산합니다.";

        // pnlCommonCard
        pnlCommonCard.AutoSize = true;
        pnlCommonCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlCommonCard.BackColor = UiTheme.Surface;
        pnlCommonCard.BorderStyle = BorderStyle.FixedSingle;
        pnlCommonCard.Controls.Add(commonLayout);
        pnlCommonCard.Dock = DockStyle.Fill;
        pnlCommonCard.Margin = new Padding(0, 0, 0, 12);
        pnlCommonCard.Name = "pnlCommonCard";
        pnlCommonCard.Padding = new Padding(18, 15, 18, 15);
        pnlCommonCard.TabIndex = 2;

        // commonLayout
        commonLayout.AutoSize = true;
        commonLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        commonLayout.ColumnCount = 2;
        commonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
        commonLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        commonLayout.Controls.Add(lblCommonSection, 0, 0);
        commonLayout.Controls.Add(lblTitleField, 0, 1);
        commonLayout.Controls.Add(txtTitle, 1, 1);
        commonLayout.Controls.Add(lblCategoryField, 0, 2);
        commonLayout.Controls.Add(cboCategory, 1, 2);
        commonLayout.Controls.Add(lblMemoField, 0, 3);
        commonLayout.Controls.Add(txtMemo, 1, 3);
        commonLayout.Dock = DockStyle.Top;
        commonLayout.Margin = new Padding(0);
        commonLayout.Name = "commonLayout";
        commonLayout.RowCount = 4;
        commonLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        commonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        commonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        commonLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        commonLayout.TabIndex = 0;

        // lblCommonSection
        lblCommonSection.AutoSize = true;
        commonLayout.SetColumnSpan(lblCommonSection, 2);
        lblCommonSection.Font = UiTheme.HeadingFont;
        lblCommonSection.ForeColor = UiTheme.Text;
        lblCommonSection.Margin = new Padding(0, 0, 0, 12);
        lblCommonSection.Name = "lblCommonSection";
        lblCommonSection.Text = "공통 정보";

        // lblTitleField
        lblTitleField.Anchor = AnchorStyles.Left;
        lblTitleField.AutoSize = true;
        lblTitleField.Font = UiTheme.BodyFont;
        lblTitleField.ForeColor = UiTheme.Text;
        lblTitleField.Margin = new Padding(0);
        lblTitleField.Name = "lblTitleField";
        lblTitleField.Text = "제목";

        // txtTitle
        txtTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtTitle.Font = UiTheme.BodyFont;
        txtTitle.Margin = new Padding(0, 5, 0, 5);
        txtTitle.Name = "txtTitle";
        txtTitle.PlaceholderText = "일정 제목을 입력하세요";
        txtTitle.TabIndex = 0;

        // lblCategoryField
        lblCategoryField.Anchor = AnchorStyles.Left;
        lblCategoryField.AutoSize = true;
        lblCategoryField.Font = UiTheme.BodyFont;
        lblCategoryField.ForeColor = UiTheme.Text;
        lblCategoryField.Margin = new Padding(0);
        lblCategoryField.Name = "lblCategoryField";
        lblCategoryField.Text = "카테고리";

        // cboCategory
        cboCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.Font = UiTheme.BodyFont;
        cboCategory.FormattingEnabled = true;
        cboCategory.Margin = new Padding(0, 5, 0, 5);
        cboCategory.Name = "cboCategory";
        cboCategory.TabIndex = 1;

        // lblMemoField
        lblMemoField.Anchor = AnchorStyles.Left;
        lblMemoField.AutoSize = true;
        lblMemoField.Font = UiTheme.BodyFont;
        lblMemoField.ForeColor = UiTheme.Text;
        lblMemoField.Margin = new Padding(0);
        lblMemoField.Name = "lblMemoField";
        lblMemoField.Text = "메모";

        // txtMemo
        txtMemo.Dock = DockStyle.Fill;
        txtMemo.Font = UiTheme.BodyFont;
        txtMemo.Margin = new Padding(0, 5, 0, 0);
        txtMemo.Multiline = true;
        txtMemo.Name = "txtMemo";
        txtMemo.PlaceholderText = "메모를 입력하세요";
        txtMemo.ScrollBars = ScrollBars.Vertical;
        txtMemo.TabIndex = 2;

        // pnlAutomaticFields
        pnlAutomaticFields.AutoSize = true;
        pnlAutomaticFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlAutomaticFields.BackColor = UiTheme.Surface;
        pnlAutomaticFields.BorderStyle = BorderStyle.FixedSingle;
        pnlAutomaticFields.Controls.Add(automaticLayout);
        pnlAutomaticFields.Dock = DockStyle.Fill;
        pnlAutomaticFields.Margin = new Padding(0, 0, 0, 12);
        pnlAutomaticFields.Name = "pnlAutomaticFields";
        pnlAutomaticFields.Padding = new Padding(18, 15, 18, 15);
        pnlAutomaticFields.TabIndex = 3;

        // automaticLayout
        automaticLayout.AutoSize = true;
        automaticLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        automaticLayout.ColumnCount = 2;
        automaticLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
        automaticLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        automaticLayout.Controls.Add(lblAutomaticSection, 0, 0);
        automaticLayout.Controls.Add(lblAutomaticBadge, 1, 0);
        automaticLayout.Controls.Add(lblAutoStartDate, 0, 1);
        automaticLayout.Controls.Add(dtpAutoStartDate, 1, 1);
        automaticLayout.Controls.Add(lblAutoDeadline, 0, 2);
        automaticLayout.Controls.Add(dtpAutoDeadline, 1, 2);
        automaticLayout.Controls.Add(lblExpectedDuration, 0, 3);
        automaticLayout.Controls.Add(durationLayout, 1, 3);
        automaticLayout.Controls.Add(lblPriority, 0, 4);
        automaticLayout.Controls.Add(cboPriority, 1, 4);
        automaticLayout.Controls.Add(lblAllowedDays, 0, 5);
        automaticLayout.Controls.Add(allowedDaysLayout, 1, 5);
        automaticLayout.Controls.Add(lblAutomaticNote, 0, 6);
        automaticLayout.Dock = DockStyle.Top;
        automaticLayout.Margin = new Padding(0);
        automaticLayout.Name = "automaticLayout";
        automaticLayout.RowCount = 7;
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        automaticLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        automaticLayout.TabIndex = 0;

        // lblAutomaticSection
        lblAutomaticSection.AutoSize = true;
        lblAutomaticSection.Font = UiTheme.HeadingFont;
        lblAutomaticSection.ForeColor = UiTheme.Text;
        lblAutomaticSection.Margin = new Padding(0, 0, 0, 12);
        lblAutomaticSection.Name = "lblAutomaticSection";
        lblAutomaticSection.Text = "자동 일정 조건";

        // lblAutomaticBadge
        lblAutomaticBadge.Anchor = AnchorStyles.Right;
        lblAutomaticBadge.AutoSize = true;
        lblAutomaticBadge.BackColor = UiTheme.AutoSoft;
        lblAutomaticBadge.Font = UiTheme.SmallFont;
        lblAutomaticBadge.ForeColor = UiTheme.Auto;
        lblAutomaticBadge.Margin = new Padding(0, 0, 0, 12);
        lblAutomaticBadge.Name = "lblAutomaticBadge";
        lblAutomaticBadge.Padding = new Padding(8, 4, 8, 4);
        lblAutomaticBadge.Text = "AUTO";

        // lblAutoStartDate
        lblAutoStartDate.Anchor = AnchorStyles.Left;
        lblAutoStartDate.AutoSize = true;
        lblAutoStartDate.Font = UiTheme.BodyFont;
        lblAutoStartDate.ForeColor = UiTheme.Text;
        lblAutoStartDate.Margin = new Padding(0);
        lblAutoStartDate.Name = "lblAutoStartDate";
        lblAutoStartDate.Text = "시작 가능일";

        // dtpAutoStartDate
        dtpAutoStartDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpAutoStartDate.CalendarForeColor = UiTheme.Text;
        dtpAutoStartDate.CalendarMonthBackground = UiTheme.Surface;
        dtpAutoStartDate.CustomFormat = "yyyy-MM-dd";
        dtpAutoStartDate.Font = UiTheme.BodyFont;
        dtpAutoStartDate.Format = DateTimePickerFormat.Custom;
        dtpAutoStartDate.Margin = new Padding(0, 5, 0, 5);
        dtpAutoStartDate.Name = "dtpAutoStartDate";
        dtpAutoStartDate.TabIndex = 0;

        // lblAutoDeadline
        lblAutoDeadline.Anchor = AnchorStyles.Left;
        lblAutoDeadline.AutoSize = true;
        lblAutoDeadline.Font = UiTheme.BodyFont;
        lblAutoDeadline.ForeColor = UiTheme.Text;
        lblAutoDeadline.Margin = new Padding(0);
        lblAutoDeadline.Name = "lblAutoDeadline";
        lblAutoDeadline.Text = "마감일";

        // dtpAutoDeadline
        dtpAutoDeadline.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpAutoDeadline.CalendarForeColor = UiTheme.Text;
        dtpAutoDeadline.CalendarMonthBackground = UiTheme.Surface;
        dtpAutoDeadline.CustomFormat = "yyyy-MM-dd";
        dtpAutoDeadline.Font = UiTheme.BodyFont;
        dtpAutoDeadline.Format = DateTimePickerFormat.Custom;
        dtpAutoDeadline.Margin = new Padding(0, 5, 0, 5);
        dtpAutoDeadline.Name = "dtpAutoDeadline";
        dtpAutoDeadline.TabIndex = 1;

        // lblExpectedDuration
        lblExpectedDuration.Anchor = AnchorStyles.Left;
        lblExpectedDuration.AutoSize = true;
        lblExpectedDuration.Font = UiTheme.BodyFont;
        lblExpectedDuration.ForeColor = UiTheme.Text;
        lblExpectedDuration.Margin = new Padding(0);
        lblExpectedDuration.Name = "lblExpectedDuration";
        lblExpectedDuration.Text = "예상 작업 시간";

        // durationLayout
        durationLayout.ColumnCount = 4;
        durationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        durationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        durationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        durationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        durationLayout.Controls.Add(nudExpectedHours, 0, 0);
        durationLayout.Controls.Add(lblHoursUnit, 1, 0);
        durationLayout.Controls.Add(nudExpectedMinutes, 2, 0);
        durationLayout.Controls.Add(lblMinutesUnit, 3, 0);
        durationLayout.Dock = DockStyle.Fill;
        durationLayout.Margin = new Padding(0);
        durationLayout.Name = "durationLayout";
        durationLayout.RowCount = 1;
        durationLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        durationLayout.TabIndex = 2;

        // nudExpectedHours
        nudExpectedHours.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudExpectedHours.Font = UiTheme.BodyFont;
        nudExpectedHours.Margin = new Padding(0, 5, 4, 5);
        nudExpectedHours.Maximum = 999;
        nudExpectedHours.Name = "nudExpectedHours";
        nudExpectedHours.TabIndex = 0;
        nudExpectedHours.TextAlign = HorizontalAlignment.Right;

        // lblHoursUnit
        lblHoursUnit.Anchor = AnchorStyles.Left;
        lblHoursUnit.AutoSize = true;
        lblHoursUnit.Font = UiTheme.BodyFont;
        lblHoursUnit.ForeColor = UiTheme.Muted;
        lblHoursUnit.Margin = new Padding(0);
        lblHoursUnit.Name = "lblHoursUnit";
        lblHoursUnit.Text = "시간";

        // nudExpectedMinutes
        nudExpectedMinutes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudExpectedMinutes.Font = UiTheme.BodyFont;
        nudExpectedMinutes.Margin = new Padding(0, 5, 4, 5);
        nudExpectedMinutes.Maximum = 59;
        nudExpectedMinutes.Name = "nudExpectedMinutes";
        nudExpectedMinutes.TabIndex = 1;
        nudExpectedMinutes.TextAlign = HorizontalAlignment.Right;

        // lblMinutesUnit
        lblMinutesUnit.Anchor = AnchorStyles.Left;
        lblMinutesUnit.AutoSize = true;
        lblMinutesUnit.Font = UiTheme.BodyFont;
        lblMinutesUnit.ForeColor = UiTheme.Muted;
        lblMinutesUnit.Margin = new Padding(0);
        lblMinutesUnit.Name = "lblMinutesUnit";
        lblMinutesUnit.Text = "분";

        // lblPriority
        lblPriority.Anchor = AnchorStyles.Left;
        lblPriority.AutoSize = true;
        lblPriority.Font = UiTheme.BodyFont;
        lblPriority.ForeColor = UiTheme.Text;
        lblPriority.Margin = new Padding(0);
        lblPriority.Name = "lblPriority";
        lblPriority.Text = "우선순위";

        // cboPriority
        cboPriority.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboPriority.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPriority.Font = UiTheme.BodyFont;
        cboPriority.FormattingEnabled = true;
        cboPriority.Items.AddRange(new object[] { "낮음", "보통", "높음" });
        cboPriority.Margin = new Padding(0, 5, 0, 5);
        cboPriority.Name = "cboPriority";
        cboPriority.SelectedIndex = 1;
        cboPriority.TabIndex = 3;

        // lblAllowedDays
        lblAllowedDays.Anchor = AnchorStyles.Left;
        lblAllowedDays.AutoSize = true;
        lblAllowedDays.Font = UiTheme.BodyFont;
        lblAllowedDays.ForeColor = UiTheme.Text;
        lblAllowedDays.Margin = new Padding(0);
        lblAllowedDays.Name = "lblAllowedDays";
        lblAllowedDays.Text = "배치 허용 요일";

        // allowedDaysLayout
        allowedDaysLayout.ColumnCount = 2;
        allowedDaysLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        allowedDaysLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        allowedDaysLayout.Controls.Add(chkWeekdayAllowed, 0, 0);
        allowedDaysLayout.Controls.Add(chkWeekendAllowed, 1, 0);
        allowedDaysLayout.Dock = DockStyle.Fill;
        allowedDaysLayout.Margin = new Padding(0);
        allowedDaysLayout.Name = "allowedDaysLayout";
        allowedDaysLayout.RowCount = 1;
        allowedDaysLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        allowedDaysLayout.TabIndex = 4;

        // chkWeekdayAllowed
        chkWeekdayAllowed.Anchor = AnchorStyles.Left;
        chkWeekdayAllowed.AutoSize = true;
        chkWeekdayAllowed.Checked = true;
        chkWeekdayAllowed.CheckState = CheckState.Checked;
        chkWeekdayAllowed.Font = UiTheme.BodyFont;
        chkWeekdayAllowed.ForeColor = UiTheme.Text;
        chkWeekdayAllowed.Margin = new Padding(0);
        chkWeekdayAllowed.Name = "chkWeekdayAllowed";
        chkWeekdayAllowed.TabIndex = 0;
        chkWeekdayAllowed.Text = "평일 허용";
        chkWeekdayAllowed.UseVisualStyleBackColor = true;

        // chkWeekendAllowed
        chkWeekendAllowed.Anchor = AnchorStyles.Left;
        chkWeekendAllowed.AutoSize = true;
        chkWeekendAllowed.Font = UiTheme.BodyFont;
        chkWeekendAllowed.ForeColor = UiTheme.Text;
        chkWeekendAllowed.Margin = new Padding(0);
        chkWeekendAllowed.Name = "chkWeekendAllowed";
        chkWeekendAllowed.TabIndex = 1;
        chkWeekendAllowed.Text = "주말 허용";
        chkWeekendAllowed.UseVisualStyleBackColor = true;

        // lblAutomaticNote
        lblAutomaticNote.AutoSize = true;
        lblAutomaticNote.BackColor = UiTheme.AutoSoft;
        automaticLayout.SetColumnSpan(lblAutomaticNote, 2);
        lblAutomaticNote.Dock = DockStyle.Fill;
        lblAutomaticNote.Font = UiTheme.SmallFont;
        lblAutomaticNote.ForeColor = UiTheme.Auto;
        lblAutomaticNote.Margin = new Padding(0, 10, 0, 0);
        lblAutomaticNote.Name = "lblAutomaticNote";
        lblAutomaticNote.Padding = new Padding(12, 9, 12, 9);
        lblAutomaticNote.Text = "안내: 자동 일정의 실제 시작·종료 시간은 이후 자동배치 기능에서 계산됩니다.";
        lblAutomaticNote.TextAlign = ContentAlignment.MiddleLeft;

        // pnlFixedFields
        pnlFixedFields.AutoSize = true;
        pnlFixedFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlFixedFields.BackColor = UiTheme.Surface;
        pnlFixedFields.BorderStyle = BorderStyle.FixedSingle;
        pnlFixedFields.Controls.Add(fixedLayout);
        pnlFixedFields.Dock = DockStyle.Fill;
        pnlFixedFields.Margin = new Padding(0, 0, 0, 12);
        pnlFixedFields.Name = "pnlFixedFields";
        pnlFixedFields.Padding = new Padding(18, 15, 18, 15);
        pnlFixedFields.TabIndex = 4;
        pnlFixedFields.Visible = false;

        // fixedLayout
        fixedLayout.AutoSize = true;
        fixedLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fixedLayout.ColumnCount = 2;
        fixedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
        fixedLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fixedLayout.Controls.Add(lblFixedSection, 0, 0);
        fixedLayout.Controls.Add(lblFixedBadge, 1, 0);
        fixedLayout.Controls.Add(lblFixedDate, 0, 1);
        fixedLayout.Controls.Add(dtpFixedDate, 1, 1);
        fixedLayout.Controls.Add(lblFixedStartTime, 0, 2);
        fixedLayout.Controls.Add(dtpFixedStartTime, 1, 2);
        fixedLayout.Controls.Add(lblFixedEndTime, 0, 3);
        fixedLayout.Controls.Add(dtpFixedEndTime, 1, 3);
        fixedLayout.Controls.Add(lblFixedNote, 0, 4);
        fixedLayout.Dock = DockStyle.Top;
        fixedLayout.Margin = new Padding(0);
        fixedLayout.Name = "fixedLayout";
        fixedLayout.RowCount = 5;
        fixedLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fixedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fixedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fixedLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fixedLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fixedLayout.TabIndex = 0;

        // lblFixedSection
        lblFixedSection.AutoSize = true;
        lblFixedSection.Font = UiTheme.HeadingFont;
        lblFixedSection.ForeColor = UiTheme.Text;
        lblFixedSection.Margin = new Padding(0, 0, 0, 12);
        lblFixedSection.Name = "lblFixedSection";
        lblFixedSection.Text = "고정 일정 시간";

        // lblFixedBadge
        lblFixedBadge.Anchor = AnchorStyles.Right;
        lblFixedBadge.AutoSize = true;
        lblFixedBadge.BackColor = UiTheme.FixedSoft;
        lblFixedBadge.Font = UiTheme.SmallFont;
        lblFixedBadge.ForeColor = UiTheme.Warning;
        lblFixedBadge.Margin = new Padding(0, 0, 0, 12);
        lblFixedBadge.Name = "lblFixedBadge";
        lblFixedBadge.Padding = new Padding(8, 4, 8, 4);
        lblFixedBadge.Text = "FIXED";

        // lblFixedDate
        lblFixedDate.Anchor = AnchorStyles.Left;
        lblFixedDate.AutoSize = true;
        lblFixedDate.Font = UiTheme.BodyFont;
        lblFixedDate.ForeColor = UiTheme.Text;
        lblFixedDate.Margin = new Padding(0);
        lblFixedDate.Name = "lblFixedDate";
        lblFixedDate.Text = "날짜";

        // dtpFixedDate
        dtpFixedDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpFixedDate.CalendarForeColor = UiTheme.Text;
        dtpFixedDate.CalendarMonthBackground = UiTheme.Surface;
        dtpFixedDate.CustomFormat = "yyyy-MM-dd";
        dtpFixedDate.Font = UiTheme.BodyFont;
        dtpFixedDate.Format = DateTimePickerFormat.Custom;
        dtpFixedDate.Margin = new Padding(0, 5, 0, 5);
        dtpFixedDate.Name = "dtpFixedDate";
        dtpFixedDate.TabIndex = 0;

        // lblFixedStartTime
        lblFixedStartTime.Anchor = AnchorStyles.Left;
        lblFixedStartTime.AutoSize = true;
        lblFixedStartTime.Font = UiTheme.BodyFont;
        lblFixedStartTime.ForeColor = UiTheme.Text;
        lblFixedStartTime.Margin = new Padding(0);
        lblFixedStartTime.Name = "lblFixedStartTime";
        lblFixedStartTime.Text = "시작 시간";

        // dtpFixedStartTime
        dtpFixedStartTime.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpFixedStartTime.CustomFormat = "HH:mm";
        dtpFixedStartTime.Font = UiTheme.BodyFont;
        dtpFixedStartTime.Format = DateTimePickerFormat.Custom;
        dtpFixedStartTime.Margin = new Padding(0, 5, 0, 5);
        dtpFixedStartTime.Name = "dtpFixedStartTime";
        dtpFixedStartTime.ShowUpDown = true;
        dtpFixedStartTime.TabIndex = 1;

        // lblFixedEndTime
        lblFixedEndTime.Anchor = AnchorStyles.Left;
        lblFixedEndTime.AutoSize = true;
        lblFixedEndTime.Font = UiTheme.BodyFont;
        lblFixedEndTime.ForeColor = UiTheme.Text;
        lblFixedEndTime.Margin = new Padding(0);
        lblFixedEndTime.Name = "lblFixedEndTime";
        lblFixedEndTime.Text = "종료 시간";

        // dtpFixedEndTime
        dtpFixedEndTime.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpFixedEndTime.CustomFormat = "HH:mm";
        dtpFixedEndTime.Font = UiTheme.BodyFont;
        dtpFixedEndTime.Format = DateTimePickerFormat.Custom;
        dtpFixedEndTime.Margin = new Padding(0, 5, 0, 5);
        dtpFixedEndTime.Name = "dtpFixedEndTime";
        dtpFixedEndTime.ShowUpDown = true;
        dtpFixedEndTime.TabIndex = 2;

        // lblFixedNote
        lblFixedNote.AutoSize = true;
        lblFixedNote.BackColor = UiTheme.FixedSoft;
        fixedLayout.SetColumnSpan(lblFixedNote, 2);
        lblFixedNote.Dock = DockStyle.Fill;
        lblFixedNote.Font = UiTheme.SmallFont;
        lblFixedNote.ForeColor = UiTheme.Warning;
        lblFixedNote.Margin = new Padding(0, 10, 0, 0);
        lblFixedNote.Name = "lblFixedNote";
        lblFixedNote.Padding = new Padding(12, 9, 12, 9);
        lblFixedNote.Text = "안내: 고정 일정은 30분 단위로 입력하며 자동배치로 이동하지 않습니다.";
        lblFixedNote.TextAlign = ContentAlignment.MiddleLeft;

        // footerPanel
        footerPanel.AutoSize = true;
        footerPanel.BackColor = UiTheme.Surface;
        footerPanel.BorderStyle = BorderStyle.FixedSingle;
        footerPanel.Controls.Add(footerButtons);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Padding = new Padding(20, 12, 20, 12);
        footerPanel.TabIndex = 1;

        // footerButtons
        footerButtons.AutoSize = true;
        footerButtons.Controls.Add(btnAdd);
        footerButtons.Controls.Add(btnCancel);
        footerButtons.Dock = DockStyle.Fill;
        footerButtons.FlowDirection = FlowDirection.RightToLeft;
        footerButtons.Margin = new Padding(0);
        footerButtons.Name = "footerButtons";
        footerButtons.TabIndex = 0;
        footerButtons.WrapContents = false;

        // btnAdd
        btnAdd.Font = UiTheme.BodyFont;
        btnAdd.Margin = new Padding(8, 0, 0, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(112, 38);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "일정 추가";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += BtnAdd_Click;

        // btnCancel
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Font = UiTheme.BodyFont;
        btnCancel.Margin = new Padding(0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(96, 38);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "취소";
        btnCancel.UseVisualStyleBackColor = false;

        // ScheduleAddForm
        AcceptButton = btnAdd;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(720, 780);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(620, 650);
        Name = "ScheduleAddForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "일정 추가";
        Shown += ScheduleAddForm_Shown;
        ((System.ComponentModel.ISupportInitialize)nudExpectedHours).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudExpectedMinutes).EndInit();
        ResumeLayout(false);
    }
}
