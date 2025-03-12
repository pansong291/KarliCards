using System.Globalization;
using System.Windows.Data;

namespace KarliCards_GUI;

[ValueConversion(typeof(bool), typeof(bool))]
public class InverseBoolConverter: IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        var b = value as bool?;
        return b == null ? b : !b;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
        var b = value as bool?;
        return b == null ? b : !b;
    }
}
