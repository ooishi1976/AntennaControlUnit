using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Data;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class ModuleSelectionPanelViewModel : ObservableObject
{
    /// <summary>
    /// モジュール種類リスト
    /// </summary>
    private ObservableCollection<ModuleKindViewModel> ModuleKindItems = new ()
    {
        new () { IsSelected = true, Kind = ModuleKinds.Kind1 },
        new () { IsSelected = false, Kind = ModuleKinds.Kind2 },
        new () { IsSelected = false, Kind = ModuleKinds.Kind3 },
        new () { IsSelected = false, Kind = ModuleKinds.Kind4 },
    };

    public CollectionViewSource ModuleKindViewSource { get; private set; }

    /// <summary>
    /// モジュール系統リスト
    /// </summary>
    private ObservableCollection<ModuleGroupViewModel> ModuleGroupItems = new ()
    {
        new () { IsSelected = true, Group = ModuleGroups.Group1 },
        new () { IsSelected = false, Group = ModuleGroups.Group2 },
        new () { IsSelected = false, Group = ModuleGroups.Group3 },
        new () { IsSelected = false, Group = ModuleGroups.Group4 },
        new () { IsSelected = false, Group = ModuleGroups.Group5 },
    };

    public CollectionViewSource ModuleGroupViewSource { get; private set; }

    /// <summary>
    /// 種類の一覧(選択状態を外から読む)
    /// </summary>
    public IReadOnlyList<ModuleKindViewModel> Kinds => ModuleKindItems;

    /// <summary>
    /// 系統の一覧(選択状態を外から読む)
    /// </summary>
    public IReadOnlyList<ModuleGroupViewModel> Groups => ModuleGroupItems;


    /// <summary>
    /// コンストラクタ
    /// </summary>
    public ModuleSelectionPanelViewModel() 
    { 
        ModuleKindViewSource = new ()
        {
            Source = ModuleKindItems
        };

        ModuleGroupViewSource = new ()
        {
            Source = ModuleGroupItems
        };
    }
}
