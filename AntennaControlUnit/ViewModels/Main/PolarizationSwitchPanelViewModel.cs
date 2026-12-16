using System.Collections.Generic;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// Ka帯偏波切替(要求機能 6-5)のパネルのViewModel。画面の上で選んでいるモジュールが対象。
/// 操作の仕方は仕様に無いため、顧客に確認するための仮の画面。
/// </summary>
public partial class PolarizationSwitchPanelViewModel : ObservableObject
{
    /// <summary>
    /// 対象のモジュールの選択
    /// </summary>
    private readonly ModuleSelectionPanelViewModel moduleSelection;

    /// <summary>
    /// 偏波の選択肢
    /// </summary>
    public Dictionary<PolarizationTypes, string> PolarizationItems { get; } = new()
    {
        { PolarizationTypes.LeftHanded, PolarizationTypes.LeftHanded.Name() },
        { PolarizationTypes.RightHanded, PolarizationTypes.RightHanded.Name() },
    };

    /// <summary>
    /// 選んでいる偏波
    /// </summary>
    [ObservableProperty]
    public partial PolarizationTypes SelectedPolarization { get; set; } = PolarizationTypes.LeftHanded;

    /// <summary>
    /// 選んでいるモジュールがKa帯か。偏波を切り替えられるのはKa帯だけ
    /// </summary>
    public bool IsKaBand => moduleSelection.SelectedKind is ModuleKinds.Kind1 or ModuleKinds.Kind2;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public PolarizationSwitchPanelViewModel(ModuleSelectionPanelViewModel moduleSelection)
    {
        this.moduleSelection = moduleSelection;

        // 前のモジュールの選択が残らないように、対象が変わったら初期値の左旋に戻す
        moduleSelection.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(ModuleSelectionPanelViewModel.SelectedKind) or nameof(ModuleSelectionPanelViewModel.SelectedGroup))
            {
                SelectedPolarization = PolarizationTypes.LeftHanded;
                OnPropertyChanged(nameof(IsKaBand));
                SwitchPolarizationCommand.NotifyCanExecuteChanged();
            }
        };
    }

    /// <summary>
    /// 偏波を切り替えられるか
    /// </summary>
    private bool CanSwitchPolarization() => IsKaBand;

    /// <summary>
    /// 選んでいるモジュールの偏波を切り替える。通信仕様が未定のため、モックでは何もしない
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSwitchPolarization))]
    private void SwitchPolarization()
    {
    }
}
