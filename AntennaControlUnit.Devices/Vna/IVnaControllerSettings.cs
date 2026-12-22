using MwCommonTools.Devices.Visa;

namespace AntennaControlUnit.Devices.Vna;

/// <summary>
/// VNA の接続と、測り方の設定<br/>
/// どのポート間の透過係数を測るかは、仕様に書かれていないため、設定で変えられるようにする
/// </summary>
public interface IVnaControllerSettings : IVisaControllerSettings
{
    /// <summary>
    /// 使うチャネル
    /// </summary>
    int Channel { get; set; }

    /// <summary>
    /// 信号を出すポート(DUT の入力側につなぐポート)
    /// </summary>
    int SourcePort { get; set; }

    /// <summary>
    /// 信号を受けるポート(DUT の出力側につなぐポート)
    /// </summary>
    int ReceiverPort { get; set; }
}
