using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using AntennaControlUnit.ViewModels.Main;

namespace AntennaControlUnit.Views.Main;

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
    /// 並べて表示するときの、素子マップの幅
    /// </summary>
    private GridLength _splitMapWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// 並べて表示するときの、グラフの幅
    /// </summary>
    private GridLength _splitGraphWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// いま並べて表示しているか
    /// </summary>
    private bool _isSplit = false;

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
            ApplyView(newModel.CenterViewIndex);
        }
    }

    private void OnModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is RevTestPanelViewModel model && e.PropertyName == nameof(RevTestPanelViewModel.CenterViewIndex))
        {
            ApplyView(model.CenterViewIndex);
        }
    }

    /// <summary>
    /// 表示の切り替えに合わせて、素子マップとグラフの幅を決める
    /// </summary>
    private void ApplyView(int viewIndex)
    {
        // 仕切りで変えた幅は、次に並べるときまで覚えておく
        if (_isSplit)
        {
            _splitMapWidth = MapColumn.Width;
            _splitGraphWidth = GraphColumn.Width;
        }
        _isSplit = viewIndex == RevTestPanelViewModel.SplitViewIndex;
        var showMap = viewIndex != RevTestPanelViewModel.GraphViewIndex;
        var showGraph = viewIndex != RevTestPanelViewModel.MapViewIndex;

        MapColumn.Width = !showMap ? new GridLength(0) : _isSplit ? _splitMapWidth : new GridLength(1, GridUnitType.Star);
        GraphColumn.Width = !showGraph ? new GridLength(0) : _isSplit ? _splitGraphWidth : new GridLength(1, GridUnitType.Star);
        SplitterColumn.Width = new GridLength(_isSplit ? SplitterWidth : 0);
        MapHost.Visibility = showMap ? Visibility.Visible : Visibility.Collapsed;
        Splitter.Visibility = _isSplit ? Visibility.Visible : Visibility.Collapsed;
        Graph.Visibility = showGraph ? Visibility.Visible : Visibility.Collapsed;
    }
}
