using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// ビーム走査の部品を使う試験(軸比補正、ビーム走査)の、共通のViewModel。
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
        appStatus.RunningKind = value ? RunningKinds.Test : RunningKinds.None;
        NotifyCommandStates();
    }

    /// <summary>
    /// 実行中かどうかで押せるボタンを、見直す。ボタンを足した派生クラスは、ここに加える
    /// </summary>
    protected virtual void NotifyCommandStates()
    {
        StartBeamSteeringCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 処理を始められるか
    /// </summary>
    /// <returns></returns>
    protected bool CanStart() => !IsRunning;

    /// <summary>
    /// 処理を実行する。モックのため、実行中の表示を一定の時間だけ出す。中断すると、そこで終わる
    /// </summary>
    /// <param name="name">処理の名前</param>
    /// <param name="token">中断の合図</param>
    protected async Task RunAsync(string name, CancellationToken token)
    {
        try
        {
            RunningText = $"{name} 実行中";
            IsRunning = true;
            await Task.Delay(5000, token);
        }
        catch (OperationCanceledException)
        {
            // 中断した。処理なし
        }
        finally
        {
            IsRunning = false;
        }
    }

    /// <summary>
    /// ビーム走査を開始する。中断の命令(StartBeamSteeringCancelCommand)は、この処理だけを止める
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStart), IncludeCancelCommand = true)]
    private Task StartBeamSteeringAsync(CancellationToken token) => RunAsync("ビーム走査", token);
}
