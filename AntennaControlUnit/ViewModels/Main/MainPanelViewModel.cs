using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using AntennaControlUnit.Models;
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
    /// Windowクラス
    /// </summary>
    [ObservableProperty]
    public partial Window? Owner { get; set; } = null;

    protected IContentService ContentService { get; set; }

    [ObservableProperty]
    public partial ModuleSelectionPanelViewModel ModuleSelectionPanelViewModel { get; set; }

    [ObservableProperty]
    public partial RfIcStatusPanelViewModel RfIcStatusPanelViewModel { get; set; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public MainPanelViewModel(
        IContentService contentService,
        ModuleSelectionPanelViewModel moduleSelectionPanelViewModel,
        RfIcStatusPanelViewModel rfIcStatusPanelViewModel)
    { 
        ContentService = contentService;
        ModuleSelectionPanelViewModel = moduleSelectionPanelViewModel;
        RfIcStatusPanelViewModel = rfIcStatusPanelViewModel;

        VisitCommand = new AsyncRelayCommand(VisitAsync);
        var optionMenuItems = CreateOptionMenu();
        OptionMenuViewSource.Source　= optionMenuItems;
    }

    /// <inheritdoc/>
    protected override Task VisitAsync()
    {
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
}
