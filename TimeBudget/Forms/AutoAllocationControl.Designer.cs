#nullable enable

namespace TimeBudget.Forms;

partial class AutoAllocationControl
{
    private System.ComponentModel.IContainer? components = null;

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
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = TimeBudget.Ui.UiTheme.Background;
        Name = "AutoAllocationControl";
        Size = new Size(1080, 680);
    }
}
