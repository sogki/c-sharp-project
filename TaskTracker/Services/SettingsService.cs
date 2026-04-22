namespace TaskTracker;

public class SettingsService : ISettingsService
{
    private readonly ISettingsRepository _settingsRepository;

    public SettingsService(ISettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public AppSettings LoadSettings()
    {
        return _settingsRepository.LoadSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        _settingsRepository.SaveSettings(settings);
    }
}
