using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels;

public partial class AppStatusModel : ObservableObject
{
    /// <summary>
    /// Windowタイトル<br/>
    /// Ku/Lで変わるため持たせてる。
    /// </summary>
    [ObservableProperty]
    public partial string WindowTitle { get; set; } = string.Empty;

    /// <summary>
    /// メインウィンドウ<br/>
    /// ダイアログを表示する時に使うために持たせてる。
    /// </summary>
    [ObservableProperty]
    public partial Window? MainWindow { get; set; } = null;

    /// <summary>
    /// 試験や書込みを実行中か。<br />
    /// 実行中は、実行中の処理を止めてからでないと、画面や機器の操作を変えられない。
    /// 実行する側が立てて、終わったら下ろす。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    public partial bool IsBusy { get; set; } = false;

    /// <summary>
    /// 実行中ではないか。画面の部品を、実行中は押せなくするときに結ぶ
    /// </summary>
    public bool IsIdle => !IsBusy;

    /// <summary>
    /// エラー有無。<br />
    /// いずれかのエラーがある場合にTrue.
    /// </summary>
    /// <remarks>
    /// <list>
    ///     <item><description>通信異常(IsCommunicationError)</description></item>
    ///     <item><description>システム異常(IsSystemError: 予期せぬ例外)</description></item>
    /// </list>
    /// 入力値エラーは異常ではないため含めない(IRunConfigHolder.HasErrors で別に扱う)。
    /// </remarks>
    public bool HasErrors => IsCommunicationError || IsSystemError;

    /// <summary>
    /// システム異常(想定外の例外)
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasErrors))]
    public partial bool IsSystemError { get; set; } = false;

    /// <summary>
    /// 通信異常(アンプと通信できなくなった)
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasErrors))]
    public partial bool IsCommunicationError { get; set; } = false;
}
