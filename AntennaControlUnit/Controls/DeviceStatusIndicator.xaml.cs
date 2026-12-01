using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Controls;

/// <summary>
/// 機器のON/OFF状態を示すツインランプ風の表示部品。
/// <see cref="DeviceStatus.On"/>の時はON側が<see cref="OnColor"/>、
/// <see cref="DeviceStatus.Off"/>の時はOFF側が<see cref="OffColor"/>で点灯し、
/// <see cref="DeviceStatus.NG"/>の時は両方とも<see cref="ErrorColor"/>で点灯する。
/// <see cref="DeviceStatus.None"/>の時はどちらも色を付けず、既定(neutral)のままにする。
/// </summary>
/// <remarks>
/// OnColor/OffColor/ErrorColor/HeaderBackground/HeaderForegroundは、
/// コンストラクタでSetResourceReferenceを使って既定値を入れない(あえてnullのまま)。
/// SetResourceReferenceはローカル値扱いになり、Styleのセッターやトリガーより
/// 常に優先されてしまって上書きできなくなるため。
/// 代わりに、未設定(null)の時だけ使用時にリソースへフォールバックすることで、
/// ローカル値・Styleセッター・Styleトリガーのどれでも正しく上書きできるようにしている。
/// </remarks>
public partial class DeviceStatusIndicator : UserControl
{
    public DeviceStatusIndicator()
    {
        InitializeComponent();
        UpdateRowBackgrounds();
        UpdateRowContents();
    }

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(DeviceStatusIndicator));

    /// <summary>
    /// ヘッダ見出し(例: "X帯アンプ")。
    /// </summary>
    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(object), typeof(DeviceStatusIndicator), new PropertyMetadata(null, OnTextInputChanged));

    /// <summary>
    /// ON/OFF共通の内容。<see cref="OnText"/>・<see cref="OffText"/>が未設定の時に使う。
    /// </summary>
    public object? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DependencyProperty OnTextProperty =
        DependencyProperty.Register(nameof(OnText), typeof(object), typeof(DeviceStatusIndicator), new PropertyMetadata(null, OnTextInputChanged));

    /// <summary>
    /// ON側ランプの内容(文字列やUI要素)。未設定時は<see cref="Text"/>を使い、それも無ければ"ON"。
    /// </summary>
    public object? OnText
    {
        get => GetValue(OnTextProperty);
        set => SetValue(OnTextProperty, value);
    }

    public static readonly DependencyProperty OffTextProperty =
        DependencyProperty.Register(nameof(OffText), typeof(object), typeof(DeviceStatusIndicator), new PropertyMetadata(null, OnTextInputChanged));

    /// <summary>
    /// OFF側ランプの内容(文字列やUI要素)。未設定時は<see cref="Text"/>を使い、それも無ければ"OFF"。
    /// </summary>
    public object? OffText
    {
        get => GetValue(OffTextProperty);
        set => SetValue(OffTextProperty, value);
    }

    private static readonly DependencyPropertyKey OnDisplayContentPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(OnDisplayContent), typeof(object), typeof(DeviceStatusIndicator), new PropertyMetadata(null));

    public static readonly DependencyProperty OnDisplayContentProperty = OnDisplayContentPropertyKey.DependencyProperty;

    /// <summary>
    /// ON側ランプに実際に表示される内容(計算される)。
    /// </summary>
    public object? OnDisplayContent
    {
        get => GetValue(OnDisplayContentProperty);
        private set => SetValue(OnDisplayContentPropertyKey, value);
    }

    private static readonly DependencyPropertyKey OffDisplayContentPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(OffDisplayContent), typeof(object), typeof(DeviceStatusIndicator), new PropertyMetadata(null));

    public static readonly DependencyProperty OffDisplayContentProperty = OffDisplayContentPropertyKey.DependencyProperty;

    /// <summary>
    /// OFF側ランプに実際に表示される内容(計算される)。
    /// </summary>
    public object? OffDisplayContent
    {
        get => GetValue(OffDisplayContentProperty);
        private set => SetValue(OffDisplayContentPropertyKey, value);
    }

    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(
            nameof(Status),
            typeof(DeviceStatus),
            typeof(DeviceStatusIndicator),
            new PropertyMetadata(DeviceStatus.None, OnStatusDisplayInputChanged));

    /// <summary>
    /// 現在の機器状態。
    /// </summary>
    public DeviceStatus Status
    {
        get => (DeviceStatus)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public static readonly DependencyProperty HeaderBackgroundProperty =
        DependencyProperty.Register(nameof(HeaderBackground), typeof(Brush), typeof(DeviceStatusIndicator));

    /// <summary>
    /// ヘッダの背景色(枠線の色も兼ねる)。未設定時はテーマの"GroupBgColor"にフォールバックする。
    /// </summary>
    public Brush HeaderBackground
    {
        get => (Brush)GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    public static readonly DependencyProperty HeaderForegroundProperty =
        DependencyProperty.Register(nameof(HeaderForeground), typeof(Brush), typeof(DeviceStatusIndicator));

    /// <summary>
    /// ヘッダの文字色。未設定時はテーマの"GroupColor"にフォールバックする。
    /// </summary>
    public Brush HeaderForeground
    {
        get => (Brush)GetValue(HeaderForegroundProperty);
        set => SetValue(HeaderForegroundProperty, value);
    }

    public static readonly DependencyProperty OnColorProperty =
        DependencyProperty.Register(
            nameof(OnColor),
            typeof(Brush),
            typeof(DeviceStatusIndicator),
            new PropertyMetadata(null, OnStatusDisplayInputChanged));

    /// <summary>
    /// ON側ランプが点灯した時の色。未設定時はテーマの"StatusBgColor"にフォールバックする。
    /// </summary>
    public Brush OnColor
    {
        get => (Brush)GetValue(OnColorProperty);
        set => SetValue(OnColorProperty, value);
    }

    public static readonly DependencyProperty OffColorProperty =
        DependencyProperty.Register(
            nameof(OffColor),
            typeof(Brush),
            typeof(DeviceStatusIndicator),
            new PropertyMetadata(null, OnStatusDisplayInputChanged));

    /// <summary>
    /// OFF側ランプが点灯した時の色。未設定時はテーマの"StatusBgColor"にフォールバックする。
    /// </summary>
    public Brush OffColor
    {
        get => (Brush)GetValue(OffColorProperty);
        set => SetValue(OffColorProperty, value);
    }

    public static readonly DependencyProperty ErrorColorProperty =
        DependencyProperty.Register(
            nameof(ErrorColor),
            typeof(Brush),
            typeof(DeviceStatusIndicator),
            new PropertyMetadata(null, OnStatusDisplayInputChanged));

    /// <summary>
    /// <see cref="DeviceStatus.NG"/>の時に両方のランプへ使う色。未設定時はテーマの"ErrorBgColor"にフォールバックする。
    /// </summary>
    public Brush ErrorColor
    {
        get => (Brush)GetValue(ErrorColorProperty);
        set => SetValue(ErrorColorProperty, value);
    }

    private static readonly DependencyPropertyKey OnRowBackgroundPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(OnRowBackground),
            typeof(Brush),
            typeof(DeviceStatusIndicator),
            new PropertyMetadata(Brushes.Transparent));

    public static readonly DependencyProperty OnRowBackgroundProperty = OnRowBackgroundPropertyKey.DependencyProperty;

    /// <summary>
    /// ON側ランプの実際の背景色(状態から計算される)。
    /// </summary>
    public Brush OnRowBackground
    {
        get => (Brush)GetValue(OnRowBackgroundProperty);
        private set => SetValue(OnRowBackgroundPropertyKey, value);
    }

    private static readonly DependencyPropertyKey OffRowBackgroundPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(OffRowBackground),
            typeof(Brush),
            typeof(DeviceStatusIndicator),
            new PropertyMetadata(Brushes.Transparent));

    public static readonly DependencyProperty OffRowBackgroundProperty = OffRowBackgroundPropertyKey.DependencyProperty;

    /// <summary>
    /// OFF側ランプの実際の背景色(状態から計算される)。
    /// </summary>
    public Brush OffRowBackground
    {
        get => (Brush)GetValue(OffRowBackgroundProperty);
        private set => SetValue(OffRowBackgroundPropertyKey, value);
    }

    private static void OnStatusDisplayInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DeviceStatusIndicator indicator)
        {
            indicator.UpdateRowBackgrounds();
        }
    }

    private static void OnTextInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DeviceStatusIndicator indicator)
        {
            indicator.UpdateRowContents();
        }
    }

    private void UpdateRowContents()
    {
        OnDisplayContent = OnText ?? Text ?? "ON";
        OffDisplayContent = OffText ?? Text ?? "OFF";
    }

    private Brush ResolveBrush(Brush? explicitBrush, string resourceKey, Brush fallback)
        => explicitBrush ?? (TryFindResource(resourceKey) as Brush) ?? fallback;

    private void UpdateRowBackgrounds()
    {
        var neutral = ResolveBrush(null, "ReadyBgColor", Brushes.LightGray);
        var onColor = ResolveBrush(OnColor, "StatusBgColor", neutral);
        var offColor = ResolveBrush(OffColor, "StatusBgColor", neutral);
        var errorColor = ResolveBrush(ErrorColor, "ErrorBgColor", neutral);

        OnRowBackground = Status switch
        {
            DeviceStatus.On => onColor,
            DeviceStatus.NG => errorColor,
            DeviceStatus.None => neutral,
            _ => neutral,
        };

        OffRowBackground = Status switch
        {
            DeviceStatus.Off => offColor,
            DeviceStatus.NG => errorColor,
            DeviceStatus.None => neutral,
            _ => neutral,
        };
    }
}
