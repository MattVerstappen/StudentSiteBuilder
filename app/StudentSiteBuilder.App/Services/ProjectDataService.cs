using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

/// <summary>Loads and saves portfolio projects through the central <see cref="JsonHelper"/>.</summary>
public class ProjectDataService
{
    /// <summary>
    /// Loads projects from disk. A missing or unreadable file yields an empty list. Null elements
    /// from a malformed array are dropped, and the remaining projects are normalized for editing.
    /// </summary>
    public async Task<List<ProjectItem>> LoadProjectsAsync(string projectsPath)
    {
        List<ProjectItem>? projects = await JsonHelper.ReadJsonAsync<List<ProjectItem>>(projectsPath);

        // A null list, or null elements from a malformed array such as [null], must not crash the
        // editor. Drop null entries and normalize the rest so downstream fields are never null.
        List<ProjectItem> safeProjects = (projects ?? [])
            .Where(project => project is not null)
            .ToList();

        foreach (ProjectItem project in safeProjects)
        {
            project.NormalizeForEditing();
        }

        return safeProjects;
    }

    /// <summary>
    /// Saves projects, creating a timestamped backup first. Returns <c>true</c> when a change was
    /// written and <c>false</c> when the file was already up to date.
    /// </summary>
    public async Task<bool> SaveProjectsAsync(string projectsPath, IEnumerable<ProjectItem> projects)
    {
        List<ProjectItem> projectList = projects.ToList();
        foreach (ProjectItem project in projectList)
        {
            project.SyncTemplateFields();
        }

        return await JsonHelper.SaveWithBackupAsync(projectsPath, projectList);
    }
}
