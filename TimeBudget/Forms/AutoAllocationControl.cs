using MySqlConnector;
using TimeBudget.Dtos;
using TimeBudget.Exceptions;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

/// <summary>
/// MainForm의 자동 배치 탭에 표시되는 화면입니다.
/// 자동배치 계산과 저장은 이 Control이 아닌 ScheduleAllocationService에 연결합니다.
/// </summary>
public partial class AutoAllocationControl : UserControl
{
    private static readonly TimeSpan ManualPreviewSaveLeadTime =
        TimeSpan.FromMinutes(2);

    private readonly ScheduleAllocationService? scheduleAllocationService;
    private AutoSchedulePreview? currentPreview;
    private bool busy;
    private int previewStateVersion;
    private Button previewButton = null!;
    private Button saveAllocationButton = null!;
    private DataGridView previewGrid = null!;
    private Label allocatedValueLabel = null!;
    private Label allocatedHintLabel = null!;
    private Label fixedValueLabel = null!;
    private Label fixedHintLabel = null!;
    private Label unallocatedValueLabel = null!;
    private Label unallocatedHintLabel = null!;
    private Label riskValueLabel = null!;
    private Label riskHintLabel = null!;
    private Label previewDescriptionLabel = null!;

    /// <summary>Windows Forms Designer가 화면을 열기 위한 기본 생성자입니다.</summary>
    public AutoAllocationControl()
        : this(scheduleAllocationService: null)
    {
    }

    /// <summary>실제 자동배치 미리보기와 저장에 사용할 Service를 받습니다.</summary>
    public AutoAllocationControl(ScheduleAllocationService? scheduleAllocationService)
    {
        this.scheduleAllocationService = scheduleAllocationService;
        InitializeComponent();
        BuildLayout();
    }

    /// <summary>자동배치 저장이 완료되어 MainForm의 화면 갱신이 필요할 때 발생합니다.</summary>
    public event EventHandler? DataChanged;

    /// <summary>
    /// 자동배치 결과가 DB에 저장된 직후 발생합니다.
    /// 홈 또는 캘린더를 담당하는 쪽은 이 이벤트로 저장된 결과를 전달받아 표시를 갱신할 수 있습니다.
    /// </summary>
    public event Action<AutoSchedulePreview>? AllocationSaved;

    /// <summary>
    /// 다른 화면의 실행 결과를 반영해 자동배치를 다시 만드는 동안 이전 미리보기를 폐기합니다.
    /// 늦게 끝난 이전 계산이 최신 화면을 덮지 못하도록 상태 버전도 함께 올립니다.
    /// </summary>
    public void BeginExternalRefresh()
    {
        previewStateVersion++;
        currentPreview = null;
        previewButton.Text = "미리보기 계산";
        saveAllocationButton.Text = "이 배치로 저장";
        ClearPreviewResult("실행 결과를 반영해 자동배치를 다시 계산하고 있습니다...");
        SetBusy(true);
    }

    /// <summary>다른 화면에서 자동으로 다시 계산해 저장한 최신 결과를 표시합니다.</summary>
    public void ApplyExternallySavedPreview(AutoSchedulePreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);

