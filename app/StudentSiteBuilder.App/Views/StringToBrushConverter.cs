using System.Globalization;
using System.Windows.Data;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using BrushConverter = System.Windows.Media.BrushConverter;

namespace StudentSiteBuilder.App.Views;

/// <summary>
/// Converts a hex colour string (for example "#3157D5") into a <see cref="SolidColorBrush"/> so a
/// text element's Foreground can be bound to a colour value computed in the view model.
/// </summary>
public class StringToBrushConverter : IValueConverter
{
    private static readonly BrushConverter BrushConverter = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string hex && !string.IsNullOrWhiteSpace(hex))
        {
            try
            {
                if (BrushConverter.ConvertFromString(hex) is Brush brush)
                {
                    return brush;
                }
            }
            catch (FormatException)
            {
                // Fall through to the default brush below.
            }
        }

        return Brushes.Black;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
