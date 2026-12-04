using System.Configuration;
using System.Data;
using System.Windows;
using AntennaControlUnit.Services;
using AntennaControlUnit.Shared;
using AntennaControlUnit.ViewModels;
using AntennaControlUnit.ViewModels.Main;
using AntennaControlUnit.ViewModels.Main.Rev;
using AntennaControlUnit.Views;
using AntennaControlUnit.Views.Main;
using AntennaControlUnit.Views.Main.Rev;
using Microsoft.Extensions.DependencyInjection;

namespace AntennaControlUnit;
/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : AppBase
{
    /// <inheritdoc/>
    protected override string GetSemaphoreName() => "AntennaControlUnit";

    /// <inheritdoc/>
    protected override Type GetWindowClass() => typeof(MainWindow);

    /// <inheritdoc/>
    protected override Type GetWindowModelClass() => typeof(MainWindowViewModel);

    /// <inheritdoc/>
    protected override void RegisterLogger(IServiceCollection services) => LoggingSetup.Register(services);

    /// <inheritdoc/>
    protected override void RegisterViews(ServiceCollection services)
    {
        // View
        services.AddTransient<MainWindow>();
        services.AddTransient<MainPanel>();
        services.AddTransient<VnaControlPanel>();
        services.AddTransient<RfIcControlPanel>();
        services.AddTransient<RevTestPanel>();
        services.AddTransient<AxialRatioCorrectionTestPanel>();
        services.AddTransient<RadiationPatternTestPanel>();
        services.AddTransient<WriteCorrectionValuesPanel>();
        services.AddTransient<CorrectionTableViewPanel>();
        // 素子マップは作り直すと時間がかかるため、1つを使い回す
        services.AddSingleton<ElementMapPanel>();
        // REVの中央は、グラフと仕切りの幅を保つため、1つを使い回す
        services.AddSingleton<RevCenterPanel>();

        // VM
        services.AddSingleton<AppStatusModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainPanelViewModel>();
        services.AddSingleton<ModuleSelectionPanelViewModel>();
        services.AddSingleton<VnaControlPanelViewModel>();
        services.AddSingleton<RfIcControlPanelViewModel>();
        services.AddSingleton<RfIcStatusPanelViewModel>();
        services.AddSingleton<RevTestPanelViewModel>();
        services.AddSingleton<AxialRatioCorrectionTestPanelViewModel>();
        services.AddSingleton<RadiationPatternTestPanelViewModel>();
        // ビーム走査の部品は、使う試験パネルごとに別のインスタンスにする
        services.AddTransient<BeamSteeringControlViewModel>();
        services.AddSingleton<WriteCorrectionValuesPanelViewModel>();
        services.AddSingleton<ElementMapPanelViewModel>();

        // サービス
        services.AddSingleton<TestResultFileStore>();
    }
}

