using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REV試験のViewModel。右の操作パネルと、中央のグラフの両方で同じインスタンスを使う。
/// </summary>
public partial class RevTestPanelViewModel : ObservableObject
{
    /// <summary>
    /// 中央の表示: 素子マップ
    /// </summary>
    public const int MapViewIndex = 0;

    /// <summary>
    /// 中央の表示: 素子マップとグラフを左右に並べる
    /// </summary>
    public const int SplitViewIndex = 1;

    /// <summary>
    /// 中央の表示: グラフ
    /// </summary>
    public const int GraphViewIndex = 2;

    // モック用の数。本実装では .ini などから読む
    private const int ElementCount = 728;

    /// <summary>
    /// 測定するportの数(素子ごとにport AとB)
    /// </summary>
    public int PortCount => ElementCount * 2;

    /// <summary>
    /// 位相状態の数(5bitの移相器)
    /// </summary>
    public int PhaseStateCount => 32;

    /// <summary>
    /// 中央の表示
    /// </summary>
    //[ObservableProperty]
    //public partial int CenterViewIndex { get; set; } = SplitViewIndex;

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


    private const string NoPortText = "素子 ─";

    partial void OnMeasurementChanged(RevMeasurement? value)
    {
        DisplayPortText = value is null ? NoPortText : ToPortText(value.ElementNumber, value.PortName);
    }

    private static string ToPortText(int elementNumber, string portName) => $"素子 #{elementNumber:000}  port {portName}";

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
    /// コンストラクタ
    /// </summary>
    public RevTestPanelViewModel()
    {
    }


    private CancellationTokenSource? cancellation;

    private bool CanStartRev() => !IsRunning;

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
                var portName = i < ElementCount ? "A" : "B";
                CurrentPortText = ToPortText(elementNumber, portName);
                var levels = CreateSampleLevels(i);
                for (var state = 1; state <= PhaseStateCount; state++)
                {
                    PhaseState = state;
                    // 中断は、測定中のportを終えてから止める
                    await Task.Delay(30, CancellationToken.None);
                }

                AddResult(new RevMeasurement(elementNumber, portName, levels));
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
    public RevMeasurement? FindMeasurement(int elementNumber, string portName)
    {
        return results.FirstOrDefault(x => x.ElementNumber == elementNumber && x.PortName == portName);
    }

    /// <summary>
    /// グラフに出すportを選ぶ。測っていないportは、グラフを空にする
    /// </summary>
    public void SelectPort(int elementNumber, string portName)
    {
        IsFollowing = false;
        Measurement = FindMeasurement(elementNumber, portName);
        if (Measurement is null)
        {
            DisplayPortText = ToPortText(elementNumber, portName) + "(未測定)";
        }
    }

    /// <summary>
    /// 指定したportの測定結果を、グラフが見える表示で開く
    /// </summary>
    public void OpenMeasurement(int elementNumber, string portName)
    {
        SelectPort(elementNumber, portName);
        if (RevTestViewType == RevTestViewTypes.Map)
        {
            RevTestViewType = RevTestViewTypes.MapAndGraph;
        }
    }

    private bool CanShowPrevious() => 0 < GetDisplayIndex();

    private bool CanShowNext() => 0 <= GetDisplayIndex() && GetDisplayIndex() < results.Count - 1;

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

    private int GetDisplayIndex()
    {
        return Measurement is null ? -1 : results.IndexOf(Measurement);
    }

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
