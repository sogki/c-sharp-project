using TaskTracker.Wpf.Models;
using TaskTracker.Wpf.Repositories;

namespace TaskTracker.Wpf.Services;

public class TaskService(ITaskRepository taskRepository) : ITaskService
{
    public List<TodoItem> LoadTasks() => taskRepository.LoadTasks();
    public void SaveTasks(List<TodoItem> tasks) => taskRepository.SaveTasks(tasks);
}
