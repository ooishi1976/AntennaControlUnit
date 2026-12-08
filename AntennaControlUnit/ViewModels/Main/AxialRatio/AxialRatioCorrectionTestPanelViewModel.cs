using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class AxialRatioCorrectionTestPanelViewModel : ObservableObject
{
    /// <summary>
    /// 中央に出す素子マップのモデル
    /// </summary>
    public ElementMapPanelViewModel ElementMap { get; } = new();

    /// <summary>
    /// Middle ICの指定値。ほかの試験パネルと同じ値を使う
    /// </summary>
    public MiddleIcPanelViewModel MiddleIc { get; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public AxialRatioCorrectionTestPanelViewModel(MiddleIcPanelViewModel middleIc)
    {
        MiddleIc = middleIc;
    }
}
