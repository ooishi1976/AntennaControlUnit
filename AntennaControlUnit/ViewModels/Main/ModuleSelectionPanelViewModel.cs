using System.Collections.Generic;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 対象のアンテナモジュールを選ぶパネルのViewModel。G01は1台だけを選ぶ
/// </summary>
public partial class ModuleSelectionPanelViewModel : ObservableObject
{
    /// <summary>
    /// モジュール種類の選択肢
    /// </summary>
    public Dictionary<ModuleKinds, string> ModuleKindItems { get; } = new()
    {
        { ModuleKinds.Kind1, ModuleKinds.Kind1.Name() },
        { ModuleKinds.Kind2, ModuleKinds.Kind2.Name() },
        { ModuleKinds.Kind3, ModuleKinds.Kind3.Name() },
        { ModuleKinds.Kind4, ModuleKinds.Kind4.Name() },
    };

    /// <summary>
    /// 系統の選択肢
    /// </summary>
    public Dictionary<ModuleGroups, string> ModuleGroupItems { get; } = new()
    {
        { ModuleGroups.Group1, ModuleGroups.Group1.Name() },
        { ModuleGroups.Group2, ModuleGroups.Group2.Name() },
        { ModuleGroups.Group3, ModuleGroups.Group3.Name() },
        { ModuleGroups.Group4, ModuleGroups.Group4.Name() },
        { ModuleGroups.Group5, ModuleGroups.Group5.Name() },
    };

    /// <summary>
    /// 選んでいる種類
    /// </summary>
    [ObservableProperty]
    public partial ModuleKinds SelectedKind { get; set; } = ModuleKinds.Kind1;

    /// <summary>
    /// 選んでいる系統
    /// </summary>
    [ObservableProperty]
    public partial ModuleGroups SelectedGroup { get; set; } = ModuleGroups.Group1;
}
