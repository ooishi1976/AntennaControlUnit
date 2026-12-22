using System.Windows;
using System.Windows.Controls;
using AntennaControlUnit.Simulator.ViewModels;

namespace AntennaControlUnit.Simulator;

/// <summary>
/// シミュレータの画面
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel viewModel = new();

    /// <summary>
    /// コンストラクタ<br/>
    /// 「--start」付きで起動すると、すべての機器の待ち受けを自動で始める
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        DataContext = viewModel;

        if (Environment.GetCommandLineArgs().Contains("--start"))
        {
            Loaded += (sender, e) => viewModel.StartAll();
        }
        Closed += (sender, e) => viewModel.Dispose();
    }

    /// <summary>
    /// ログが増えたら、最後の行が見えるように送る
    /// </summary>
    private void LogText_TextChanged(object sender, TextChangedEventArgs e)
    {
        ((TextBox)sender).ScrollToEnd();
    }
}
