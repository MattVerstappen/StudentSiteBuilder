namespace StudentSiteBuilder.App.Models;

public class PublishChecklistItem
{
    public string Label { get; set; } = "";
    public string RelativePath { get; set; } = "";
    public bool Exists { get; set; }
    public string Status => Exists ? "Ready" : "Missing";
}
