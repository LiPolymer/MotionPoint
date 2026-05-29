using System.Globalization;
using System.Windows.Data;

namespace MotionPoint.Converters;

public class PlayStatusBoolToStringConverter: IValueConverter {
    public object? Convert(object? value,Type targetType,object? parameter,CultureInfo culture) {
        bool val = (bool)value!;
        return val ? "| |" : "▶";
    }
    public object? ConvertBack(object? value,Type targetType,object? parameter,CultureInfo culture) {
        throw new NotSupportedException();
    }
}