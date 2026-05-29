using System.Globalization;
using System.Windows.Data;

namespace MotionPoint.Converters;

public class TimeSpanToStringConverter: IValueConverter {
    public object? Convert(object? value,Type targetType,object? parameter,CultureInfo culture) {
        TimeSpan val = (TimeSpan)value!;
        string tRaw = val.ToString("g");
        string[] ts = tRaw.Split('.');
        try {
            ts[1] = ts[1][..3];
        }
        catch {
            //neutralized
        }
        return string.Join(".",ts);
    }
    public object? ConvertBack(object? value,Type targetType,object? parameter,CultureInfo culture) {
        string val = (string)value!;
        try {
            return TimeSpan.Parse(val);
        }
        catch (Exception e) {
            Console.WriteLine(e);
            return TimeSpan.Zero;
        }
    }
}