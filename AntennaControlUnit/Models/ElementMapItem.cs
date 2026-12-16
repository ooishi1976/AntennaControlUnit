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
    public partial double SetPhase { get; set; }

    /// <summary>
    /// 初期値(位相)[deg]
    /// </summary>
    [ObservableProperty]
    public partial double InitialPhase { get; set; }

    /// <summary>
    /// REV補正位相[deg]
    /// </summary>
    [ObservableProperty]
    public partial double RevPhase { get; set; }

    /// <summary>
    /// タイルの色にする位相[deg]。どの値を入れるかは、素子マップを使う画面が決める。nullは「データなし」
    /// </summary>
    [ObservableProperty]
    public partial double? ColorPhase { get; set; }

    /// <summary>
    /// REV試験の進み具合。指定があるときは、位相の色の代わりに進み具合の色で塗る
    /// </summary>
    [ObservableProperty]
    public partial RevElementStates? MeasureState { get; set; }

    /// <summary>
    /// 試験の対象に選んでいるか。対象を指定する画面だけが使う
    /// </summary>
    [ObservableProperty]
    public partial bool IsTarget { get; set; }

    /// <summary>
    /// 利得[dB]
    /// </summary>
    [ObservableProperty]
    public partial double Gain { get; set; }

    /// <summary>
    /// 拡大したタイルに出す文字(複数行)。何を出すかは、素子マップを使う画面が決める
    /// </summary>
    [ObservableProperty]
    public partial string DetailText { get; private set; } = string.Empty;

    /// <summary>
    /// 選んだ素子の内容を1行にまとめた文字
    /// </summary>
    [ObservableProperty]
    public partial string SummaryText { get; private set; } = string.Empty;

    /// <summary>
    /// 素子の位置の表示
    /// </summary>
    private string PositionText => $"素子 {Number:000}  (X={GridX}, Y={GridY})";

    /// <summary>
    /// 文字を、素子の設定の値にする
    /// </summary>
    public void ShowSettingText()
    {
        DetailText = $"設定値:{SetPhase:000.000}°\n初期値:{InitialPhase:000.000}°\nREV補正:{RevPhase:000.000}°\n利得:{Gain:0.0}dB\nNo.{Number:000}";
        SummaryText = $"{PositionText}   設定値 {SetPhase:000.000}°   初期値 {InitialPhase:000.000}°   REV補正位相 {RevPhase:000.000}°   利得 {Gain:0.0} dB";
    }

    /// <summary>
    /// 文字を、REVの結果の値にする。値がないときは、値の項目を出さない
    /// </summary>
    /// <param name="correctionPhase">REV補正位相[deg]。結果がないときはnull</param>
    /// <param name="peakToPeak">近似曲線の山から谷までの大きさ[dB]。結果がないときはnull</param>
    /// <param name="stateText">下の行に足す状態。出さないときは空</param>
    public void ShowRevResultText(double? correctionPhase, double? peakToPeak, string stateText = "")
    {
        var heading = stateText.Length == 0 ? PositionText : $"{PositionText}   {stateText}";
        if (correctionPhase is null)
        {
            DetailText = $"No.{Number:000}";
            SummaryText = heading;
        }
        else
        {
            DetailText = $"REV補正:{correctionPhase:000.000}°\nP-P:{peakToPeak:0.00}dB\nNo.{Number:000}";
            SummaryText = $"{heading}   REV補正位相 {correctionPhase:000.000}°   Peak-to-Peak {peakToPeak:0.00} dB";
        }
    }
}
