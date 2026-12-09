namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 放射パターン試験のViewModel
/// </summary>
public class RadiationPatternTestPanelViewModel : BeamSteeringTestViewModelBase
{
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RadiationPatternTestPanelViewModel(MiddleIcPanelViewModel middleIc, AppStatusModel appStatus)
        : base(middleIc, appStatus)
    {
    }
}
