using System.IO;
using System.Text.Json;
using StudentSiteBuilder.App.ViewModels;

namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Persists small app-level preferences (currently the selected app theme) to
/// <c>%LOCALAPPDATA%\StudentSiteBuilder\appsettings.json</c> so they survive restarts.
/// </summary>
public static class AppSettingsService
{
    private sealed class StoredSettings
    {
        public string AppTheme { get; set; } = nameof(ViewModels.AppTheme.Light);
    }

    private static readonly string SettingsFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "StudentSiteBuilder");

    private static readonly string SettingsPath = Path.Combine(SettingsFolder, "appsettings.json");

    /// <summary>Reads the saved app theme, defaulting to Light if none is saved or on failure.</summary>
    public static AppTheme LoadAppTheme()
    {
        try
        {
            if (!File.Exists(SettingsPath))
            {
                return AppTheme.Light;
            }

            StoredSettings? stored = JsonSerializer.Deserialize<StoredSettings>(File.ReadAllText(SettingsPath));
            return stored is not null && Enum.TryParse(stored.AppTheme, out AppTheme theme)
                ? theme
                : AppTheme.Light;
        }
        catch (Exception ex)
        {
            Logger.Error("Could not read app settings; using the Light theme.", ex);
            return AppTheme.Light;
        }
    }

    /// <summary>Saves the selected app theme. Never throws.</summary>
    public static void SaveAppTheme(AppTheme theme)
    {
        try
        {
            Directory.CreateDirectory(SettingsFolder);
            string json = JsonSerializer.Serialize(new StoredSettings { AppTheme = theme.ToString() },
                new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
        catch (Exception ex)
        {
            Logger.Error("Could not save the selected app theme.", ex);
        }
    }
}
