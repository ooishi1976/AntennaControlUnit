using AntennaControlUnit.Models;
using ScottPlot.WPF;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REVのグラフ1枚分。グラフの部品を持ち、ここで描く。画面はContentControlに部品を出すだけにする。
/// </summary>
public class RevPlotModel
{
    /// <summary>
    /// 描いている測定点。測定結果が無いときはnull
    /// </summary>
    private ScottPlot.Plottables.Scatter? points;

    /// <summary>
    /// マウスを当てた測定点の値を出す吹き出し。測定結果が無いときはnull
    /// </summary>
    private ScottPlot.Plottables.Text? pointLabel;

    /// <summary>
    /// グラフの部品
    /// </summary>
    public WpfPlot Control { get; } = new();

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RevPlotModel()
    {
        // 拡大や移動のたびに描き直されるので、その前に目盛りを決める。
        // RenderStartingは目盛りの計算より後に呼ばれ、間に合わない
        Control.Plot.RenderManager.PreRenderLock += (_, _) => UpdateAngleTicks();
        Control.MouseMove += (_, e) => ShowPointValue(Control.GetPlotPixelPosition(e));
        Control.MouseLeave += (_, _) => HidePointValue();
        Draw(null);
    }

    /// <summary>
    /// グラフを描き直す。測定結果が無いときは軸だけを出す。
    /// </summary>
    /// <param name="measurement">描くportの測定結果</param>
    public void Draw(RevMeasurement? measurement)
    {
        var plot = Control.Plot;
        plot.Clear();
        points = null;
        pointLabel = null;
        if (measurement is not null)
        {
            points = plot.Add.ScatterPoints(measurement.Angles, measurement.Levels);
            points.LegendText = "透過係数レベル";
            points.MarkerSize = 9;

            var angles = Enumerable.Range(0, 361).Select(i => (double)i).ToArray();
            var curve = plot.Add.ScatterLine(angles, angles.Select(measurement.GetFitLevel).ToArray());
            curve.LegendText = "Cos近似曲線";
            curve.LineWidth = 2;

            plot.ShowLegend();
        }

        plot.XLabel("位相 [deg]");
        plot.YLabel("透過係数レベル [dB]");
        plot.Axes.AutoScale();
        plot.Axes.SetLimitsX(-5, 365);
        // 日本語が出るフォントをPCから探して指定する(Meiryoを名前で指定すると、日本語が四角になる)。
        // 指定した時点にある文字に効くため、内容を作った後に呼ぶ
        plot.Font.Set(ScottPlot.Fonts.Detect("位相"));
        if (points is not null)
        {
            // 吹き出しは別のフォントにするため、上の指定より後に作る
            pointLabel = CreatePointLabel(points.Data.GetScatterPoints()[0]);
        }
        Control.Refresh();
    }

    /// <summary>
    /// 横軸の目盛りを決める。全体(0～360°)を見ているときは45°刻みにする。
    /// 拡大や縮小をしたときは、見えている幅に合わせて自動で決める(45°刻みのままでは、数字が消えたり重なったりする)。
    /// </summary>
    private void UpdateAngleTicks()
    {
        var axes = Control.Plot.Axes;
        var isWholeView = axes.GetLimits().HorizontalSpan is > 180 and < 450;
        axes.Bottom.TickGenerator = isWholeView
            ? new ScottPlot.TickGenerators.NumericFixedInterval(45)
            : new ScottPlot.TickGenerators.NumericAutomatic();
    }

    /// <summary>
    /// 測定点の値を出す吹き出しを作る。マウスを当てるまでは隠しておく。
    /// </summary>
    /// <param name="location">初めの位置。隠れていても縦横の範囲の計算に入るため、測定点のどれかにする</param>
    private ScottPlot.Plottables.Text CreatePointLabel(ScottPlot.Coordinates location)
    {
        var label = Control.Plot.Add.Text("", location);
        // 値と単位の桁をそろえるため、等幅フォントにする。
        // Drawのplot.Font.Setの後は、LabelFontNameで名前を指定しても効かないため、フォントそのものを渡す
        label.LabelStyle.Font = ScottPlot.Fonts.GetTypeface("Consolas", bold: false, italic: false);
        label.LabelFontSize = 16;
        label.LabelPadding = 6;
        label.LabelBackgroundColor = ScottPlot.Colors.White;
        label.LabelBorderColor = ScottPlot.Colors.Gray;
        label.LabelBorderWidth = 1;
        label.IsVisible = false;
        return label;
    }

    /// <summary>
    /// マウスの近くに測定点があれば、その値を吹き出しで出す。無ければ吹き出しを隠す。
    /// </summary>
    /// <param name="mousePixel">グラフの上のマウスの位置</param>
    private void ShowPointValue(ScottPlot.Pixel mousePixel)
    {
        if (points is not null && pointLabel is not null)
        {
            var plot = Control.Plot;
            var nearest = points.GetNearest(plot.GetCoordinates(mousePixel), plot.LastRender, 15);
            if (nearest.IsReal)
            {
                // グラフの端で切れないように、右半分の点は左側に出す
                var isRightHalf = nearest.X > plot.Axes.GetLimits().HorizontalCenter;
                pointLabel.LabelAlignment = isRightHalf ? ScottPlot.Alignment.MiddleRight : ScottPlot.Alignment.MiddleLeft;
                pointLabel.OffsetX = isRightHalf ? -12 : 12;
                pointLabel.Location = nearest.Coordinates;
                // 値は右、単位は左にそろうように、文字数を空白でそろえる
                pointLabel.LabelText = $"{nearest.X,6:0.00} deg\n{nearest.Y,6:0.00} dB ";
                pointLabel.IsVisible = true;
                Control.Refresh();
            }
            else
            {
                HidePointValue();
            }
        }
    }

    /// <summary>
    /// 測定点の値の吹き出しを隠す
    /// </summary>
    private void HidePointValue()
    {
        if (pointLabel is { IsVisible: true })
        {
            pointLabel.IsVisible = false;
            Control.Refresh();
        }
    }
}
