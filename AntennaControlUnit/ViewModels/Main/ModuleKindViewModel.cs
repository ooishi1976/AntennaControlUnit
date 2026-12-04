using System;
using System.Collections.Generic;
using System.Text;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class ModuleKindViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; } = false;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Kind))]
    public partial ModuleKinds Kind { get; set; } = ModuleKinds.None;

    public string Name => Kind.Name();
}
