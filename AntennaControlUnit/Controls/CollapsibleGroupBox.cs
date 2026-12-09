using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.Controls;

/// <summary>
/// 畳める GroupBox。
/// 展開時と畳んだ時で、別のパネルを持ち、見出しのボタンで差し替える。
/// 畳んだ時のパネルを指定しない場合は、ふつうの GroupBox と同じで、ボタンは出ない。
/// </summary>
[ContentProperty(nameof(ExpandedContent))]
public class CollapsibleGroupBox : GroupBox
{
    public static readonly DependencyProperty IsExpandedProperty =
        DependencyProperty.Register(nameof(IsExpanded), typeof(bool), typeof(CollapsibleGroupBox),
            new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnBodyChanged));

    public static readonly DependencyProperty ExpandedContentProperty =
        DependencyProperty.Register(nameof(ExpandedContent), typeof(object), typeof(CollapsibleGroupBox),
            new PropertyMetadata(null, OnBodyChanged));

    public static readonly DependencyProperty CollapsedContentProperty =
        DependencyProperty.Register(nameof(CollapsedContent), typeof(object), typeof(CollapsibleGroupBox),
            new PropertyMetadata(null, OnBodyChanged));

    public CollapsibleGroupBox()
    {
        ToggleCommand = new RelayCommand(Toggle);
    }

    /// <summary>
    /// 展開しているか
    /// </summary>
    public bool IsExpanded
    {
        get => (bool)GetValue(IsExpandedProperty);
        set => SetValue(IsExpandedProperty, value);
    }

    /// <summary>
    /// 展開時のパネル
    /// </summary>
    public object? ExpandedContent
    {
        get => GetValue(ExpandedContentProperty);
        set => SetValue(ExpandedContentProperty, value);
    }

    /// <summary>
    /// 畳んだ時のパネル
    /// </summary>
    public object? CollapsedContent
    {
        get => GetValue(CollapsedContentProperty);
        set => SetValue(CollapsedContentProperty, value);
    }

    /// <summary>
    /// 展開と畳みを切り替えるコマンド
    /// </summary>
    public ICommand ToggleCommand { get; }

    private void Toggle()
    {
        IsExpanded = !IsExpanded;
    }

    private static void OnBodyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        ((CollapsibleGroupBox)sender).UpdateContent();
    }

    /// <summary>
    /// 表示するパネルを、今の状態に合わせて入れ替える
    /// </summary>
    private void UpdateContent()
    {
        var showExpanded = IsExpanded || CollapsedContent is null;

        Content = showExpanded ? ExpandedContent : CollapsedContent;
    }
}
