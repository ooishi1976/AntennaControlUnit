using System;
using System.Globalization;
using System.Windows.Data;

namespace AntennaControlUnit.Converters;

/// <summary>
/// 有効フラグに応じて、値を書式化した文字列か無効時の文字列を返す<br/>
/// MultiBindingで [0]=表示する値、[1]=有効フラグ(bool) の順にバインドする<br/>
/// ConverterParameterに書式(例: "{}{0:F3}℃")を指定する。省略時は値をそのまま文字列にする
/// </summary>
public sealed class EnabledValueConverter : IMultiValueConverter
{
    /// <summary>
    /// 無効の場合に表示する文字列
    /// </summary>
    public string DisabledText { get; set; } = "-";

    /// <inheritdoc/>
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        // 値と有効フラグが揃っていない場合(バインド未解決のUnsetValueを含む)は無効扱いにする
        if (values is not [var value, bool enabled] || !enabled || value is null)
        {
            return DisabledText;
        }

        if (parameter is string format && !string.IsNullOrEmpty(format))
        {
            return string.Format(culture, format, value);
        }
        return System.Convert.ToString(value, culture) ?? DisabledText;
    }

    /// <inheritdoc/>
    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
