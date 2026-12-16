using System.ComponentModel;
using System.Windows;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REVの結果を素子マップとグラフで見る画面の、共通のViewModel。
/// REV試験(測定中の結果)と、REV結果読込(保存した結果)で使う。結果はそれぞれが別に持つ。
/// </summary>
public abstract partial class RevViewViewModelBase : AbstractValidatableViewModel
{
    // モック用の数。本実装では .ini などから読む
    protected const int ElementCount = 728;

    private const string NoPortText = "素子 ─";

    /// <summary>
    /// portの数(素子ごとにport AとB)
    /// </summary>
    public int PortCount => ElementCount * 2;

    /// <summary>
    /// 位相状態の数(5bitの移相器)
    /// </summary>
    public int PhaseStateCount => 32;

    /// <summary>
    /// 中央のパネルに出す素子マップのモデル。画面ごとに自分のものを持つ
    /// </summary>
    public ElementMapPanelViewModel ElementMap { get; } = new();

    /// <summary>
    /// コンストラクタ
    /// </summary>
    protected RevViewViewModelBase()
    {
        // 素子マップは自分のものなので、作ったときにつないだままにする
        ElementMap.PropertyChanged += OnElementMapPropertyChanged;
        ElementMap.OpenCommand = OpenGraphCommand;
        UpdateOpenButton();
    }

