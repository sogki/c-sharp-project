namespace TaskTracker;

public class TaskRepository : ITaskRepository
{
    private readonly string _storagePath;

    public TaskRepository()
    {
        _storagePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");
    }

    // Read tasks from disk. Return empty list if no file exists yet.
    public List<TodoItem> LoadTasks()
    {
        if (!File.Exists(_storagePath))
        {
            return [];
        }

        var json = File.ReadAllText(_storagePath);
        var items = System.Text.Json.JsonSerializer.Deserialize<List<TodoItem>>(json);
        return items ?? [];
    }

    // Persist tasks to disk in readable JSON format.
    public void SaveTasks(List<TodoItem> tasks)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(tasks, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_storagePath, json);
    }
}
