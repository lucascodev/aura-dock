using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AuraDock.Desktop.Features.Preferences.Typography;

internal sealed class FontNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => new FontFamily((string)value);

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}
