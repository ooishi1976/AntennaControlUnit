using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using AntennaControlUnit.ViewModels.Main;

namespace AntennaControlUnit.Views.Main;

/// <summary>
/// ElementMapPanel.xaml の相互作用ロジック
/// </summary>
public partial class ElementMapPanel : UserControl
{
    /// <summary>
    /// 最初の表示で全体表示にしたか
    /// </summary>
    private bool _isFitted = false;

    /// <summary>
    /// 全体表示にしたときの拡大率。この拡大率のままなら、表示の大きさが変わったら全体表示にし直す
    /// </summary>
    private double _fitZoom = double.NaN;

    public ElementMapPanel()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (!_isFitted)
        {
            // 大きさが決まってから全体表示にする
            Dispatcher.BeginInvoke(FitToView, DispatcherPriority.Loaded);
            _isFitted = true;
        }
    }

    private void OnFitClick(object sender, RoutedEventArgs e)
    {
        FitToView();
    }

    private void OnMapDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ElementMapPanelViewModel viewModel && viewModel.OpenRevGraphCommand.CanExecute(null))
        {
            viewModel.OpenRevGraphCommand.Execute(null);
        }
    }

    private void OnMapSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (DataContext is ElementMapPanelViewModel viewModel && viewModel.Zoom == _fitZoom)
        {
            // レイアウトの途中で拡大率を変えないよう、後で行う
            Dispatcher.BeginInvoke(FitToView, DispatcherPriority.Loaded);
        }
    }

    private void OnMapKeyDown(object sender, KeyEventArgs e)
    {
        var (dx, dy) = e.Key switch
        {
            Key.Left => (-1, 0),
            Key.Right => (1, 0),
            Key.Up => (0, -1),
            Key.Down => (0, 1),
            _ => (0, 0),
        };
        if (DataContext is ElementMapPanelViewModel viewModel && (dx, dy) != (0, 0) && sender is ListBox map)
        {
            viewModel.MoveSelection(dx, dy);
            if (map.ItemContainerGenerator.ContainerFromItem(viewModel.SelectedElement) is ListBoxItem item)
            {
                item.Focus();
                item.BringIntoView();
            }
            // 標準の矢印キーの動き(並び順の移動とスクロール)は使わない
            e.Handled = true;
        }
    }

    private void OnMapMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && DataContext is ElementMapPanelViewModel viewModel)
        {
            var factor = 0 < e.Delta ? 1.15 : 1.0 / 1.15;
            viewModel.Zoom = Math.Clamp(viewModel.Zoom * factor, 0.2, 3.0);
            e.Handled = true;
        }
    }

    /// <summary>
    /// マップ全体が収まる拡大率にする
    /// </summary>
    private void FitToView()
    {
        if (DataContext is ElementMapPanelViewModel viewModel && 0 < MapScroll.ActualWidth && 0 < MapScroll.ActualHeight)
        {
            var zoom = Math.Min(MapScroll.ActualWidth / viewModel.MapWidth, MapScroll.ActualHeight / viewModel.MapHeight);
            viewModel.Zoom = Math.Clamp(zoom, 0.2, 3.0);
            _fitZoom = viewModel.Zoom;
        }
    }
}
