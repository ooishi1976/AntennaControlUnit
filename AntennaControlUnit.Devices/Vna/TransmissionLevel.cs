namespace AntennaControlUnit.Devices.Vna;

/// <summary>
/// 測った透過係数レベル
/// </summary>
/// <param name="Parameter">測った S パラメータの名前(例: S21)</param>
/// <param name="LevelDb">透過係数レベル(振幅)[dB]</param>
public sealed record TransmissionLevel(string Parameter, double LevelDb);
