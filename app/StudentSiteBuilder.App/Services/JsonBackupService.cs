using System.Globalization;
using System.IO;

namespace StudentSiteBuilder.App.Services;

public class JsonBackupService
{
    public async Task<bool> SaveJsonWithBackupAsync(string filePath, string newJson)
    {
        string directory = Path.GetDirectoryName(filePath) ?? "";
        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new IOException("The data file location could not be found.");
        }

        Directory.CreateDirectory(directory);

        if (File.Exists(filePath))
        {
            string currentJson = await File.ReadAllTextAsync(filePath);
            if (string.Equals(currentJson, newJson, StringComparison.Ordinal))
            {
                return false;
            }

            string backupFolder = Path.Combine(directory, "backups");
            Directory.CreateDirectory(backupFolder);

            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd-HHmm", CultureInfo.InvariantCulture);
            string backupPath = Path.Combine(backupFolder, $"{fileName}-{timestamp}.json");
            backupPath = GetUniqueBackupPath(backupPath);

            await Task.Run(() => File.Copy(filePath, backupPath));
        }

        string tempPath = Path.Combine(directory, $"{Path.GetFileName(filePath)}.tmp");
        await File.WriteAllTextAsync(tempPath, newJson);
        await Task.Run(() => File.Move(tempPath, filePath, overwrite: true));
        return true;
    }

    private static string GetUniqueBackupPath(string backupPath)
    {
        if (!File.Exists(backupPath))
        {
            return backupPath;
        }

        string directory = Path.GetDirectoryName(backupPath) ?? "";
        string name = Path.GetFileNameWithoutExtension(backupPath);
        string extension = Path.GetExtension(backupPath);
        int suffix = 2;

        string candidate;
        do
        {
            candidate = Path.Combine(directory, $"{name}-{suffix}{extension}");
            suffix++;
        }
        while (File.Exists(candidate));

        return candidate;
    }
}
