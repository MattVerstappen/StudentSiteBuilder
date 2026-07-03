using System.IO;

namespace StudentSiteBuilder.App.Services;

public class WebsiteGeneratorService
{
    /// <summary>Creates a website from the default template, off the UI thread.</summary>
    public Task<WebsiteGenerationResult> CreateWebsite(string destinationFolder, bool overwriteExistingFiles)
    {
        return CreateWebsite(destinationFolder, GetTemplateFolder(), overwriteExistingFiles);
    }

    /// <summary>Creates a website by copying the chosen template into the destination, off the UI thread.</summary>
    public async Task<WebsiteGenerationResult> CreateWebsite(string destinationFolder, string templateFolder, bool overwriteExistingFiles)
    {
        if (string.IsNullOrWhiteSpace(destinationFolder))
        {
            return WebsiteGenerationResult.Fail("Choose a destination folder before creating a website.");
        }

        if (string.IsNullOrWhiteSpace(templateFolder))
        {
            return WebsiteGenerationResult.Fail("Choose a template before creating a website.");
        }

        if (!Directory.Exists(templateFolder))
        {
            return WebsiteGenerationResult.Fail($"Template folder was not found: {templateFolder}");
        }

        string fullDestinationPath = destinationFolder;

        try
        {
            string fullTemplatePath = Path.GetFullPath(templateFolder);
            fullDestinationPath = Path.GetFullPath(destinationFolder);
            string templatesRoot = Path.GetFullPath(GetTemplatesRoot());

            if (PathsAreSame(fullTemplatePath, fullDestinationPath) || IsSubfolderOf(fullDestinationPath, fullTemplatePath))
            {
                return WebsiteGenerationResult.Fail("Choose a destination outside the selected template folder so the reusable template is not changed.");
            }

            if (PathsAreSame(templatesRoot, fullDestinationPath) || IsSubfolderOf(fullDestinationPath, templatesRoot))
            {
                return WebsiteGenerationResult.Fail("Choose a destination outside the templates folder so reusable templates are not changed.");
            }

            Directory.CreateDirectory(fullDestinationPath);
            await Task.Run(() => CopyDirectory(fullTemplatePath, fullDestinationPath, overwriteExistingFiles));
            return WebsiteGenerationResult.Ok(fullDestinationPath);
        }
        catch (IOException ex)
        {
            return WebsiteGenerationResult.Fail($"Could not copy the website files: {ex.Message}", fullDestinationPath);
        }
        catch (UnauthorizedAccessException ex)
        {
            return WebsiteGenerationResult.Fail($"The app does not have permission to copy files there: {ex.Message}", fullDestinationPath);
        }
        catch (Exception ex)
        {
            return WebsiteGenerationResult.Fail($"Could not create the website: {ex.Message}", fullDestinationPath);
        }
    }

    public bool DestinationHasFiles(string destinationFolder)
    {
        return Directory.Exists(destinationFolder)
            && Directory.EnumerateFileSystemEntries(destinationFolder).Any();
    }

    public string GetTemplateFolder()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);

        while (current is not null)
        {
            string candidate = Path.Combine(current.FullName, AppConstants.TemplatesFolderName, AppConstants.DefaultTemplateFolderName);
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, AppConstants.TemplatesFolderName, AppConstants.DefaultTemplateFolderName);
    }

    public string GetTemplatesRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);

        while (current is not null)
        {
            string candidate = Path.Combine(current.FullName, AppConstants.TemplatesFolderName);
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            current = current.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, AppConstants.TemplatesFolderName);
    }

    private static void CopyDirectory(string sourceFolder, string destinationFolder, bool overwriteExistingFiles)
    {
        foreach (string directory in Directory.EnumerateDirectories(sourceFolder, "*", SearchOption.AllDirectories))
        {
            string relativePath = Path.GetRelativePath(sourceFolder, directory);
            Directory.CreateDirectory(Path.Combine(destinationFolder, relativePath));
        }

        foreach (string sourceFile in Directory.EnumerateFiles(sourceFolder, "*", SearchOption.AllDirectories))
        {
            string relativePath = Path.GetRelativePath(sourceFolder, sourceFile);
            string destinationFile = Path.Combine(destinationFolder, relativePath);
            string? destinationDirectory = Path.GetDirectoryName(destinationFile);

            if (!string.IsNullOrWhiteSpace(destinationDirectory))
            {
                Directory.CreateDirectory(destinationDirectory);
            }

            if (File.Exists(destinationFile) && !overwriteExistingFiles)
            {
                throw new IOException($"File already exists: {destinationFile}");
            }

            File.Copy(sourceFile, destinationFile, overwriteExistingFiles);
        }
    }

    private static bool PathsAreSame(string firstPath, string secondPath)
    {
        return string.Equals(
            Path.TrimEndingDirectorySeparator(firstPath),
            Path.TrimEndingDirectorySeparator(secondPath),
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSubfolderOf(string possibleChildPath, string possibleParentPath)
    {
        string child = Path.TrimEndingDirectorySeparator(possibleChildPath) + Path.DirectorySeparatorChar;
        string parent = Path.TrimEndingDirectorySeparator(possibleParentPath) + Path.DirectorySeparatorChar;
        return child.StartsWith(parent, StringComparison.OrdinalIgnoreCase);
    }
}
