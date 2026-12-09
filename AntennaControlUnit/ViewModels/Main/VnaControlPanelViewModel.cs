using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// VNAの設定と操作のパネルのViewModel。全ての試験の画面で共用する。
/// </summary>
public partial class VnaControlPanelViewModel : AbstractValidatableViewModel
{
    /// <summary>
    /// 値が入っていないときの、要約の表示
    /// </summary>
    private const string EmptyText = "---";

    /// <summary>
    /// 周波数[MHz]の範囲。DUT諸元1-3の動作周波数 25～35 GHz(LSB 1 MHz)
    /// </summary>
    private static readonly Limits FrequencyLimits = new(25000, 35000);

    /// <summary>
    /// 出力電力[dBm]の範囲。仕様に無いため、仮の広い値にしてある。決まったらここだけ直す
    /// </summary>
    private static readonly Limits OutputPowerLimits = new(-999, 999);

    /// <summary>
    /// VNA設定の枠を展開しているか。画面を切り替えて、パネルを作り直しても保つ
    /// </summary>
    [ObservableProperty]
    public partial bool IsSettingExpanded { get; set; } = true;

    /// <summary>
    /// 入力した周波数[MHz]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SettingSummary))]
    public partial string Frequency { get; set; } = string.Empty;

    partial void OnFrequencyChanged(string value)
    {
        ValidateInteger(value, FrequencyLimits, nameof(Frequency));
    }

    /// <summary>
    /// 入力した出力電力[dBm]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SettingSummary))]
    public partial string OutputPower { get; set; } = string.Empty;

    partial void OnOutputPowerChanged(string value)
    {
        ValidateNumeric(value, OutputPowerLimits, nameof(OutputPower));
    }

    /// <summary>
    /// VNA設定の枠を畳んだときに見せる要約
    /// </summary>
    public string SettingSummary => $"{ToDisplay(Frequency)} MHz / {ToDisplay(OutputPower)} dBm";

    private static string ToDisplay(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? EmptyText : value;
    }
}
