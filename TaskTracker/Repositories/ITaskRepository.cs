namespace TaskTracker;

public interface ITaskRepository
{
    List<TodoItem> LoadTasks();
    void SaveTasks(List<TodoItem> tasks);
}
