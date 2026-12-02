using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using AntennaControlUnit.WindowMessages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.Logging;
using MwCommonTools.Services;
using MwCommonTools.Utils;

namespace AntennaControlUnit.ViewModels;

/// <summary>
/// MainWindow用のViewModelの基底クラス
/// </summary>
public abstract partial class AbstractMainWindowViewModel : ObservableObject
{
    /// <summary>
    /// ウィンドウ幅
    /// </summary>
    [ObservableProperty]
    public partial int Width { get; set; } = 1600;

    /// <summary>
    /// ウィンドウ高さ
    /// </summary>
    [ObservableProperty]
    public partial int Height { get; set; } = 1000;

    /// <summary>
    /// ウィンドウタイトル
    /// </summary>
    [ObservableProperty]
    public partial string Title { get; set; } = "Antenna Control Unit";

    /// <summary>
    /// デフォルトフォント
    /// </summary>
    [ObservableProperty]
    public partial FontFamily DefaultFont { get; set; }

    /// <summary>
    /// デフォルトフォントサイズ
    /// </summary>
    [ObservableProperty]
    public partial int DefaultFontSize { get; set; }

    /// <summary>
    /// カルチャ言語
    /// </summary>
    [ObservableProperty]
    public partial XmlLanguage? CultureLang { get; set; } = null;

    /// <summary>
    /// メインコンテンツ
    /// </summary>
    [ObservableProperty]
    public partial UserControl? MainContent { get; set; }

    /// <summary>
    /// オーナーウィンドウ
    /// </summary>
    [ObservableProperty]
    public partial Window? Owner { get; set; }

    /// <summary>
    /// コンテンツサービス
    /// </summary>
    protected IContentService ContentService { get; private set; }

    /// <summary>
    /// ロガー
    /// </summary>
    protected ILogger Logger { get; private set; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="contentService"></param>
    public AbstractMainWindowViewModel(
        IContentService contentService,
        //IPreferenceService preferenceService,
        ILoggerFactory loggerFactory)
    {
        ContentService = contentService;
        Logger = loggerFactory.CreateLogger(GetType());

        DefaultFont = ResUtils.GetAppResourceOrDefault("DefaultFontFamily", Fonts.SystemFontFamilies.First());
        DefaultFontSize = ResUtils.GetAppResourceOrDefault("DefaultFontSize", 12);
        CultureLang = XmlLanguage.GetLanguage(System.Globalization.CultureInfo.CurrentCulture.IetfLanguageTag);
    }

    /// <summary>
    /// リージョン登録
    /// </summary>
    protected virtual void RegisterRegions()
    {
        ContentService.RegisterRegion(nameof(MainContent), this);
    }

    /// <summary>
    /// Window終了
    /// </summary>
    [RelayCommand]
    private void Close()
    {
        WeakReferenceMessenger.Default.Send(new ShutdownRequestMessage());
    }

    /// <summary>
    /// Window終了
    /// </summary>
    [RelayCommand]
    protected abstract void Closing(CancelEventArgs e);

    /// <summary>
    /// StartUp
    /// </summary>
    [RelayCommand]
    private void StartUp()
    {
        var appName = Application.Current.Resources["AppName"];
        var windowTitle = Application.Current.Resources["WindowTitle"];
        if (Assembly.GetEntryAssembly() is Assembly assembly)
        {
            var assemblyName = assembly.GetName();
            string title;
            if (windowTitle == null && appName == null)
            {
                title = $"{assemblyName.Name} {assemblyName.Version}";
            }
            else if (windowTitle == null) 
            { 
                title = $"{appName} {assemblyName.Version}";
            }
            else
            {
                title = $"{windowTitle} {assemblyName.Version}";
            }
            Application.Current.Resources["WindowTitle"] = windowTitle;
            Title = title;
        }
        else
        {
            if (windowTitle != null)
            {
                Title = $"{windowTitle}";
            }
            else if (appName != null)
            {
                Title = $"{appName}";
                Application.Current.Resources["WindowTitle"] = Title;
            }
        }

        // リージョン登録
        RegisterRegions();
        // メインコンテンツ呼び出し
        NavigateMainContent();
    }

    protected abstract void NavigateMainContent();
}
