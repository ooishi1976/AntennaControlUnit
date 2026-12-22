namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// ビーム走査の試験のViewModel
/// </summary>
public class BeamSteeringTestPanelViewModel : BeamSteeringTestViewModelBase
{
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public BeamSteeringTestPanelViewModel(MiddleIcPanelViewModel middleIc, AppStatusModel appStatus)
        : base(middleIc, appStatus)
    {
    }
}
