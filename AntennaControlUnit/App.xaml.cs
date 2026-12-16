using System.Configuration;
using System.Data;
using System.Windows;
using AntennaControlUnit.Services;
using AntennaControlUnit.Shared;
using AntennaControlUnit.ViewModels;
using AntennaControlUnit.ViewModels.Main;
using AntennaControlUnit.ViewModels.Main.Rev;
using AntennaControlUnit.ViewModels.Preference;
using AntennaControlUnit.Views;
using AntennaControlUnit.Views.Main;
using AntennaControlUnit.Views.Main.Rev;
using AntennaControlUnit.Views.Preference;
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
        services.AddTransient<RevTestControlPanel>();
        services.AddTransient<RevResultControlPanel>();
        services.AddTransient<AxialRatioCorrectionTestPanel>();
        services.AddTransient<RadiationPatternTestPanel>();
        services.AddTransient<WriteCorrectionValuesPanel>();
        services.AddTransient<CorrectionTableViewPanel>();
        services.AddTransient<BeamSteeringViewPanel>();
        services.AddTransient<RevTestViewPanel>();
        services.AddTransient<RevResultViewPanel>();
        services.AddTransient<PreferencePanel>();
        services.AddTransient<PolarizationSwitchPanel>();

        // 環境設定。値はアプリを動かしている間、保持する
        services.AddSingleton<PreferencePanelViewModel>();
        services.AddSingleton<VisaSettingsViewModel>();
        services.AddSingleton<SerialSettingsViewModel>();
        services.AddSingleton<FileSettingsViewModel>();
        services.AddSingleton<MonitorSettingsViewModel>();

        // VM
        services.AddSingleton<AppStatusModel>();
        services.AddSingleton<WarningPanelViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainPanelViewModel>();
        services.AddSingleton<ModuleSelectionPanelViewModel>();
        services.AddSingleton<VnaControlPanelViewModel>();
        services.AddSingleton<RfIcStatusPanelViewModel>();
        services.AddSingleton<RevTestPanelViewModel>();
        services.AddSingleton<RevResultPanelViewModel>();
        services.AddSingleton<AxialRatioCorrectionTestPanelViewModel>();
        services.AddSingleton<RadiationPatternTestPanelViewModel>();
        // ビーム走査の部品は、使う試験パネルごとに別のインスタンスにする
        services.AddTransient<BeamSteeringControlViewModel>();
        // Middle ICの指定値は、軸比補正と放射パターンで共通
        services.AddSingleton<MiddleIcPanelViewModel>();
        services.AddSingleton<WriteCorrectionValuesPanelViewModel>();
        services.AddSingleton<PolarizationSwitchPanelViewModel>();

        // サービス
        services.AddSingleton<TestResultFileStore>();
    }
}

