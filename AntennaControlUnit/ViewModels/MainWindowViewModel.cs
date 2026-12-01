using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using AntennaControlUnit.ViewModels.Main;
using AntennaControlUnit.Views;
using AntennaControlUnit.Views.Main;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.Logging;
using MwCommonTools.Services;

namespace AntennaControlUnit.ViewModels;

public partial class MainWindowViewModel : AbstractMainWindowViewModel
{
    /// <summary>
    /// アプリ状態
    /// </summary>
    public AppStatusModel AppStatus { get; private set; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="appStatusModel"></param>
    /// <param name="contentService"></param>
    /// <param name="loggerFactory"></param>
    public MainWindowViewModel(
        AppStatusModel appStatusModel,
        IContentService contentService,
        ILoggerFactory loggerFactory) : base(contentService, loggerFactory)
    {
        AppStatus = appStatusModel;
    }

    protected override void Closing(CancelEventArgs e)
    {
        if (Ioc.Default.GetService<MainPanelViewModel>() is MainPanelViewModel mainPanelViewModel)
        {
            // 終了処理の呼び出し
            mainPanelViewModel.ClosingCommand.Execute(e);
        }
    }

    protected override void NavigateMainContent()
    {
        AppStatus.WindowTitle = Title;
        AppStatus.MainWindow = Owner;
        ContentService.Navigate<MainPanel, MainPanelViewModel>(nameof(MainContent));
    }

}
