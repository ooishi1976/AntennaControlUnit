using System.Windows;
using System.Windows.Media;

namespace AntennaControlUnit.Controls
{
    /// <summary>
    /// CounterProgressBar スタイルの、バーに重ねる件数の文字色を指定する添付プロパティ。
    /// </summary>
    public static class CounterProgressBarAssist
    {
        /// <summary>
        /// 進んだ部分の文字色。
        /// </summary>
        public static readonly DependencyProperty FilledTextBrushProperty =
            DependencyProperty.RegisterAttached(
                "FilledTextBrush",
                typeof(Brush),
                typeof(CounterProgressBarAssist),
                new PropertyMetadata(Brushes.White));

        /// <summary>
        /// 残りの部分の文字色。
        /// </summary>
        public static readonly DependencyProperty TrackTextBrushProperty =
            DependencyProperty.RegisterAttached(
                "TrackTextBrush",
                typeof(Brush),
                typeof(CounterProgressBarAssist),
                new PropertyMetadata(Brushes.Black));

        public static Brush GetFilledTextBrush(DependencyObject target)
        {
            return (Brush)target.GetValue(FilledTextBrushProperty);
        }

        public static void SetFilledTextBrush(DependencyObject target, Brush value)
        {
            target.SetValue(FilledTextBrushProperty, value);
        }

        public static Brush GetTrackTextBrush(DependencyObject target)
        {
            return (Brush)target.GetValue(TrackTextBrushProperty);
        }

        public static void SetTrackTextBrush(DependencyObject target, Brush value)
        {
            target.SetValue(TrackTextBrushProperty, value);
        }
    }
}
