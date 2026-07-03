using StudentSiteBuilder.App.ViewModels;
using Application = System.Windows.Application;
using ResourceDictionary = System.Windows.ResourceDictionary;

namespace StudentSiteBuilder.App.Services;

/// <summary>
/// Applies the app's own UI colour theme at runtime by swapping the merged theme
/// <see cref="ResourceDictionary"/> on <see cref="Application.Current"/>. The controls reference the
/// theme brushes with DynamicResource, so switching updates the UI without a restart.
/// </summary>
public static class ThemeManager
{
    // A key present in every theme dictionary, used to find and replace the active theme.
    private const string ThemeMarkerKey = "AppBackground";

    /// <summary>The currently applied app theme.</summary>
    public static AppTheme Current { get; private set; } = AppTheme.Light;

    /// <summary>
    /// Applies the given theme, removing any previously applied theme dictionary. Safe to call at
    /// startup and when the user switches themes.
    /// </summary>
    public static void Apply(AppTheme theme)
    {
        Application? app = Application.Current;
        if (app is null)
        {
            return;
        }

        ResourceDictionary newTheme = new()
        {
            Source = new Uri($"Themes/{theme}Theme.xaml", UriKind.Relative)
        };

        ResourceDictionary? existing = app.Resources.MergedDictionaries
            .FirstOrDefault(dictionary => dictionary.Contains(ThemeMarkerKey));

        if (existing is not null)
        {
            app.Resources.MergedDictionaries.Remove(existing);
        }

        app.Resources.MergedDictionaries.Add(newTheme);
        Current = theme;
    }
}
