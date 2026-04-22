using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using TaskTracker.Wpf.Infrastructure;
using TaskTracker.Wpf.Models;
using TaskTracker.Wpf.Services;

namespace TaskTracker.Wpf.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ITaskService _taskService;
    private readonly ISettingsService _settingsService;
    private readonly AppSettings _settings;

    private string _newTaskTitle = string.Empty;
    private TodoItem? _selectedTask;
    private string _selectedThemeKey = "Indigo";
    private double _listFontSize = 15;

    public ObservableCollection<TodoItem> Tasks { get; } = [];
    public ObservableCollection<string> ThemeOptions { get; } = ["Indigo", "Emerald", "Coral", "Slate"];

    public ICommand AddTaskCommand { get; }
    public ICommand MarkDoneCommand { get; }
    public ICommand DeleteTaskCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel(ITaskService taskService, ISettingsService settingsService)
    {
        _taskService = taskService;
        _settingsService = settingsService;
        _settings = _settingsService.LoadSettings();

        AddTaskCommand = new RelayCommand(AddTask);
        MarkDoneCommand = new RelayCommand(MarkDone, () => SelectedTask is not null);
        DeleteTaskCommand = new RelayCommand(DeleteTask, () => SelectedTask is not null);

        LoadInitialData();
    }

    public string NewTaskTitle
    {
        get => _newTaskTitle;
        set
        {
            _newTaskTitle = value;
            OnPropertyChanged();
        }
    }

    public TodoItem? SelectedTask
    {
        get => _selectedTask;
        set
        {
            _selectedTask = value;
            OnPropertyChanged();
            RaiseSelectionCommands();
        }
    }

    public string SelectedThemeKey
    {
        get => _selectedThemeKey;
        set
        {
            _selectedThemeKey = value;
            _settings.ThemeKey = value;
            _settingsService.SaveSettings(_settings);
            OnPropertyChanged();
            OnPropertyChanged(nameof(ThemeBrush));
        }
    }

    public double ListFontSize
    {
        get => _listFontSize;
        set
        {
            _listFontSize = value;
            _settings.ListFontSize = value;
            _settingsService.SaveSettings(_settings);
            OnPropertyChanged();
        }
    }

    public Brush ThemeBrush => SelectedThemeKey switch
    {
        "Emerald" => new SolidColorBrush(Color.FromRgb(16, 185, 129)),
        "Coral" => new SolidColorBrush(Color.FromRgb(251, 113, 133)),
        "Slate" => new SolidColorBrush(Color.FromRgb(100, 116, 139)),
        _ => new SolidColorBrush(Color.FromRgb(99, 102, 241))
    };

    private void LoadInitialData()
    {
        SelectedThemeKey = _settings.ThemeKey;
        ListFontSize = Math.Clamp(_settings.ListFontSize, 12, 22);

        foreach (var task in _taskService.LoadTasks())
        {
            Tasks.Add(task);
        }
    }

    private void AddTask()
    {
        var title = NewTaskTitle.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            return;
        }

        Tasks.Add(new TodoItem { Title = title, IsDone = false });
        NewTaskTitle = string.Empty;
        SaveTasks();
    }

    private void MarkDone()
    {
        if (SelectedTask is null)
        {
            return;
        }

        SelectedTask.IsDone = true;
        OnPropertyChanged(nameof(Tasks));
        SaveTasks();
    }

    private void DeleteTask()
    {
        if (SelectedTask is null)
        {
            return;
        }

        Tasks.Remove(SelectedTask);
        SaveTasks();
    }

    private void SaveTasks() => _taskService.SaveTasks([.. Tasks]);

    private void RaiseSelectionCommands()
    {
        if (MarkDoneCommand is RelayCommand markDone)
        {
            markDone.RaiseCanExecuteChanged();
        }

        if (DeleteTaskCommand is RelayCommand deleteTask)
        {
            deleteTask.RaiseCanExecuteChanged();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
