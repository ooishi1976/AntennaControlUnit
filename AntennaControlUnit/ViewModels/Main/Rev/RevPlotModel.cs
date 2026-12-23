using AntennaControlUnit.Models;
using ScottPlot.WPF;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REVのグラフ1枚分。グラフの部品を持ち、ここで描く。画面はContentControlに部品を出すだけにする。
/// </summary>
public class RevPlotModel
{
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
        if (measurement is not null)
        {
            var points = plot.Add.ScatterPoints(measurement.Angles, measurement.Levels);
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
}
