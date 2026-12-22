using System;
using System.Linq;
using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Models;

/// <summary>
/// REVの1port分の測定結果と、一次フーリエ級数展開で求めたCos近似曲線
/// </summary>
public class RevMeasurement
{
    /// <summary>
    /// 素子番号
    /// </summary>
    public int ElementNumber { get; }

    /// <summary>
    /// port(A、B)
    /// </summary>
    public ElementPortTypes PortType { get; }

    /// <summary>
    /// 位相状態ごとの角度[°]
    /// </summary>
    public double[] Angles { get; }

    /// <summary>
    /// 位相状態ごとの透過係数レベル
    /// </summary>
    public double[] Levels { get; }

    /// <summary>
    /// 近似曲線の平均値
    /// </summary>
    private readonly double mean;

    /// <summary>
    /// 近似曲線のcosの係数
    /// </summary>
    private readonly double cosFactor;

    /// <summary>
    /// 近似曲線のsinの係数
    /// </summary>
    private readonly double sinFactor;

    /// <summary>
    /// 近似曲線の山から谷までの大きさ
    /// </summary>
    public double PeakToPeak => 2.0 * Math.Sqrt(cosFactor * cosFactor + sinFactor * sinFactor);

    /// <summary>
    /// REV補正位相[deg]。近似曲線で透過係数レベルが最大になる位相(山の位相)を、11.25°刻みに丸めたもの。
    /// モックではここで計算する。本実装ではREV法の演算結果(保存したファイルの値)を使う
    /// </summary>
    public double CorrectionPhase
    {
        get
        {
            var peakAngle = Math.Atan2(sinFactor, cosFactor) * 180.0 / Math.PI;
            // Atan2は-180～180°を返すため、1周(32段)を足して0～348.75°にそろえる
            var step = (int)Math.Round(peakAngle / 11.25) + 32;
            return step % 32 * 11.25;
        }
    }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="elementNumber">素子番号</param>
    /// <param name="portType">port</param>
    /// <param name="levels">位相状態の順に並んだ透過係数レベル。位相状態は1周を等分する</param>
    public RevMeasurement(int elementNumber, ElementPortTypes portType, double[] levels)
    {
        ElementNumber = elementNumber;
        PortType = portType;
        Levels = levels;
        Angles = Enumerable.Range(0, levels.Length).Select(i => i * 360.0 / levels.Length).ToArray();
        mean = levels.Average();
        cosFactor = 2.0 * levels.Zip(Angles, (level, angle) => level * Math.Cos(ToRadian(angle))).Average();
        sinFactor = 2.0 * levels.Zip(Angles, (level, angle) => level * Math.Sin(ToRadian(angle))).Average();
    }

    /// <summary>
    /// 指定した角度の、近似曲線の値
    /// </summary>
    public double GetFitLevel(double angle)
    {
        return mean + cosFactor * Math.Cos(ToRadian(angle)) + sinFactor * Math.Sin(ToRadian(angle));
    }

    private static double ToRadian(double angle) => angle * Math.PI / 180.0;
}
