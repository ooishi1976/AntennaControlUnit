using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using AntennaControlUnit.Models;
using AntennaControlUnit.ViewModels.Main;

namespace AntennaControlUnit.Views.Main;

/// <summary>
/// ElementMapPanel.xaml の相互作用ロジック
/// </summary>
public partial class ElementMapPanel : UserControl
{
    public static readonly DependencyProperty LegendProperty =
        DependencyProperty.Register(nameof(Legend), typeof(FrameworkElement), typeof(ElementMapPanel));

    /// <summary>
    /// マップの右隣に置く凡例。何を出すかは、素子マップを使う画面が決める
    /// </summary>
    public FrameworkElement? Legend
    {
        get => (FrameworkElement?)GetValue(LegendProperty);
        set => SetValue(LegendProperty, value);
    }

    public ElementMapPanel()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        FitIfFitMode();
    }

    private void OnFitClick(object sender, RoutedEventArgs e)
    {
        FitToView();
    }

    private void OnMapDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ElementMapPanelViewModel { OpenCommand: { } command } && command.CanExecute(null))
        {
            command.Execute(null);
        }
    }

    /// <summary>
    /// 対象を選ぶ状態のときは、クリックした素子を対象に入れる、または外す。
    /// 選んでいる素子をもう一度クリックしても効くように、選択の変化ではなくクリックを見る
    /// </summary>
    private void OnMapClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is ElementMapPanelViewModel viewModel
            && sender is ListBox map
            && ItemsControl.ContainerFromElement(map, (DependencyObject)e.OriginalSource) is ListBoxItem { DataContext: ElementMapItem element })
        {
            viewModel.ToggleTarget(element);
        }
    }

    private void OnMapSizeChanged(object sender, SizeChangedEventArgs e)
    {
        FitIfFitMode();
    }

    /// <summary>
    /// 全体表示にしているときは、いまの大きさに合わせ直す
    /// </summary>
    private void FitIfFitMode()
    {
        if (DataContext is ElementMapPanelViewModel viewModel && viewModel.IsFitMode)
        {
            // 大きさが決まってから行う。レイアウトの途中で拡大率を変えないためでもある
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
        // 対象を選ぶ状態では、スペースキーでもクリックと同じ操作をする
        if (e.Key == Key.Space && DataContext is ElementMapPanelViewModel { IsTargetSelecting: true, SelectedElement: { } selected } selecting)
        {
            selecting.ToggleTarget(selected);
            e.Handled = true;
        }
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
            viewModel.FitZoom(Math.Clamp(zoom, 0.2, 3.0));
        }
    }
}
