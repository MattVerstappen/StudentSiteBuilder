using System.IO;
using System.Text.Json;
using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

public class JsonDataService
{
    private readonly JsonBackupService _backupService = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public async Task<Profile> LoadProfileAsync(string profilePath)
    {
        await using FileStream stream = File.OpenRead(profilePath);
        Profile? profile = await JsonSerializer.DeserializeAsync<Profile>(stream, _jsonOptions);
        profile ??= new Profile();
        profile.Name ??= "";
        profile.Role ??= "";
        profile.Headline ??= "";
        profile.ShortBio ??= "";
        profile.Bio ??= "";
        profile.Email ??= "";
        profile.Location ??= "";
        profile.Image ??= "";
        profile.Cv ??= "";
        profile.Skills ??= [];
        profile.SocialLinks ??= [];
        return profile;
    }

    public async Task<bool> SaveProfileAsync(string profilePath, Profile profile)
    {
        string json = JsonSerializer.Serialize(profile, _jsonOptions);
        return await _backupService.SaveJsonWithBackupAsync(profilePath, json);
    }
}
