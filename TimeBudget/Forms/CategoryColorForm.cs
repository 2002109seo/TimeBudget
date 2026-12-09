using TimeBudget.Models;
using TimeBudget.Service;

namespace TimeBudget.Forms;

public partial class CategoryColorForm : Form
{
    private readonly List<CategoryColorItem> _categories = new();
    private CategoryService? _categoryService;
    private Color _lastChosenCategoryColor = Ui.UiTheme.Brand;

    // Windows Forms Designer가 사용할 기본 생성자입니다.
    public CategoryColorForm()
    {
        InitializeComponent();

        descriptionLabel.Text =
            "색상을 변경하면 바로 저장됩니다. 사용자 카테고리는 추가하거나 삭제할 수 있습니다.";

        categoryScrollPanel.MouseEnter += CategoryScrollControl_MouseEnter;
        categoryScrollPanel.MouseWheel += CategoryScrollControl_MouseWheel;
        AttachScrollEvents(categoryTable);

        Shown += CategoryColorForm_Shown;

        // DB 연결 전에는 임시 개인/업무 카테고리를 넣지 않습니다.
        SetCategories(Array.Empty<CategoryColorItem>());
    }

    // MainForm 담당자가 Service를 전달할 때 사용하는 생성자입니다.
    public CategoryColorForm(CategoryService categoryService)
        : this()
    {
        _categoryService = categoryService
            ?? throw new ArgumentNullException(nameof(categoryService));
    }

    private async void CategoryColorForm_Shown(object? sender, EventArgs e)
    {
        await ReloadCategoriesAsync();
    }

    /// <summary>
    /// 외부에서 전달받은 카테고리 목록으로 화면을 다시 구성합니다.
    /// </summary>
    public void SetCategories(IEnumerable<CategoryColorItem> categories)
    {
        ArgumentNullException.ThrowIfNull(categories);

        _categories.Clear();

        foreach (CategoryColorItem category in categories)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
            {
                continue;
            }

            _categories.Add(new CategoryColorItem
            {
                CategoryId = category.CategoryId,
                Name = category.Name.Trim(),
                Color = category.Color,
                IsEditable = category.IsEditable
            });
        }

