using System.IO;

namespace StudentSiteBuilder.App.Services;

public class ValidationService
{
    private static readonly (string Label, string RelativePath, bool IsDirectory)[] PublishChecklist =
    [
        ("index.html exists", "index.html", false),
        ("assets/css/style.css exists", Path.Combine("assets", "css", "style.css"), false),
        ("assets/data/profile.json exists", Path.Combine("assets", "data", "profile.json"), false),
        ("assets/data/projects.json exists", Path.Combine("assets", "data", "projects.json"), false),
        ("assets/images/profile/ exists", Path.Combine("assets", "images", "profile"), true),
        ("assets/images/projects/ exists", Path.Combine("assets", "images", "projects"), true),
        ("assets/docs/ exists", Path.Combine("assets", "docs"), true),
        ("README.md exists", "README.md", false)
    ];

    private static readonly string[] RequiredFiles =
    [
        "index.html",
        Path.Combine("assets", "data", "profile.json"),
        Path.Combine("assets", "data", "projects.json"),
        Path.Combine("assets", "css", "style.css")
    ];

    public bool IsValidWebsiteFolder(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
        {
            return false;
        }

        return RequiredFiles.All(relativePath => File.Exists(Path.Combine(folderPath, relativePath)));
    }

    public string GetProfilePath(string folderPath)
    {
        return Path.Combine(folderPath, "assets", "data", "profile.json");
    }

    public string GetProjectsPath(string folderPath)
    {
        return Path.Combine(folderPath, "assets", "data", "projects.json");
    }

    public string GetSettingsPath(string folderPath)
    {
        return Path.Combine(folderPath, "assets", "data", "settings.json");
    }

    public bool SupportsCurrentThemeBuilder(string folderPath)
    {
        if (!IsValidWebsiteFolder(folderPath))
        {
            return false;
        }

        string mainJsPath = Path.Combine(folderPath, "assets", "js", "main.js");
        string stylePath = Path.Combine(folderPath, "assets", "css", "style.css");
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
