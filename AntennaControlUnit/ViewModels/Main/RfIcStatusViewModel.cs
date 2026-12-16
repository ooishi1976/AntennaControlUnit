using System;
using System.Collections.Generic;
using System.Text;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class RfIcStatusViewModel : ObservableObject
{
    /// <summary>
    /// インデックス
    /// </summary>
    [ObservableProperty]
    public partial int Index { get; set; } = 1;

    /// <summary>
    /// 有効/無効
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    public partial bool Enabled { get; set; } = false;

    /// <summary>
    /// 温度
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    public partial decimal Temperature { get; set; } = 0M;

    /// <summary>
    /// 閾値
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Status))]
    public partial decimal Threshold { get; set; } = 0M;

    /// <summary>
    /// 表示状態。無効なら None、閾値以上なら NG、それ以外は On
    /// </summary>
    public DeviceStatus Status
    {
        get
        {
            var result = DeviceStatus.None;
            if (Enabled) 
            {
                if (Threshold <= Temperature) 
                {
                    result = DeviceStatus.NG;
                }
            }
            return result;
        }
    }

    public RfIcStatusViewModel(int index)
    {
        Index = index;
    }

    public RfIcStatusViewModel(int index, bool enabled, decimal temperature, decimal threshold) : this(index)
    {
        Enabled = enabled;
        Temperature = temperature;
        Threshold = threshold;
    }


    public void Update(RfIcStatus status)
    {
        Enabled = status.Enabled;
        Temperature = status.Temperature;
    }

}
