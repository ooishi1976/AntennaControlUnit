using MwCommonTools.Devices.Visa;

namespace AntennaControlUnit.Devices.Vna;

/// <summary>
/// アンテナ校正で使う VNA の操作<br/>
/// 1つの周波数(CW)で、透過係数レベル(振幅)を測る使い方だけを定める。<br/>
/// どのチャネル、どのポート間で測るかは、<see cref="IVnaControllerSettings"/> で決める
/// </summary>
public interface IVnaDevice : IVisaController
{
    /// <summary>
    /// 周波数を設定する(CW、1点)
    /// </summary>
    /// <param name="frequencyMhz">周波数[MHz]</param>
    /// <param name="token"></param>
    Task SetFrequencyAsync(double frequencyMhz, CancellationToken token);

    /// <summary>
    /// 設定されている周波数を読む
    /// </summary>
    /// <param name="token"></param>
    /// <returns>周波数[MHz]</returns>
    Task<double> GetFrequencyAsync(CancellationToken token);

    /// <summary>
    /// 出力電力を設定する
    /// </summary>
    /// <param name="powerDbm">出力電力[dBm]</param>
    /// <param name="token"></param>
    Task SetPowerAsync(double powerDbm, CancellationToken token);

    /// <summary>
    /// 設定されている出力電力を読む
    /// </summary>
    /// <param name="token"></param>
    /// <returns>出力電力[dBm]</returns>
    Task<double> GetPowerAsync(CancellationToken token);

    /// <summary>
    /// 出力電力の、設定できる範囲を読む
    /// </summary>
    /// <param name="token"></param>
    /// <returns>下限と上限[dBm]</returns>
    Task<(double Min, double Max)> GetPowerRangeAsync(CancellationToken token);

    /// <summary>
    /// RF出力を ON/OFF する
    /// </summary>
    /// <param name="isOn">ONにするか</param>
    /// <param name="token"></param>
    Task SetRfOutputAsync(bool isOn, CancellationToken token);

    /// <summary>
    /// 1回測定して、透過係数レベル(振幅)を読む
    /// </summary>
    /// <param name="token"></param>
    /// <returns>測った S パラメータの名前と、透過係数レベル[dB]</returns>
    Task<TransmissionLevel> MeasureTransmissionLevelAsync(CancellationToken token);
}
