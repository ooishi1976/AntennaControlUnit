using System.Collections.Generic;
using System.Threading.Tasks;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 対象のアンテナモジュールを選ぶパネルのViewModel。G01は1台だけを選ぶ
/// </summary>
public partial class ModuleSelectionPanelViewModel : ObservableObject
{
    /// <summary>
    /// 偏波の切替にかかる時間[ms]。モックの仮の値
    /// </summary>
    private const int SwitchPolarizationDelayMs = 5000;

    /// <summary>
    /// アプリ全体の状態。偏波の切替中を知らせる
    /// </summary>
    private readonly AppStatusModel appStatus;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public ModuleSelectionPanelViewModel(AppStatusModel appStatus)
    {
        this.appStatus = appStatus;
    }

    /// <summary>
    /// モジュール種類の選択肢
    /// </summary>
    public Dictionary<ModuleKinds, string> ModuleKindItems { get; } = new()
    {
        { ModuleKinds.Kind1, ModuleKinds.Kind1.Name() },
        { ModuleKinds.Kind2, ModuleKinds.Kind2.Name() },
        { ModuleKinds.Kind3, ModuleKinds.Kind3.Name() },
        { ModuleKinds.Kind4, ModuleKinds.Kind4.Name() },
    };

    /// <summary>
    /// 系統の選択肢
    /// </summary>
    public Dictionary<ModuleGroups, string> ModuleGroupItems { get; } = new()
    {
        { ModuleGroups.Group1, ModuleGroups.Group1.Name() },
        { ModuleGroups.Group2, ModuleGroups.Group2.Name() },
        { ModuleGroups.Group3, ModuleGroups.Group3.Name() },
        { ModuleGroups.Group4, ModuleGroups.Group4.Name() },
        { ModuleGroups.Group5, ModuleGroups.Group5.Name() },
    };

    /// <summary>
    /// 選んでいる種類
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsKaBand))]
    [NotifyPropertyChangedFor(nameof(SelectedPolarization))]
    public partial ModuleKinds SelectedKind { get; set; } = ModuleKinds.Kind1;

    /// <summary>
    /// 選んでいる系統
    /// </summary>
    [ObservableProperty]
    public partial ModuleGroups SelectedGroup { get; set; } = ModuleGroups.Group1;

    /// <summary>
    /// 偏波の選択肢
    /// </summary>
    public Dictionary<PolarizationTypes, string> PolarizationItems { get; } = new()
    {
        { PolarizationTypes.LeftHanded, PolarizationTypes.LeftHanded.Name() },
        { PolarizationTypes.RightHanded, PolarizationTypes.RightHanded.Name() },
    };

    /// <summary>
    /// 種類ごとに選んでいる偏波。送信と受信を個別に切り替えるため、種類ごとに覚えておく(要求機能 6-5)
    /// </summary>
    private readonly Dictionary<ModuleKinds, PolarizationTypes> polarizations = new()
    {
        { ModuleKinds.Kind1, PolarizationTypes.LeftHanded },
        { ModuleKinds.Kind2, PolarizationTypes.LeftHanded },
        { ModuleKinds.Kind3, PolarizationTypes.LeftHanded },
        { ModuleKinds.Kind4, PolarizationTypes.LeftHanded },
    };

    /// <summary>
    /// 選んでいる種類の偏波。選ぶだけでは切り替わらず、切替の操作で装置に入れる
    /// </summary>
    public PolarizationTypes SelectedPolarization
    {
        get => polarizations[SelectedKind];
        set
        {
            polarizations[SelectedKind] = value;
            OnPropertyChanged();
        }
    }

    /// <summary>
    /// 偏波の切替中か。終わるまで、試験などの操作をできなくする
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SwitchingPolarizationText))]
    public partial bool IsSwitchingPolarization { get; set; } = false;

    partial void OnIsSwitchingPolarizationChanged(bool value)
    {
        appStatus.RunningKind = value ? RunningKinds.PolarizationSwitch : RunningKinds.None;
    }

    /// <summary>
    /// 偏波の切替中に出す文
    /// </summary>
    public string SwitchingPolarizationText => $"偏波を{SelectedPolarization.Name()}に切り替えています";

    /// <summary>
    /// 選んでいる偏波に切り替える。同じ偏波を、もう一度入れ直すこともできる。
    /// 切替の方法と時間が未定のため、モックでは装置に送らず、一定の時間のあと、切り替わったものとして扱う。
    /// 途中で止めると、一部のportだけ切り替わった状態になりうるため、中断は用意しない
    /// </summary>
    [RelayCommand]
    private async Task SwitchPolarizationAsync()
    {
        IsSwitchingPolarization = true;
        await Task.Delay(SwitchPolarizationDelayMs);
        IsSwitchingPolarization = false;
    }

    /// <summary>
    /// 選んでいるモジュールがKa帯か。偏波を切り替えられるのはKa帯だけ
    /// </summary>
    public bool IsKaBand => SelectedKind is ModuleKinds.Kind1 or ModuleKinds.Kind2;

    /// <summary>
    /// RF-ICの電源がONか
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanOperateRfIcPower))]
    public partial bool IsRfIcPowerOn { get; set; } = false;

    partial void OnIsRfIcPowerOnChanging(bool value)
    {
        // 電源を切るときは、先にRF出力を切る
        if (!value)
        {
            IsRfIcRfOutputOn = false;
        }
    }

    /// <summary>
    /// RF-ICのRF出力がONか。電源がONの間だけ、ONにできる
    /// </summary>
    [ObservableProperty]
    public partial bool IsRfIcRfOutputOn { get; set; } = false;

    /// <summary>
    /// 選んでいるモジュールが温度異常か。温度を監視する側が知らせる
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanOperateRfIcPower))]
    public partial bool HasTemperatureError { get; set; } = false;

    /// <summary>
    /// RF-ICの電源を操作できるか。温度異常の間は、ONにできない。OFFにする操作は、いつでもできる
    /// </summary>
    public bool CanOperateRfIcPower => IsRfIcPowerOn || !HasTemperatureError;
}
