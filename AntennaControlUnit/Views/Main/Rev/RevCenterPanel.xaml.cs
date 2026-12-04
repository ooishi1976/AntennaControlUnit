using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using AntennaControlUnit.Enums;
using AntennaControlUnit.ViewModels.Main;
using AntennaControlUnit.ViewModels.Main.Rev;

namespace AntennaControlUnit.Views.Main.Rev;

/// <summary>
/// RevCenterPanel.xaml の相互作用ロジック
/// </summary>
public partial class RevCenterPanel : UserControl
{
    /// <summary>
    /// 仕切りの幅
    /// </summary>
    private const double SplitterWidth = 5;

    /// <summary>
    /// 残りの幅いっぱい
    /// </summary>
    private static readonly GridLength FillWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// 表示しない列の幅
    /// </summary>
    private static readonly GridLength HiddenWidth = new(0);

    /// <summary>
    /// 並べて表示するときの、素子マップの幅
    /// </summary>
    private GridLength splitMapWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// 並べて表示するときの、グラフの幅
    /// </summary>
    private GridLength splitGraphWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// いま並べて表示しているか
    /// </summary>
    private bool isSplit = false;

    public RevCenterPanel()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is RevTestPanelViewModel oldModel)
        {
            oldModel.PropertyChanged -= OnModelPropertyChanged;
        }
        if (e.NewValue is RevTestPanelViewModel newModel)
        {
            newModel.PropertyChanged += OnModelPropertyChanged;
            ApplyView(newModel.RevTestViewType);
        }
    }

    private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is RevTestPanelViewModel model && e.PropertyName == nameof(RevTestPanelViewModel.RevTestViewType))
        {
            ApplyView(model.RevTestViewType);
        }
    }

    /// <summary>
    /// 表示の切り替えに合わせて、素子マップとグラフの幅を決める
    /// </summary>
    private void ApplyView(RevTestViewTypes viewType)
    {
        // 仕切りで変えた幅は、次に並べるときまで覚えておく
        if (isSplit)
        {
            splitMapWidth = MapColumn.Width;
            splitGraphWidth = GraphColumn.Width;
        }
        isSplit = (viewType == RevTestViewTypes.MapAndGraph);

        switch (viewType)
        {
            case RevTestViewTypes.Map:
                ShowMapOnly();
                break;
            case RevTestViewTypes.Graph:
                ShowGraphOnly();
                break;
            default:
                ShowSideBySide();
                break;
        }
    }

    /// <summary>
    /// 素子マップだけを表示する
    /// </summary>
    private void ShowMapOnly()
    {
        MapColumn.Width = FillWidth;
        SplitterColumn.Width = HiddenWidth;
        GraphColumn.Width = HiddenWidth;

        MapHost.Visibility = Visibility.Visible;
        Splitter.Visibility = Visibility.Collapsed;
        Graph.Visibility = Visibility.Collapsed;
    }

    /// <summary>
    /// グラフだけを表示する
    /// </summary>
    private void ShowGraphOnly()
    {
        MapColumn.Width = HiddenWidth;
        SplitterColumn.Width = HiddenWidth;
        GraphColumn.Width = FillWidth;

        MapHost.Visibility = Visibility.Collapsed;
        Splitter.Visibility = Visibility.Collapsed;
        Graph.Visibility = Visibility.Visible;
    }

    /// <summary>
    /// 素子マップとグラフを左右に並べて表示する
    /// </summary>
    private void ShowSideBySide()
    {
        MapColumn.Width = splitMapWidth;
        SplitterColumn.Width = new GridLength(SplitterWidth);
        GraphColumn.Width = splitGraphWidth;

        MapHost.Visibility = Visibility.Visible;
        Splitter.Visibility = Visibility.Visible;
        Graph.Visibility = Visibility.Visible;
    }
}
