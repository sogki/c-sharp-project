using System.IO;
using System.Text.Json;
using TaskTracker.Wpf.Models;

namespace TaskTracker.Wpf.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly string _storagePath = Path.Combine(AppContext.BaseDirectory, "tasks-wpf.json");

    public List<TodoItem> LoadTasks()
    {
        if (!File.Exists(_storagePath))
        {
            return [];
        }

        var json = File.ReadAllText(_storagePath);
        return JsonSerializer.Deserialize<List<TodoItem>>(json) ?? [];
    }

    public void SaveTasks(List<TodoItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_storagePath, json);
    }
}
