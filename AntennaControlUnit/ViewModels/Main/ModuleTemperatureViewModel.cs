using System;
using System.Collections.Generic;
using System.Linq;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 温度の格子の升1つ分(1モジュール)
/// </summary>
public partial class ModuleTemperatureViewModel : ObservableObject
{
    /// <summary>
    /// 種類
    /// </summary>
    public ModuleKinds Kind { get; }

    /// <summary>
    /// 系統
    /// </summary>
    public ModuleGroups Group { get; }

    /// <summary>
    /// 温度センサ。モジュールにある数(0～9個)だけ持つ
    /// </summary>
    public RfIcStatusViewModel[] Sensors { get; }

    /// <summary>
    /// 右にセンサを表示しているモジュールか
    /// </summary>
    [ObservableProperty]
    public partial bool IsCurrent { get; set; } = false;

    /// <summary>
    /// 見出し
    /// </summary>
    public string Title => $"{Kind.Name()} / {Group.Name()}" + (Sensors.Length == 0 ? "(温度センサなし)" : string.Empty);

    /// <summary>
    /// 升に出す文字(一番高い温度)
    /// </summary>
    public string MaxText
    {
        get
        {
            var enabled = Sensors.Where(x => x.Enabled).ToList();
            return enabled.Count == 0 ? "─" : $"{enabled.Max(x => x.Temperature):F0}℃";
        }
    }

    /// <summary>
    /// しきい値を超えたセンサがあるか
    /// </summary>
    public bool IsOver => Sensors.Any(x => x.Status == DeviceStatus.NG);

    public ModuleTemperatureViewModel(ModuleKinds kind, ModuleGroups group, RfIcStatusViewModel[] sensors)
    {
        Kind = kind;
        Group = group;
        Sensors = sensors;
    }

    /// <summary>
    /// センサの値を更新したあとに、升の表示を更新する
    /// </summary>
    public void Refresh()
    {
        OnPropertyChanged(nameof(MaxText));
        OnPropertyChanged(nameof(IsOver));
    }
}
