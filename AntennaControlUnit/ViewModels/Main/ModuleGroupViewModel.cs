using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class ModuleGroupViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; } = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Group))]
    public partial ModuleGroups Group { get; set; } = ModuleGroups.None;

    public string Name => Group.Name();
}
