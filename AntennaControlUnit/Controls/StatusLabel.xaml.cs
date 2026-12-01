using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AntennaControlUnit.Controls;

/// <summary>
/// <see cref="StatusLabelTemplate"/>(SteelBlue縁取りの状態表示ランプ)1個分の共通部品。
/// <see cref="IsOn"/>のOn/Offで、表示文言と色を自動で切り替える。
/// </summary>
/// <remarks>
/// OnColor/OffColorは、<see cref="DeviceStatusIndicator"/>と同じ理由で
/// コンストラクタでは既定値を入れない(nullのまま)。使用時にリソースへフォールバックすることで、
/// ローカル値・Styleセッター・Styleトリガーのどれでも正しく上書きできるようにしている。
/// </remarks>
public partial class StatusLabel : UserControl
{
    public StatusLabel()
    {
        InitializeComponent();
        UpdateDisplay();
    }

    public static readonly DependencyProperty IsOnProperty =
        DependencyProperty.Register(
            nameof(IsOn),
            typeof(bool),
            typeof(StatusLabel),
            new PropertyMetadata(false, OnDisplayInputChanged));

    /// <summary>
    /// 状態。true=On、false=Off。
    /// </summary>
    public bool IsOn
    {
        get => (bool)GetValue(IsOnProperty);
        set => SetValue(IsOnProperty, value);
    }

    public static readonly DependencyProperty OnTextProperty =
        DependencyProperty.Register(nameof(OnText), typeof(object), typeof(StatusLabel), new PropertyMetadata(null, OnDisplayInputChanged));

    /// <summary>
    /// <see cref="IsOn"/>がtrueの時に表示する内容(文字列やUI要素)。未設定時は<see cref="Text"/>を使う。
    /// </summary>
    public object? OnText
    {
        get => GetValue(OnTextProperty);
        set => SetValue(OnTextProperty, value);
    }

    public static readonly DependencyProperty OffTextProperty =
        DependencyProperty.Register(nameof(OffText), typeof(object), typeof(StatusLabel), new PropertyMetadata(null, OnDisplayInputChanged));

    /// <summary>
    /// <see cref="IsOn"/>がfalseの時に表示する内容(文字列やUI要素)。未設定時は<see cref="Text"/>を使う。
    /// </summary>
    public object? OffText
    {
        get => GetValue(OffTextProperty);
        set => SetValue(OffTextProperty, value);
    }

    public static readonly DependencyProperty TextProperty =
        DependencyProperty.Register(nameof(Text), typeof(object), typeof(StatusLabel), new PropertyMetadata(null, OnDisplayInputChanged));

    /// <summary>
    /// On/Off共通の内容。<see cref="OnText"/>・<see cref="OffText"/>が未設定の時に使う。
    /// </summary>
    public object? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static readonly DependencyProperty OnColorProperty =
        DependencyProperty.Register(nameof(OnColor), typeof(Brush), typeof(StatusLabel), new PropertyMetadata(null, OnDisplayInputChanged));

    /// <summary>
    /// <see cref="IsOn"/>がtrueの時の背景色。未設定時はテーマの"StatusBgColor"にフォールバックする。
    /// </summary>
    public Brush OnColor
    {
        get => (Brush)GetValue(OnColorProperty);
        set => SetValue(OnColorProperty, value);
    }

    public static readonly DependencyProperty OffColorProperty =
        DependencyProperty.Register(nameof(OffColor), typeof(Brush), typeof(StatusLabel), new PropertyMetadata(null, OnDisplayInputChanged));

    /// <summary>
    /// <see cref="IsOn"/>がfalseの時の背景色。未設定時はテーマの"StatusBgColor"にフォールバックする。
    /// </summary>
    public Brush OffColor
    {
        get => (Brush)GetValue(OffColorProperty);
        set => SetValue(OffColorProperty, value);
    }

    private static readonly DependencyPropertyKey DisplayContentPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(DisplayContent), typeof(object), typeof(StatusLabel), new PropertyMetadata(null));

    public static readonly DependencyProperty DisplayContentProperty = DisplayContentPropertyKey.DependencyProperty;

    /// <summary>
    /// 実際に表示される内容(<see cref="IsOn"/>から計算される)。
    /// </summary>
    public object? DisplayContent
    {
        get => GetValue(DisplayContentProperty);
        private set => SetValue(DisplayContentPropertyKey, value);
    }

    private static readonly DependencyPropertyKey DisplayBackgroundPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(DisplayBackground), typeof(Brush), typeof(StatusLabel), new PropertyMetadata(Brushes.Transparent));

    public static readonly DependencyProperty DisplayBackgroundProperty = DisplayBackgroundPropertyKey.DependencyProperty;

    /// <summary>
    /// 実際に表示される背景色(<see cref="IsOn"/>から計算される)。
    /// </summary>
    public Brush DisplayBackground
    {
        get => (Brush)GetValue(DisplayBackgroundProperty);
        private set => SetValue(DisplayBackgroundPropertyKey, value);
    }

    private static void OnDisplayInputChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is StatusLabel label)
        {
            label.UpdateDisplay();
        }
    }

    private Brush ResolveBrush(Brush? explicitBrush, string resourceKey, Brush fallback)
        => explicitBrush ?? (TryFindResource(resourceKey) as Brush) ?? fallback;

    private void UpdateDisplay()
    {
        DisplayContent = IsOn
            ? OnText ?? Text ?? "ON"
            : OffText ?? Text ?? "OFF";
        DisplayBackground = IsOn
            ? ResolveBrush(OnColor, "StatusBgColor", Brushes.LightGray)
            : ResolveBrush(OffColor, "ReadyBgColor", Brushes.LightGray);
    }
}
