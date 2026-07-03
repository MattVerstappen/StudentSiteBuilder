using System.IO;

namespace StudentSiteBuilder.App.Services;

public class ReadmeService
{
    public const string StartMarker = "<!-- STUDENT-SITE-BUILDER:START -->";
    public const string EndMarker = "<!-- STUDENT-SITE-BUILDER:END -->";

    public string GetReadmePath(string websiteFolder)
    {
        return Path.Combine(websiteFolder, AppConstants.ReadmeFileName);
    }

    public async Task CreateOrUpdateReadmeAsync(string websiteFolder)
    {
        string readmePath = GetReadmePath(websiteFolder);
        string managedSection = BuildManagedSection();

        if (!File.Exists(readmePath))
        {
            await File.WriteAllTextAsync(readmePath, managedSection);
            return;
        }

        string existing = await File.ReadAllTextAsync(readmePath);
        int startIndex = existing.IndexOf(StartMarker, StringComparison.Ordinal);
        int endIndex = existing.IndexOf(EndMarker, StringComparison.Ordinal);

        if (startIndex >= 0 && endIndex > startIndex)
        {
            int replaceEnd = endIndex + EndMarker.Length;
            string updated = existing[..startIndex] + managedSection + existing[replaceEnd..];
            await File.WriteAllTextAsync(readmePath, updated);
            return;
        }

        string separator = existing.EndsWith(Environment.NewLine, StringComparison.Ordinal)
            ? Environment.NewLine
            : Environment.NewLine + Environment.NewLine;

        await File.WriteAllTextAsync(readmePath, existing + separator + managedSection);
    }

    private static string BuildManagedSection()
    {
        return $"""
        {StartMarker}
        # Student Portfolio Website

        This website is a static student portfolio created with StudentSiteBuilder. It uses plain HTML, CSS, JavaScript, and JSON data files, so it can be published with GitHub Pages without a build step.

        ## File Structure

        ```text
        index.html
        about.html
        projects.html
        contact.html
        project.html
        README.md
        assets/css/style.css
        assets/js/main.js
        assets/js/projects.js
        assets/js/individual-project.js
        assets/data/profile.json
        assets/data/projects.json
        assets/data/site.json
        assets/data/settings.json
        assets/images/profile/
        assets/images/projects/
        assets/images/general/
        assets/docs/
        ```

        ## Edit Profile Data Manually

        Open `assets/data/profile.json` to edit the student's name, role, headline, bio, email, location, skills, profile image path, CV path, and social links.

        ## Edit Project Data Manually

        Open `assets/data/projects.json` to edit project ids, titles, categories, descriptions, technologies, featured status, image paths, and links. Keep each project id unique and URL-friendly, such as `space-shooter`.

        ## Images and Documents

        Put profile images in `assets/images/profile/`.
        Put project images in `assets/images/projects/`.
        Put general images in `assets/images/general/`.
        Put CVs, PDFs, and documents in `assets/docs/`.

        ## Preview Locally

        From this website folder, run:

        ```powershell
        python -m http.server 8000
        ```

        Then open `http://localhost:8000` in a browser.

        ## Publish with GitHub Desktop

        1. Open GitHub Desktop.
        2. Choose `File` then `Add local repository`.
        3. Select this website folder.
        4. Commit the website files.
        5. Publish or push the repository to GitHub.

        ## Enable GitHub Pages

        1. Open the repository on GitHub.
        2. Go to `Settings` then `Pages`.
        3. Under source, choose the main branch and root folder.
        4. Save the settings.
        5. Wait for GitHub Pages to show the published site URL.
        {EndMarker}
        """;
    }
}
