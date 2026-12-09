namespace TimeBudget.Forms
{
    partial class SelectedDayScheduleControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            mainLayoutPanel = new TableLayoutPanel();
            datePanel = new Panel();
            addScheduleButton = new Button();
            dateHintLabel = new Label();
            selectedDateLabel = new Label();
            timelineTitleLabel = new Label();
            scheduleListPanel = new FlowLayoutPanel();
            mainLayoutPanel.SuspendLayout();
            datePanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayoutPanel
            // 
            mainLayoutPanel.ColumnCount = 1;
            mainLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayoutPanel.Controls.Add(datePanel, 0, 0);
            mainLayoutPanel.Controls.Add(timelineTitleLabel, 0, 2);
            mainLayoutPanel.Controls.Add(scheduleListPanel, 0, 3);
            mainLayoutPanel.Dock = DockStyle.Fill;
            mainLayoutPanel.Location = new Point(20, 20);
            mainLayoutPanel.Margin = new Padding(0);
            mainLayoutPanel.Name = "mainLayoutPanel";
            mainLayoutPanel.RowCount = 4;
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayoutPanel.Size = new Size(380, 580);
            mainLayoutPanel.TabIndex = 0;
            // 
            // datePanel
            // 
            datePanel.Controls.Add(addScheduleButton);
            datePanel.Controls.Add(dateHintLabel);
            datePanel.Controls.Add(selectedDateLabel);
            datePanel.Dock = DockStyle.Fill;
            datePanel.Location = new Point(0, 0);
            datePanel.Margin = new Padding(0);
            datePanel.Name = "datePanel";
            datePanel.Size = new Size(380, 60);
            datePanel.TabIndex = 0;
            // 
            // addScheduleButton
            // 
            addScheduleButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addScheduleButton.Location = new Point(270, 8);
            addScheduleButton.Margin = new Padding(0);
            addScheduleButton.Name = "addScheduleButton";
            addScheduleButton.Size = new Size(110, 38);
            addScheduleButton.TabIndex = 2;
            addScheduleButton.Text = "+ 일정 추가";
            addScheduleButton.UseVisualStyleBackColor = false;
            addScheduleButton.Click += AddScheduleButton_Click;
            // 
            // dateHintLabel
            // 
            dateHintLabel.AutoSize = true;
            dateHintLabel.Font = new Font("맑은 고딕", 8F);
            dateHintLabel.ForeColor = Color.FromArgb(104, 117, 138);
            dateHintLabel.Location = new Point(1, 29);
            dateHintLabel.Name = "dateHintLabel";
            dateHintLabel.Size = new Size(147, 19);
            dateHintLabel.TabIndex = 1;
            dateHintLabel.Text = "선택 날짜의 상세 일정";
            // 
            // selectedDateLabel
            // 
            selectedDateLabel.AutoSize = true;
            selectedDateLabel.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            selectedDateLabel.ForeColor = Color.FromArgb(23, 32, 51);
            selectedDateLabel.Location = new Point(0, 0);
            selectedDateLabel.Name = "selectedDateLabel";
            selectedDateLabel.Size = new Size(109, 25);
            selectedDateLabel.TabIndex = 0;
            selectedDateLabel.Text = "선택한 날짜";
            // 
            // timelineTitleLabel
            // 
            timelineTitleLabel.Dock = DockStyle.Fill;
            timelineTitleLabel.Font = new Font("맑은 고딕", 11F, FontStyle.Bold);
            timelineTitleLabel.ForeColor = Color.FromArgb(23, 32, 51);
            timelineTitleLabel.Location = new Point(0, 78);
            timelineTitleLabel.Margin = new Padding(0);
            timelineTitleLabel.Name = "timelineTitleLabel";
            timelineTitleLabel.Size = new Size(380, 46);
            timelineTitleLabel.TabIndex = 2;
            timelineTitleLabel.Text = "시간대별 상세 일정";
            timelineTitleLabel.TextAlign = ContentAlignment.BottomLeft;
            // 
            // scheduleListPanel
            // 
            scheduleListPanel.AutoScroll = true;
            scheduleListPanel.BackColor = Color.White;
            scheduleListPanel.Dock = DockStyle.Fill;
            scheduleListPanel.FlowDirection = FlowDirection.TopDown;
            scheduleListPanel.Location = new Point(0, 134);
            scheduleListPanel.Margin = new Padding(0, 10, 0, 0);
            scheduleListPanel.Name = "scheduleListPanel";
            scheduleListPanel.Size = new Size(380, 446);
            scheduleListPanel.TabIndex = 3;
            scheduleListPanel.WrapContents = false;
            // 
            // SelectedDayScheduleControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(mainLayoutPanel);
            MinimumSize = new Size(320, 400);
            Name = "SelectedDayScheduleControl";
            Padding = new Padding(20);
            Size = new Size(420, 620);
            mainLayoutPanel.ResumeLayout(false);
            datePanel.ResumeLayout(false);
            datePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainLayoutPanel;
        private Panel datePanel;
        private Button addScheduleButton;
        private Label dateHintLabel;
        private Label selectedDateLabel;
        private Label timelineTitleLabel;
        private FlowLayoutPanel scheduleListPanel;
    }
}
