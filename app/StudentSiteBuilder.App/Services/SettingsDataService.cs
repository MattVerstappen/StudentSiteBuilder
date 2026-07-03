using System.IO;
using System.Text.Json;
using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

public class SettingsDataService
{
    private readonly JsonBackupService _backupService = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public async Task<SiteSettings> LoadSettingsAsync(string settingsPath)
    {
        await using FileStream stream = File.OpenRead(settingsPath);
        SiteSettings? settings = await JsonSerializer.DeserializeAsync<SiteSettings>(stream, _jsonOptions);
        return settings ?? new SiteSettings();
    }

    public async Task<bool> SaveSettingsAsync(string settingsPath, SiteSettings settings)
    {
        string json = JsonSerializer.Serialize(settings, _jsonOptions);
        return await _backupService.SaveJsonWithBackupAsync(settingsPath, json);
    }
}
