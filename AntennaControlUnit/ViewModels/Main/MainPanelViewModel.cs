using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using AntennaControlUnit.ViewModels.Main.Rev;
using AntennaControlUnit.ViewModels.Preference;
using AntennaControlUnit.Views.Preference;
using AntennaControlUnit.Views.Main;
using AntennaControlUnit.Views.Main.Rev;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using MwCommonTools.Controls.Enums;
using MwCommonTools.Services;

namespace AntennaControlUnit.ViewModels.Main;


/// <summary>
/// メインパネル用のViewModelの基底クラス
/// </summary>
public partial class MainPanelViewModel : AbstractMainPanelViewModel
{
    /// <summary>
    /// テストメニューのグループ名: 試験
    /// </summary>
    private const string TestMenuGroupTest = "Test";

    /// <summary>
    /// テストメニューのグループ名: 読み書き
    /// </summary>
    private const string TestMenuGroupWrite = "ReadWrite";

    /// <summary>
    /// テストメニューのグループ名: 切り替え。試験とは独立した機能
    /// </summary>
    private const string TestMenuGroupSwitch = "Switch";

    /// <summary>
    /// オプションメニューのグループ名: モック用の仮の項目
    /// </summary>
    private const string OptionMenuGroupMock = "Mock";

    /// <summary>
    /// Windowクラス
    /// </summary>
    [ObservableProperty]
    public partial Window? Owner { get; set; } = null;

    /// <summary>
    /// コンテンツサービス
    /// </summary>
    protected IContentService ContentService { get; set; }

    /// <summary>
    /// VNAパネル
    /// </summary>
    [ObservableProperty]
    public partial UserControl? VnaPanel { get; set; }

    /// <summary>
    /// テストパネル
    /// </summary>
    [ObservableProperty]
    public partial UserControl? TestPanel { get; set; }

    /// <summary>
    /// 中央パネル
    /// </summary>
    [ObservableProperty]
    public partial UserControl? CenterPanel { get; set; }

    /// <summary>
    /// モジュール選択パネルモデル
    /// </summary>
    [ObservableProperty]
    public partial ModuleSelectionPanelViewModel ModuleSelectionPanelViewModel { get; set; }

    /// <summary>
    /// RF-IC状態パネルモデル
    /// </summary>
    [ObservableProperty]
    public partial RfIcStatusPanelViewModel RfIcStatusPanelViewModel { get; set; }

    /// <summary>
    /// 選択しているメニュー
    /// </summary>
    [ObservableProperty]
    public partial OptionMenuItem? SelectedMenu { get; set; }

    partial void OnSelectedMenuChanged(OptionMenuItem? value)
    {
        if (value is OptionMenuItem item)
        {
            item.Command?.Execute(null);
        }
    }

    /// <summary>
    /// 補正値書込の操作パネルモデル
    /// </summary>
    private readonly WriteCorrectionValuesPanelViewModel writeCorrectionValuesPanelViewModel;

    /// <summary>
    /// テストメニュー
    /// </summary>
    public CollectionViewSource TestMenuSource { get; private set; } = new();

    private ObservableCollection<OptionMenuItem> TestMenuItems { get; set; }

    /// <summary>
    /// アプリ全体の状態。実行中は、画面の切り替えや機器の操作を押せなくするために使う
    /// </summary>
    public AppStatusModel AppStatus { get; }

    /// <summary>
    /// 画面の上部に出す警告
    /// </summary>
    private readonly WarningPanelViewModel warningPanel;

    /// <summary>
    /// モック用の「VNA設定エラー」のメニュー項目。チェックの有無をアイコンで見せる
    /// </summary>
    private OptionMenuItem? vnaFailureMenuItem;

