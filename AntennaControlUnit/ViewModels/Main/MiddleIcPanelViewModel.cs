using System.Collections.Generic;
using System.Linq;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// Middle ICの利得と位相を指定するパネルのViewModel。軸比補正と放射パターンで同じ値を使う。
/// 指定する場所は仕様に無いため、顧客に確認するための仮の画面。
/// </summary>
public partial class MiddleIcPanelViewModel : ObservableObject
{
    /// <summary>
    /// Middle ICの有効portの数(DUT諸元)
    /// </summary>
    private const int PortCount = 56;

    /// <summary>
    /// 枠を展開しているか。画面を切り替えて、パネルを作り直しても保つ
    /// </summary>
    [ObservableProperty]
    public partial bool IsExpanded { get; set; } = true;

    /// <summary>
    /// 指定方法の選択肢
    /// </summary>
    public Dictionary<MiddleIcSettingTypes, string> SettingTypeItems { get; } = new()
    {
        { MiddleIcSettingTypes.Common, MiddleIcSettingTypes.Common.Name() },
        { MiddleIcSettingTypes.EachPort, MiddleIcSettingTypes.EachPort.Name() },
    };

    /// <summary>
    /// 選んでいる指定方法
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial MiddleIcSettingTypes SettingType { get; set; } = MiddleIcSettingTypes.Common;

    /// <summary>
    /// 一括で指定する利得[dB]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial decimal CommonGain { get; set; } = 0M;

    /// <summary>
    /// 一括で指定する位相[deg]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Summary))]
    public partial decimal CommonPhase { get; set; } = 0M;

    /// <summary>
    /// 枠を畳んだときに見せる要約
    /// </summary>
    public string Summary
    {
        get
        {
            var settingTypeName = SettingType.Name();

            return SettingType == MiddleIcSettingTypes.Common
                ? $"{settingTypeName}  利得 {CommonGain} dB / 位相 {CommonPhase}°"
                : $"{settingTypeName}  {PortValues.Count} port";
        }
    }

    /// <summary>
    /// portごとの指定値
    /// </summary>
    public IReadOnlyList<MiddleIcPortValue> PortValues { get; } =
        Enumerable.Range(1, PortCount).Select(port => new MiddleIcPortValue { Port = port }).ToList();
}
