using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentSiteBuilder.App.Models;

public class SiteSettings
{
    public string ThemeName { get; set; } = "";
    public string Theme { get; set; } = "";
    public string PrimaryColor { get; set; } = "";
    public string SecondaryColor { get; set; } = "";
    public string AccentColor { get; set; } = "";
    public string BackgroundColor { get; set; } = "";
    public string SurfaceColor { get; set; } = "";
    public string TextColor { get; set; } = "";
    public string MutedTextColor { get; set; } = "";
    public string HeadingFont { get; set; } = "";
    public string BodyFont { get; set; } = "";
    public string BorderRadius { get; set; } = "";
    public string CardStyle { get; set; } = "";
    public bool ShowFeaturedProjects { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement> ExtraFields { get; set; } = [];
}
