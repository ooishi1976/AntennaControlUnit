using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 軸比補正試験のViewModel
/// </summary>
public partial class AxialRatioCorrectionTestPanelViewModel : BeamSteeringTestViewModelBase
{
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public AxialRatioCorrectionTestPanelViewModel(MiddleIcPanelViewModel middleIc, AppStatusModel appStatus)
        : base(middleIc, appStatus)
    {
    }

    /// <inheritdoc/>
    protected override void NotifyCommandStates()
    {
        base.NotifyCommandStates();
        CalculateCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 軸比補正演算を実行する。中断の命令(CalculateCancelCommand)は、この処理だけを止める
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanStart), IncludeCancelCommand = true)]
    private Task CalculateAsync(CancellationToken token) => RunAsync("軸比補正演算", token);
}
