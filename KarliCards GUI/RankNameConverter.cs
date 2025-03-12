using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CardLib;

namespace KarliCards_GUI;

[ValueConversion(typeof(Rank), typeof(string))]
public class RankNameConverter: IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        var r = value as Rank?;
        return r switch {
            null => null,
            >= Rank.Deuce and <= Rank.Ten => ((int) r).ToString(),
            _ => r.ToString()
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
        return DependencyProperty.UnsetValue;
    }
}