    /// <summary>
    /// グラフに出す測定結果
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ShowPreviousCommand))]
    [NotifyCanExecuteChangedFor(nameof(ShowNextCommand))]
    public partial RevMeasurement? Measurement { get; protected set; }

    /// <summary>
    /// グラフに出しているport
    /// </summary>
    [ObservableProperty]
    public partial string DisplayPortText { get; protected set; } = NoPortText;

    /// <summary>
    /// グラフ
    /// </summary>
    public RevPlotModel PlotModel { get; } = new();

    partial void OnMeasurementChanged(RevMeasurement? value)
    {
        PlotModel.Draw(value);
        DisplayPortText = value is null ? NoPortText : ToPortText(value.ElementNumber, value.PortType);
        // 別のファイルを読み込んだときも、開ける素子が変わる
        OpenGraphCommand.NotifyCanExecuteChanged();
        SelectDisplayedPort();
    }

    protected static string ToPortText(int elementNumber, ElementPortTypes portType) => $"素子 #{elementNumber:000}  {portType.Name()}";

    /// <summary>
    /// 測り終えたportに合わせて、グラフを切り替えていくか。過去の結果を開いている間はfalse
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FollowLatestCommand))]
    public partial bool IsFollowing { get; protected set; } = true;

    /// <summary>
    /// 「最新の結果」を出すか。結果が増えていく画面だけで出す
    /// </summary>
    public virtual bool IsFollowLatestVisible => false;

    /// <summary>
    /// 結果(測定した順)
    /// </summary>
    protected readonly List<RevMeasurement> results = [];

    /// <summary>
    /// 中央に素子マップとグラフを出すか。出すデータがないうちは、何も出さない
    /// </summary>
    public abstract bool IsContentVisible { get; }

    /// <summary>
    /// REV表示タイプリスト
    /// </summary>
    public Dictionary<RevTestViewTypes, string> RevTestViewTypeItems { get; private set; } = new ()
    {
        { RevTestViewTypes.Map, RevTestViewTypes.Map.Name() },
        { RevTestViewTypes.Graph, RevTestViewTypes.Graph.Name() },
        { RevTestViewTypes.MapAndGraph, RevTestViewTypes.MapAndGraph.Name() },
    };

    /// <summary>
    /// REV表示タイプ
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsMapVisible))]
    [NotifyPropertyChangedFor(nameof(IsGraphVisible))]
    [NotifyPropertyChangedFor(nameof(IsSplit))]
    [NotifyPropertyChangedFor(nameof(MapColumnWidth))]
    [NotifyPropertyChangedFor(nameof(GraphColumnWidth))]
    public partial RevTestViewTypes RevTestViewType { get; set; } = RevTestViewTypes.Map;

    /// <summary>
    /// 素子マップを出すか
    /// </summary>
    public bool IsMapVisible => RevTestViewType != RevTestViewTypes.Graph;

    /// <summary>
    /// グラフを出すか
    /// </summary>
    public bool IsGraphVisible => RevTestViewType != RevTestViewTypes.Map;

    /// <summary>
    /// 素子マップとグラフを並べているか
    /// </summary>
    public bool IsSplit => RevTestViewType == RevTestViewTypes.MapAndGraph;

    /// <summary>
    /// 並べるときの素子マップの幅。仕切りで変えた幅を覚える
    /// </summary>
    private GridLength splitMapWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// 並べるときのグラフの幅。仕切りで変えた幅を覚える
    /// </summary>
    private GridLength splitGraphWidth = new(1, GridUnitType.Star);

    /// <summary>
    /// 素子マップの列の幅
    /// </summary>
    public GridLength MapColumnWidth
    {
        get => RevTestViewType switch
        {
            RevTestViewTypes.Map => new GridLength(1, GridUnitType.Star),
            RevTestViewTypes.Graph => new GridLength(0),
            _ => splitMapWidth,
        };
        set
        {
            if (IsSplit)
            {
                splitMapWidth = value;
            }
        }
    }

    /// <summary>
    /// グラフの列の幅
    /// </summary>
    public GridLength GraphColumnWidth
    {
        get => RevTestViewType switch
        {
            RevTestViewTypes.Map => new GridLength(0),
            RevTestViewTypes.Graph => new GridLength(1, GridUnitType.Star),
            _ => splitGraphWidth,
        };
        set
        {
            if (IsSplit)
            {
                splitGraphWidth = value;
            }
        }
    }

    partial void OnRevTestViewTypeChanged(RevTestViewTypes value)
    {
        UpdateOpenButton();
        // 測定を追いかけているときは、グラフを選択で上書きしない
        if (!IsFollowing)
        {
            ShowSelectionOnGraph();
        }
    }

    /// <summary>
    /// グラフに合わせて、素子の選択を変えている途中か
    /// </summary>
    private bool isSyncing = false;

    private void OnElementMapPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ElementMapPanelViewModel.SelectedElement)
            or nameof(ElementMapPanelViewModel.DisplayPortType))
        {
            OpenGraphCommand.NotifyCanExecuteChanged();
            ShowSelectionOnGraph();
        }
    }

    /// <summary>
    /// 「グラフを見る」は、素子マップだけを出しているときに出す。並べているときは、選ぶだけで切り替わる
    /// </summary>
    private void UpdateOpenButton()
    {
        ElementMap.IsOpenButtonVisible = (RevTestViewType == RevTestViewTypes.Map);
    }

    /// <summary>
    /// グラフを並べて表示しているときは、選んだ素子とportをグラフに出す
    /// </summary>
    private void ShowSelectionOnGraph()
    {
        if (RevTestViewType == RevTestViewTypes.MapAndGraph
            && !isSyncing
            && ElementMap.SelectedElement is ElementMapItem element)
        {
            SelectPort(element.Number, ElementMap.DisplayPortType);
        }
    }

    /// <summary>
    /// グラフの「前のport」「次のport」に合わせて、素子の選択を移す
    /// </summary>
    private void SelectDisplayedPort()
    {
        if (!IsFollowing && Measurement is RevMeasurement measurement)
        {
            isSyncing = true;
            ElementMap.DisplayPortType = measurement.PortType;
            ElementMap.SelectedElement = ElementMap.Elements[measurement.ElementNumber - 1];
            isSyncing = false;
        }
    }

    /// <summary>
    /// 素子マップに出すportを切り替える。選んでいる素子のグラフは開かない
    /// </summary>
    /// <param name="portType">出すport</param>
    protected void ShowPortOnMap(ElementPortTypes portType)
    {
        isSyncing = true;
        ElementMap.DisplayPortType = portType;
        isSyncing = false;
    }

    /// <summary>
    /// 指定したportの測定結果。測っていないときはnull
    /// </summary>
    protected RevMeasurement? FindMeasurement(int elementNumber, ElementPortTypes portType)
    {
        return results.FirstOrDefault(x => x.ElementNumber == elementNumber && x.PortType == portType);
    }

    /// <summary>
    /// グラフに出すportを選ぶ。測っていないportは、グラフを空にする
    /// </summary>
    private void SelectPort(int elementNumber, ElementPortTypes portType)
    {
        IsFollowing = false;
        Measurement = FindMeasurement(elementNumber, portType);
        if (Measurement is null)
        {
            DisplayPortText = ToPortText(elementNumber, portType) + "(未測定)";
        }
    }

    /// <summary>
    /// 素子マップで選んでいる素子とportに、結果があるか
    /// </summary>
    /// <returns></returns>
    private bool CanOpenGraph()
    {
        return ElementMap.SelectedElement is ElementMapItem element
            && FindMeasurement(element.Number, ElementMap.DisplayPortType) is not null;
    }

    /// <summary>
    /// 素子マップで選んでいる素子とportの結果を、グラフが見える表示で開く
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanOpenGraph))]
    private void OpenGraph()
    {
        if (ElementMap.SelectedElement is ElementMapItem element)
        {
            SelectPort(element.Number, ElementMap.DisplayPortType);
            if (RevTestViewType == RevTestViewTypes.Map)
            {
                RevTestViewType = RevTestViewTypes.MapAndGraph;
            }
        }
    }

    /// <summary>
    /// 「前のport」を押せるか。グラフに出している結果より前に、測った結果があるときに押せる。
    /// 何も出していないとき(位置が-1)や、先頭を出しているときは押せない
    /// </summary>
    /// <returns></returns>
    private bool CanShowPrevious() => 0 < GetDisplayIndex();

    /// <summary>
    /// 「次のport」を押せるか。グラフに結果を出していて、その後に測った結果があるときに押せる。
    /// 何も出していないとき(位置が-1)や、最新の結果を出しているときは押せない
    /// </summary>
    /// <returns></returns>
    private bool CanShowNext() => 0 <= GetDisplayIndex() && GetDisplayIndex() < results.Count - 1;

    /// <summary>
    /// 「最新の結果」を押せるか。過去の結果を開いていて、測定に合わせた表示を止めているときに押せる
    /// </summary>
    /// <returns></returns>
    private bool CanFollowLatest() => !IsFollowing;

    /// <summary>
    /// 1つ前に測ったportを表示する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanShowPrevious))]
    private void ShowPrevious()
    {
        IsFollowing = false;
        Measurement = results[GetDisplayIndex() - 1];
    }

    /// <summary>
    /// 1つ後に測ったportを表示する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanShowNext))]
    private void ShowNext()
    {
        IsFollowing = false;
        Measurement = results[GetDisplayIndex() + 1];
    }

    /// <summary>
    /// 最新の結果に戻り、測定に合わせた表示を再開する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanFollowLatest))]
    private void FollowLatest()
    {
        IsFollowing = true;
        Measurement = results.LastOrDefault();
    }

    /// <summary>
    /// グラフに出している結果が、測った順で何番目かを返す
    /// </summary>
    /// <returns>0から始まる位置。何も出していないときは-1</returns>
    private int GetDisplayIndex()
    {
        return Measurement is null ? -1 : results.IndexOf(Measurement);
    }

    /// <summary>
    /// モックの仮の測定結果を作る。図10.2のとおり、port Aを全素子分まわしてから、port Bをまわす順にする
    /// </summary>
    /// <param name="index">測定した順の位置(0から)</param>
    /// <param name="seed">仮の値を変えるための数</param>
    protected RevMeasurement CreateSampleMeasurement(int index, int seed)
    {
        var elementNumber = index % ElementCount + 1;
        var portType = index < ElementCount ? ElementPortTypes.PortA : ElementPortTypes.PortB;

        var random = new Random(seed);
        var mean = -30.0 + random.NextDouble() * 4.0;
        var amplitude = 0.5 + random.NextDouble() * 1.5;
        // 山の位置は、素子の並び(28列)に沿ってなだらかに変え、少しばらつかせる。色の傾向が見えるようにするため
        var column = (elementNumber - 1) % 28;
        var row = (elementNumber - 1) / 28;
        var peak = (column + row) * 0.12 + random.NextDouble() * 0.6;
        var levels = Enumerable.Range(0, PhaseStateCount)
            .Select(i => mean
                + amplitude * Math.Cos(i * 2.0 * Math.PI / PhaseStateCount - peak)
                + (random.NextDouble() - 0.5) * 0.3)
            .ToArray();

        return new RevMeasurement(elementNumber, portType, levels);
    }
}
