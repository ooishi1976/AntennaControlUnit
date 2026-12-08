using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REV試験のViewModel。右の操作パネルと、中央のグラフの両方で同じインスタンスを使う。
/// </summary>
public partial class RevTestPanelViewModel : RevViewViewModelBase
{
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

    /// <inheritdoc/>
    public override bool IsFollowLatestVisible => true;

    /// <summary>
    /// 一度でも実行したか。終了や中断の後も、結果を出したままにする
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsContentVisible))]
    public partial bool HasStarted { get; private set; } = false;

    /// <inheritdoc/>
    public override bool IsContentVisible => HasStarted;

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
            HasStarted = true;
            results.Clear();
            IsFollowing = true;
            Measurement = null;
            CompletedCount = 0;
            if (RevTestViewType == RevTestViewTypes.Map)
            {
                // グラフが見える表示にする
                RevTestViewType = RevTestViewTypes.MapAndGraph;
            }

            for (var i = 0; i < PortCount; i++)
            {
                token.ThrowIfCancellationRequested();

                var measurement = CreateSampleMeasurement(i, i);
                CurrentPortText = ToPortText(measurement.ElementNumber, measurement.PortType);
                for (var state = 1; state <= PhaseStateCount; state++)
                {
                    PhaseState = state;
                    // 中断は、測定中のportを終えてから止める
                    await Task.Delay(30, CancellationToken.None);
                }

                AddResult(measurement);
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
        // 測定が進むと、素子マップから開ける素子が増える
        OpenGraphCommand.NotifyCanExecuteChanged();
    }
}
