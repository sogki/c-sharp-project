using System.Windows;
using TaskTracker.Wpf.Repositories;
using TaskTracker.Wpf.Services;
using TaskTracker.Wpf.ViewModels;

namespace TaskTracker.Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel(
            new TaskService(new TaskRepository()),
            new SettingsService(new SettingsRepository()));
    }
}