using System.Windows.Controls;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REV試験のViewModel。右の操作パネルと、中央のグラフの両方で同じインスタンスを使う。
/// </summary>
public partial class RevTestPanelViewModel : ObservableObject
{
    // モック用の数。本実装では .ini などから読む
    private const int ElementCount = 728;

    private const string NoPortText = "素子 ─";

    /// <summary>
    /// 測定するportの数(素子ごとにport AとB)
    /// </summary>
    public int PortCount => ElementCount * 2;

    /// <summary>
    /// 位相状態の数(5bitの移相器)
    /// </summary>
    public int PhaseStateCount => 32;

    /// <summary>
    /// 中央のパネルに入れる素子マップ。ほかの試験のメニューを開くときは外す
    /// </summary>
    [ObservableProperty]
    public partial UserControl? RevMapPanel { get; set; }

    /// <summary>
    /// 試験を実行中か
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartRevCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelRevCommand))]
    public partial bool IsRunning { get; private set; } = false;

    /// <summary>
    /// 測定中のport
    /// </summary>
    [ObservableProperty]
    public partial string CurrentPortText { get; private set; } = "未実行";

    /// <summary>
    /// 測定を終えたportの数
    /// </summary>
    [ObservableProperty]
    public partial int CompletedCount { get; private set; } = 0;

    /// <summary>
    /// 測定中の位相状態
    /// </summary>
    [ObservableProperty]
    public partial int PhaseState { get; private set; } = 0;

    /// <summary>
    /// グラフに出す測定結果
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ShowPreviousCommand))]
    [NotifyCanExecuteChangedFor(nameof(ShowNextCommand))]
    public partial RevMeasurement? Measurement { get; private set; }

    /// <summary>
    /// グラフに出しているport
    /// </summary>
    [ObservableProperty]
    public partial string DisplayPortText { get; private set; } = NoPortText;

    partial void OnMeasurementChanged(RevMeasurement? value)
    {
        DisplayPortText = value is null ? NoPortText : ToPortText(value.ElementNumber, value.PortType);
    }

    private static string ToPortText(int elementNumber, ElementPortTypes portType) => $"素子 #{elementNumber:000}  {portType.Name()}";

    /// <summary>
    /// 測り終えたportに合わせて、グラフを切り替えていくか。過去の結果を開いている間はfalse
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FollowLatestCommand))]
    public partial bool IsFollowing { get; private set; } = true;

    /// <summary>
    /// 測り終えた結果(測定した順)。本実装では測定データの読込でも入れる
    /// </summary>
    private readonly List<RevMeasurement> results = [];

    /// <summary>
    /// REV試験タイプリスト
    /// </summary>
    public Dictionary<RevTestTypes, string> RevTestTypeItems { get; private set; } = new ()
    {
        { RevTestTypes.All, RevTestTypes.All.Name() },
        { RevTestTypes.Part, RevTestTypes.Part.Name() },
        { RevTestTypes.Check, RevTestTypes.Check.Name() },
    };

    /// <summary>
    /// REV試験タイプ
    /// </summary>
    [ObservableProperty]
    public partial RevTestTypes RevTestType { get; set; } = RevTestTypes.All;

    /// <summary>
    /// REV法リスト
    /// </summary>
    public Dictionary<RevMethodTypes, string> RevMethodTypeItems { get; private set; } = new ()
    {
        { RevMethodTypes.TraditionalRev, RevMethodTypes.TraditionalRev.Name() },
        { RevMethodTypes.Development, RevMethodTypes.Development.Name() },
    };

    /// <summary>
    /// REV法選択
    /// </summary>
    [ObservableProperty]
    public partial RevMethodTypes RevMethodType { get; set; } = RevMethodTypes.TraditionalRev;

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
    public partial RevTestViewTypes RevTestViewType { get; set; } = RevTestViewTypes.Map;

    /// <summary>
    /// 実行処理用のCTS
    /// </summary>
    private CancellationTokenSource? cancellation;


    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RevTestPanelViewModel()
    {
    }

    /// <summary>
    /// REV試験を実行できるか
    /// </summary>
    /// <returns></returns>
    private bool CanStartRev() => !IsRunning;

    /// <summary>
    /// REV試験を中断できるか
    /// </summary>
    /// <returns></returns>
    private bool CanCancelRev() => IsRunning;

    /// <summary>
    /// REV試験を実行する。モックのため、仮の値を作りながらportを順に進める。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStartRev))]
    private async Task StartRevAsync()
    {
        var tokenSource = new CancellationTokenSource();
        var token = tokenSource.Token;
        try
        {
            cancellation = tokenSource;
            IsRunning = true;
            results.Clear();
            IsFollowing = true;
            Measurement = null;
            CompletedCount = 0;
            if (RevTestViewType == RevTestViewTypes.Map)
            {
                // グラフが見える表示にする
                RevTestViewType = RevTestViewTypes.MapAndGraph;
            }

            // 図10.2のとおり、port Aを全素子分まわしてから、port Bをまわす
            for (var i = 0; i < PortCount; i++)
            {
                token.ThrowIfCancellationRequested();

                var elementNumber = i % ElementCount + 1;
                var portType = i < ElementCount ? ElementPortTypes.PortA : ElementPortTypes.PortB;
                CurrentPortText = ToPortText(elementNumber, portType);
                var levels = CreateSampleLevels(i);
                for (var state = 1; state <= PhaseStateCount; state++)
                {
                    PhaseState = state;
                    // 中断は、測定中のportを終えてから止める
                    await Task.Delay(30, CancellationToken.None);
                }

                AddResult(new RevMeasurement(elementNumber, portType, levels));
                CompletedCount = i + 1;
            }
        }
        catch (OperationCanceledException)
        {
            // 処理なし
        }
        finally
        {
            tokenSource.Dispose();
            cancellation = null;
            IsRunning = false;
        }
    }

    /// <summary>
    /// REV試験を中断する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCancelRev))]
    private void CancelRev()
    {
        cancellation?.Cancel();
    }

    /// <summary>
    /// 指定したportの測定結果。測っていないときはnull
    /// </summary>
    public RevMeasurement? FindMeasurement(int elementNumber, ElementPortTypes portType)
    {
        return results.FirstOrDefault(x => x.ElementNumber == elementNumber && x.PortType == portType);
    }

    /// <summary>
    /// グラフに出すportを選ぶ。測っていないportは、グラフを空にする
    /// </summary>
    public void SelectPort(int elementNumber, ElementPortTypes portType)
    {
        IsFollowing = false;
        Measurement = FindMeasurement(elementNumber, portType);
        if (Measurement is null)
        {
            DisplayPortText = ToPortText(elementNumber, portType) + "(未測定)";
        }
    }

    /// <summary>
    /// 指定したportの測定結果を、グラフが見える表示で開く
    /// </summary>
    public void OpenMeasurement(int elementNumber, ElementPortTypes portType)
    {
        SelectPort(elementNumber, portType);
        if (RevTestViewType == RevTestViewTypes.Map)
        {
            RevTestViewType = RevTestViewTypes.MapAndGraph;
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
    /// 測り終えた結果を追加する。測定に合わせた表示をしているときは、グラフもその結果に切り替える
    /// </summary>
    /// <param name="measurement">測り終えたportの結果</param>
    private void AddResult(RevMeasurement measurement)
    {
        results.Add(measurement);
        if (IsFollowing)
        {
            Measurement = measurement;
        }
        // 表示を変えていなくても、次のportができると「次」を押せるようになる
        ShowNextCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// モックの仮の透過係数レベルを作る
    /// </summary>
    private double[] CreateSampleLevels(int seed)
    {
        var random = new Random(seed);
        var mean = -30.0 + random.NextDouble() * 4.0;
        var amplitude = 0.5 + random.NextDouble() * 1.5;
        var peak = random.NextDouble() * 2.0 * Math.PI;
        return Enumerable.Range(0, PhaseStateCount)
            .Select(i => mean
                + amplitude * Math.Cos(i * 2.0 * Math.PI / PhaseStateCount - peak)
                + (random.NextDouble() - 0.5) * 0.3)
            .ToArray();
    }
}
