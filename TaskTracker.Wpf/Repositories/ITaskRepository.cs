using TaskTracker.Wpf.Models;

namespace TaskTracker.Wpf.Repositories;

public interface ITaskRepository
{
    List<TodoItem> LoadTasks();
    void SaveTasks(List<TodoItem> tasks);
}
