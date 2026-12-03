using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.Models;

/// <summary>
/// 補正値書込の、テーブル一覧の1行分
/// </summary>
public partial class CorrectionTableRow : ObservableObject
{
    /// <summary>
    /// 書込みの対象にするか
    /// </summary>
    [ObservableProperty]
    public partial bool IsSelected { get; set; } = false;

    /// <summary>
    /// テーブル名
    /// </summary>
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    /// <summary>
    /// 元になるファイル名
    /// </summary>
    [ObservableProperty]
    public partial string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 書込みの状態
    /// </summary>
    [ObservableProperty]
    public partial string State { get; set; } = string.Empty;
}
