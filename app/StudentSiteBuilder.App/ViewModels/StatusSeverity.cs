namespace StudentSiteBuilder.App.ViewModels;

/// <summary>Severity of a status message, used to colour the status bar.</summary>
public enum StatusSeverity
{
    /// <summary>Neutral informational message.</summary>
    Info,

    /// <summary>An action completed successfully.</summary>
    Success,

    /// <summary>A non-fatal warning or a cancelled action.</summary>
    Warning,

    /// <summary>An action failed.</summary>
    Error
}
