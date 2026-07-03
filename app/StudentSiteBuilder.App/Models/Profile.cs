using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudentSiteBuilder.App.Models;

public class Profile
{
    public string Name { get; set; } = "";
    public string Role { get; set; } = "";
    public string Headline { get; set; } = "";
    public string ShortBio { get; set; } = "";
    public string Bio { get; set; } = "";
    public string Email { get; set; } = "";
    public string Location { get; set; } = "";
    public string Image { get; set; } = "";
    public string Cv { get; set; } = "";
    public List<string> Skills { get; set; } = [];
    public List<SocialLinks> SocialLinks { get; set; } = [];

    [JsonExtensionData]
    public Dictionary<string, JsonElement> ExtraFields { get; set; } = [];
}
