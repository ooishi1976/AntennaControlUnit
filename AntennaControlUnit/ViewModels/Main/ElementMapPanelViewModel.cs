using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using AntennaControlUnit.ViewModels.Main.Rev;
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
    [NotifyCanExecuteChangedFor(nameof(OpenRevGraphCommand))]
    public partial ElementMapItem? SelectedElement { get; set; }

    ///// <summary>
    ///// 表示するport(0=A、1=B)
    ///// </summary>
    //[ObservableProperty]
    //[NotifyCanExecuteChangedFor(nameof(OpenRevGraphCommand))]
    //public partial int SelectedPortIndex { get; set; } = 0;

    /// <summary>
    /// 素子のポートタイプリスト
    /// </summary>
    public Dictionary<ElementPortTypes, string> ElementPortTypeItems { get; set; } = new ()
    {
        { ElementPortTypes.PortA, ElementPortTypes.PortA.Name() },
        { ElementPortTypes.PortB, ElementPortTypes.PortB.Name() },
    };

    /// <summary>
    /// 表示するport(0=A、1=B)
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OpenRevGraphCommand))]
    public partial ElementPortTypes DisplayPortType { get; set; } = ElementPortTypes.PortA;

    partial void OnDisplayPortTypeChanged(ElementPortTypes value)
    {
        LoadValues(value == ElementPortTypes.PortA ? 0 : 1);
        ShowSelectionOnRevGraph();
    }

    /// <summary>
    /// REVのグラフと連動するか(REV試験のメニューのときだけ)
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRevGraphButtonVisible))]
    public partial bool IsRevGraphVisible { get; set; } = false;

    /// <summary>
    /// 「グラフを見る」を出すか。グラフを並べているときは、選ぶだけで切り替わるので出さない
    /// </summary>
    public bool IsRevGraphButtonVisible =>
        IsRevGraphVisible && 
        revTestPanelViewModel.RevTestViewType == RevTestViewTypes.Map;

    /// <summary>
    /// グラフに合わせて、素子の選択を変えている途中か
    /// </summary>
    private bool isSyncing = false;

    private readonly RevTestPanelViewModel revTestPanelViewModel;

    /// <summary>
    /// 表示しているportの名前
    /// </summary>
    private string SelectedPortName => DisplayPortType == ElementPortTypes.PortA ? "A" : "B";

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
    public ElementMapPanelViewModel(RevTestPanelViewModel revTestPanelViewModel)
    {
        this.revTestPanelViewModel = revTestPanelViewModel;
        revTestPanelViewModel.PropertyChanged += OnRevTestPropertyChanged;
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
        LoadValues(DisplayPortType == ElementPortTypes.PortA ? 0 : 1);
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

    partial void OnSelectedElementChanged(ElementMapItem? value)
    {
        ShowSelectionOnRevGraph();
    }

    partial void OnIsRevGraphVisibleChanged(bool value)
    {
        // ほかの試験で選び直した素子を、REVに戻ったときのグラフに反映する
        if (!revTestPanelViewModel.IsFollowing)
        {
            ShowSelectionOnRevGraph();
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
    /// グラフを並べて表示しているときは、選んだ素子とportをグラフに出す
    /// </summary>
    private void ShowSelectionOnRevGraph()
    {
        if (IsRevGraphVisible
            && !isSyncing
            && revTestPanelViewModel.RevTestViewType == RevTestViewTypes.MapAndGraph
            && SelectedElement is not null)
        {
            revTestPanelViewModel.SelectPort(SelectedElement.Number, SelectedPortName);
        }
    }

    /// <summary>
    /// グラフの「前のport」「次のport」に合わせて、素子の選択を移す
    /// </summary>
    private void SelectDisplayedPort()
    {
        if (IsRevGraphVisible
            && !revTestPanelViewModel.IsFollowing
            && revTestPanelViewModel.Measurement is RevMeasurement measurement)
        {
            isSyncing = true;
            //SelectedPortIndex = measurement.PortName == "A" ? 0 : 1;
            DisplayPortType = measurement.PortName == "A" ? ElementPortTypes.PortA : ElementPortTypes.PortB;
            SelectedElement = Elements[measurement.ElementNumber - 1];
            isSyncing = false;
        }
    }

    private bool CanOpenRevGraph()
    {
        return SelectedElement is not null
            && revTestPanelViewModel.FindMeasurement(SelectedElement.Number, SelectedPortName) is not null;
    }

    /// <summary>
    /// 選んでいる素子とportのREVの結果を、グラフで開く
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanOpenRevGraph))]
    private void OpenRevGraph()
    {
        if (SelectedElement is not null)
        {
            revTestPanelViewModel.OpenMeasurement(SelectedElement.Number, SelectedPortName);
        }
    }

    private void OnRevTestPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(RevTestPanelViewModel.CompletedCount):
                // 測定が進むと、開ける素子が増える
                OpenRevGraphCommand.NotifyCanExecuteChanged();
                break;
            case nameof(RevTestPanelViewModel.Measurement):
                SelectDisplayedPort();
                break;
            case nameof(RevTestPanelViewModel.RevTestViewType):
                OnPropertyChanged(nameof(IsRevGraphButtonVisible));
                // 測定を追いかけているときは、グラフを選択で上書きしない
                if (!revTestPanelViewModel.IsFollowing)
                {
                    ShowSelectionOnRevGraph();
                }
                break;
        }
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
