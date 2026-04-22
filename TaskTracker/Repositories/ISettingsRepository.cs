namespace TaskTracker;

public interface ISettingsRepository
{
    AppSettings LoadSettings();
    void SaveSettings(AppSettings settings);
}
