using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.Services;

/// <summary>
/// 試験で保存した、次の試験の入力になるファイルの最新のパスを持つ。
/// 試験パネルは、ここから読んで入力欄の初期値にする。
/// </summary>
public partial class TestResultFileStore : ObservableObject
{
    /// <summary>
    /// REV補正値データ（.csv）の最新のパス
    /// </summary>
    [ObservableProperty]
    public partial string RevCorrectionFile { get; set; } = string.Empty;

    /// <summary>
    /// 軸比補正データ（.csv）の最新のパス
    /// </summary>
    [ObservableProperty]
    public partial string AxialRatioCorrectionFile { get; set; } = string.Empty;
}
