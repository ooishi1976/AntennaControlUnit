using System.Globalization;
using AntennaControlUnit.Simulator.Protocol;
using CommunityToolkit.Mvvm.ComponentModel;
using MwCommonTools.Simulator.ViewModels;

namespace AntennaControlUnit.Simulator.ViewModels;

/// <summary>
/// N5244B のパネル
/// </summary>
public partial class VnaPanelViewModel : TcpPanelViewModelBase
{
    /// <summary>
    /// 待ち受けるポートの初期値(SCPI のソケットでよく使う番号)
    /// </summary>
    private const int DefaultPort = 5025;

    private readonly VnaSimulator simulator = new();

    /// <summary>
    /// 測定で返す、透過係数レベル[dB]
    /// </summary>
    [ObservableProperty]
    public partial double TransmissionLevelDb { get; set; } = -20;

    /// <summary>
    /// 出力電力の範囲の下限[dBm]
    /// </summary>
    [ObservableProperty]
    public partial double MinPowerDbm { get; set; } = VnaSimulator.DefaultMinPowerDbm;

    /// <summary>
    /// 出力電力の範囲の上限[dBm]
    /// </summary>
    [ObservableProperty]
    public partial double MaxPowerDbm { get; set; } = VnaSimulator.DefaultMaxPowerDbm;

    /// <summary>
    /// チャネルごとの、周波数、出力電力、掃引の表示
    /// </summary>
    [ObservableProperty]
    public partial string ChannelText { get; set; } = string.Empty;

    /// <summary>
    /// RF出力の表示
    /// </summary>
    [ObservableProperty]
    public partial string RfOutputText { get; set; } = string.Empty;

    /// <summary>
    /// 測定の表示
    /// </summary>
    [ObservableProperty]
    public partial string MeasurementText { get; set; } = string.Empty;

    /// <summary>
    /// エラーキューの表示
    /// </summary>
    [ObservableProperty]
    public partial string ErrorQueueText { get; set; } = string.Empty;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public VnaPanelViewModel() : base(DefaultPort)
    {
        simulator.Changed += () => OnUi(Refresh);
        simulator.Reset();
    }

    /// <inheritdoc/>
    protected override string? HandleCommand(string command)
    {
        return simulator.Handle(command);
    }

    /// <inheritdoc/>
    protected override void OnStarting()
    {
        simulator.Reset();
        simulator.SetTransmissionLevel(TransmissionLevelDb);
        simulator.SetPowerRange(MinPowerDbm, MaxPowerDbm);
    }

    partial void OnTransmissionLevelDbChanged(double value)
    {
        simulator.SetTransmissionLevel(value);
    }

    partial void OnMinPowerDbmChanged(double value)
    {
        simulator.SetPowerRange(value, MaxPowerDbm);
    }

    partial void OnMaxPowerDbmChanged(double value)
    {
        simulator.SetPowerRange(MinPowerDbm, value);
    }

    /// <summary>
    /// シミュレータの状態を、画面の表示に移す
    /// </summary>
    private void Refresh()
    {
        var snapshot = simulator.Snapshot();
        var channelLines = snapshot.Channels.Select(DescribeChannel);
        ChannelText = string.Join(Environment.NewLine, channelLines);
        var measurementLines = snapshot.Measurements.Select(DescribeMeasurement);
        MeasurementText = string.Join(Environment.NewLine, measurementLines);
        RfOutputText = snapshot.IsRfOn ? "ON" : "OFF";
        ErrorQueueText = $"{snapshot.ErrorCount} 件";
    }

    /// <summary>
    /// チャネル1つを、1行の文にする
    /// </summary>
    private static string DescribeChannel(VnaChannelState channel)
    {
        var frequencyMhz = channel.FrequencyHz / 1_000_000d;
        var frequency = frequencyMhz.ToString("0.######", CultureInfo.InvariantCulture);
        var powers = channel.PowerDbm.Select(pair => $"Port{pair.Key} {pair.Value.ToString("0.##", CultureInfo.InvariantCulture)} dBm");
        var powerText = string.Join(", ", powers);
        return $"CH{channel.Number}: {frequency} MHz / {channel.SweepType} {channel.Points}点 / {channel.SweepMode} (1回掃引 {channel.SweepCount} 回) / {powerText}";
    }

    /// <summary>
    /// 測定1つを、1行の文にする
    /// </summary>
    private static string DescribeMeasurement(VnaMeasurementState measurement)
    {
        var window = measurement.Window is int number ? $"窓{number}" : "表示なし";
        return $"測定{measurement.Number}: CH{measurement.Channel} {measurement.Parameter} {measurement.Format} {window}";
    }
}
