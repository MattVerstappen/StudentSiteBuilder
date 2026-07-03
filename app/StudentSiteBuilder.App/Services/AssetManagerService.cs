using System.IO;

namespace StudentSiteBuilder.App.Services;

public class AssetManagerService
{
    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };

    private static readonly HashSet<string> DocumentExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".txt"
    };

    /// <summary>Website-relative destination path for the profile image, based on its extension.</summary>
    public string GetProfileImageRelativePath(string sourceFile)
    {
        return Path.Combine(AppConstants.ProfileImagesFolder, $"profile{GetExtension(sourceFile)}").Replace('\\', '/');
    }

    /// <summary>Website-relative destination path for the CV or document, based on its extension.</summary>
    public string GetCvRelativePath(string sourceFile)
    {
        return Path.Combine(AppConstants.DocsFolder, $"cv{GetExtension(sourceFile)}").Replace('\\', '/');
    }

    /// <summary>Website-relative destination path for a project's main image.</summary>
    public string GetProjectImageRelativePath(string projectId, string sourceFile)
    {
        string safeProjectId = MakeSafeFileName(projectId);
        return Path.Combine(AppConstants.ProjectImagesFolder, $"{safeProjectId}{GetExtension(sourceFile)}").Replace('\\', '/');
    }

    public bool DestinationExists(string websiteFolder, string relativePath)
    {
        return File.Exists(GetDestinationPath(websiteFolder, relativePath));
    }

    /// <summary>Copies an image into the website, off the UI thread. Returns the copy outcome.</summary>
    public Task<AssetCopyResult> CopyImage(string websiteFolder, string sourceFile, string relativePath, bool overwrite, CancellationToken cancellationToken = default)
    {
        return CopyAsset(websiteFolder, sourceFile, relativePath, ImageExtensions, overwrite, cancellationToken);
    }

    /// <summary>Copies a document into the website, off the UI thread. Returns the copy outcome.</summary>
    public Task<AssetCopyResult> CopyDocument(string websiteFolder, string sourceFile, string relativePath, bool overwrite, CancellationToken cancellationToken = default)
    {
        return CopyAsset(websiteFolder, sourceFile, relativePath, DocumentExtensions, overwrite, cancellationToken);
    }

    private static async Task<AssetCopyResult> CopyAsset(
        string websiteFolder,
        string sourceFile,
        string relativePath,
        HashSet<string> allowedExtensions,
        bool overwrite,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(websiteFolder) || !Directory.Exists(websiteFolder))
        {
            return AssetCopyResult.Fail("Choose a valid website folder before copying assets.");
        }

        if (string.IsNullOrWhiteSpace(sourceFile) || !File.Exists(sourceFile))
        {
            return AssetCopyResult.Fail("The selected file could not be found. It may have been moved or deleted. Choose the file again.");
        }

        string extension = GetExtension(sourceFile);
        if (!allowedExtensions.Contains(extension))
        {
            return AssetCopyResult.Fail($"This file type is not allowed: {extension}. Choose a supported image or document file.");
        }

        try
        {
            string destinationPath = GetDestinationPath(websiteFolder, relativePath);
            string? destinationDirectory = Path.GetDirectoryName(destinationPath);

            if (!string.IsNullOrWhiteSpace(destinationDirectory))
            {
                Directory.CreateDirectory(destinationDirectory);
            }

            if (File.Exists(destinationPath) && !overwrite)
            {
                return AssetCopyResult.Fail($"A file with this name already exists in the website assets folder: {destinationPath}");
            }

            await Task.Run(() => File.Copy(sourceFile, destinationPath, overwrite), cancellationToken);
            return AssetCopyResult.Ok(relativePath, destinationPath);
        }
        catch (Exception ex)
        {
            return AssetCopyResult.Fail($"The file could not be copied. Check that the website folder still exists and try again. Details: {ex.Message}");
        }
    }

    private static string GetDestinationPath(string websiteFolder, string relativePath)
    {
        return Path.Combine(websiteFolder, relativePath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static string GetExtension(string sourceFile)
    {
        return Path.GetExtension(sourceFile).ToLowerInvariant();
    }

    private static string MakeSafeFileName(string value)
    {
        List<char> characters = [];
        bool previousWasDash = false;

        foreach (char character in value.Trim().ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                characters.Add(character);
                previousWasDash = false;
            }
            else if (!previousWasDash && characters.Count > 0)
            {
                characters.Add('-');
                previousWasDash = true;
            }
        }

        string safeName = new string(characters.ToArray()).Trim('-');
        return string.IsNullOrWhiteSpace(safeName) ? "project-image" : safeName;
    }
}
