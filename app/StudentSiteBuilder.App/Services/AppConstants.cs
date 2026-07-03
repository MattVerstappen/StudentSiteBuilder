using System.IO;

namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Central definitions for file names, relative paths, and other strings that are shared across
/// more than one part of the app. Keeping them here avoids scattered magic strings that can drift
/// out of sync. Relative paths are stored with the platform directory separator so they can be
/// combined with a website root using <see cref="Path.Combine(string, string)"/>.
/// </summary>
public static class AppConstants
{
    /// <summary>Name of the folder that holds reusable templates, relative to the app or repo root.</summary>
    public const string TemplatesFolderName = "templates";

    /// <summary>Folder name of the template used when none is chosen explicitly.</summary>
    public const string DefaultTemplateFolderName = "DefaultPortfolio";

    /// <summary>Metadata file that describes a template.</summary>
    public const string TemplateMetadataFileName = "template.json";

    /// <summary>Sub-folder (relative to a website root) where timestamped JSON backups are written.</summary>
    public const string BackupFolderName = "backups";

    /// <summary>Default preview server port range advertised to the user for manual fallback.</summary>
    public const int PreviewFallbackPort = 8000;

    // Top-level website pages.
    public const string IndexHtml = "index.html";
    public const string AboutHtml = "about.html";
    public const string ProjectsHtml = "projects.html";
    public const string ProjectHtml = "project.html";
    public const string ContactHtml = "contact.html";
    public const string ReadmeFileName = "README.md";

    // JSON data files, relative to the website root.
    public static readonly string ProfileJson = Path.Combine("assets", "data", "profile.json");
    public static readonly string ProjectsJson = Path.Combine("assets", "data", "projects.json");
    public static readonly string SettingsJson = Path.Combine("assets", "data", "settings.json");
    public static readonly string SiteJson = Path.Combine("assets", "data", "site.json");

    // Stylesheet and scripts, relative to the website root.
    public static readonly string StyleCss = Path.Combine("assets", "css", "style.css");
    public static readonly string MainJs = Path.Combine("assets", "js", "main.js");
    public static readonly string ProjectsJs = Path.Combine("assets", "js", "projects.js");
    public static readonly string IndividualProjectJs = Path.Combine("assets", "js", "individual-project.js");

    // Asset folders, relative to the website root.
    public static readonly string ProfileImagesFolder = Path.Combine("assets", "images", "profile");
    public static readonly string ProjectImagesFolder = Path.Combine("assets", "images", "projects");
    public static readonly string GeneralImagesFolder = Path.Combine("assets", "images", "general");
    public static readonly string DocsFolder = Path.Combine("assets", "docs");

    /// <summary>Default template preview image, relative to a template root.</summary>
    public static readonly string TemplatePreviewImage = Path.Combine("assets", "images", "general", "template-preview.png");

    /// <summary>Builds an absolute path to a website's profile.json.</summary>
    public static string ProfilePath(string websiteRoot) => Path.Combine(websiteRoot, ProfileJson);

    /// <summary>Builds an absolute path to a website's projects.json.</summary>
    public static string ProjectsPath(string websiteRoot) => Path.Combine(websiteRoot, ProjectsJson);

    /// <summary>Builds an absolute path to a website's settings.json.</summary>
    public static string SettingsPath(string websiteRoot) => Path.Combine(websiteRoot, SettingsJson);
}
