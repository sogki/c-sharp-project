namespace TaskTracker;

public class MainForm : Form
{
    // App data is kept in memory; services handle orchestration/persistence.
    private readonly List<TodoItem> _tasks = [];
    private readonly ITaskService _taskService;
    private readonly ISettingsService _settingsService;
    private AppSettings _settings = new();

    // UI controls are fields so all event handlers can access them.
    private readonly TextBox _taskInput = new();
    private readonly ListBox _taskList = new();
    private readonly Button _addButton = new();
    private readonly Button _markDoneButton = new();
    private readonly Button _deleteButton = new();
    private readonly Button _themeButton = new();
    private readonly Label _titleLabel = new();
    private readonly Label _helperLabel = new();
    private readonly Label _fontSizeLabel = new();
    private readonly TrackBar _fontSizeTrackBar = new();

    public MainForm(ITaskService taskService, ISettingsService settingsService)
    {
        _taskService = taskService;
        _settingsService = settingsService;

        InitializeWindow();
        InitializeControls();
        WireEvents();
        LoadSettings();
        LoadTasks();
        ApplyListFontSize(_fontSizeTrackBar.Value);
        RenderTaskList();
    }

    private void InitializeWindow()
    {
        Text = "Task Tracker - WinForms";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(720, 520);
        MinimumSize = new Size(640, 460);

        // Styling: base colors for a simple modern dark theme.
        BackColor = Color.FromArgb(24, 26, 32);
        ForeColor = Color.WhiteSmoke;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
    }

    private void InitializeControls()
    {
        _titleLabel.Text = "Task Tracker";
        _titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _titleLabel.AutoSize = true;
        _titleLabel.Location = new Point(24, 18);

        _helperLabel.Text = "Add a task, then mark it done or delete it.";
        _helperLabel.AutoSize = true;
        _helperLabel.ForeColor = Color.Gainsboro;
        _helperLabel.Location = new Point(28, 58);

        _taskInput.PlaceholderText = "Type a task title...";
        _taskInput.Location = new Point(28, 94);
        _taskInput.Size = new Size(490, 34);
        _taskInput.BorderStyle = BorderStyle.FixedSingle;
        _taskInput.BackColor = Color.FromArgb(34, 37, 46);
        _taskInput.ForeColor = Color.WhiteSmoke;

        ConfigureButton(_addButton, "Add Task", new Point(530, 94), Color.FromArgb(46, 160, 67));
        ConfigureButton(_markDoneButton, "Mark Done", new Point(28, 392), Color.FromArgb(53, 120, 229));
        ConfigureButton(_deleteButton, "Delete Task", new Point(158, 392), Color.FromArgb(213, 63, 63));
        ConfigureButton(_themeButton, "Theme Color", new Point(540, 392), Color.FromArgb(97, 80, 193));
        _themeButton.Size = new Size(120, 34);

        _taskList.Location = new Point(28, 140);
        _taskList.Size = new Size(632, 236);
        _taskList.Font = new Font("Consolas", 11F, FontStyle.Regular);
        _taskList.BackColor = Color.FromArgb(34, 37, 46);
        _taskList.ForeColor = Color.WhiteSmoke;
        _taskList.BorderStyle = BorderStyle.FixedSingle;

        _fontSizeLabel.Text = "List Font Size: 11";
        _fontSizeLabel.AutoSize = true;
        _fontSizeLabel.Location = new Point(296, 398);

        _fontSizeTrackBar.Location = new Point(390, 388);
        _fontSizeTrackBar.Size = new Size(136, 45);
        _fontSizeTrackBar.Minimum = 9;
        _fontSizeTrackBar.Maximum = 18;
        _fontSizeTrackBar.TickFrequency = 1;
        _fontSizeTrackBar.Value = 11;
        _fontSizeTrackBar.BackColor = Color.FromArgb(24, 26, 32);

        Controls.AddRange(
        [
            _titleLabel, _helperLabel, _taskInput, _addButton, _taskList, _markDoneButton, _deleteButton,
            _fontSizeLabel, _fontSizeTrackBar, _themeButton
        ]);
    }

    // Small helper to keep button style consistent in one place.
    private static void ConfigureButton(Button button, string text, Point location, Color backColor)
    {
        button.Text = text;
        button.Location = location;
        button.Size = new Size(120, 34);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = backColor;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
    }

