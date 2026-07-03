using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentSiteBuilder.App.Models;

public class SocialLinks
{
    public string Label { get; set; } = "";
    public string Url { get; set; } = "";

    [JsonExtensionData]
    public Dictionary<string, JsonElement> ExtraFields { get; set; } = [];
}