    /// <summary>
    /// VNAの操作パネルモデル
    /// </summary>
    private readonly VnaControlPanelViewModel vnaControlPanelViewModel;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public MainPanelViewModel(
        IContentService contentService,
        AppStatusModel appStatus,
        WarningPanelViewModel warningPanel,
        ModuleSelectionPanelViewModel moduleSelectionPanelViewModel,
        RfIcStatusPanelViewModel rfIcStatusPanelViewModel,
        VnaControlPanelViewModel vnaControlPanelViewModel,
        WriteCorrectionValuesPanelViewModel writeCorrectionValuesPanelViewModel)
    {
        ContentService = contentService;
        AppStatus = appStatus;
        this.warningPanel = warningPanel;
        this.vnaControlPanelViewModel = vnaControlPanelViewModel;
        this.writeCorrectionValuesPanelViewModel = writeCorrectionValuesPanelViewModel;
        ModuleSelectionPanelViewModel = moduleSelectionPanelViewModel;
        RfIcStatusPanelViewModel = rfIcStatusPanelViewModel;

        // 電源とRFの状態が変わったら、環境設定を押せるかを見直す
        ModuleSelectionPanelViewModel.PropertyChanged += OnModuleSelectionChanged;
        RfIcStatusPanelViewModel.PropertyChanged += (_, _) => ShowPreferenceCommand.NotifyCanExecuteChanged();
        this.vnaControlPanelViewModel.PropertyChanged += (_, _) => ShowPreferenceCommand.NotifyCanExecuteChanged();

        VisitCommand = new AsyncRelayCommand(VisitAsync);
        var optionMenuItems = CreateOptionMenu();
        OptionMenuViewSource.Source　= optionMenuItems;
        OptionMenuViewSource.GroupDescriptions.Add(new PropertyGroupDescription(nameof(OptionMenuItem.Group)));

        TestMenuItems = CreateTestMenuItems();
        TestMenuSource.Source = TestMenuItems;

        // グループ単位で区切り線を出すため、グループ名でグループ分けする
        TestMenuSource.GroupDescriptions.Add(new PropertyGroupDescription(nameof(OptionMenuItem.Group)));

        RegisterRegion();
    }

