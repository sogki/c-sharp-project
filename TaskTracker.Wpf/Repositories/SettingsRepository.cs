using System.IO;
using System.Text.Json;
using TaskTracker.Wpf.Models;

namespace TaskTracker.Wpf.Repositories;

public class SettingsRepository : ISettingsRepository
{
    private readonly string _settingsPath = Path.Combine(AppContext.BaseDirectory, "settings-wpf.json");

    public AppSettings LoadSettings()
    {
        if (!File.Exists(_settingsPath))
        {
            return new AppSettings();
        }

        var json = File.ReadAllText(_settingsPath);
        return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_settingsPath, json);
    }
}
