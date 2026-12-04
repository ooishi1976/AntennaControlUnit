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
using AntennaControlUnit.Models;
using AntennaControlUnit.ViewModels.Main.Rev;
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
    /// テストメニューのグループ名: 書込み
    /// </summary>
    private const string TestMenuGroupWrite = "Write";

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
    /// RF-ICパネル
    /// </summary>
    [ObservableProperty]
    public partial UserControl? RfIcPanel { get; set; }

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
    /// REV試験の操作パネルモデル
    /// </summary>
    private readonly RevTestPanelViewModel revTestPanelViewModel;

    /// <summary>
    /// 素子マップのモデル
    /// </summary>
    private readonly ElementMapPanelViewModel elementMapPanelViewModel;

    /// <summary>
    /// テストメニュー
    /// </summary>
    public CollectionViewSource TestMenuSource { get; private set; } = new();

    private ObservableCollection<OptionMenuItem> TestMenuItems { get; set; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public MainPanelViewModel(
        IContentService contentService,
        ModuleSelectionPanelViewModel moduleSelectionPanelViewModel,
        RfIcStatusPanelViewModel rfIcStatusPanelViewModel,
        WriteCorrectionValuesPanelViewModel writeCorrectionValuesPanelViewModel,
        RevTestPanelViewModel revTestPanelViewModel,
        ElementMapPanelViewModel elementMapPanelViewModel)
    {
        ContentService = contentService;
        this.elementMapPanelViewModel = elementMapPanelViewModel;
        this.writeCorrectionValuesPanelViewModel = writeCorrectionValuesPanelViewModel;
        this.revTestPanelViewModel = revTestPanelViewModel;
        ModuleSelectionPanelViewModel = moduleSelectionPanelViewModel;
        RfIcStatusPanelViewModel = rfIcStatusPanelViewModel;

        VisitCommand = new AsyncRelayCommand(VisitAsync);
        var optionMenuItems = CreateOptionMenu();
        OptionMenuViewSource.Source　= optionMenuItems;

        TestMenuItems = CreateTestMenuItems();
        TestMenuSource.Source = TestMenuItems;

        // グループ単位で区切り線を出すため、グループ名でグループ分けする
        TestMenuSource.GroupDescriptions.Add(new PropertyGroupDescription(nameof(OptionMenuItem.Group)));

        RegisterRegion();
    }

    /// <inheritdoc/>
    protected override Task VisitAsync()
    {
        SelectedMenu = TestMenuItems[0];
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    protected override void Leave()
    {

    }

    /// <inheritdoc/>
    protected override void Closing(CancelEventArgs e)
    {

    }

    /// <inheritdoc/>
    protected override void ShowPreference()
    {

    }

    /// <inheritdoc/>
    protected override bool CanExecuteShowPreference()
    {
        return true;
    }

    private void RegisterRegion()
    {
        ContentService.RegisterRegion(nameof(VnaPanel), this);
        ContentService.RegisterRegion(nameof(RfIcPanel), this);
        ContentService.RegisterRegion(nameof(TestPanel), this);
        ContentService.RegisterRegion(nameof(CenterPanel), this);
        ContentService.RegisterRegion(nameof(RevTestPanelViewModel.RevMapPanel), revTestPanelViewModel);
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
                Name = "補正値書込",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.Memory,
                Command = ShowWriteWriteCorrectionValuesCommand,
                Group = TestMenuGroupWrite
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
        ContentService.Navigate<RfIcControlPanel, RfIcControlPanelViewModel>(nameof(RfIcPanel));
    }

    [RelayCommand]
    private void ShowRevTest()
    {
        ShowDevicePanels(showVna: true);
        elementMapPanelViewModel.IsRevGraphVisible = true;
        ContentService.Navigate<RevTestPanel, RevTestPanelViewModel>(nameof(TestPanel));
        // 素子マップは1つを使い回すため、中央から外れてから、REVの中央パネルの中に入れる
        ContentService.Navigate<RevCenterPanel, RevTestPanelViewModel>(nameof(CenterPanel));
        ContentService.Navigate<ElementMapPanel, ElementMapPanelViewModel>(nameof(RevTestPanelViewModel.RevMapPanel));
    }

    /// <summary>
    /// 素子マップを、REVの中央パネルから外す。ほかの試験の中央に出す前に呼ぶ
    /// </summary>
    private void ReleaseRevMapPanel()
    {
        elementMapPanelViewModel.IsRevGraphVisible = false;
        revTestPanelViewModel.RevMapPanel = null;
    }

    [RelayCommand]
    private void ShowAxialRatioCorrectionTest()
    {
        ShowDevicePanels(showVna: true);
        ReleaseRevMapPanel();
        ContentService.Navigate<AxialRatioCorrectionTestPanel, AxialRatioCorrectionTestPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<ElementMapPanel, ElementMapPanelViewModel>(nameof(CenterPanel));
    }

    [RelayCommand]
    private void ShowRadiationPatternTest()
    {
        ShowDevicePanels(showVna: true);
        ReleaseRevMapPanel();
        ContentService.Navigate<RadiationPatternTestPanel, RadiationPatternTestPanelViewModel>(nameof(TestPanel));
        ContentService.Navigate<ElementMapPanel, ElementMapPanelViewModel>(nameof(CenterPanel));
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
}
