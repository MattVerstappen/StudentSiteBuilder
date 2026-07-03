using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentSiteBuilder.App.Models;

public class ProjectItem
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public string ShortDescription { get; set; } = "";
    public string Summary { get; set; } = "";
    public string Description { get; set; } = "";
    public List<string> Technologies { get; set; } = [];
    public List<string> Skills { get; set; } = [];
    public bool Featured { get; set; }
    public string AccentColor { get; set; } = "#3157d5";
    public string Image { get; set; } = "";
    public List<string> Images { get; set; } = [];
    public List<ProjectLink> Links { get; set; } = [];

    [JsonExtensionData]
    public Dictionary<string, JsonElement> ExtraFields { get; set; } = [];

    public void NormalizeForEditing()
    {
        Skills ??= [];
        Technologies ??= [];
        Images ??= [];
        Links ??= [];

        if (string.IsNullOrWhiteSpace(ShortDescription))
        {
            ShortDescription = Summary;
        }

        if (Technologies.Count == 0 && Skills.Count > 0)
        {
            Technologies = [.. Skills];
        }
    }

    public void SyncTemplateFields()
    {
        Technologies ??= [];
        Images ??= [];
        Links ??= [];

        Summary = ShortDescription;
        Skills = [.. Technologies];
    }
}
