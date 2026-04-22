namespace TaskTracker;

public interface ITaskService
{
    List<TodoItem> LoadTasks();
    void SaveTasks(List<TodoItem> tasks);
}
