using System;
using System.Collections.Generic;
using System.Linq;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 素子マップのViewModel
/// </summary>
public partial class ElementMapPanelViewModel : ObservableObject
{
    // モック用の並び。本実装では .ini の素子座標から作る
    private const int Columns = 28;
    private const int RowCount = 26;

    /// <summary>
    /// タイルの幅(拡大率100%のとき)
    /// </summary>
    public double TileWidth => 96;

    /// <summary>
    /// タイルの高さ(拡大率100%のとき)
    /// </summary>
    public double TileHeight => 76;

    /// <summary>
    /// マップ全体の幅
    /// </summary>
    public double MapWidth => Columns * TileWidth;

    /// <summary>
    /// マップ全体の高さ
    /// </summary>
    public double MapHeight => RowCount * TileHeight;

    /// <summary>
    /// 素子の一覧
    /// </summary>
    public IReadOnlyList<ElementMapItem> Elements { get; }

    /// <summary>
    /// 選んでいる素子
    /// </summary>
    [ObservableProperty]
    public partial ElementMapItem? SelectedElement { get; set; }

    /// <summary>
    /// 表示するport(0=A、1=B)
    /// </summary>
    [ObservableProperty]
    public partial int SelectedPortIndex { get; set; } = 0;

    /// <summary>
    /// 拡大率
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailLevel))]
    [NotifyPropertyChangedFor(nameof(ScaledWidth))]
    [NotifyPropertyChangedFor(nameof(ScaledHeight))]
    public partial double Zoom { get; set; } = 0.5;

    /// <summary>
    /// 拡大後のマップの幅(スクロール範囲)
    /// </summary>
    public double ScaledWidth => MapWidth * Zoom;

    /// <summary>
    /// 拡大後のマップの高さ(スクロール範囲)
    /// </summary>
    public double ScaledHeight => MapHeight * Zoom;

    /// <summary>
    /// タイルに出す内容の段階
    /// </summary>
    public ElementMapDetailLevels DetailLevel => Zoom switch
    {
        < 0.7 => ElementMapDetailLevels.Color,
        < 1.1 => ElementMapDetailLevels.Number,
        _ => ElementMapDetailLevels.Detail,
    };

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public ElementMapPanelViewModel()
    {
        Elements = Enumerable.Range(0, Columns * RowCount)
            .Select(i => new ElementMapItem
            {
                Number = i + 1,
                GridX = i % Columns + 1,
                GridY = i / Columns + 1,
                Left = i % Columns * TileWidth,
                Top = i / Columns * TileHeight,
                Width = TileWidth,
                Height = TileHeight,
            })
            .ToList();
        LoadValues(SelectedPortIndex);
    }

    partial void OnZoomChanged(double value)
    {
        // 段階が変わった素子だけ、表示の中身が作り直される(同じ値の設定は通知されない)
        var level = DetailLevel;
        foreach (var element in Elements)
        {
            element.DetailLevel = level;
        }
    }

    partial void OnSelectedPortIndexChanged(int value)
    {
        LoadValues(value);
    }

    /// <summary>
    /// 素子の値を読み込む。モックのため仮の値を作る。
    /// </summary>
    private void LoadValues(int portIndex)
    {
        var random = new Random(portIndex + 1);
        foreach (var element in Elements)
        {
            // 位相は11.25°刻みの32状態。座標に沿って変わるようにして、少しばらつかせる
            var step = (element.GridX + element.GridY + portIndex * 8 + random.Next(0, 3)) % 32;
            element.SetPhase = step * 11.25;
            element.InitialPhase = random.Next(0, 32) * 11.25;
            element.RevPhase = random.Next(0, 32) * 11.25;
            element.Gain = random.Next(-6, 1) * 0.5;
        }
    }
}
