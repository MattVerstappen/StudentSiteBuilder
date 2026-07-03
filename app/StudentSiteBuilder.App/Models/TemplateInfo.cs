namespace StudentSiteBuilder.App.Models;

public class TemplateInfo
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string PreviewImage { get; set; } = "";
    public string Version { get; set; } = "";
    public string DefaultThemePreset { get; set; } = "";
    public bool SupportsCustomTheme { get; set; }
    public bool SupportsProjectGallery { get; set; }
    public string FolderPath { get; set; } = "";
    public string FolderName { get; set; } = "";
    public string PreviewImagePath { get; set; } = "";
    public bool IsValid { get; set; }
    public string ValidationMessage { get; set; } = "";

    public bool HasPreview => !string.IsNullOrWhiteSpace(PreviewImagePath);

    public string SupportSummary =>
        $"Custom themes: {(SupportsCustomTheme ? "Yes" : "No")} | Project galleries: {(SupportsProjectGallery ? "Yes" : "No")}";

    public string ReadinessSummary => IsValid ? "Ready to use" : "Needs attention";

    public override string ToString()
    {
        return Name;
    }
}
