using System.IO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MwCommonTools.Utils;
using NLog;
using NLog.Extensions.Logging;

namespace AntennaControlUnit.Shared;

/// <summary>
/// NLog の登録(Ku帯、L帯、無印のアプリで共通)。<br/>
/// <br/>
/// 【このファイルの置き方】<br/>
/// LethalityTesterLib は、ログの実装(NLog)を知らない(Microsoft.Extensions.Logging だけを使う)。<br/>
/// そのため、NLog に触れる処理は、Lib に置かず、このファイルに集めている。<br/>
/// このファイルは、プロジェクトではなく、ソリューション直下の Directory.Build.targets が、
/// <b>NLog.Extensions.Logging を参照するプロジェクトに、自動でリンクする</b>。<br/>
/// 新しくアプリを足す時は、そのアプリの csproj で、NLog.Extensions.Logging を参照するだけでよい。
/// 各アプリの App.xaml.cs の RegisterLogger から、Register を呼ぶ。<br/>
/// (Lib に NLog の参照を足すと、Lib にもこのファイルがリンクされてしまうため、足さないこと)
/// </summary>
internal static class LoggingSetup
{
    /// <summary>
    /// ロガーを登録する(ProgramData の NLog.config があれば、それを優先する)
    /// </summary>
    /// <param name="services"></param>
    public static void Register(IServiceCollection services)
    {
        LoadNLogOverride();
        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
            builder.AddNLog();
        });
    }

    /// <summary>
    /// ProgramData の NLog.config を読む(無ければ、何もしない)。<br/>
    /// AddNLog より前に呼ぶこと。消し忘れが分かるよう、読んだ場所をログに残す。<br/>
    /// 壊れていて読めない時は、インストール先の NLog.config に戻して、読めなかったことをログに残す
    /// </summary>
    private static void LoadNLogOverride()
    {
        var path = Path.Combine(PathUtils.GetProgramDataPath(), "NLog.config");
        if (File.Exists(path))
        {
            try
            {
                // 既定では、壊れた設定でも例外にならず、ログが黙って出なくなる。
                // 読み込みの間だけ、例外にする
                NLog.LogManager.Setup()
                    .SetupLogFactory(setup => setup.SetThrowConfigExceptions(true))
                    .LoadConfigurationFromFile(path);
                NLog.LogManager.GetCurrentClassLogger().Info("NLog config loaded from {Path}", path);
            }
            catch (NLogConfigurationException ex)
            {
                // ログが止まるより、既定のログに戻す
                NLog.LogManager.Setup()
                    .SetupLogFactory(setup => setup.SetThrowConfigExceptions(false))
                    .LoadConfigurationFromFile(Path.Combine(AppContext.BaseDirectory, "NLog.config"));
                NLog.LogManager.GetCurrentClassLogger().Warn(
                    ex, "NLog config could not be loaded: {Path}. Using the default.", path);
            }
            finally
            {
                // 以降、ログの設定の問題で、アプリ側に例外が飛ばないようにする
                NLog.LogManager.Setup().SetupLogFactory(setup => setup.SetThrowConfigExceptions(false));
            }
        }
    }
}
