using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// ビーム走査を使う試験(軸比補正、放射パターン)の、共通のViewModel。
/// 右の試験パネルと、中央の実行中の表示で同じインスタンスを使う。
/// </summary>
public abstract partial class BeamSteeringTestViewModelBase : ObservableObject
{
    /// <summary>
    /// Middle ICの指定値。ほかの試験パネルと同じ値を使う
    /// </summary>
    public MiddleIcPanelViewModel MiddleIc { get; }

    /// <summary>
    /// 処理を実行中か
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanEditInput))]
    public partial bool IsRunning { get; private set; } = false;

    /// <summary>
    /// 入力欄を変えられるか。実行中は、変えられない
    /// </summary>
    public bool CanEditInput => !IsRunning;

    /// <summary>
    /// 実行中の処理の表示
    /// </summary>
    [ObservableProperty]
    public partial string RunningText { get; private set; } = string.Empty;

    /// <summary>
    /// アプリ全体の状態。実行中を知らせる
    /// </summary>
    private readonly AppStatusModel appStatus;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    protected BeamSteeringTestViewModelBase(MiddleIcPanelViewModel middleIc, AppStatusModel appStatus)
    {
        MiddleIc = middleIc;
        this.appStatus = appStatus;
    }

    partial void OnIsRunningChanged(bool value)
    {
        appStatus.IsBusy = value;
        NotifyCommandStates();
    }

    /// <summary>
    /// 実行中かどうかで押せるボタンを、見直す。ボタンを足した派生クラスは、ここに加える
    /// </summary>
    protected virtual void NotifyCommandStates()
    {
        StartBeamSteeringCommand.NotifyCanExecuteChanged();
        CancelBeamSteeringCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 実行中の処理を止める合図
    /// </summary>
    private CancellationTokenSource? cancellation;

    /// <summary>
    /// 処理を始められるか
    /// </summary>
    /// <returns></returns>
    protected bool CanStart() => !IsRunning;

    /// <summary>
    /// 処理を中断できるか
    /// </summary>
    private bool CanCancel() => IsRunning;

    /// <summary>
    /// 処理を実行する。モックのため、実行中の表示を一定の時間だけ出す。中断すると、そこで終わる
    /// </summary>
    /// <param name="name">処理の名前</param>
    protected async Task RunAsync(string name)
    {
        var tokenSource = new CancellationTokenSource();
        try
        {
            cancellation = tokenSource;
            RunningText = $"{name} 実行中";
            IsRunning = true;
            await Task.Delay(5000, tokenSource.Token);
        }
        catch (OperationCanceledException)
        {
            // 中断した。処理なし
        }
        finally
        {
            tokenSource.Dispose();
            cancellation = null;
            IsRunning = false;
        }
    }

    /// <summary>
    /// ビーム走査を開始する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStart))]
    private Task StartBeamSteeringAsync() => RunAsync("ビーム走査");

    /// <summary>
    /// 実行中の処理を中断する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCancel))]
    private void CancelBeamSteering()
    {
        cancellation?.Cancel();
    }
}
