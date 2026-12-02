using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using MaterialDesignThemes.Wpf;


namespace AntennaControlUnit.Models;

public partial class OptionMenuItem : ObservableObject
{
    [ObservableProperty]
    public partial ICommand? Command { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial PackIconKind IconKind { get; set; } = PackIconKind.None;

    [ObservableProperty]
    public partial bool IsEnabled { get; set; } = true;

    /// <summary>
    /// メニューのグループ名。グループ分けする一覧で、区切りの単位に使う。
    /// </summary>
    [ObservableProperty]
    public partial string Group { get; set; } = string.Empty;
}
