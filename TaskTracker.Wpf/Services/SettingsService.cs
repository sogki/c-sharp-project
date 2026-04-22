using TaskTracker.Wpf.Models;
using TaskTracker.Wpf.Repositories;

namespace TaskTracker.Wpf.Services;

public class SettingsService(ISettingsRepository settingsRepository) : ISettingsService
{
    public AppSettings LoadSettings() => settingsRepository.LoadSettings();
    public void SaveSettings(AppSettings settings) => settingsRepository.SaveSettings(settings);
}
