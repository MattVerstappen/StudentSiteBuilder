using System.IO;
using System.Text.Json;
using StudentSiteBuilder.App.Models;

namespace StudentSiteBuilder.App.Services;

public class ProjectDataService
{
    private readonly JsonBackupService _backupService = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public async Task<List<ProjectItem>> LoadProjectsAsync(string projectsPath)
    {
        await using FileStream stream = File.OpenRead(projectsPath);
        List<ProjectItem>? projects = await JsonSerializer.DeserializeAsync<List<ProjectItem>>(stream, _jsonOptions);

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

    public async Task<bool> SaveProjectsAsync(string projectsPath, IEnumerable<ProjectItem> projects)
    {
        List<ProjectItem> projectList = projects.ToList();
        foreach (ProjectItem project in projectList)
        {
            project.SyncTemplateFields();
        }

        string json = JsonSerializer.Serialize(projectList, _jsonOptions);
        return await _backupService.SaveJsonWithBackupAsync(projectsPath, json);
    }
}
