using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using AntennaControlUnit.ViewModels.Preference;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 選んでいるモジュールの温度センサを表示するViewModel
/// </summary>
public partial class RfIcStatusPanelViewModel : ObservableObject
{
    /// <summary>
    /// RF IC 状態監視数(1モジュールの最大)
    /// </summary>
    private const int RFIC_STATUS_ITEM_NUM = 9;

    private readonly ModuleSelectionPanelViewModel selection;

    /// <summary>
    /// 温度のしきい値は、環境設定の監視の値を使う
    /// </summary>
    private readonly MonitorSettingsViewModel monitorSettings;

    /// <summary>
    /// モジュールごとの温度センサ。選択を変えても値を保つ
    /// </summary>
    private readonly Dictionary<(ModuleKinds, ModuleGroups), RfIcStatusViewModel[]> sensorsByModule = new();

    /// <summary>
    /// Rf ICの状態(選んでいるモジュールのセンサ。0～9個)
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoSensor))]
    public partial RfIcStatusViewModel[] RfIcStatusItems { get; private set; } = [];

    /// <summary>
    /// 選んでいるモジュールに温度センサが無いか
    /// </summary>
    public bool HasNoSensor => RfIcStatusItems.Length == 0;

    /// <summary>
    /// 空中線の状態(要求機能 6-2)。NGが異常、それ以外は正常。
    /// 何を監視するかが決まっていないため、モックは正常に固定する
    /// </summary>
    public DeviceStatus AntennaStatus { get; } = DeviceStatus.Off;

    /// <summary>
    /// 空中線の状態の表示
    /// </summary>
    public string AntennaStatusText => AntennaStatus == DeviceStatus.NG ? "異常" : "正常";

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RfIcStatusPanelViewModel(ModuleSelectionPanelViewModel selection, MonitorSettingsViewModel monitorSettings)
    {
        this.selection = selection;
        this.monitorSettings = monitorSettings;
        selection.PropertyChanged += OnSelectionChanged;
        monitorSettings.PropertyChanged += OnMonitorSettingsChanged;
        ShowSelectedModule();
    }

    private void OnMonitorSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MonitorSettingsViewModel.Threshold))
        {
            foreach (var sensor in sensorsByModule.Values.SelectMany(x => x))
            {
                sensor.Threshold = monitorSettings.Threshold;
            }
        }
    }

    public void Update(IReadOnlyList<RfIcStatus> statuses)
    {
        foreach (var s in statuses.Where(x => x.Index <= RfIcStatusItems.Length))
        {
            RfIcStatusItems[s.Index - 1].Update(s);
        }
    }

    private void OnSelectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        ShowSelectedModule();
    }

    /// <summary>
    /// 選んでいるモジュールの温度センサを表示する
    /// </summary>
    private void ShowSelectedModule()
    {
        var kind = selection.SelectedKind;
        var group = selection.SelectedGroup;
        if (!sensorsByModule.TryGetValue((kind, group), out var sensors))
        {
            sensors = CreateSampleSensors(kind, group);
            sensorsByModule.Add((kind, group), sensors);
        }
        RfIcStatusItems = sensors;
    }

    /// <summary>
    /// モックの仮の温度を作る。センサの数はモジュールによって変わる(0～9個)。
    /// </summary>
    private RfIcStatusViewModel[] CreateSampleSensors(ModuleKinds kind, ModuleGroups group)
    {
        var count = (kind, group) switch
        {
            (ModuleKinds.Kind4, ModuleGroups.Group5) => 0,
            (ModuleKinds.Kind2, ModuleGroups.Group2) => 5,
            _ => RFIC_STATUS_ITEM_NUM,
        };
        var random = new Random((int)kind * 10 + (int)group);
        var isHot = kind == ModuleKinds.Kind1 && group == ModuleGroups.Group1;
        return Enumerable.Range(1, count)
            .Select(i => new RfIcStatusViewModel(
                i, true, isHot ? i * 5.0M : random.Next(40, 60) / 2.0M, monitorSettings.Threshold))
            .ToArray();
    }
}
