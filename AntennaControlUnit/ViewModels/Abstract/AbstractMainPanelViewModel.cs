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

namespace AntennaControlUnit.ViewModels;

public abstract partial class AbstractMainPanelViewModel : ObservableObject
{
    /// <summary>
    /// タイトル
    /// </summary>
    [ObservableProperty]
    public partial string WindowTitle { get; set; } = string.Empty;

    /// <summary>
    /// オプションメニュー
    /// </summary>
    public CollectionViewSource OptionMenuViewSource { get; private set; } = new();

    /// <summary>
    /// Visitコマンド
    /// </summary>
    public IAsyncRelayCommand VisitCommand { get; set; }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public AbstractMainPanelViewModel()
    { 
        VisitCommand = new AsyncRelayCommand(VisitAsync);
        var optionMenuItems = CreateOptionMenu();
        OptionMenuViewSource.Source　= optionMenuItems;
    }

    /// <summary>
    /// パネル遷移時(OnLoad)
    /// </summary>
    /// <returns></returns>
    protected abstract Task VisitAsync();

    /// <summary>
    /// パネル移動時(OnLeave)
    /// </summary>
    [RelayCommand]
    protected abstract void Leave();

    /// <summary>
    /// ウィンドウが閉じられるとき
    /// </summary>
    /// <param name="e"></param>
    [RelayCommand]
    protected abstract void Closing(CancelEventArgs e);

    /// <summary>
    /// 環境設定表示
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExecuteShowPreference))]
    protected abstract void ShowPreference();

    /// <summary>
    /// 環境設定が表示できるか
    /// </summary>
    /// <returns></returns>
    protected abstract bool CanExecuteShowPreference();

    /// <summary>
    /// 終了
    /// </summary>
    [RelayCommand]
    protected virtual void Exit()
    {
        Application.Current.MainWindow.Close();
    }

    /// <summary>
    /// オプションメニュー作成
    /// </summary>
    /// <returns></returns>
    protected virtual ObservableCollection<OptionMenuItem> CreateOptionMenu()
    {
        var result = new ObservableCollection<OptionMenuItem>()
        {
            new ()
            {
                Name = "環境設定",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.CogBox,
                Command = ShowPreferenceCommand
            },
            new ()
            {
                Name = "終了",
                IconKind = MaterialDesignThemes.Wpf.PackIconKind.ExitToApp,
                Command = ExitCommand
            }
        };
        return result;
    }
}
