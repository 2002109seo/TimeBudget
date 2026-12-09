#nullable enable

using TimeBudget.Ui;

namespace TimeBudget.Forms;

partial class CategoryColorForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Label titleLabel = null!;
    private Label descriptionLabel = null!;
    private Panel categoryScrollPanel = null!;
    private TableLayoutPanel categoryTable = null!;
    private Button closeButton = null!;
    private ColorDialog categoryColorDialog = null!;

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
        titleLabel = new Label();
        descriptionLabel = new Label();
        categoryScrollPanel = new Panel();
        categoryTable = new TableLayoutPanel();
        closeButton = new Button();
        categoryColorDialog = new ColorDialog();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        categoryScrollPanel.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.BackColor = UiTheme.Background;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(categoryScrollPanel, 0, 1);
        rootLayout.Controls.Add(closeButton, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        //
        // headerPanel
        //
        headerPanel.Controls.Add(descriptionLabel);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Margin = new Padding(0);
        //
        // titleLabel
        //
        titleLabel.AutoSize = true;
        titleLabel.Font = UiTheme.TitleFont;
        titleLabel.ForeColor = UiTheme.Text;
        titleLabel.Location = new Point(0, 0);
        titleLabel.Text = "카테고리 설정";
        //
        // descriptionLabel
        //
        descriptionLabel.AutoSize = true;
        descriptionLabel.Font = UiTheme.BodyFont;
        descriptionLabel.ForeColor = UiTheme.Muted;
        descriptionLabel.Location = new Point(2, 43);
        descriptionLabel.Text = "색상은 미리보기에만 반영되며, 목록은 마우스 휠로 이동합니다.";
        //
        // categoryScrollPanel
        //
        categoryScrollPanel.AutoScroll = true;
        categoryScrollPanel.BackColor = UiTheme.Surface;
        categoryScrollPanel.BorderStyle = BorderStyle.FixedSingle;
        categoryScrollPanel.Controls.Add(categoryTable);
        categoryScrollPanel.Dock = DockStyle.Fill;
        categoryScrollPanel.Margin = new Padding(0, 0, 0, 14);
        categoryScrollPanel.TabStop = true;
        //
        // categoryTable
        //
        categoryTable.AutoSize = true;
        categoryTable.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        categoryTable.BackColor = UiTheme.Surface;
        categoryTable.ColumnCount = 3;
        categoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        categoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        categoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        categoryTable.Dock = DockStyle.Top;
        categoryTable.Margin = new Padding(0);
        categoryTable.Padding = new Padding(18, 12, 18, 12);
        categoryTable.RowCount = 0;
        //
        // closeButton
        //
        closeButton.Anchor = AnchorStyles.Right;
        closeButton.DialogResult = DialogResult.OK;
        closeButton.Margin = new Padding(0);
        closeButton.MinimumSize = new Size(112, 40);
        closeButton.Text = "닫기";
        closeButton.UseVisualStyleBackColor = false;
        UiTheme.StylePrimaryButton(closeButton);
        //
        // categoryColorDialog
        //
        categoryColorDialog.AllowFullOpen = true;
        categoryColorDialog.AnyColor = true;
        categoryColorDialog.FullOpen = true;
        //
        // CategoryColorForm
        //
        AcceptButton = closeButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiTheme.Background;
        ClientSize = new Size(540, 420);
        Controls.Add(rootLayout);
        Font = UiTheme.BodyFont;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CategoryColorForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "카테고리 설정";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        categoryScrollPanel.ResumeLayout(false);
        categoryScrollPanel.PerformLayout();
        ResumeLayout(false);
    }
}
