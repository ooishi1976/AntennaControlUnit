using System;
using System.Globalization;
using System.Windows.Data;
using AntennaControlUnit.Models;

namespace AntennaControlUnit.Converters;

/// <summary>
/// バインドした値が、ConverterParameterと等しいかをboolで返す<br/>
/// 状態(enum)に応じてランプを点灯させる時に使う
/// </summary>
public sealed class RfIfTemperatureStringConverter : IValueConverter
{
    /// <summary>
    /// 無効の場合の値
    /// </summary>
    private const string DISABLE_VALUE_STR = "-";

    /// <inheritdoc/>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var result = DISABLE_VALUE_STR;
        if (value is RfIcStatus status && status.Enabled)
        {
            if (parameter is string format)
            {
                result = string.Format(format, status.Temperature);
            }
            else
            {
                result = status.ToString() ?? DISABLE_VALUE_STR;
            }
        }
        return result;
    }

    /// <inheritdoc/>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
