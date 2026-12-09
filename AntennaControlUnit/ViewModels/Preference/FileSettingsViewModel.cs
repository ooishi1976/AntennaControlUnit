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
    /// 試験データの保存先フォルダ
    /// </summary>
    [ObservableProperty]
    public partial string DataFolder { get; set; } = string.Empty;

    /// <summary>
    /// パラメータファイル(.ini)
    /// </summary>
    [ObservableProperty]
    public partial string ParameterFile { get; set; } = string.Empty;

    [RelayCommand]
    private void SelectDataFolder()
    {
        var dialog = new OpenFolderDialog() { InitialDirectory = DataFolder };
        if (dialog.ShowDialog() == true)
        {
            DataFolder = dialog.FolderName;
        }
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
}
