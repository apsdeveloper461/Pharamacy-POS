using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PharmaCare.Helpers.Converters;

/// <summary>
/// Converts string values to visibility.
/// String is visible if it's not null and not empty.
/// </summary>
public class StringNullOrEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string str)
        {
            return string.IsNullOrEmpty(str) ? Visibility.Collapsed : Visibility.Visible;
        }
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
