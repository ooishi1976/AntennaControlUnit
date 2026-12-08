using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AntennaControlUnit.Converters;

namespace AntennaControlUnit.Controls;

/// <summary>
/// 位相の色の凡例
/// </summary>
public partial class PhaseLegend : UserControl
{
    public PhaseLegend()
    {
        InitializeComponent();

        // タイルと同じ変換で色を作り、凡例とタイルの色が食い違わないようにする
        var converter = new PhaseToBrushConverter();
        SolidColorBrush ToBrush(object? phase)
            => (SolidColorBrush)converter.Convert(phase!, typeof(Brush), null!, CultureInfo.CurrentCulture);

        // 下から上に向かって、0°から360°の色にする
        var gradient = new LinearGradientBrush { StartPoint = new Point(0, 1), EndPoint = new Point(0, 0) };
        for (var phase = 0; phase <= 360; phase += 30)
        {
            gradient.GradientStops.Add(new GradientStop(ToBrush((double)phase).Color, phase / 360.0));
        }

        PhaseBar.Fill = gradient;
        NoDataMark.Fill = ToBrush(null);
    }
}
