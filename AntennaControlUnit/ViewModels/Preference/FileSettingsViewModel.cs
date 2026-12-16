using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;

namespace AntennaControlUnit.ViewModels.Preference;

/// <summary>
/// ファイルの置き場所の設定
/// </summary>
public partial class FileSettingsViewModel : ObservableObject
{
    /// <summary>
    /// 試験結果ファイルの保存先フォルダ
    /// </summary>
    [ObservableProperty]
    public partial string TestResultFolder { get; set; } = string.Empty;

    /// <summary>
    /// 初期位相ファイルを置いてあるフォルダ
    /// </summary>
    [ObservableProperty]
    public partial string InitialPhaseFolder { get; set; } = string.Empty;

    /// <summary>
    /// 放射パターン測定データを置いてあるフォルダ
    /// </summary>
    [ObservableProperty]
    public partial string RadiationPatternFolder { get; set; } = string.Empty;

    /// <summary>
    /// パラメータファイル(.ini)
    /// </summary>
    [ObservableProperty]
    public partial string ParameterFile { get; set; } = string.Empty;

    [RelayCommand]
    private void SelectTestResultFolder()
    {
        TestResultFolder = SelectFolder(TestResultFolder);
    }

    [RelayCommand]
    private void SelectInitialPhaseFolder()
    {
        InitialPhaseFolder = SelectFolder(InitialPhaseFolder);
    }

    [RelayCommand]
    private void SelectRadiationPatternFolder()
    {
        RadiationPatternFolder = SelectFolder(RadiationPatternFolder);
    }

    [RelayCommand]
    private void SelectParameterFile()
    {
        var dialog = new OpenFileDialog() { Filter = "パラメータファイル (*.ini)|*.ini|すべてのファイル (*.*)|*.*" };
        if (dialog.ShowDialog() == true)
        {
            ParameterFile = dialog.FileName;
        }
    }

    /// <summary>
    /// フォルダを選ぶダイアログを出す。取り消したときは、今のフォルダのままにする。
    /// </summary>
    private static string SelectFolder(string currentFolder)
    {
        var dialog = new OpenFolderDialog() { InitialDirectory = currentFolder };

        return dialog.ShowDialog() == true ? dialog.FolderName : currentFolder;
    }
}
