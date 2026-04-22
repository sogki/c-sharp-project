using TaskTracker.Wpf.Models;

namespace TaskTracker.Wpf.Services;

public interface ITaskService
{
    List<TodoItem> LoadTasks();
    void SaveTasks(List<TodoItem> tasks);
}
