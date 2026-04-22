namespace TaskTracker;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public List<TodoItem> LoadTasks()
    {
        return _taskRepository.LoadTasks();
    }

    public void SaveTasks(List<TodoItem> tasks)
    {
        _taskRepository.SaveTasks(tasks);
    }
}
