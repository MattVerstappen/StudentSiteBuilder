using System.IO;

namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Single source of truth for deciding whether a folder is a usable StudentSiteBuilder website.
/// Replaces scattered inline file-existence checks with one result object that also flags when the
/// user has selected a reusable template folder.
/// </summary>
public class WebsiteFolderValidator
{
    private static readonly string[] RequiredFiles =
    [
        AppConstants.IndexHtml,
        AppConstants.ProfileJson,
        AppConstants.ProjectsJson,
        AppConstants.StyleCss
    ];

    // Optional files that are expected in a healthy website but do not make it invalid if absent.
    private static readonly string[] RecommendedFiles =
    [
        AppConstants.SettingsJson,
        AppConstants.MainJs,
        AppConstants.ReadmeFileName
    ];

    /// <summary>
    /// Validates a folder. Pass <paramref name="templatesRoot"/> so the result can flag when the
    /// folder is one of the reusable source templates.
    /// </summary>
    public ValidationResult Validate(string folderPath, string? templatesRoot = null)
    {
        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
        {
            return new ValidationResult
            {
                IsValid = false,
                Summary = "No folder selected, or the folder does not exist."
            };
        }

        List<string> missing = RequiredFiles
            .Where(relativePath => !File.Exists(Path.Combine(folderPath, relativePath)))
            .ToList();

        List<string> warnings = RecommendedFiles
            .Where(relativePath => !File.Exists(Path.Combine(folderPath, relativePath)))
            .Select(relativePath => $"Optional file not found: {relativePath}.")
            .ToList();

        bool isTemplate = IsUnderTemplatesRoot(folderPath, templatesRoot);
        if (isTemplate)
        {
            warnings.Add("This is a reusable template folder. Create a new website copy before editing student content.");
        }

        bool isValid = missing.Count == 0;
        string summary = isValid
            ? isTemplate
                ? "Valid website, but it is a reusable template."
                : "Valid StudentSiteBuilder website."
            : $"Not a valid website. Missing: {string.Join(", ", missing)}.";

        return new ValidationResult
        {
            IsValid = isValid,
            IsTemplate = isTemplate,
            MissingFiles = missing,
            Warnings = warnings,
            Summary = summary
        };
    }

    private static bool IsUnderTemplatesRoot(string folderPath, string? templatesRoot)
    {
        if (string.IsNullOrWhiteSpace(templatesRoot) || !Directory.Exists(templatesRoot))
        {
            return false;
        }

        try
        {
            string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(templatesRoot)) + Path.DirectorySeparatorChar;
            string selected = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folderPath)) + Path.DirectorySeparatorChar;
            return selected.StartsWith(root, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
