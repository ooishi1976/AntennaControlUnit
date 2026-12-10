using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Preference;

/// <summary>
/// VISAで接続する機器(VNA)の設定
/// </summary>
public partial class VisaSettingsViewModel : AbstractValidatableViewModel
{
    private readonly Limits readTimeoutLimits = new(1000, int.MaxValue);

    /// <summary>
    /// VISAアドレス
    /// </summary>
    [ObservableProperty]
    public partial string VisaAddress { get; set; } = "TCPIP0::192.168.0.10::INSTR";

    partial void OnVisaAddressChanged(string value)
    {
        ValidateRequired(value, nameof(VisaAddress));
    }

    /// <summary>
    /// タイムアウトの入力値[ms]
    /// </summary>
    [ObservableProperty]
    public partial string ReadTimeoutMsStr { get; set; } = "5000";

    partial void OnReadTimeoutMsStrChanged(string value)
    {
        if (ValidateInteger(value, readTimeoutLimits, nameof(ReadTimeoutMsStr)))
        {
            ReadTimeoutMs = int.Parse(value);
        }
    }

    /// <summary>
    /// タイムアウト[ms]
    /// </summary>
    public int ReadTimeoutMs { get; private set; } = 5000;
}
