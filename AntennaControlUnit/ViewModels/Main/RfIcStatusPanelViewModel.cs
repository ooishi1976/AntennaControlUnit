using System;
using System.Collections.Generic;
using System.Text;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

public partial class RfIcStatusPanelViewModel : ObservableObject
{
    /// <summary>
    /// RF IC 状態監視数
    /// </summary>
    private const int RFIC_STATUS_ITEM_NUM = 9;

    /// <summary>
    /// Rf ICの状態
    /// item VMは最初に9個作って使い回し、値だけ更新する
    /// </summary>
    [ObservableProperty]
    public partial RfIcStatusViewModel[] RfIcStatusItems { get; private set; } = Enumerable.Range(
        1, RFIC_STATUS_ITEM_NUM).Select(i => new RfIcStatusViewModel(i, true, i * 5.0M, 30M)).ToArray();

    public void Update(IReadOnlyList<RfIcStatus> statuses)
    {
        foreach (var s in statuses)
        {
            RfIcStatusItems[s.Index - 1].Update(s);
        }
    }

}
