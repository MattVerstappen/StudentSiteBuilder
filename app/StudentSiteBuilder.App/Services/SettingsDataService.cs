using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

/// <summary>Loads and saves site theme settings through the central <see cref="JsonHelper"/>.</summary>
public class SettingsDataService
{
    /// <summary>
    /// Loads settings from disk. A missing or unreadable file yields default settings rather than
    /// throwing.
    /// </summary>
    public async Task<SiteSettings> LoadSettingsAsync(string settingsPath)
    {
        return await JsonHelper.ReadJsonAsync<SiteSettings>(settingsPath) ?? new SiteSettings();
    }

    /// <summary>
    /// Saves settings, creating a timestamped backup first. Returns <c>true</c> when a change was
    /// written and <c>false</c> when the file was already up to date.
    /// </summary>
    public async Task<bool> SaveSettingsAsync(string settingsPath, SiteSettings settings)
    {
        return await JsonHelper.SaveWithBackupAsync(settingsPath, settings);
    }
}
