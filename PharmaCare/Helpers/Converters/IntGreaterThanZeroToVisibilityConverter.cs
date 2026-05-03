using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PharmaCare.Helpers.Converters;

/// <summary>
/// Converts integer to visibility.
/// If value > 0, returns Visible, otherwise Collapsed
/// </summary>
public class IntGreaterThanZeroToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int i)
            return i > 0 ? Visibility.Visible : Visibility.Collapsed;
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
