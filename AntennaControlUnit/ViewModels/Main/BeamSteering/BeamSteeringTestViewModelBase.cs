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
    public partial bool IsRunning { get; private set; } = false;

    /// <summary>
    /// 実行中の処理の表示
    /// </summary>
    [ObservableProperty]
    public partial string RunningText { get; private set; } = string.Empty;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    protected BeamSteeringTestViewModelBase(MiddleIcPanelViewModel middleIc)
    {
        MiddleIc = middleIc;
    }

    partial void OnIsRunningChanged(bool value)
    {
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
    /// 処理を実行する。モックのため、実行中の表示を一定の時間だけ出す
    /// </summary>
    /// <param name="name">処理の名前</param>
    protected async Task RunAsync(string name)
    {
        try
        {
            RunningText = $"{name} 実行中";
            IsRunning = true;
            await Task.Delay(5000);
        }
        finally
        {
            IsRunning = false;
        }
    }

    /// <summary>
    /// ビーム走査を開始する
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStart))]
    private Task StartBeamSteeringAsync() => RunAsync("ビーム走査");
}
