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

        // 横軸は、位相状態の回数と角度を併記する
        var states = new[] { 1, 5, 9, 13, 17, 21, 25, 29, 32 };
        plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(
            states.Select(n => (n - 1) * 11.25).ToArray(),
            states.Select(n => $"{n}回\n{(n - 1) * 11.25:0.##}°").ToArray());
        plot.Axes.Bottom.MinimumSize = 60;
        plot.XLabel("位相状態(回数、角度)");
        plot.YLabel("透過係数レベル S21 [dB]");
        plot.Axes.AutoScale();
        plot.Axes.SetLimitsX(-5, 365);
        // 日本語が出るフォントをPCから探して指定する(Meiryoを名前で指定すると、日本語が四角になる)。
        // 指定した時点にある文字に効くため、内容を作った後に呼ぶ
        plot.Font.Set(ScottPlot.Fonts.Detect("位相状態"));
        Control.Refresh();
    }
}