    private void OnModuleSelectionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ModuleSelectionPanelViewModel.HasTemperatureError))
        {
            if (ModuleSelectionPanelViewModel.HasTemperatureError && ModuleSelectionPanelViewModel.IsRfIcPowerOn)
            {
                StopByTemperatureError();
            }
        }
        else if (e.PropertyName == nameof(ModuleSelectionPanelViewModel.IsRfIcPowerOn))
        {
            // 電源を入れ直したら、前に止めたことの警告は役目を終える
            if (ModuleSelectionPanelViewModel.IsRfIcPowerOn)
            {
                warningPanel.Clear(WarningKinds.Temperature);
            }
        }
        ShowPreferenceCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// 温度異常のため、RF-ICを止めて、止めたことを警告する。<br/>
    /// 電源がOFFのときの温度異常は、止めるものが無いため、温度の表示だけで知らせる
    /// </summary>
    private void StopByTemperatureError()
    {
        ModuleSelectionPanelViewModel.IsRfIcPowerOn = false;
        var sensor = RfIcStatusPanelViewModel.RfIcStatusItems.First(x => x.Status == DeviceStatus.NG);
        warningPanel.Show(
            WarningKinds.Temperature,
            $"センサ {sensor.Index} が {sensor.Temperature:0.0} ℃ になりました。RF-ICの電源とRFをOFFにしました。",
            canClose: true);
    }

    /// <inheritdoc/>
    protected override Task VisitAsync()
    {
        // 環境設定から戻ったときは、つなぎ直して監視を再開する。モックは、つながったものとして扱う
        RfIcStatusPanelViewModel.IsMonitoring = true;
        SelectedMenu = TestMenuItems[0];
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    protected override void Leave()
    {
        // 戻ってきたときは、パネルを作り直して最初のメニューから始める
        SelectedMenu = null;
        VnaPanel = null;
        TestPanel = null;
        CenterPanel = null;
    }

    /// <inheritdoc/>
    protected override void Closing(CancelEventArgs e)
    {
        if (AppStatus.IsBusy)
        {
            ContentService.ShowMessage(
                $"{AppStatus.RunningKind.Message()}\n中断してから終了してください。",
                title: AppStatus.WindowTitle,
                type: MessageDialogTypes.OK,
                status: MessageStatusTypes.Warning);
            e.Cancel = true;
        }
        else
        {
            var onItems = GetOnItemNames();
            if (0 < onItems.Count)
            {
                if (ConfirmTurnOffAndExit(onItems))
                {
                    TurnOffAll();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
    }

    /// <summary>
    /// ONになっている電源とRFの名前を返す
    /// </summary>
    private List<string> GetOnItemNames()
    {
        var result = new List<string>();
        if (vnaControlPanelViewModel.IsRfOutputOn)
        {
            result.Add("VNA RF出力");
        }
        if (ModuleSelectionPanelViewModel.IsRfIcRfOutputOn)
        {
            result.Add("RF-IC RF出力");
        }
        if (ModuleSelectionPanelViewModel.IsRfIcPowerOn)
        {
            result.Add("RF-IC 電源");
        }
        return result;
    }

    /// <summary>
    /// ONになっているものを見せて、OFFにして終了してよいかを確かめる
    /// </summary>
    /// <param name="onItems">ONになっているものの名前</param>
    /// <returns>終了するときはtrue</returns>
    private bool ConfirmTurnOffAndExit(List<string> onItems)
    {
        var list = string.Join("\n", onItems.Select(x => $"・{x}"));
        var result = ContentService.ShowMessage(
            $"次の項目がONになっています。\n\n{list}\n\nすべてOFFにして終了しますか？",
            title: AppStatus.WindowTitle,
            type: MessageDialogTypes.YesNo,
            status: MessageStatusTypes.Warning);
        return result == DialogResults.Yes;
    }

    /// <summary>
    /// VNAのRF、RF-ICのRF、RF-ICの電源の順にOFFにする
    /// </summary>
    private void TurnOffAll()
    {
        vnaControlPanelViewModel.IsRfOutputOn = false;
        // 電源をOFFにすると、先にRF出力もOFFになる
        ModuleSelectionPanelViewModel.IsRfIcPowerOn = false;
    }

    /// <inheritdoc/>
    protected override void ShowPreference()
    {
        // 本実装では、通信設定を変えられるように、ここで監視(ポーリング)を止める。
        // 再接続もやめるため、通信異常の警告は消す。温度異常の警告は、見たうえで移るため、消す
        warningPanel.Clear(WarningKinds.Communication);
        warningPanel.Clear(WarningKinds.Temperature);
        // メインウィンドウの中身を、環境設定に入れ替える
        ContentService.Navigate<PreferencePanel, PreferencePanelViewModel>(nameof(MainWindowViewModel.MainContent));
    }

    /// <summary>
    /// 環境設定が表示できるか。監視を止めるため、VNAかRF-ICがONの間は表示できない。<br/>
    /// ACUと通信できない間は、RF-ICの状態が分からない。通信設定を直せるように、ONとはみなさない
    /// </summary>
    protected override bool CanExecuteShowPreference()
    {
        var isRfIcOn = RfIcStatusPanelViewModel.IsMonitoring
            && (ModuleSelectionPanelViewModel.IsRfIcPowerOn || ModuleSelectionPanelViewModel.IsRfIcRfOutputOn);
        return !vnaControlPanelViewModel.IsRfOutputOn && !isRfIcOn;
    }

    /// <inheritdoc/>
    protected override ObservableCollection<OptionMenuItem> CreateOptionMenu()
    {
        var result = base.CreateOptionMenu();
        // 警告の見え方を確かめるための仮の項目。本実装では外し、監視の処理から出す
        result.Add(new OptionMenuItem()
        {
            Name = "温度異常（モック）",
            IconKind = MaterialDesignThemes.Wpf.PackIconKind.ThermometerAlert,
            Command = ToggleSampleTemperatureErrorCommand,
            Group = OptionMenuGroupMock
        });
        result.Add(new OptionMenuItem()
        {
            Name = "通信異常（モック）",
            IconKind = MaterialDesignThemes.Wpf.PackIconKind.LanDisconnect,
            Command = ToggleSampleCommunicationWarningCommand,
            Group = OptionMenuGroupMock
        });
        vnaFailureMenuItem = new OptionMenuItem()
        {
            Name = "VNA設定エラー（モック）",
            IconKind = MaterialDesignThemes.Wpf.PackIconKind.CheckboxBlankOutline,
            Command = ToggleSampleVnaFailureCommand,
            Group = OptionMenuGroupMock
        };
        result.Add(vnaFailureMenuItem);
        return result;
    }

    /// <summary>
    /// モックの仮の温度異常を、押すたびに発生、正常と切り替える
    /// </summary>
    [RelayCommand]
    private void ToggleSampleTemperatureError()
    {
        RfIcStatusPanelViewModel.IsTemperatureErrorSample = !RfIcStatusPanelViewModel.IsTemperatureErrorSample;
    }

    /// <summary>
    /// モックの仮の通信異常を、押すたびに発生、復旧と切り替える。
    /// 本実装では、ポーリングを続けて、つながったら自動で消す
    /// </summary>
    [RelayCommand]
    private void ToggleSampleCommunicationWarning()
    {
        RfIcStatusPanelViewModel.IsMonitoring = !RfIcStatusPanelViewModel.IsMonitoring;
        if (RfIcStatusPanelViewModel.IsMonitoring)
        {
            warningPanel.Clear(WarningKinds.Communication);
        }
        else
        {
            warningPanel.Show(
                WarningKinds.Communication,
                "ACUと通信できません。再接続しています。",
                canClose: false);
        }
    }

    /// <summary>
    /// VNAの設定を失敗させるかを切り替える。チェックが付いている間は、VNAの設定ボタンでエラーのダイアログが出る
    /// </summary>
    [RelayCommand]
    private void ToggleSampleVnaFailure()
    {
        vnaControlPanelViewModel.IsSettingFailureSample = !vnaControlPanelViewModel.IsSettingFailureSample;
        vnaFailureMenuItem!.IconKind = vnaControlPanelViewModel.IsSettingFailureSample
            ? MaterialDesignThemes.Wpf.PackIconKind.CheckboxMarkedOutline
            : MaterialDesignThemes.Wpf.PackIconKind.CheckboxBlankOutline;
    }

    private void RegisterRegion()
    {
        ContentService.RegisterRegion(nameof(VnaPanel), this);
        ContentService.RegisterRegion(nameof(TestPanel), this);
        ContentService.RegisterRegion(nameof(CenterPanel), this);
    }

    private ObservableCollection<OptionMenuItem> CreateTestMenuItems()
    {
        return
        [
            new OptionMenuItem()
            {
                Name = "REV",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.Rotate_3dVariant,
                Command = ShowRevTestCommand,
                Group = TestMenuGroupTest
            },
            new OptionMenuItem()
            {
                Name = "軸比補正",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.EllipseOutline,
                Command = ShowAxialRatioCorrectionTestCommand,
                Group = TestMenuGroupTest
            },
            new OptionMenuItem()
            {
                Name = "放射パターン",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.Radar,
                Command = ShowRadiationPatternTestCommand,
                Group = TestMenuGroupTest
            },
            new OptionMenuItem()
            {
                Name = "REV結果読込",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.BookOpenPageVariantOutline,
                Command = ShowRevResultCommand,
                Group = TestMenuGroupWrite
            },
            new OptionMenuItem()
            {
                Name = "補正値書込",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.Memory,
                Command = ShowWriteWriteCorrectionValuesCommand,
                Group = TestMenuGroupWrite
            },
            new OptionMenuItem()
            {
                Name = "偏波切替",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.SwapHorizontalCircleOutline,
                Command = ShowPolarizationSwitchCommand,
                Group = TestMenuGroupSwitch
            },
        ];
    }

    /// <summary>
    /// 右の列の上に出す、装置の操作パネルを切り替える
    /// </summary>
    /// <param name="showVna">VNAのパネルを出すか</param>
    private void ShowDevicePanels(bool showVna)
    {
        if (showVna)
        {
            ContentService.Navigate<VnaControlPanel, VnaControlPanelViewModel>(nameof(VnaPanel));
        }
        else
        {
            // 本実装では、VNAのRF出力がONのまま隠れないようにする(OFFにしてから隠すなど)
            VnaPanel = null;
        }
    }

    [RelayCommand]
    private void ShowRevTest()
    {
        ShowDevicePanels(showVna: true);
        ContentService.Navigate<RevTestControlPanel, RevTestPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<RevTestViewPanel, RevTestPanelViewModel>(nameof(CenterPanel));
    }

    [RelayCommand]
    private void ShowAxialRatioCorrectionTest()
    {
        ShowDevicePanels(showVna: true);
        ContentService.Navigate<AxialRatioCorrectionTestPanel, AxialRatioCorrectionTestPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<BeamSteeringViewPanel, AxialRatioCorrectionTestPanelViewModel>(nameof(CenterPanel));
    }

    [RelayCommand]
    private void ShowRadiationPatternTest()
    {
        ShowDevicePanels(showVna: true);
        ContentService.Navigate<RadiationPatternTestPanel, RadiationPatternTestPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<BeamSteeringViewPanel, RadiationPatternTestPanelViewModel>(nameof(CenterPanel));
    }

    [RelayCommand]
    private void ShowRevResult()
    {
        // 保存したデータを見る画面で、VNAは使わないため、隠す
        ShowDevicePanels(showVna: false);
        ContentService.Navigate<RevResultControlPanel, RevResultPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<RevResultViewPanel, RevResultPanelViewModel>(nameof(CenterPanel));
    }

    [RelayCommand]
    private void ShowWriteWriteCorrectionValues()
    {
        // 補正値の書込みにVNAは使わないため、隠す
        ShowDevicePanels(showVna: false);
        // 開いたときは選択を解除して、中央の表を空にする
        writeCorrectionValuesPanelViewModel.SelectedRow = null;
        ContentService.Navigate<WriteCorrectionValuesPanel, WriteCorrectionValuesPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<CorrectionTableViewPanel, WriteCorrectionValuesPanelViewModel>(nameof(CenterPanel));
    }

    [RelayCommand]
    private void ShowPolarizationSwitch()
    {
        // 偏波の切り替えにVNAは使わないため、隠す
        ShowDevicePanels(showVna: false);
        ContentService.Navigate<PolarizationSwitchPanel, PolarizationSwitchPanelViewModel>(nameof(TestPanel));
        // 中央に出すものは無い
        CenterPanel = null;
    }
}
