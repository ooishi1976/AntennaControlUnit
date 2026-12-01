using System.Configuration;
using System.Data;
using System.Windows;
using AntennaControlUnit.Shared;
using AntennaControlUnit.ViewModels;
using AntennaControlUnit.ViewModels.Main;
using AntennaControlUnit.Views;
using AntennaControlUnit.Views.Main;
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

        // VM
        services.AddSingleton<AppStatusModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainPanelViewModel>();
        services.AddSingleton<ModuleSelectionPanelViewModel>();
        services.AddSingleton<RfIcStatusPanelViewModel>();
    }
}

