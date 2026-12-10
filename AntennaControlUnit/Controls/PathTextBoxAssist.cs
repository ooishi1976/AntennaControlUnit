using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AntennaControlUnit.Controls;

/// <summary>
/// ファイルやフォルダのパスを入れる TextBox の見え方を指定する添付プロパティ。
/// 入力していないときはパスの末尾(ファイル名の側)を見せ、マウスを乗せると全体を出す。
/// 中身は変えない。
/// </summary>
public static class PathTextBoxAssist
{
    /// <summary>
    /// パスの末尾を見せるか。
    /// </summary>
    public static readonly DependencyProperty ShowPathEndProperty =
        DependencyProperty.RegisterAttached(
            "ShowPathEnd",
            typeof(bool),
            typeof(PathTextBoxAssist),
            new PropertyMetadata(false, OnShowPathEndChanged));

    public static bool GetShowPathEnd(DependencyObject target)
    {
        return (bool)target.GetValue(ShowPathEndProperty);
    }

    public static void SetShowPathEnd(DependencyObject target, bool value)
    {
        target.SetValue(ShowPathEndProperty, value);
    }

    private static void OnShowPathEndChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TextBox textBox && (bool)e.NewValue)
        {
            textBox.TextChanged += (_, _) => Refresh(textBox);
            textBox.SizeChanged += (_, _) => Refresh(textBox);
            textBox.LostKeyboardFocus += (_, _) => Refresh(textBox);
        }
    }

    /// <summary>
    /// 吹き出しと、見える位置を、今のパスに合わせる
    /// </summary>
    private static void Refresh(TextBox textBox)
    {
        textBox.ToolTip = string.IsNullOrEmpty(textBox.Text) ? null : textBox.Text;

        // 文字の幅が決まってから位置を合わせる。入力している間は動かさない
        textBox.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            if (!textBox.IsKeyboardFocused)
            {
                textBox.ScrollToHorizontalOffset(textBox.ExtentWidth);
            }
        });
    }
}
