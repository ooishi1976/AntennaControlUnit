using System;
using System.Collections.Generic;
using System.Linq;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 素子マップのViewModel
/// </summary>
public partial class ElementMapPanelViewModel : ObservableObject
{
    // モック用の並び。本実装では .ini の素子座標から作る
    /// <summary>
    /// 列要素数
    /// </summary>
    private const int Columns = 28;

    /// <summary>
    /// 行要素数
    /// </summary>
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
    /// 素子のポートタイプリスト
    /// </summary>
    public Dictionary<ElementPortTypes, string> ElementPortTypeItems { get; set; } = new ()
    {
        { ElementPortTypes.PortA, ElementPortTypes.PortA.Name() },
        { ElementPortTypes.PortB, ElementPortTypes.PortB.Name() },
    };

    /// <summary>
    /// 表示するport
    /// </summary>
    [ObservableProperty]
    public partial ElementPortTypes DisplayPortType { get; set; } = ElementPortTypes.PortA;

    partial void OnDisplayPortTypeChanged(ElementPortTypes value)
    {
        LoadValues(value);
    }

    /// <summary>
    /// 「グラフを見る」ボタンと、ダブルクリックの動作。素子マップを使う画面が入れる
    /// </summary>
    [ObservableProperty]
    public partial IRelayCommand? OpenCommand { get; set; }

    /// <summary>
    /// 「グラフを見る」ボタンを出すか。素子マップを使う画面が決める
    /// </summary>
    [ObservableProperty]
    public partial bool IsOpenButtonVisible { get; set; } = false;

    /// <summary>
    /// クリックで対象を選ぶ状態か。そうでないときは、クリックは素子の内容を見るだけ
    /// </summary>
    [ObservableProperty]
    public partial bool IsTargetSelecting { get; set; } = false;

    /// <summary>
    /// 対象を変えられるか。試験の実行中は変えられない
    /// </summary>
    [ObservableProperty]
    public partial bool CanSelectTarget { get; set; } = true;

    /// <summary>
    /// 素子を対象に入れる、または外す。素子マップを使う画面が入れる
    /// </summary>
    [ObservableProperty]
    public partial IRelayCommand? ToggleTargetCommand { get; set; }

    /// <summary>
    /// 選ぶ状態のときに、素子を対象に入れる、または外す
    /// </summary>
    /// <param name="element">クリックした素子</param>
    public void ToggleTarget(ElementMapItem element)
    {
        if (IsTargetSelecting && CanSelectTarget)
        {
            ToggleTargetCommand?.Execute(element);
        }
    }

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
        LoadValues(DisplayPortType);
    }

    /// <summary>
    /// 全体表示にしているか。全体表示の間は、表示の大きさが変わるたびに合わせ直す
    /// </summary>
    public bool IsFitMode { get; private set; } = true;

    /// <summary>
    /// 全体表示の拡大率にする
    /// </summary>
    /// <param name="zoom">マップ全体が収まる拡大率</param>
    public void FitZoom(double zoom)
    {
        Zoom = zoom;
        IsFitMode = true;
    }

    partial void OnZoomChanged(double value)
    {
        // スライダーなどで変えたら、全体表示をやめる
        IsFitMode = false;

        // 段階が変わった素子だけ、表示の中身が作り直される(同じ値の設定は通知されない)
        var level = DetailLevel;
        foreach (var element in Elements)
        {
            element.DetailLevel = level;
        }
    }

    /// <summary>
    /// 選んでいる素子を、上下左右の隣に移す
    /// </summary>
    public void MoveSelection(int dx, int dy)
    {
        if (SelectedElement is ElementMapItem current)
        {
            SelectedElement = Elements.FirstOrDefault(x => x.GridX == current.GridX + dx && x.GridY == current.GridY + dy)
                ?? current;
        }
    }

    /// <summary>
    /// 素子の値を読み込む。モックのため仮の値を作る。
    /// </summary>
    private void LoadValues(ElementPortTypes portType)
    {
        // 仮の値は、port Aとport Bで違う並びにする
        var portIndex = portType == ElementPortTypes.PortA ? 0 : 1;
        var random = new Random(portIndex + 1);
        foreach (var element in Elements)
        {
            // 位相は11.25°刻みの32状態。座標に沿って変わるようにして、少しばらつかせる
            var step = (element.GridX + element.GridY + portIndex * 8 + random.Next(0, 3)) % 32;
            element.SetPhase = step * 11.25;
            element.InitialPhase = random.Next(0, 32) * 11.25;
            element.RevPhase = random.Next(0, 32) * 11.25;
            element.Gain = random.Next(-6, 1) * 0.5;
            // タイルの色は、指定がなければ設定値の位相
            element.ColorPhase = element.SetPhase;
            element.ShowSettingText();
        }
    }
}
