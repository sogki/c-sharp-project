using TaskTracker.Wpf.Models;

namespace TaskTracker.Wpf.Services;

public interface ISettingsService
{
    AppSettings LoadSettings();
    void SaveSettings(AppSettings settings);
}
