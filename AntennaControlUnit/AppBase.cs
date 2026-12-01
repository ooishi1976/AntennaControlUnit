using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using AntennaControlUnit.ViewModels;
using AntennaControlUnit.WindowMessages;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using MwCommonTools.Services;

namespace AntennaControlUnit;

public abstract class AppBase : Application
{
    private string SemaphoreName => GetSemaphoreName();

    private bool CreatedNew { get; set; } = false;

    private System.Threading.Semaphore? Semaphore { get; set; }

    public AppBase() : base()
    {
        //this.InitializeComponent();
        Services = ConfigureServices();
        Ioc.Default.ConfigureServices(Services);
        // 終了処理の呼び出し
        WeakReferenceMessenger.Default.Register<ShutdownRequestMessage>(this, OnReceiveShutdownRequest);
    }

    /// <summary>
    /// Gets the current <see cref="App"/> instance in use
    /// </summary>
    public static new AppBase Current => (AppBase)Application.Current;

    /// <summary>
    /// Gets the <see cref="IServiceProvider"/> instance to resolve application services.
    /// </summary>
    public IServiceProvider Services { get; }

    private void OnReceiveShutdownRequest(object sender, ShutdownRequestMessage message)
    {
        Shutdown();
    }

    /// <summary>
    /// Configures the services for the application.
    /// </summary>
    protected IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // Logger
        RegisterLogger(services);

        // Service
        RegisterServices(services);

        // Views
        RegisterViews(services);

        return services.BuildServiceProvider();
    }

    protected abstract string GetSemaphoreName();

    /// <summary>
    /// ロガーの登録<br/>
    /// このLibは、ログの実装(NLog)を知らない(Microsoft.Extensions.Logging だけを使う)。<br/>
    /// NLog の登録は、各アプリが、Shared/LoggingSetup.cs(Directory.Build.targets が自動でリンクする)を呼んで行う
    /// </summary>
    /// <param name="services"></param>
    protected abstract void RegisterLogger(IServiceCollection services);

    /// <summary>
    /// サービス登録
    /// </summary>
    /// <param name="services"></param>
    protected virtual void RegisterServices(ServiceCollection services)
    {
        services.AddSingleton<IContentService, ContentService>();
    }

    /// <summary>
    /// View登録
    /// </summary>
    /// <param name="services"></param>
    protected abstract void RegisterViews(ServiceCollection services);

    /// <summary>
    /// 初期表示のウィンドウのClass Typeを取得する
    /// </summary>
    /// <returns></returns>
    protected abstract Type GetWindowClass();

    /// <summary>
    /// 初期表示のウィンドウのVMのClass Typeを取得する
    /// </summary>
    /// <returns></returns>
    protected abstract Type GetWindowModelClass();

    /// <summary>
    /// 初期ウィンドウ表示
    /// </summary>
    /// <param name="viewClass"></param>
    /// <param name="modelClass"></param>
    protected void ShowStartUpWindow(Type viewClass, Type modelClass)
    {
        if (Services.GetRequiredService(viewClass) is Window window) {
            var windowModel = Services.GetRequiredService(modelClass);
            if (windowModel is MainWindowViewModel mainWindowModel) 
            {
                mainWindowModel.Owner = window;
            }
            window.DataContext = windowModel;
            window.Show();
        }
    }

    /// <inheritdoc/>
    protected void Application_Startup(object sender, StartupEventArgs e)
    {
        var semaphore = new System.Threading.Semaphore(1, 1, SemaphoreName, out var createdNew);
        if (!createdNew) 
        {
            // 他のプロセスが先にセマフォを作っていた
            MessageBox.Show(
                "This program cannot be started multiple times.", SemaphoreName,
                            MessageBoxButton.OK, MessageBoxImage.Hand);
            Shutdown();
            return;
        }
        Semaphore = semaphore;
        CreatedNew = createdNew;

        ShowStartUpWindow(GetWindowClass(), GetWindowModelClass());
    }

    /// <inheritdoc/>
    protected void Application_Exit(object sender, ExitEventArgs e)
    {
        if (Semaphore != null && CreatedNew)
        {
            Semaphore.Dispose();
        }
    }
}
