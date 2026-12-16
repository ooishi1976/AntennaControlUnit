using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MwCommonTools.Controls.Enums;
using MwCommonTools.Services;
using System.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// VNAの設定と操作のパネルのViewModel。全ての試験の画面で共用する。
/// </summary>
public partial class VnaControlPanelViewModel : AbstractValidatableViewModel
{
    /// <summary>
    /// 値が入っていないときの、要約の表示
    /// </summary>
    private const string EmptyText = "---";

    /// <summary>
    /// 設定を送ってから、確認できるまでの待ち時間[ms]。モックのため、仮の時間
    /// </summary>
    private const int SendDelayMs = 500;

    /// <summary>
    /// 周波数[MHz]の初期値。動作周波数の範囲の真ん中。仮の値
    /// </summary>
    private const string DefaultFrequency = "30000";

    /// <summary>
    /// 出力電力[dBm]の初期値。仮の値
    /// </summary>
    private const string DefaultOutputPower = "0";

    /// <summary>
    /// 周波数[MHz]の範囲。DUT諸元1-3の動作周波数 25～35 GHz(LSB 1 MHz)
    /// </summary>
    private static readonly Limits FrequencyLimits = new(25000, 35000);

    /// <summary>
    /// 出力電力[dBm]の範囲。仕様に無いため、仮の広い値にしてある。決まったらここだけ直す
    /// </summary>
    private static readonly Limits OutputPowerLimits = new(-999, 999);

    /// <summary>
    /// コンテンツサービス。ダイアログを出すときに使う
    /// </summary>
    private readonly IContentService contentService;

    /// <summary>
    /// アプリ全体の状態。ダイアログのタイトルに使う
    /// </summary>
    private readonly AppStatusModel appStatus;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public VnaControlPanelViewModel(IContentService contentService, AppStatusModel appStatus)
    {
        this.contentService = contentService;
        this.appStatus = appStatus;

        // 入力エラーがある間は、設定を送れないようにする
        ErrorsChanged += OnErrorsChanged;

        // 初期値を入れて、入力の検査と、数値への変換を通す
        Frequency = DefaultFrequency;
        OutputPower = DefaultOutputPower;
    }

    private void OnErrorsChanged(object? sender, DataErrorsChangedEventArgs e)
    {
        SendSettingCommand.NotifyCanExecuteChanged();
    }

    private bool CanSendSetting() => !HasErrors;

    /// <summary>
    /// VNA設定の枠を展開しているか。画面を切り替えて、パネルを作り直しても保つ
    /// </summary>
    [ObservableProperty]
    public partial bool IsSettingExpanded { get; set; } = true;

    /// <summary>
    /// VNAのRF出力がONか。画面を切り替えて、パネルを作り直しても保つ
    /// </summary>
    [ObservableProperty]
    public partial bool IsRfOutputOn { get; set; } = false;

    /// <summary>
    /// 設定を失敗させるか。エラーの見え方を確かめるための、モック用の仮の印
    /// </summary>
    public bool IsSettingFailureSample { get; set; } = false;

    /// <summary>
    /// 入力した周波数[MHz]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SettingSummary))]
    public partial string Frequency { get; set; } = string.Empty;

    partial void OnFrequencyChanged(string value)
    {
        var isValid = ValidateInteger(value, FrequencyLimits, nameof(Frequency));

        FrequencyMhz = isValid ? int.Parse(value) : null;
    }

    /// <summary>
    /// 入力した出力電力[dBm]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SettingSummary))]
    public partial string OutputPower { get; set; } = string.Empty;

    partial void OnOutputPowerChanged(string value)
    {
        var isValid = ValidateNumeric(value, OutputPowerLimits, nameof(OutputPower));

        OutputPowerDbm = isValid ? decimal.Parse(value) : null;
    }

    /// <summary>
    /// 周波数[MHz]。入力が正しいときだけ値が入る
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFrequencyApplied))]
    public partial int? FrequencyMhz { get; private set; }

    /// <summary>
    /// 出力電力[dBm]。入力が正しいときだけ値が入る
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOutputPowerApplied))]
    public partial decimal? OutputPowerDbm { get; private set; }

    /// <summary>
    /// VNAに設定して、確認できた周波数[MHz]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsFrequencyApplied))]
    public partial int? AppliedFrequencyMhz { get; private set; }

    /// <summary>
    /// VNAに設定して、確認できた出力電力[dBm]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOutputPowerApplied))]
    public partial decimal? AppliedOutputPowerDbm { get; private set; }

    /// <summary>
    /// 入力している周波数が、VNAに設定して確認できた値と同じか。入力を変えると、外れる
    /// </summary>
    public bool IsFrequencyApplied => FrequencyMhz is not null && FrequencyMhz == AppliedFrequencyMhz;

    /// <summary>
    /// 入力している出力電力が、VNAに設定して確認できた値と同じか。入力を変えると、外れる
    /// </summary>
    public bool IsOutputPowerApplied => OutputPowerDbm is not null && OutputPowerDbm == AppliedOutputPowerDbm;

    /// <summary>
    /// VNA設定の枠を畳んだときに見せる要約
    /// </summary>
    public string SettingSummary => $"{ToDisplay(Frequency)} MHz / {ToDisplay(OutputPower)} dBm";

    /// <summary>
    /// 入力した周波数と出力電力を、VNAに設定する。
    /// モックのため、一定の時間のあと、設定できたものとして扱う。
    /// 失敗は、ユーザの操作の結果のため、上部の警告ではなくダイアログで知らせる
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanSendSetting))]
    private async Task SendSettingAsync()
    {
        var frequency = FrequencyMhz;
        var outputPower = OutputPowerDbm;

        await Task.Delay(SendDelayMs);

        if (IsSettingFailureSample)
        {
            // VNAの今の値が分からないため、設定済みのチェックマークを消す
            AppliedFrequencyMhz = null;
            AppliedOutputPowerDbm = null;
            contentService.ShowMessage(
                "VNAに設定できませんでした。",
                title: appStatus.WindowTitle,
                type: MessageDialogTypes.OK,
                status: MessageStatusTypes.Error);
        }
        else
        {
            // 本実装では、設定を送ったあとに Query で値を読み戻し、一致したら確認できたものとする
            AppliedFrequencyMhz = frequency ?? AppliedFrequencyMhz;
            AppliedOutputPowerDbm = outputPower ?? AppliedOutputPowerDbm;
        }
    }

    private static string ToDisplay(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? EmptyText : value;
    }
}