        RebuildCategoryRows();
    }

    /// <summary>
    /// 화면에 표시 중인 카테고리 목록을 복사해서 반환합니다.
    /// </summary>
    public IReadOnlyList<CategoryColorItem> GetPreviewCategories()
    {
        return _categories
            .Select(category => new CategoryColorItem
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Color = category.Color,
                IsEditable = category.IsEditable
            })
            .ToList();
    }

    private async Task ReloadCategoriesAsync()
    {
        if (_categoryService is null)
        {
            return;
        }

        try
        {
            List<Category> categories = await _categoryService.GetActiveAsync();

            SetCategories(categories.Select(category => new CategoryColorItem
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Color = ToColor(category.ColorKey),
                IsEditable = category.IsEditable
            }));
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"카테고리 목록을 불러오지 못했습니다.\n{exception.Message}",
                "불러오기 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void RebuildCategoryRows()
    {
        categoryTable.SuspendLayout();

        while (categoryTable.Controls.Count > 0)
        {
            Control control = categoryTable.Controls[0];
            categoryTable.Controls.RemoveAt(0);
            control.Dispose();
        }

        categoryTable.RowStyles.Clear();

        categoryTable.ColumnCount = 4;
        categoryTable.ColumnStyles.Clear();
        categoryTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100F));
        categoryTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 62F));
        categoryTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 126F));
        categoryTable.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 72F));

        int row = 0;

        if (_categories.Count == 0)
        {
            categoryTable.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 58F));

            Label emptyLabel = new()
            {
                Dock = DockStyle.Fill,
                Font = Ui.UiTheme.BodyFont,
                ForeColor = Ui.UiTheme.Muted,
                Text = "표시할 카테고리가 없습니다.",
                TextAlign = ContentAlignment.MiddleCenter
            };

            categoryTable.Controls.Add(emptyLabel, 0, row);
            categoryTable.SetColumnSpan(emptyLabel, 4);
            AttachScrollEvents(emptyLabel);
            row++;
        }
        else
        {
            foreach (CategoryColorItem category in _categories)
            {
                categoryTable.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 58F));

                AddCategoryRow(category, row);
                row++;
            }
        }

        categoryTable.RowStyles.Add(
            new RowStyle(SizeType.Absolute, 48F));

        AddCategoryInputRow(row);
        row++;

        categoryTable.RowCount = row;

        categoryTable.ResumeLayout(true);
        categoryScrollPanel.AutoScrollPosition = Point.Empty;
    }

    private void AddCategoryRow(CategoryColorItem category, int row)
    {
        Label nameLabel = new()
        {
            Dock = DockStyle.Fill,
            Font = Ui.UiTheme.HeadingFont,
            ForeColor = Ui.UiTheme.Text,
            Margin = new Padding(4, 0, 0, 0),
            Text = category.Name,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        Panel previewPanel = new()
        {
            Anchor = AnchorStyles.None,
            BackColor = category.Color,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(8),
            Size = new Size(34, 34)
        };

        Button colorButton = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Height = 38,
            Margin = new Padding(8, 0, 0, 0),
            Tag = category,
            Text = "색상 선택",
            UseVisualStyleBackColor = false
        };
        Ui.UiTheme.StyleSecondaryButton(colorButton);
        colorButton.Click += ColorButton_Click;

        Control deleteControl;

        if (category.IsEditable)
        {
            Button deleteButton = new()
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Height = 38,
                Margin = new Padding(8, 0, 0, 0),
                Tag = category,
                Text = "삭제",
                UseVisualStyleBackColor = false
            };
            Ui.UiTheme.StyleSecondaryButton(deleteButton);
            deleteButton.Click += DeleteButton_Click;
            deleteControl = deleteButton;

            AttachScrollEvents(deleteButton);
        }
        else
        {
            Label systemLabel = new()
            {
                Dock = DockStyle.Fill,
                Font = Ui.UiTheme.BodyFont,
                ForeColor = Ui.UiTheme.Muted,
                Text = "기본",
                TextAlign = ContentAlignment.MiddleCenter
            };
            deleteControl = systemLabel;

            AttachScrollEvents(systemLabel);
        }

        AttachScrollEvents(nameLabel);
        AttachScrollEvents(previewPanel);
        AttachScrollEvents(colorButton);

        categoryTable.Controls.Add(nameLabel, 0, row);
        categoryTable.Controls.Add(previewPanel, 1, row);
        categoryTable.Controls.Add(colorButton, 2, row);
        categoryTable.Controls.Add(deleteControl, 3, row);
    }

    private void AddCategoryInputRow(int row)
    {
        TextBox nameTextBox = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            BorderStyle = BorderStyle.FixedSingle,
            Font = Ui.UiTheme.BodyFont,
            Margin = new Padding(4, 5, 8, 5),
            PlaceholderText = "새 카테고리 이름",
            Size = new Size(1, 32)
        };

        Button addButton = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            Height = 34,
            Margin = new Padding(0, 5, 0, 5),
            Tag = nameTextBox,
            Text = "카테고리 추가",
            UseVisualStyleBackColor = false
        };
        Ui.UiTheme.StylePrimaryButton(addButton);
        addButton.Click += AddCategoryButton_Click;

        AttachScrollEvents(nameTextBox);
        AttachScrollEvents(addButton);

        categoryTable.Controls.Add(nameTextBox, 0, row);
        categoryTable.SetColumnSpan(nameTextBox, 2);

        categoryTable.Controls.Add(addButton, 2, row);
        categoryTable.SetColumnSpan(addButton, 2);
    }

    private async void AddCategoryButton_Click(object? sender, EventArgs e)
    {
        if (_categoryService is null
            || sender is not Button { Tag: TextBox nameTextBox })
        {
            return;
        }

        string name = nameTextBox.Text.Trim();

        if (name.Length == 0)
        {
            MessageBox.Show(
                this,
                "새 카테고리 이름을 입력하세요.",
                "카테고리 추가",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            nameTextBox.Focus();
            return;
        }

        categoryColorDialog.Color = _lastChosenCategoryColor;

        if (categoryColorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _lastChosenCategoryColor = categoryColorDialog.Color;

        try
        {
            await _categoryService.AddAsync(
                name,
                ToColorKey(categoryColorDialog.Color));

            await ReloadCategoriesAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                "카테고리 추가 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async void ColorButton_Click(object? sender, EventArgs e)
    {
        if (_categoryService is null
            || sender is not Button { Tag: CategoryColorItem category })
        {
            return;
        }

        categoryColorDialog.Color = category.Color;

        if (categoryColorDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            bool changed = await _categoryService.ChangeColorAsync(
                category.CategoryId,
                ToColorKey(categoryColorDialog.Color));

            if (!changed)
            {
                MessageBox.Show(
                    this,
                    "색상을 변경할 카테고리를 찾지 못했습니다.",
                    "색상 변경",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            await ReloadCategoriesAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                "색상 변경 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (_categoryService is null
            || sender is not Button { Tag: CategoryColorItem category }
            || !category.IsEditable)
        {
            return;
        }

        DialogResult result = MessageBox.Show(
            this,
            $"'{category.Name}' 카테고리를 삭제하시겠습니까?\n\n"
                + "기존 일정은 삭제되지 않으며, 새 일정에서는 선택할 수 없게 됩니다.",
            "카테고리 삭제",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            bool deleted = await _categoryService.DeactivateAsync(
                category.CategoryId);

            if (!deleted)
            {
                MessageBox.Show(
                    this,
                    "삭제할 수 없는 카테고리입니다.",
                    "카테고리 삭제",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            await ReloadCategoriesAsync();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                exception.Message,
                "카테고리 삭제 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private static Color ToColor(string colorKey)
    {
        try
        {
            return ColorTranslator.FromHtml(colorKey);
        }
        catch
        {
            return Ui.UiTheme.Brand;
        }
    }

    private static string ToColorKey(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    private void AttachScrollEvents(Control control)
    {
        control.MouseEnter += CategoryScrollControl_MouseEnter;
        control.MouseWheel += CategoryScrollControl_MouseWheel;
    }

    private void CategoryScrollControl_MouseEnter(
        object? sender,
        EventArgs e)
    {
        categoryScrollPanel.Focus();
    }

    private void CategoryScrollControl_MouseWheel(
        object? sender,
        MouseEventArgs e)
    {
        if (!categoryScrollPanel.VerticalScroll.Visible)
        {
            return;
        }

        int currentPosition = -categoryScrollPanel.AutoScrollPosition.Y;
        int scrollAmount = Math.Max(
            categoryScrollPanel.VerticalScroll.SmallChange * 3,
            30);

        int nextPosition = e.Delta > 0
            ? currentPosition - scrollAmount
            : currentPosition + scrollAmount;

        int maximumPosition = Math.Max(
            categoryScrollPanel.VerticalScroll.Minimum,
            categoryScrollPanel.VerticalScroll.Maximum
                - categoryScrollPanel.VerticalScroll.LargeChange
                + 1);

        nextPosition = Math.Max(
            categoryScrollPanel.VerticalScroll.Minimum,
            Math.Min(nextPosition, maximumPosition));

        categoryScrollPanel.AutoScrollPosition =
            new Point(0, nextPosition);

        if (e is HandledMouseEventArgs handledMouseEventArgs)
        {
            handledMouseEventArgs.Handled = true;
        }
    }
}

public sealed class CategoryColorItem
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public Color Color { get; set; }

    public bool IsEditable { get; set; }
}