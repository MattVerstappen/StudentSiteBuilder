using System.IO;
using System.Text.Json;

namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Central place for reading and writing the app's JSON data files. Owns the shared serializer
/// options and routes writes through <see cref="JsonBackupService"/> so a timestamped backup is
/// created before an existing file is changed. All failures are logged through <see cref="Logger"/>.
/// </summary>
public static class JsonHelper
{
    private static readonly JsonBackupService BackupService = new();

    /// <summary>Shared serializer options for the app's data files (camelCase, indented).</summary>
    public static JsonSerializerOptions Options { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    /// <summary>
    /// Reads and deserializes a JSON file. Returns <c>null</c> if the file is missing, empty, or
    /// cannot be parsed, logging the reason. Never throws.
    /// </summary>
    public static async Task<T?> ReadJsonAsync<T>(string path) where T : class
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                Logger.Warn($"JSON file not found: {path}");
                return null;
            }

            await using FileStream stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<T>(stream, Options);
        }
        catch (Exception ex)
        {
            Logger.Error($"Could not read JSON file: {path}", ex);
            return null;
        }
    }

    /// <summary>
    /// Serializes and writes data to a JSON file, creating a "<c>.bak</c>" copy of any existing file
    /// first. Returns <c>false</c> and logs if the write fails. Never throws.
    /// </summary>
    public static async Task<bool> WriteJsonAsync<T>(string path, T data)
    {
        try
        {
            await BackupFileAsync(path);
            string json = JsonSerializer.Serialize(data, Options);
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(path, json);
            return true;
        }
        catch (Exception ex)
        {
            Logger.Error($"Could not write JSON file: {path}", ex);
            return false;
        }
    }

    /// <summary>
    /// Copies a file to "<c>&lt;path&gt;.bak</c>" before it is overwritten. Returns <c>false</c> if
    /// the source does not exist or the copy fails. Never throws.
    /// </summary>
    public static async Task<bool> BackupFileAsync(string path)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return false;
            }

            await Task.Run(() => File.Copy(path, path + ".bak", overwrite: true));
            return true;
        }
        catch (Exception ex)
        {
            Logger.Error($"Could not back up file: {path}", ex);
            return false;
        }
    }

    /// <summary>
    /// Serializes data and writes it through the timestamped-backup engine, which also skips the
    /// write when the content is unchanged. Returns <c>true</c> when a change was written and
    /// <c>false</c> when the file was already up to date.
    /// </summary>
    public static async Task<bool> SaveWithBackupAsync<T>(string path, T data)
    {
        string json = JsonSerializer.Serialize(data, Options);
        return await BackupService.SaveJsonWithBackupAsync(path, json);
    }
}
