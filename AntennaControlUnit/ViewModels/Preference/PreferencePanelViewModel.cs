using System.ComponentModel;
using System.Windows;
using AntennaControlUnit.Views.Main;
using AntennaControlUnit.ViewModels.Main;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MwCommonTools.Services;

namespace AntennaControlUnit.ViewModels.Preference;

/// <summary>
/// 環境設定のViewModel。メインウィンドウの中身を、メイン画面と入れ替えて表示する。
/// モックのため、値は保存せず、アプリを動かしている間だけ持つ。
/// </summary>
public partial class PreferencePanelViewModel : ObservableObject
{
    /// <summary>
    /// タイトル
    /// </summary>
    public string WindowTitle { get; } =
        Application.Current.Resources["PreferenceWindowTitle"] as string ?? string.Empty;

    public VisaSettingsViewModel Vna { get; }

    public SerialSettingsViewModel MockAcu { get; }

    public FileSettingsViewModel Files { get; }

    public MonitorSettingsViewModel Monitor { get; }

    private readonly IContentService contentService;

    public PreferencePanelViewModel(
        IContentService contentService,
        VisaSettingsViewModel vna,
        SerialSettingsViewModel mockAcu,
        FileSettingsViewModel files,
        MonitorSettingsViewModel monitor)
    {
        this.contentService = contentService;
        Vna = vna;
        MockAcu = mockAcu;
        Files = files;
        Monitor = monitor;

        // 入力エラーがある間は、戻れないようにする
        vna.ErrorsChanged += OnErrorsChanged;
        mockAcu.ErrorsChanged += OnErrorsChanged;
        monitor.ErrorsChanged += OnErrorsChanged;
    }

    private void OnErrorsChanged(object? sender, DataErrorsChangedEventArgs e)
    {
        MoveBackCommand.NotifyCanExecuteChanged();
    }

    private bool CanMoveBack() => !Vna.HasErrors && !MockAcu.HasErrors && !Monitor.HasErrors;

    /// <summary>
    /// メイン画面に戻る
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanMoveBack))]
    private void MoveBack()
    {
        contentService.Navigate<MainPanel, MainPanelViewModel>(nameof(MainWindowViewModel.MainContent));
    }
}
