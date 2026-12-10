using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Preference;

/// <summary>
/// 監視の設定
/// </summary>
public partial class MonitorSettingsViewModel : AbstractValidatableViewModel
{
    /// <summary>
    /// 温度異常しきい値の入力範囲
    /// </summary>
    private readonly Limits thresholdLimits = new(-40M, 125M);

    /// <summary>
    /// ポーリング間隔の入力範囲
    /// </summary>
    private readonly Limits pollingIntervalMsLimits = new(1000M, int.MaxValue); 

    /// <summary>
    /// 温度異常のしきい値[℃]。
    /// </summary>
    [ObservableProperty]
    public partial decimal Threshold { get; private set; } = 30M;

    /// <summary>
    /// 温度異常のしきい値の入力値[℃]
    /// </summary>
    [ObservableProperty]
    public partial string ThresholdStr { get; set; } = "30";

    partial void OnThresholdStrChanged(string value)
    {
        if (ValidateNumeric(value, thresholdLimits, nameof(ThresholdStr)))
        {
            Threshold = decimal.Parse(value);
        }
    }

    /// <summary>
    /// ポーリング間隔
    /// </summary>
    [ObservableProperty]
    public partial decimal PollingIntervalMs { get; private set; } = 1000M;

    /// <summary>
    /// 温度のしきい値の入力値[℃]
    /// </summary>
    [ObservableProperty]
    public partial string PollingIntervalMsStr { get; set; } = "1000";

    partial void OnPollingIntervalMsStrChanged(string value)
    {
        if (ValidateInteger(value, pollingIntervalMsLimits, nameof(PollingIntervalMsStr)))
        {
            PollingIntervalMs = decimal.Parse(value);
        }
    }
}
