using System;
using System.Collections.Generic;
using System.Text;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class ModuleSelectionPanelViewModel : ObservableObject
{
    /// <summary>
    /// モジュール種類リスト
    /// </summary>
    [ObservableProperty]
    public partial Dictionary<ModuleKinds, string> ModuleKindItems { get; set; } = new ()
    {
        { ModuleKinds.Kind1, "Ka帯送信" },
        { ModuleKinds.Kind2, "Ka帯受信" },
        { ModuleKinds.Kind3, "X帯送信" },
        { ModuleKinds.Kind4, "X帯受信" },
    };

    /// <summary>
    /// モジュール系統リスト
    /// </summary>
    [ObservableProperty]
    public partial Dictionary<ModuleGroups, string> ModuleGroupItems { get; set; } = new ()
    {
        { ModuleGroups.Group1, "系統１" },
        { ModuleGroups.Group2, "系統２" },
        { ModuleGroups.Group3, "系統３" },
        { ModuleGroups.Group4, "系統４" },
        { ModuleGroups.Group5, "系統５" },
    };

    /// <summary>
    /// 種類
    /// </summary>
    [ObservableProperty]
    public partial ModuleKinds ModuleKind { get; set; } = ModuleKinds.Kind1;

    /// <summary>
    /// 系統
    /// </summary>
    [ObservableProperty]
    public partial ModuleGroups ModuleGroups { get; set; } = ModuleGroups.Group1;
    
}
