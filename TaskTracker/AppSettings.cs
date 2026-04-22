namespace TaskTracker;

public class AppSettings
{
    // Stored as ARGB int so Color can be recreated exactly on next launch.
    public int ThemeArgb { get; set; } = Color.FromArgb(24, 26, 32).ToArgb();
    public int ListFontSize { get; set; } = 11;
}
