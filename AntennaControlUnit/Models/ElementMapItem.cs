using AntennaControlUnit.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.Models;

/// <summary>
/// 素子マップの1素子分
/// </summary>
public partial class ElementMapItem : ObservableObject
{
    /// <summary>
    /// 素子番号
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    /// 素子の座標(X)
    /// </summary>
    public int GridX { get; init; }

    /// <summary>
    /// 素子の座標(Y)
    /// </summary>
    public int GridY { get; init; }

    /// <summary>
    /// マップ上の表示位置(左)
    /// </summary>
    public double Left { get; init; }

    /// <summary>
    /// マップ上の表示位置(上)
    /// </summary>
    public double Top { get; init; }

    /// <summary>
    /// タイルの幅(拡大率100%のとき)
    /// </summary>
    public double Width { get; init; }

    /// <summary>
    /// タイルの高さ(拡大率100%のとき)
    /// </summary>
    public double Height { get; init; }

    /// <summary>
    /// タイルに出す内容の段階
    /// </summary>
    [ObservableProperty]
    public partial ElementMapDetailLevels DetailLevel { get; set; } = ElementMapDetailLevels.Color;

    /// <summary>
    /// 設定値(位相)[deg]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailText))]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    public partial double SetPhase { get; set; }

    /// <summary>
    /// 初期値(位相)[deg]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailText))]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    public partial double InitialPhase { get; set; }

    /// <summary>
    /// REV値(位相)[deg]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailText))]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    public partial double RevPhase { get; set; }

    /// <summary>
    /// 利得[dB]
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailText))]
    [NotifyPropertyChangedFor(nameof(SummaryText))]
    public partial double Gain { get; set; }

    /// <summary>
    /// タイルに出す5行の文字(TextBlockを1つで済ませる)
    /// </summary>
    public string DetailText =>
        $"設定値:{SetPhase:000.000}\n初期値:{InitialPhase:000.000}\nREV値:{RevPhase:000.000}\n利得:{Gain:0.0}dB\nNo.{Number:000}";

    /// <summary>
    /// 選んだ素子の内容を1行にまとめた文字
    /// </summary>
    public string SummaryText =>
        $"素子 {Number:000}  (X={GridX}, Y={GridY})   設定値 {SetPhase:000.000}°   初期値 {InitialPhase:000.000}°   REV値 {RevPhase:000.000}°   利得 {Gain:0.0} dB";
}
