using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Controls;

/// <summary>
/// 機器の状態を1つのランプで示す表示部品。<see cref="DeviceStatusIndicator"/>の1灯版。
/// <see cref="DeviceStatus.On"/>の時は<see cref="OnColor"/>、
/// <see cref="DeviceStatus.Off"/>の時は<see cref="OffColor"/>、
/// <see cref="DeviceStatus.NG"/>の時は<see cref="ErrorColor"/>でランプを点灯する。
/// <see cref="DeviceStatus.None"/>の時は色を付けず、既定(neutral)のままにする。
/// </summary>
/// <remarks>
/// <see cref="OffColor"/>の既定はneutral("ReadyBgColor")のため、
/// 何も指定しなければ「ONで点灯、OFFで消灯」の表示になる。
/// 色系のプロパティにコンストラクタで既定値を入れない理由は<see cref="DeviceStatusIndicator"/>と同じ
/// (SetResourceReferenceはローカル値扱いになり、Styleで上書きできなくなるため)。
/// </remarks>
public partial class SingleStatusIndicator : UserControl
{
    public SingleStatusIndicator()
    {
        InitializeComponent();
        UpdateLamp();
    }

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(string), typeof(SingleStatusIndicator));

    /// <summary>
    /// ヘッダ見出し(例: "X帯アンプ")。
    /// </summary>
    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(object), typeof(SingleStatusIndicator), new PropertyMetadata(null, OnLampInputChanged));

    /// <summary>
    /// 状態によらない共通の内容。<see cref="OnText"/>・<see cref="OffText"/>が未設定の時と、
    /// <see cref="DeviceStatus.NG"/>・<see cref="DeviceStatus.None"/>の時に使う。未設定時は"-"。
    /// </summary>
    public object? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DependencyProperty OnTextProperty =
        DependencyProperty.Register(nameof(OnText), typeof(object), typeof(SingleStatusIndicator), new PropertyMetadata(null, OnLampInputChanged));

    /// <summary>
    /// ONの時の内容(文字列やUI要素)。未設定時は<see cref="Text"/>を使い、それも無ければ"ON"。
    /// </summary>
    public object? OnText
    {
        get => GetValue(OnTextProperty);
        set => SetValue(OnTextProperty, value);
    }

    public static readonly DependencyProperty OffTextProperty =
        DependencyProperty.Register(nameof(OffText), typeof(object), typeof(SingleStatusIndicator), new PropertyMetadata(null, OnLampInputChanged));

    /// <summary>
    /// OFFの時の内容(文字列やUI要素)。未設定時は<see cref="Text"/>を使い、それも無ければ"OFF"。
    /// </summary>
    public object? OffText
    {
        get => GetValue(OffTextProperty);
        set => SetValue(OffTextProperty, value);
    }

    private static readonly DependencyPropertyKey DisplayContentPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(DisplayContent), typeof(object), typeof(SingleStatusIndicator), new PropertyMetadata(null));

    public static readonly DependencyProperty DisplayContentProperty = DisplayContentPropertyKey.DependencyProperty;

    /// <summary>
    /// ランプに実際に表示される内容(状態から計算される)。
    /// </summary>
    public object? DisplayContent
    {
        get => GetValue(DisplayContentProperty);
        private set => SetValue(DisplayContentPropertyKey, value);
    }

    public static readonly DependencyProperty StatusProperty =
        DependencyProperty.Register(
            nameof(Status),
            typeof(DeviceStatus),
            typeof(SingleStatusIndicator),
            new PropertyMetadata(DeviceStatus.None, OnLampInputChanged));

    /// <summary>
    /// 現在の機器状態。
    /// </summary>
    public DeviceStatus Status
    {
        get => (DeviceStatus)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public static readonly DependencyProperty HeaderBackgroundProperty =
        DependencyProperty.Register(nameof(HeaderBackground), typeof(Brush), typeof(SingleStatusIndicator));

    /// <summary>
    /// ヘッダの背景色(枠線の色も兼ねる)。未設定時はテーマの"GroupBgColor"にフォールバックする。
    /// </summary>
    public Brush HeaderBackground
    {
        get => (Brush)GetValue(HeaderBackgroundProperty);
        set => SetValue(HeaderBackgroundProperty, value);
    }

    public static readonly DependencyProperty HeaderForegroundProperty =
        DependencyProperty.Register(nameof(HeaderForeground), typeof(Brush), typeof(SingleStatusIndicator));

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
            typeof(SingleStatusIndicator),
            new PropertyMetadata(null, OnLampInputChanged));

    /// <summary>
    /// ONの時のランプの色。未設定時はテーマの"StatusBgColor"にフォールバックする。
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
            typeof(SingleStatusIndicator),
            new PropertyMetadata(null, OnLampInputChanged));

    /// <summary>
    /// OFFの時のランプの色。未設定時はneutral("ReadyBgColor")にフォールバックし、消灯して見える。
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
            typeof(SingleStatusIndicator),
            new PropertyMetadata(null, OnLampInputChanged));

    /// <summary>
    /// <see cref="DeviceStatus.NG"/>の時のランプの色。未設定時はテーマの"ErrorBgColor"にフォールバックする。
    /// </summary>
    public Brush ErrorColor
    {
        get => (Brush)GetValue(ErrorColorProperty);
        set => SetValue(ErrorColorProperty, value);
    }

    private static readonly DependencyPropertyKey LampBackgroundPropertyKey =
        DependencyProperty.RegisterReadOnly(
            nameof(LampBackground),
            typeof(Brush),
            typeof(SingleStatusIndicator),
            new PropertyMetadata(Brushes.Transparent));

    public static readonly DependencyProperty LampBackgroundProperty = LampBackgroundPropertyKey.DependencyProperty;

    /// <summary>
    /// ランプの実際の背景色(状態から計算される)。
    /// </summary>
    public Brush LampBackground
    {
        get => (Brush)GetValue(LampBackgroundProperty);
        private set => SetValue(LampBackgroundPropertyKey, value);
    }

    private static void OnLampInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is SingleStatusIndicator indicator)
        {
            indicator.UpdateLamp();
        }
    }

    private Brush ResolveBrush(Brush? explicitBrush, string resourceKey, Brush fallback)
        => explicitBrush ?? (TryFindResource(resourceKey) as Brush) ?? fallback;

    /// <summary>
    /// 状態に応じてランプの色と内容を更新する
    /// </summary>
    private void UpdateLamp()
    {
        var neutral = ResolveBrush(null, "ReadyBgColor", Brushes.LightGray);

        LampBackground = Status switch
        {
            DeviceStatus.On => ResolveBrush(OnColor, "StatusBgColor", neutral),
            DeviceStatus.Off => OffColor ?? neutral,
            DeviceStatus.NG => ResolveBrush(ErrorColor, "ErrorBgColor", neutral),
            _ => neutral,
        };

        DisplayContent = Status switch
        {
            DeviceStatus.On => OnText ?? Text ?? "ON",
            DeviceStatus.Off => OffText ?? Text ?? "OFF",
            _ => Text ?? "-",
        };
    }
}
