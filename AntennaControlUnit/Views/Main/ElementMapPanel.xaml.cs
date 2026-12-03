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
        }
    }
}
