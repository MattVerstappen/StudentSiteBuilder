namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Outcome of checking whether a folder is a usable StudentSiteBuilder website.
/// </summary>
public class ValidationResult
{
    /// <summary>True when the folder contains all required website files.</summary>
    public bool IsValid { get; init; }

    /// <summary>True when the folder is one of the reusable source templates.</summary>
    public bool IsTemplate { get; init; }

    /// <summary>Required files that were not found, as website-root-relative paths.</summary>
    public List<string> MissingFiles { get; init; } = [];

    /// <summary>Non-fatal notes, such as an optional file being absent.</summary>
    public List<string> Warnings { get; init; } = [];

    /// <summary>Short human-readable summary of the result.</summary>
    public string Summary { get; init; } = "";
}