    private void WireEvents()
    {
        _addButton.Click += (_, _) => AddTask();
        _markDoneButton.Click += (_, _) => MarkSelectedTaskDone();
        _deleteButton.Click += (_, _) => DeleteSelectedTask();
        _themeButton.Click += (_, _) => PickThemeColor();
        _fontSizeTrackBar.Scroll += (_, _) => ApplyListFontSize(_fontSizeTrackBar.Value);

        // Nice UX: pressing Enter in the input adds a task.
        _taskInput.KeyDown += (_, args) =>
        {
            if (args.KeyCode != Keys.Enter)
            {
                return;
            }

            AddTask();
            args.SuppressKeyPress = true;
        };
    }

    private void AddTask()
    {
        var title = _taskInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            MessageBox.Show("Please enter a task title first.", "Task Tracker", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _tasks.Add(new TodoItem { Title = title, IsDone = false });
        _taskInput.Clear();
        SaveTasks();
        RenderTaskList();
    }

    private void MarkSelectedTaskDone()
    {
        var index = _taskList.SelectedIndex;
        if (!IsValidSelection(index))
        {
            return;
        }

        _tasks[index].IsDone = true;
        SaveTasks();
        RenderTaskList();
        _taskList.SelectedIndex = index;
    }

    private void DeleteSelectedTask()
    {
        var index = _taskList.SelectedIndex;
        if (!IsValidSelection(index))
        {
            return;
        }

        _tasks.RemoveAt(index);
        SaveTasks();
        RenderTaskList();
    }

    private bool IsValidSelection(int index)
    {
        if (index >= 0 && index < _tasks.Count)
        {
            return true;
        }

        MessageBox.Show("Select a task from the list first.", "Task Tracker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    // Convert data into display text each refresh.
    private void RenderTaskList()
    {
        _taskList.Items.Clear();

        if (_tasks.Count == 0)
        {
            _taskList.Items.Add("No tasks yet. Add one above.");
            return;
        }

        for (var i = 0; i < _tasks.Count; i++)
        {
            var status = _tasks[i].IsDone ? "[Done]   " : "[Pending]";
            _taskList.Items.Add($"{i + 1,2}. {status} {_tasks[i].Title}");
        }
    }

    private void SaveTasks()
    {
        try
        {
            _taskService.SaveTasks(_tasks);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not save tasks.\n{ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadTasks()
    {
        try
        {
            var items = _taskService.LoadTasks();
            _tasks.Clear();
            _tasks.AddRange(items);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load tasks.\n{ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // Styling lesson: update one visual property and immediately re-render the control.
    private void ApplyListFontSize(int fontSize)
    {
        _fontSizeLabel.Text = $"List Font Size: {fontSize}";
        _taskList.Font = new Font("Consolas", fontSize, FontStyle.Regular);
        _settings.ListFontSize = fontSize;
        SaveSettings();
    }

    private void PickThemeColor()
    {
        using var colorDialog = new ColorDialog
        {
            Color = BackColor,
            FullOpen = true
        };

        if (colorDialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        ApplyTheme(colorDialog.Color);
    }

    private void ApplyTheme(Color baseColor)
    {
        BackColor = baseColor;
        _fontSizeTrackBar.BackColor = baseColor;

        // Derive a slightly lighter panel color from the chosen theme.
        var panelColor = Color.FromArgb(
            255,
            Math.Min(baseColor.R + 10, 255),
            Math.Min(baseColor.G + 10, 255),
            Math.Min(baseColor.B + 10, 255));

        _taskInput.BackColor = panelColor;
        _taskList.BackColor = panelColor;
        _settings.ThemeArgb = baseColor.ToArgb();
        SaveSettings();
    }

    private void SaveSettings()
    {
        try
        {
            _settingsService.SaveSettings(_settings);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not save settings.\n{ex.Message}", "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LoadSettings()
    {
        try
        {
            _settings = _settingsService.LoadSettings();

            var safeSize = Math.Clamp(_settings.ListFontSize, _fontSizeTrackBar.Minimum, _fontSizeTrackBar.Maximum);
            _fontSizeTrackBar.Value = safeSize;
            ApplyTheme(Color.FromArgb(_settings.ThemeArgb));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not load settings.\n{ex.Message}", "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ApplyTheme(Color.FromArgb(24, 26, 32));
            _fontSizeTrackBar.Value = 11;
        }
    }
}
