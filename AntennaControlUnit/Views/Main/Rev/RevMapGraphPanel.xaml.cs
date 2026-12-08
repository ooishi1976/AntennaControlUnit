using System.Windows;
using System.Windows.Controls;

namespace AntennaControlUnit.Views.Main.Rev;

/// <summary>
/// RevMapGraphPanel.xaml の相互作用ロジック
/// </summary>
public partial class RevMapGraphPanel : UserControl
{
    /// <summary>
    /// 素子マップの下に出す凡例。使う側のXAMLから渡す。渡さなければ何も出ない
    /// </summary>
    public static readonly DependencyProperty MapLegendProperty =
        DependencyProperty.Register(nameof(MapLegend), typeof(FrameworkElement), typeof(RevMapGraphPanel));

    public FrameworkElement? MapLegend
    {
        get => (FrameworkElement?)GetValue(MapLegendProperty);
        set => SetValue(MapLegendProperty, value);
    }

    public RevMapGraphPanel()
    {
        InitializeComponent();
    }
}
