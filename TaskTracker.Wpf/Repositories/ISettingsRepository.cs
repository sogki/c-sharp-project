using TaskTracker.Wpf.Models;

namespace TaskTracker.Wpf.Repositories;

public interface ISettingsRepository
{
    AppSettings LoadSettings();
    void SaveSettings(AppSettings settings);
}
