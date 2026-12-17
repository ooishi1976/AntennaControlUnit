using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels;

public partial class AppStatusModel : ObservableObject
{
    /// <summary>
    /// Windowタイトル<br/>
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
    /// 実行中の処理の種別。実行する側が入れて、終わったら None に戻す
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsBusy))]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    public partial RunningKinds RunningKind { get; set; } = RunningKinds.None;

    /// <summary>
    /// 試験や書込みを実行中か。<br />
    /// 実行中は、実行中の処理を止めてからでないと、画面や機器の操作を変えられない。
    /// </summary>
    public bool IsBusy => RunningKind != RunningKinds.None;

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
