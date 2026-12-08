using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.Models;

/// <summary>
/// Middle ICの1port分の指定値
/// </summary>
public partial class MiddleIcPortValue : ObservableObject
{
    /// <summary>
    /// port番号
    /// </summary>
    public int Port { get; init; }

    /// <summary>
    /// 利得[dB]
    /// </summary>
    [ObservableProperty]
    public partial decimal Gain { get; set; } = 0M;

    /// <summary>
    /// 位相[deg]
    /// </summary>
    [ObservableProperty]
    public partial decimal Phase { get; set; } = 0M;
}
