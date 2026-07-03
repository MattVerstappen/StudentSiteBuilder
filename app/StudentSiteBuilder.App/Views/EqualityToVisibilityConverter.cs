using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace StudentSiteBuilder.App.Views;

/// <summary>
/// Returns <see cref="Visibility.Visible"/> when the bound value equals the converter parameter
/// (compared as strings), otherwise <see cref="Visibility.Collapsed"/>. Used to show only the
/// active step panel in the Quick Start wizard.
/// </summary>
public class EqualityToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string current = value?.ToString() ?? "";
        string expected = parameter?.ToString() ?? "";
        return string.Equals(current, expected, StringComparison.OrdinalIgnoreCase)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
