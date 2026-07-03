using System.IO;
using System.Text.Json;
using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

public class TemplateService
{
    private static readonly string[] RequiredFiles =
    [
        "index.html",
        "about.html",
        "projects.html",
        "project.html",
        "contact.html",
        "README.md",
        Path.Combine("assets", "css", "style.css"),
        Path.Combine("assets", "js", "main.js"),
        Path.Combine("assets", "js", "projects.js"),
        Path.Combine("assets", "js", "individual-project.js"),
        Path.Combine("assets", "data", "profile.json"),
        Path.Combine("assets", "data", "projects.json"),
        Path.Combine("assets", "data", "site.json"),
        Path.Combine("assets", "data", "settings.json")
    ];

    private static readonly string[] RequiredDirectories =
    [
        Path.Combine("assets", "images", "profile"),
        Path.Combine("assets", "images", "projects"),
        Path.Combine("assets", "images", "general"),
        Path.Combine("assets", "docs")
    ];

    private static readonly string[] RequiredMetadataFields =
    [
        "id",
        "name",
        "description",
        "category",
        "previewImage",
        "version",
        "supportsCustomTheme",
        "supportsProjectGallery"
    ];

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public List<TemplateInfo> GetTemplates()
    {
        string templatesRoot = GetTemplatesRoot();
        if (!Directory.Exists(templatesRoot))
        {
            return [];
        }

        return Directory.EnumerateDirectories(templatesRoot)
            .Select(LoadTemplateInfo)
            .OrderBy(template => template.Name)
            .ToList();
    }

    public string GetTemplatesRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);

        while (current is not null)
        {
            string candidate = Path.Combine(current.FullName, "templates");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "templates");
    }

    public bool IsTemplateFolder(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
        {
            return false;
        }

        try
        {
            string templatesRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(GetTemplatesRoot())) + Path.DirectorySeparatorChar;
            string selectedFolder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(folderPath)) + Path.DirectorySeparatorChar;
            return selectedFolder.StartsWith(templatesRoot, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private TemplateInfo LoadTemplateInfo(string templateFolder)
    {
        string metadataPath = Path.Combine(templateFolder, "template.json");
        TemplateInfo? template = null;
        List<string> warnings = GetTemplateValidationIssues(templateFolder);

        if (File.Exists(metadataPath))
        {
            try
            {
                string json = File.ReadAllText(metadataPath);
                warnings.AddRange(GetMetadataWarnings(json));
                template = JsonSerializer.Deserialize<TemplateInfo>(json, _jsonOptions);
            }
            catch (JsonException)
            {
                warnings.Add("template.json could not be read as valid JSON.");
                template = new TemplateInfo
                {
                    Description = "Template metadata could not be read, so the folder name is being used."
                };
            }
            catch (IOException)
            {
                warnings.Add("template.json could not be opened.");
                template = new TemplateInfo
                {
                    Description = "Template metadata could not be opened, so the folder name is being used."
                };
            }
        }
        else
        {
            warnings.Add("Missing template.json metadata.");
        }

        template ??= new TemplateInfo();
        string folderName = Path.GetFileName(templateFolder);
        template.Id = string.IsNullOrWhiteSpace(template.Id) ? MakeTemplateId(folderName) : template.Id;
        template.Name = string.IsNullOrWhiteSpace(template.Name) ? SplitFolderName(folderName) : template.Name;
        template.Description = string.IsNullOrWhiteSpace(template.Description) ? "StudentSiteBuilder website template." : template.Description;
        template.Category = string.IsNullOrWhiteSpace(template.Category) ? "Portfolio" : template.Category;
        template.Version = string.IsNullOrWhiteSpace(template.Version) ? "1.0" : template.Version;
        template.FolderPath = templateFolder;
        template.FolderName = folderName;
        template.PreviewImagePath = ResolvePreviewImagePath(templateFolder, template.PreviewImage, warnings);
        template.IsValid = GetTemplateValidationIssues(templateFolder).Count == 0;
        template.ValidationMessage = warnings.Count == 0
            ? "Ready to use."
            : string.Join(" ", warnings);
        return template;
    }

    private static bool IsValidTemplateFolder(string templateFolder)
    {
        return RequiredFiles.All(relativePath => File.Exists(Path.Combine(templateFolder, relativePath)))
            && RequiredDirectories.All(relativePath => Directory.Exists(Path.Combine(templateFolder, relativePath)));
    }

    private static List<string> GetTemplateValidationIssues(string templateFolder)
    {
        List<string> issues = [];
        foreach (string relativePath in RequiredFiles)
        {
            if (!File.Exists(Path.Combine(templateFolder, relativePath)))
            {
                issues.Add($"Missing {relativePath}.");
            }
        }

        foreach (string relativePath in RequiredDirectories)
        {
            if (!Directory.Exists(Path.Combine(templateFolder, relativePath)))
            {
                issues.Add($"Missing {relativePath} folder.");
            }
        }

        return issues;
    }

    private static List<string> GetMetadataWarnings(string json)
    {
        List<string> warnings = [];

        try
        {
            using JsonDocument document = JsonDocument.Parse(json);
            foreach (string fieldName in RequiredMetadataFields)
            {
                if (!document.RootElement.TryGetProperty(fieldName, out _))
                {
                    warnings.Add($"template.json is missing {fieldName}.");
                }
            }
        }
        catch (JsonException)
        {
            warnings.Add("template.json could not be checked for required metadata fields.");
        }

        return warnings;
    }

    private static string ResolvePreviewImagePath(string templateFolder, string previewImage, List<string> warnings)
    {
        if (string.IsNullOrWhiteSpace(previewImage))
        {
            return "";
        }

        string normalizedPreviewPath = previewImage.Replace('/', Path.DirectorySeparatorChar);
        string previewPath = Path.Combine(templateFolder, normalizedPreviewPath);
        if (File.Exists(previewPath))
        {
            return previewPath;
        }

        warnings.Add($"Preview image was listed but not found: {previewImage}.");
        return "";
    }

    private static string MakeTemplateId(string folderName)
    {
        return string.Concat(folderName.Select(character => char.IsUpper(character) ? $"-{char.ToLowerInvariant(character)}" : character.ToString()))
            .Trim('-')
            .Replace(" ", "-", StringComparison.OrdinalIgnoreCase)
            .ToLowerInvariant();
    }

    private static string SplitFolderName(string folderName)
    {
        List<char> characters = [];
        for (int index = 0; index < folderName.Length; index++)
        {
            char character = folderName[index];
            if (index > 0 && char.IsUpper(character))
            {
                characters.Add(' ');
            }

            characters.Add(character);
        }

        return new string(characters.ToArray());
    }
}
