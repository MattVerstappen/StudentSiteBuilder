using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

/// <summary>Loads and saves the student profile through the central <see cref="JsonHelper"/>.</summary>
public class JsonDataService
{
    /// <summary>
    /// Loads the profile from disk. A missing or unreadable file yields an empty profile rather than
    /// throwing, and every string field is guaranteed non-null for editing.
    /// </summary>
    public async Task<Profile> LoadProfileAsync(string profilePath)
    {
        Profile profile = await JsonHelper.ReadJsonAsync<Profile>(profilePath) ?? new Profile();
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

    /// <summary>
    /// Saves the profile, creating a timestamped backup first. Returns <c>true</c> when a change was
    /// written and <c>false</c> when the file was already up to date.
    /// </summary>
    public async Task<bool> SaveProfileAsync(string profilePath, Profile profile)
    {
        return await JsonHelper.SaveWithBackupAsync(profilePath, profile);
    }
}
