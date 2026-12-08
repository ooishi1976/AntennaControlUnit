using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AntennaControlUnit.Converters;

/// <summary>
/// 位相[deg]を色に変える。位相は360°で一周するため、色相も一周させる。
/// 上に黒い文字を重ねるので、明るい色にする。
/// </summary>
public class PhaseToBrushConverter : IValueConverter
{
    /// <summary>
    /// 値がない素子の色
    /// </summary>
    private static readonly Color NoDataColor = Color.FromRgb(0xB4, 0xB2, 0xA9);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var color = value is double phase
            ? FromHsl((phase % 360.0 + 360.0) % 360.0, 0.65, 0.76)
            : NoDataColor;
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;

    private static Color FromHsl(double hue, double saturation, double lightness)
    {
        var a = saturation * Math.Min(lightness, 1.0 - lightness);
        byte Channel(double n)
        {
            var k = (n + hue / 30.0) % 12.0;
            var c = lightness - a * Math.Max(-1.0, Math.Min(Math.Min(k - 3.0, 9.0 - k), 1.0));
            return (byte)Math.Round(c * 255.0);
        }
        return Color.FromRgb(Channel(0), Channel(8), Channel(4));
    }
}