        previewStateVersion++;
        currentPreview = null;
        ShowPreviewResult(preview, saved: true);
        previewDescriptionLabel.Text =
            $"실행 결과 반영 후 자동으로 다시 계산·저장됨 · "
            + $"{preview.RecalculationBoundary:yyyy-MM-dd HH:mm} 기준 · "
            + $"{preview.Allocations.Count}개 배정 구간";
        SetBusy(false);
    }

    /// <summary>외부 자동 갱신에 실패했을 때 낡은 저장 대상을 남기지 않습니다.</summary>
    public void FailExternalRefresh()
    {
        previewStateVersion++;
        currentPreview = null;
        ClearPreviewResult("실행 결과는 저장됐지만 자동배치를 갱신하지 못했습니다.");
        SetBusy(false);
    }

    private void BuildLayout()
    {
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layout.Controls.Add(BuildHeadingCard(), 0, 0);
        layout.Controls.Add(BuildFlowCard(), 0, 1);
        layout.Controls.Add(CreateSummaryStrip(new[]
        {
            ("배치 완료", "0시간", "배정 데이터 연결 전", UiTheme.Auto),
            ("고정 일정", "0시간", "계산 기간의 고정 일정", UiTheme.Fixed),
            ("미배치 시간", "0시간", "배정 데이터 연결 전", UiTheme.Warning),
            ("마감 위험", "0개", "배정 데이터 연결 전", Color.FromArgb(196, 72, 72))
        }), 0, 2);

        previewGrid = CreateScheduleGrid(
            new[] { "날짜", "시간", "구분", "일정명", "배정 시간", "상태" });
        layout.Controls.Add(
            CreateGridSection(
                "날짜별 배치 결과",
                "배정 데이터가 연결되면 계산 결과가 표시됩니다",
                UiTheme.Brand,
                previewGrid),
            0,
            3);

        Controls.Add(layout);
    }

    private Control BuildHeadingCard()
    {
        var card = CreateCard();
        card.Margin = new Padding(0, 0, 0, 12);
        card.Padding = new Padding(18, 11, 18, 11);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var textPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        textPanel.Controls.Add(new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "자동 배치"
        });
        textPanel.Controls.Add(new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 27),
            Text = "고정 일정은 유지하고 자동 일정을 가용시간에 나누어 보여 줍니다"
        });

        previewButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = scheduleAllocationService is not null,
            Margin = new Padding(0, 1, 8, 1),
            Name = "previewButton",
            Text = "미리보기 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(previewButton);
        previewButton.Click += PreviewButton_Click;

        saveAllocationButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(0, 1, 0, 1),
            Name = "saveAllocationButton",
            Text = "이 배치로 저장",
            UseVisualStyleBackColor = false
        };
        UiTheme.StylePrimaryButton(saveAllocationButton);
        saveAllocationButton.Click += SaveAllocationButton_Click;

        layout.Controls.Add(textPanel, 0, 0);
        layout.Controls.Add(previewButton, 1, 0);
        layout.Controls.Add(saveAllocationButton, 2, 0);
        card.Controls.Add(layout);
        return card;
    }

    private static Control BuildFlowCard()
    {
        var card = CreateCard();
        card.Margin = new Padding(0, 0, 0, 12);
        card.Padding = new Padding(12);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        layout.Controls.Add(CreateFlowStep("1  가용시간 확인", UiTheme.SurfaceAlt, UiTheme.Text), 0, 0);
        layout.Controls.Add(CreateFlowArrow(), 1, 0);
        layout.Controls.Add(CreateFlowStep("2  고정 일정 제외", UiTheme.FixedSoft, UiTheme.Warning), 2, 0);
        layout.Controls.Add(CreateFlowArrow(), 3, 0);
        layout.Controls.Add(CreateFlowStep("3  자동 일정 배치", UiTheme.AutoSoft, UiTheme.Auto), 4, 0);
        layout.Controls.Add(CreateFlowArrow(), 5, 0);
        layout.Controls.Add(CreateFlowStep("4  결과 미리보기", UiTheme.BrandSoft, UiTheme.Brand), 6, 0);
        card.Controls.Add(layout);
        return card;
    }

    /// <summary>현재 시각을 재계산 기준으로 자동배치 미리보기를 계산해 이 탭 안에 표시합니다.</summary>
    private async void PreviewButton_Click(object? sender, EventArgs e)
    {
        if (scheduleAllocationService is null || busy)
        {
            if (scheduleAllocationService is null)
            {
                MessageBox.Show(
                    this,
                    "자동배치 서비스를 준비하지 못했습니다.",
                    "자동배치",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            return;
        }

        int requestVersion = ++previewStateVersion;

        // 새 계산이 실패하면 예전 결과를 실수로 저장하지 않도록 먼저 저장 대상을 비웁니다.
        currentPreview = null;
        ClearPreviewResult("미리보기를 계산하고 있습니다...");
        SetBusy(true);
        previewButton.Text = "계산 중...";

        try
        {
            AutoSchedulePreview preview =
                await scheduleAllocationService.PreviewAsync(
                    GetManualPreviewBoundary());

            if (requestVersion != previewStateVersion)
            {
                return;
            }

            currentPreview = preview;
            ShowPreviewResult(preview, saved: false);
        }
        catch (InvalidOperationException exception)
        {
            if (requestVersion != previewStateVersion)
            {
                return;
            }

            previewDescriptionLabel.Text = "미리보기를 계산하지 못했습니다. 조건을 확인해 주세요.";
            MessageBox.Show(
                this,
                exception.Message,
                "자동배치 미리보기",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (MySqlException)
        {
            if (requestVersion != previewStateVersion)
            {
                return;
            }

            previewDescriptionLabel.Text = "DB 자료를 불러오지 못해 미리보기를 계산하지 못했습니다.";
            MessageBox.Show(
                this,
                "자동배치 자료를 조회하지 못했습니다. DB 연결과 설정을 확인해 주세요.",
                "자동배치 미리보기 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (requestVersion == previewStateVersion)
            {
                previewButton.Text = "미리보기 계산";
                SetBusy(false);
            }
        }
    }

    /// <summary>
    /// 수동 미리보기를 검토하고 저장할 수 있도록 현재 시각보다 2분 뒤를 계산 기준으로 사용합니다.
    /// </summary>
    private static DateTime GetManualPreviewBoundary()
    {
        return DateTime.Now + ManualPreviewSaveLeadTime;
    }

    /// <summary>
    /// 현재 탭에 표시된 미리보기를 DB에 저장하고 MainForm에 화면 갱신을 알립니다.
    /// </summary>
    private async void SaveAllocationButton_Click(object? sender, EventArgs e)
    {
        if (scheduleAllocationService is null || currentPreview is null || busy)
        {
            return;
        }

        AutoSchedulePreview previewToSave = currentPreview;
        int requestVersion = previewStateVersion;
        SetBusy(true);
        saveAllocationButton.Text = "저장 중...";

        try
        {
            await scheduleAllocationService.SaveAsync(previewToSave);

            if (requestVersion != previewStateVersion)
            {
                return;
            }

            // 같은 미리보기를 두 번 저장하지 못하도록 저장 성공 후 대기 중인 결과를 비웁니다.
            currentPreview = null;
            ShowPreviewResult(previewToSave, saved: true);

            AllocationSaved?.Invoke(previewToSave);
            DataChanged?.Invoke(this, EventArgs.Empty);

            MessageBox.Show(
                this,
                "자동배치 결과를 저장했습니다.",
                "저장 완료",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (AllocationPreviewExpiredException)
        {
            if (requestVersion != previewStateVersion)
            {
                return;
            }

            // 사용자가 미리보기를 확인하는 동안 첫 배정 시각이 지나면
            // 오래된 결과를 실패로만 끝내지 않고 저장 여유가 있는 최신 미리보기로 바꿉니다.
            currentPreview = null;
            previewDescriptionLabel.Text =
                "첫 배정 시각이 지나 최신 미리보기를 다시 계산하고 있습니다...";

            try
            {
                AutoSchedulePreview refreshedPreview =
                    await scheduleAllocationService.PreviewAsync(
                        GetManualPreviewBoundary());

                if (requestVersion != previewStateVersion)
                {
                    return;
                }

                currentPreview = refreshedPreview;
                ShowPreviewResult(refreshedPreview, saved: false);
                previewDescriptionLabel.Text =
                    $"시간 경과로 자동 갱신됨 · 확인 후 다시 저장 · "
                    + $"{refreshedPreview.RecalculationBoundary:yyyy-MM-dd HH:mm} 기준 · "
                    + $"{refreshedPreview.Allocations.Count}개 배정 구간";

                MessageBox.Show(
                    this,
                    "첫 배정 시각이 지나 최신 시각 기준으로 미리보기를 자동 갱신했습니다.\r\n"
                    + "변경된 시간대를 확인한 뒤 '이 배치로 저장'을 다시 눌러 주세요.",
                    "미리보기 자동 갱신",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (InvalidOperationException exception)
            {
                previewDescriptionLabel.Text =
                    "최신 미리보기를 다시 계산하지 못했습니다.";
                MessageBox.Show(
                    this,
                    exception.Message,
                    "미리보기 갱신 실패",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (MySqlException)
            {
                previewDescriptionLabel.Text =
                    "DB 자료를 불러오지 못해 최신 미리보기를 계산하지 못했습니다.";
                MessageBox.Show(
                    this,
                    "자동배치 자료를 다시 조회하지 못했습니다. DB 연결과 설정을 확인해 주세요.",
                    "미리보기 갱신 실패",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        catch (InvalidOperationException exception)
        {
            if (requestVersion != previewStateVersion)
            {
                return;
            }

            // 미리보기 후 원본 자료가 바뀌었으면 Service가 저장을 거부합니다.
            currentPreview = null;
            previewDescriptionLabel.Text = "자료가 변경되었습니다. 미리보기를 다시 계산해 주세요.";
            MessageBox.Show(
                this,
                exception.Message,
                "미리보기를 다시 확인해 주세요",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (ArgumentException exception)
        {
            if (requestVersion != previewStateVersion)
            {
                return;
            }

            currentPreview = null;
            previewDescriptionLabel.Text = "저장할 수 없는 결과입니다. 미리보기를 다시 계산해 주세요.";
            MessageBox.Show(
                this,
                exception.Message,
                "저장할 수 없는 배치 결과",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (MySqlException)
        {
            if (requestVersion != previewStateVersion)
            {
                return;
            }

            // DB 연결 오류일 수 있으므로 현재 미리보기는 유지하여 다시 저장할 수 있게 합니다.
            previewDescriptionLabel.Text = "DB 저장에 실패했습니다. 연결을 확인한 뒤 다시 저장할 수 있습니다.";
            MessageBox.Show(
                this,
                "DB에 자동배치 결과를 저장하지 못했습니다. DB 연결과 설정을 확인해 주세요.",
                "자동배치 저장 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            if (requestVersion == previewStateVersion)
            {
                saveAllocationButton.Text = "이 배치로 저장";
                SetBusy(false);
            }
        }
    }

    /// <summary>
    /// 계산하거나 저장한 자동배치 결과를 이 Control의 요약 카드와 날짜별 표에 표시합니다.
    /// 고정 일정 목록의 DurationMinutes를 합산해 함께 표시합니다.
    /// </summary>
    private void ShowPreviewResult(AutoSchedulePreview preview, bool saved)
    {
        ArgumentNullException.ThrowIfNull(preview);

        allocatedValueLabel.Text = FormatMinutes(preview.TotalAllocatedMinutes);
        allocatedHintLabel.Text = saved
            ? "이번에 새로 배정됨"
            : "저장 전 미리보기";
        fixedValueLabel.Text = FormatMinutes(
            preview.FixedSchedules.Sum(fixedSchedule => fixedSchedule.DurationMinutes));
        fixedHintLabel.Text = "계산 기간의 고정 일정";
        unallocatedValueLabel.Text = FormatMinutes(preview.TotalUnallocatedMinutes);
        unallocatedHintLabel.Text = preview.TotalUnallocatedMinutes == 0
            ? "모든 작업을 배정함"
            : "마감일까지 배정하지 못함";

        int dangerCount = preview.ScheduleSummaries.Count(
            summary => summary.RiskLevel == ScheduleRiskLevel.Danger);
        int warningCount = preview.ScheduleSummaries.Count(
            summary => summary.RiskLevel == ScheduleRiskLevel.Warning);
        riskValueLabel.Text = $"{dangerCount + warningCount}개";
        riskHintLabel.Text = dangerCount + warningCount == 0
            ? "위험 또는 주의 없음"
            : $"위험 {dangerCount}건 · 주의 {warningCount}건";

        previewDescriptionLabel.Text = saved
            ? $"저장됨 · {preview.RecalculationBoundary:yyyy-MM-dd HH:mm} 기준 · " +
                $"{preview.Allocations.Count}개 배정 구간"
            : $"미리보기 · 아직 DB에 저장되지 않음 · " +
                $"{preview.RecalculationBoundary:yyyy-MM-dd HH:mm} 기준 · " +
                $"{preview.Allocations.Count}개 배정 구간";

        FillResultGrid(preview);
    }

    /// <summary>계산·저장 중 중복 실행을 막고 현재 미리보기 상태에 맞춰 버튼을 제어합니다.</summary>
    private void SetBusy(bool value)
    {
        busy = value;
        UseWaitCursor = value;
        previewButton.Enabled = !value && scheduleAllocationService is not null;
        saveAllocationButton.Enabled =
            !value && scheduleAllocationService is not null && currentPreview is not null;
    }

    /// <summary>이전 미리보기 표시를 지우고 계산 전 기본 상태로 되돌립니다.</summary>
    private void ClearPreviewResult(string description)
    {
        allocatedValueLabel.Text = "0시간";
        allocatedHintLabel.Text = "저장 전 미리보기";
        fixedValueLabel.Text = "0시간";
        fixedHintLabel.Text = "계산 기간의 고정 일정";
        unallocatedValueLabel.Text = "0시간";
        unallocatedHintLabel.Text = "미리보기 계산 전";
        riskValueLabel.Text = "0개";
        riskHintLabel.Text = "미리보기 계산 전";
        previewDescriptionLabel.Text = description;
        previewGrid.Rows.Clear();
    }

    /// <summary>
    /// 자동배치 구간과 배정하지 못한 작업을 날짜별 결과 표에 표시합니다.
    /// </summary>
    private void FillResultGrid(AutoSchedulePreview preview)
    {
        previewGrid.Rows.Clear();

        var summariesByScheduleId = preview.ScheduleSummaries
            .GroupBy(summary => summary.ScheduleId)
            .ToDictionary(group => group.Key, group => group.First());

        foreach (AllocationPreviewItem allocation in preview.Allocations
                     .OrderBy(item => item.AllocationDate.Date)
                     .ThenBy(item => item.StartTime)
                     .ThenBy(item => item.EndTime)
                     .ThenBy(item => item.ScheduleId))
        {
            summariesByScheduleId.TryGetValue(allocation.ScheduleId, out ScheduleAllocationSummary? summary);
            string status = summary is null
                ? "배정 완료"
                : GetResultStatus(summary.RiskLevel);

            int rowIndex = previewGrid.Rows.Add(
                allocation.AllocationDate.ToString("yyyy-MM-dd (ddd)"),
                $"{allocation.StartTime:hh\\:mm} ~ {allocation.EndTime:hh\\:mm}",
                string.IsNullOrWhiteSpace(allocation.CategoryName) ? "자동 일정" : allocation.CategoryName,
                allocation.ScheduleTitle,
                FormatMinutes(allocation.AllocatedMinutes),
                status);

            previewGrid.Rows[rowIndex].Cells[2].Style.ForeColor = ParseCategoryColor(allocation.CategoryColorKey);
        }

        foreach (ScheduleAllocationSummary summary in preview.ScheduleSummaries
                     .Where(item => item.UnallocatedMinutes > 0)
                     .OrderByDescending(item => item.RiskLevel)
                     .ThenBy(item => item.Title))
        {
            int rowIndex = previewGrid.Rows.Add(
                "-",
                "-",
                "자동 일정",
                summary.Title,
                FormatMinutes(summary.UnallocatedMinutes),
                "미배치");
            previewGrid.Rows[rowIndex].Cells[5].Style.ForeColor = Color.FromArgb(196, 72, 72);
        }

        previewGrid.ClearSelection();
    }

    private static string GetResultStatus(ScheduleRiskLevel riskLevel)
    {
        return riskLevel switch
        {
            ScheduleRiskLevel.Safe => "배정 완료",
            ScheduleRiskLevel.Warning => "주의",
            _ => "마감 위험"
        };
    }

    private static string FormatMinutes(long minutes)
    {
        long normalizedMinutes = Math.Max(0, minutes);
        long hours = normalizedMinutes / 60;
        long remainingMinutes = normalizedMinutes % 60;

        return hours == 0
            ? $"{remainingMinutes}분"
            : remainingMinutes == 0
                ? $"{hours}시간"
                : $"{hours}시간 {remainingMinutes}분";
    }

    private static Color ParseCategoryColor(string? colorKey)
    {
        if (string.IsNullOrWhiteSpace(colorKey))
        {
            return UiTheme.Auto;
        }

        try
        {
            Color color = ColorTranslator.FromHtml(colorKey.Trim());
            return color.A == 0 ? UiTheme.Auto : color;
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return UiTheme.Auto;
        }
    }

    private static Panel CreateCard()
    {
        return new Panel
        {
            BackColor = UiTheme.Surface,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
    }

    private TableLayoutPanel CreateSummaryStrip(
        (string Caption, string Value, string Hint, Color Accent)[] items)
    {
        var strip = new TableLayoutPanel
        {
            BackColor = UiTheme.Background,
            ColumnCount = items.Length,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 14),
            RowCount = 1
        };
        strip.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        for (var index = 0; index < items.Length; index++)
        {
            strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / items.Length));
            var item = items[index];
            var card = CreateSummaryCard(
                item.Caption,
                item.Value,
                item.Hint,
                item.Accent,
                out Label valueLabel,
                out Label hintLabel);

            AssignSummaryLabels(index, valueLabel, hintLabel);
            card.Margin = new Padding(index == 0 ? 0 : 7, 0, index == items.Length - 1 ? 0 : 7, 0);
            strip.Controls.Add(card, index, 0);
        }

        return strip;
    }

    private void AssignSummaryLabels(int index, Label valueLabel, Label hintLabel)
    {
        switch (index)
        {
            case 0:
                allocatedValueLabel = valueLabel;
                allocatedHintLabel = hintLabel;
                break;
            case 1:
                fixedValueLabel = valueLabel;
                fixedHintLabel = hintLabel;
                break;
            case 2:
                unallocatedValueLabel = valueLabel;
                unallocatedHintLabel = hintLabel;
                break;
            case 3:
                riskValueLabel = valueLabel;
                riskHintLabel = hintLabel;
                break;
        }
    }

    private static Panel CreateSummaryCard(
        string caption,
        string value,
        string hint,
        Color accent,
        out Label valueLabel,
        out Label hintLabel)
    {
        var card = CreateCard();
        card.Padding = new Padding(16, 11, 12, 8);

        var accentBar = new Panel { BackColor = accent, Dock = DockStyle.Left, Width = 4 };
        var captionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(26, 10),
            Text = caption
        };
        valueLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(26, 32),
            Text = value
        };
        hintLabel = new Label
        {
            AutoEllipsis = true,
            AutoSize = false,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(130, 31),
            Size = new Size(0, 24),
            Text = hint,
            TextAlign = ContentAlignment.MiddleRight
        };
        card.Controls.Add(hintLabel);
        card.Controls.Add(valueLabel);
        card.Controls.Add(captionLabel);
        card.Controls.Add(accentBar);
        Label valueLabelForResize = valueLabel;
        Label hintLabelForResize = hintLabel;
        void PositionHintLabel()
        {
            int left = valueLabelForResize.Right + 12;
            int right = Math.Max(
                left,
                card.ClientSize.Width - card.Padding.Right);

            hintLabelForResize.SetBounds(
                left,
                31,
                Math.Max(0, right - left),
                24);
        }

        card.Resize += (_, _) => PositionHintLabel();
        valueLabelForResize.SizeChanged += (_, _) => PositionHintLabel();
        PositionHintLabel();
        return card;
    }

    private static DataGridView CreateScheduleGrid(string[] columns)
    {
        var grid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0), Name = "previewGrid" };
        UiTheme.StyleGrid(grid);
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 35;

        for (var index = 0; index < columns.Length; index++)
        {
            grid.Columns.Add($"column{index}", columns[index]);
        }

        grid.ClearSelection();
        return grid;
    }

    private Panel CreateGridSection(string title, string description, Color accent, DataGridView grid)
    {
        var card = CreateCard();
        card.Padding = new Padding(18, 12, 18, 16);
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var heading = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var dotLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = accent,
            Location = new Point(0, 0),
            Text = "●"
        };
        heading.Controls.Add(dotLabel);
        heading.Controls.Add(new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(22, 0),
            Text = title
        });
        previewDescriptionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(23, 24),
            Text = description
        };
        heading.Controls.Add(previewDescriptionLabel);

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private static Label CreateFlowStep(string text, Color background, Color foreground)
    {
        return new Label
        {
            BackColor = background,
            Dock = DockStyle.Fill,
            Font = UiTheme.BodyFont,
            ForeColor = foreground,
            Margin = new Padding(0),
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private static Label CreateFlowArrow()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(0),
            Text = "→",
            TextAlign = ContentAlignment.MiddleCenter
        };
    }
}
