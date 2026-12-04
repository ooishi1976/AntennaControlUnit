using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

public partial class RfIcStatusPanelViewModel : ObservableObject
{
    /// <summary>
    /// RF IC 状態監視数(1モジュールの最大)
    /// </summary>
    private const int RFIC_STATUS_ITEM_NUM = 9;

    /// <summary>
    /// 温度のしきい値(モックの仮の値。本実装では.iniから読む)
    /// </summary>
    private const decimal Threshold = 30M;

    private readonly ModuleSelectionPanelViewModel _selection;

    /// <summary>
    /// モジュールごとの温度。選択を変えても値を保つ
    /// </summary>
    private readonly Dictionary<(ModuleKinds, ModuleGroups), ModuleTemperatureViewModel> _modules = new();

    /// <summary>
    /// 格子の列見出し(選んでいる系統)
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<string> GroupNames { get; private set; } = [];

    /// <summary>
    /// 格子の行(選んでいる種類)
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<ModuleTemperatureRowViewModel> Rows { get; private set; } = [];

    /// <summary>
    /// 格子に出すモジュールがあるか
    /// </summary>
    [ObservableProperty]
    public partial bool HasModules { get; private set; } = false;

    /// <summary>
    /// 右にセンサを表示しているモジュール
    /// </summary>
    [ObservableProperty]
    public partial ModuleTemperatureViewModel? CurrentModule { get; private set; }

    /// <summary>
    /// Rf ICの状態(右に表示しているモジュールのセンサ)
    /// </summary>
    [ObservableProperty]
    public partial RfIcStatusViewModel[] RfIcStatusItems { get; private set; } = [];

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RfIcStatusPanelViewModel(ModuleSelectionPanelViewModel selection)
    {
        _selection = selection;
        foreach (var kind in _selection.Kinds)
        {
            kind.PropertyChanged += OnSelectionChanged;
        }
        foreach (var group in _selection.Groups)
        {
            group.PropertyChanged += OnSelectionChanged;
        }
        Rebuild();
    }

    public void Update(IReadOnlyList<RfIcStatus> statuses)
    {
        foreach (var s in statuses.Where(x => x.Index <= RfIcStatusItems.Length))
        {
            RfIcStatusItems[s.Index - 1].Update(s);
        }
        CurrentModule?.Refresh();
    }

    [RelayCommand]
    private void SelectModule(ModuleTemperatureViewModel? module)
    {
        if (CurrentModule is not null)
        {
            CurrentModule.IsCurrent = false;
        }
        CurrentModule = module;
        if (module is not null)
        {
            module.IsCurrent = true;
        }
        RfIcStatusItems = module?.Sensors ?? [];
    }

    private void OnSelectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        Rebuild();
    }

    /// <summary>
    /// 選んでいる種類と系統から、格子を作り直す
    /// </summary>
    private void Rebuild()
    {
        var groups = _selection.Groups.Where(x => x.IsSelected).Select(x => x.Group).ToList();
        var kinds = _selection.Kinds.Where(x => x.IsSelected).Select(x => x.Kind).ToList();

        GroupNames = groups.Select(x => x.Name()).ToList();
        Rows = groups.Count == 0
            ? []
            : kinds.Select(kind => new ModuleTemperatureRowViewModel(
                    kind.Name(),
                    groups.Select(group => GetModule(kind, group)).ToList()))
                .ToList();
        HasModules = Rows.Count > 0;

        // 表示中のモジュールが格子に残っていれば保ち、無ければ先頭にする
        var cells = Rows.SelectMany(x => x.Cells).ToList();
        SelectModule(CurrentModule is not null && cells.Contains(CurrentModule) ? CurrentModule : cells.FirstOrDefault());
    }

    private ModuleTemperatureViewModel GetModule(ModuleKinds kind, ModuleGroups group)
    {
        if (!_modules.TryGetValue((kind, group), out var module))
        {
            module = new ModuleTemperatureViewModel(kind, group, CreateSampleSensors(kind, group));
            _modules.Add((kind, group), module);
        }
        return module;
    }

    /// <summary>
    /// モックの仮の温度を作る。センサの数はモジュールによって変わる(0～9個)。
    /// </summary>
    private static RfIcStatusViewModel[] CreateSampleSensors(ModuleKinds kind, ModuleGroups group)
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
                i, true, isHot ? i * 5.0M : random.Next(40, 60) / 2.0M, Threshold))
            .ToArray();
    }
}
