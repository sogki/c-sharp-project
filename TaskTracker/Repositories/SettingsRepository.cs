namespace TaskTracker;

public class SettingsRepository : ISettingsRepository
{
    private readonly string _settingsPath;

    public SettingsRepository()
    {
        _settingsPath = Path.Combine(AppContext.BaseDirectory, "settings.json");
    }

    // Return saved settings, or defaults when no file exists yet.
    public AppSettings LoadSettings()
    {
        if (!File.Exists(_settingsPath))
        {
            return new AppSettings();
        }

        var json = File.ReadAllText(_settingsPath);
        var settings = System.Text.Json.JsonSerializer.Deserialize<AppSettings>(json);
        return settings ?? new AppSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(settings, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(_settingsPath, json);
    }
}
