using System.IO;

namespace StudentSiteBuilder.App.Services;

public class ValidationService
{
    private static readonly (string Label, string RelativePath, bool IsDirectory)[] PublishChecklist =
    [
        ("index.html exists", AppConstants.IndexHtml, false),
        ("assets/css/style.css exists", AppConstants.StyleCss, false),
        ("assets/data/profile.json exists", AppConstants.ProfileJson, false),
        ("assets/data/projects.json exists", AppConstants.ProjectsJson, false),
        ("assets/images/profile/ exists", AppConstants.ProfileImagesFolder, true),
        ("assets/images/projects/ exists", AppConstants.ProjectImagesFolder, true),
        ("assets/docs/ exists", AppConstants.DocsFolder, true),
        ("README.md exists", AppConstants.ReadmeFileName, false)
    ];

    private readonly WebsiteFolderValidator _folderValidator = new();

    /// <summary>Returns true when the folder contains all files required by a website.</summary>
    public bool IsValidWebsiteFolder(string folderPath)
    {
        return _folderValidator.Validate(folderPath).IsValid;
    }

    /// <summary>Full validation result, including whether the folder is a reusable template.</summary>
    public ValidationResult ValidateWebsiteFolder(string folderPath, string? templatesRoot = null)
    {
        return _folderValidator.Validate(folderPath, templatesRoot);
    }

    /// <summary>Absolute path to the folder's profile.json.</summary>
    public string GetProfilePath(string folderPath)
    {
        return AppConstants.ProfilePath(folderPath);
    }

    /// <summary>Absolute path to the folder's projects.json.</summary>
    public string GetProjectsPath(string folderPath)
    {
        return AppConstants.ProjectsPath(folderPath);
    }

    /// <summary>Absolute path to the folder's settings.json.</summary>
    public string GetSettingsPath(string folderPath)
    {
        return AppConstants.SettingsPath(folderPath);
    }

    public bool SupportsCurrentThemeBuilder(string folderPath)
    {
        if (!IsValidWebsiteFolder(folderPath))
        {
            return false;
        }

        string mainJsPath = Path.Combine(folderPath, AppConstants.MainJs);
        string stylePath = Path.Combine(folderPath, AppConstants.StyleCss);
        if (!File.Exists(mainJsPath) || !File.Exists(stylePath))
        {
            return false;
        }

        try
        {
            string mainJs = File.ReadAllText(mainJsPath);
            string css = File.ReadAllText(stylePath);
            return mainJs.Contains("--ssb-primary", StringComparison.Ordinal)
                && mainJs.Contains("assets/data/settings.json", StringComparison.Ordinal)
                && css.Contains("--ssb-bg", StringComparison.Ordinal)
                && css.Contains("var(--ssb-primary)", StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }

    public List<Models.PublishChecklistItem> GetPublishChecklist(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
        {
            return PublishChecklist.Select(item => new Models.PublishChecklistItem
            {
                Label = item.Label,
                RelativePath = item.RelativePath,
                Exists = false
            }).ToList();
        }

        return PublishChecklist.Select(item =>
        {
            string fullPath = Path.Combine(folderPath, item.RelativePath);
            bool exists = item.IsDirectory ? Directory.Exists(fullPath) : File.Exists(fullPath);

            return new Models.PublishChecklistItem
            {
                Label = item.Label,
                RelativePath = item.RelativePath,
                Exists = exists
            };
        }).ToList();
    }
}
