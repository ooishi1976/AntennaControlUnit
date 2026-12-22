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

    /// <summary>
    /// モックの仮の温度異常で、最後のセンサに入れる温度[℃]
    /// </summary>
    private const decimal SampleHotTemperature = 45.0M;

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
    /// 状態を取得できているか。通信異常の間はfalseにして、古い温度を出さない
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AcuStatus))]
    [NotifyPropertyChangedFor(nameof(AcuStatusText))]
    [NotifyPropertyChangedFor(nameof(AntennaStatus))]
    [NotifyPropertyChangedFor(nameof(AntennaStatusText))]
    public partial bool IsMonitoring { get; set; } = true;

    partial void OnIsMonitoringChanged(bool value)
    {
        foreach (var sensor in sensorsByModule.Values.SelectMany(x => x))
        {
            sensor.Enabled = value;
        }
        UpdateTemperatureError();
    }

    /// <summary>
    /// 温度異常の見本を出すか。見え方を確かめるための、モック用の仮の印
    /// </summary>
    [ObservableProperty]
    public partial bool IsTemperatureErrorSample { get; set; } = false;

    partial void OnIsTemperatureErrorSampleChanged(bool value)
    {
        // 見本の温度を作り直す
        sensorsByModule.Clear();
        ShowSelectedModule();
    }

    /// <summary>
    /// ACU(G01は模擬ACU)との通信の状態。NGが異常、それ以外は正常
    /// </summary>
    public DeviceStatus AcuStatus => IsMonitoring ? DeviceStatus.Off : DeviceStatus.NG;

    /// <summary>
    /// ACUとの通信の状態の表示
    /// </summary>
    public string AcuStatusText => IsMonitoring ? "正常" : "異常";

    /// <summary>
    /// 空中線の状態(要求機能 6-2)。NGが異常、Noneは取得できず不明、それ以外は正常。
    /// 何を監視するかが決まっていないため、モックは、取得できている間は正常に固定する
    /// </summary>
    public DeviceStatus AntennaStatus => IsMonitoring ? DeviceStatus.Off : DeviceStatus.None;

    /// <summary>
    /// 空中線の状態の表示
    /// </summary>
    public string AntennaStatusText => AntennaStatus switch
    {
        DeviceStatus.NG => "異常",
        DeviceStatus.None => "-",
        _ => "正常"
    };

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
            UpdateTemperatureError();
        }
    }

    public void Update(IReadOnlyList<RfIcStatus> statuses)
    {
        foreach (var s in statuses.Where(x => x.Index <= RfIcStatusItems.Length))
        {
            RfIcStatusItems[s.Index - 1].Update(s);
        }
        UpdateTemperatureError();
    }

    /// <summary>
    /// 選んでいるモジュールが温度異常かを、電源を操作する側に知らせる
    /// </summary>
    private void UpdateTemperatureError()
    {
        selection.HasTemperatureError = RfIcStatusItems.Any(x => x.Status == DeviceStatus.NG);
    }

    private void OnSelectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ModuleSelectionPanelViewModel.SelectedKind) or nameof(ModuleSelectionPanelViewModel.SelectedGroup))
        {
            ShowSelectedModule();
        }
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
        UpdateTemperatureError();
    }

    /// <summary>
    /// モックの仮の温度を作る。センサの数はモジュールによって変わる(0～9個)。<br/>
    /// ふだんは全て正常にして、温度異常の見本を出す間だけ、最後のセンサを熱くする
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
        var sensors = Enumerable.Range(1, count)
            .Select(i => new RfIcStatusViewModel(i, IsMonitoring, random.Next(40, 60) / 2.0M, monitorSettings.Threshold))
            .ToArray();
        if (IsTemperatureErrorSample && 0 < sensors.Length)
        {
            sensors[^1].Temperature = SampleHotTemperature;
        }
        return sensors;
    }
}
