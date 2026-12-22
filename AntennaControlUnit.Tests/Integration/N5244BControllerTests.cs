using System.Net;
using System.Net.Sockets;
using AntennaControlUnit.Devices.Vna;
using AntennaControlUnit.Devices.Vna.N5244B;
using AntennaControlUnit.Simulator.Protocol;
using MwCommonTools.Devices.Visa;
using MwCommonTools.Simulator.Protocol;

namespace AntennaControlUnit.Tests.Integration;

/// <summary>
/// N5244BController を、VNA の模擬に、VISA のソケットでつないで確かめる<br/>
/// NI-VISA が入っている PC でだけ動く(シミュレータアプリは使わず、模擬をテストの中で待ち受ける)
/// </summary>
public sealed class N5244BControllerTests : IDisposable
{
    private readonly VnaSimulator simulator = new();
    private readonly TcpLineServer server = new();
    private readonly N5244BController controller = new(null, null);
    private readonly VnaSettings settings;

    public N5244BControllerTests()
    {
        var port = GetFreePort();
        simulator.Reset();
        server.Handler = simulator.Handle;
        server.Open(port);

        settings = new VnaSettings
        {
            VisaAddress = $"TCPIP0::127.0.0.1::{port}::SOCKET",
            ReadTimeoutMs = 1000,
            LongOperationTimeoutMs = 3000,
            Channel = 1,
            SourcePort = 1,
            ReceiverPort = 2,
        };
        controller.Open(settings);
    }

    public void Dispose()
    {
        controller.Close();
        server.Dispose();
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    /// <summary>
    /// 空いている TCP のポートを探す
    /// </summary>
    private static int GetFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    /// <summary>
    /// 設定を変えて、つなぎ直す
    /// </summary>
    private void Reopen(int channel, int sourcePort, int receiverPort)
    {
        settings.Channel = channel;
        settings.SourcePort = sourcePort;
        settings.ReceiverPort = receiverPort;
        controller.Open(settings, force: true);
    }

    [Fact]
    public async Task 初期化で今ある測定を残して空いている番号に測定を作る()
    {
        await controller.InitAsync(Token);

        var snapshot = simulator.Snapshot();
        Assert.Equal(["S11", "S21"], snapshot.Measurements.Select(m => m.Parameter));
        var created = snapshot.Measurements.Single(m => m.Parameter == "S21");
        Assert.Equal((2, 1, "MLOG", (int?)1), (created.Number, created.Channel, created.Format, created.Window));
        var channel = snapshot.FindChannel(1)!;
        Assert.Equal(("CW", 1, "HOLD"), (channel.SweepType, channel.Points, channel.SweepMode));
    }

    [Fact]
    public async Task 初期化し直すと前に作った測定を消してから作る()
    {
        await controller.InitAsync(Token);

        await controller.InitAsync(Token);

        Assert.Equal(["S11", "S21"], simulator.Snapshot().Measurements.Select(m => m.Parameter));
    }

    [Fact]
    public async Task 設定したチャネルとポートで測定を作る()
    {
        Reopen(channel: 2, sourcePort: 2, receiverPort: 1);

        await controller.InitAsync(Token);
        await controller.SetPowerAsync(-7.5, Token);

        var created = simulator.Snapshot().Measurements.Single(m => m.Channel == 2);
        Assert.Equal("S12", created.Parameter);
        Assert.Equal(-7.5, simulator.Snapshot().FindChannel(2)!.PowerDbm[2]);
        Assert.Equal("S12", controller.ParameterName);
    }

    [Fact]
    public void 二桁のポートは区切って名前にする()
    {
        Reopen(channel: 1, sourcePort: 1, receiverPort: 10);

        Assert.Equal("S10_1", controller.ParameterName);
    }

    [Fact]
    public async Task 周波数はMHzで設定してMHzで読める()
    {
        await controller.SetFrequencyAsync(30000, Token);

        Assert.Equal(30e9, simulator.Snapshot().FindChannel(1)!.FrequencyHz);
        Assert.Equal(30000, await controller.GetFrequencyAsync(Token));
    }

    [Fact]
    public async Task 出力電力を設定して読める()
    {
        await controller.SetPowerAsync(-7.5, Token);

        Assert.Equal(-7.5, simulator.Snapshot().FindChannel(1)!.PowerDbm[1]);
        Assert.Equal(-7.5, await controller.GetPowerAsync(Token));
    }

    [Fact]
    public async Task 範囲外の出力電力は機器のエラーとして例外になる()
    {
        simulator.SetPowerRange(-20, 10);

        var ex = await Assert.ThrowsAsync<VisaControllerException>(() => controller.SetPowerAsync(11, Token));

        Assert.Equal(VisaExceptionTypes.CommandFailure, ex.ResultCode);
        Assert.Contains("-222", ex.Message);
    }

    [Fact]
    public async Task 出力電力の範囲を読める()
    {
        simulator.SetPowerRange(-20, 10);

        var range = await controller.GetPowerRangeAsync(Token);

        Assert.Equal((-20d, 10d), range);
    }

    [Fact]
    public async Task RF出力を切り替えられる()
    {
        await controller.SetRfOutputAsync(false, Token);
        Assert.False(simulator.Snapshot().IsRfOn);

        await controller.SetRfOutputAsync(true, Token);
        Assert.True(simulator.Snapshot().IsRfOn);
    }

    [Fact]
    public async Task 測定すると1回掃引して透過係数レベルを読む()
    {
        simulator.SetTransmissionLevel(-23.5);
        await controller.InitAsync(Token);

        var level = await controller.MeasureTransmissionLevelAsync(Token);

        Assert.Equal(new TransmissionLevel("S21", -23.5), level);
        var channel = simulator.Snapshot().FindChannel(1)!;
        Assert.Equal(("HOLD", 1), (channel.SweepMode, channel.SweepCount));
    }

    [Fact]
    public async Task 初期化する前に測定すると例外になる()
    {
        var ex = await Assert.ThrowsAsync<VisaControllerException>(() => controller.MeasureTransmissionLevelAsync(Token));

        Assert.Equal(VisaExceptionTypes.FailedToInit, ex.ResultCode);
    }

    [Fact]
    public async Task 返事が無ければタイムアウトの例外になる()
    {
        await controller.InitAsync(Token);
        server.FaultCommand = "CALC1:MEAS2:DATA";
        server.FaultDisconnect = false;

        var ex = await Assert.ThrowsAsync<VisaControllerException>(() => controller.MeasureTransmissionLevelAsync(Token));

        Assert.Equal(VisaExceptionTypes.TimeoutOccurred, ex.ResultCode);
    }

    [Fact]
    public async Task リセットで初期状態に戻る()
    {
        await controller.InitAsync(Token);
        await controller.SetFrequencyAsync(30000, Token);

        await controller.ResetAsync(Token);

        Assert.Equal(1e9, simulator.Snapshot().FindChannel(1)!.FrequencyHz);
        await Assert.ThrowsAsync<VisaControllerException>(() => controller.MeasureTransmissionLevelAsync(Token));
    }

    [Fact]
    public async Task 終了処理でRF出力を止めて作った測定だけを消す()
    {
        await controller.InitAsync(Token);
        await controller.SetRfOutputAsync(true, Token);

        await controller.TermAsync(Token);

        var snapshot = simulator.Snapshot();
        Assert.False(snapshot.IsRfOn);
        Assert.Equal(["S11"], snapshot.Measurements.Select(m => m.Parameter));
    }

    /// <summary>
    /// テスト用の接続設定
    /// </summary>
    private sealed class VnaSettings : IVnaControllerSettings
    {
        public string VisaAddress { get; set; } = string.Empty;
        public int ReadTimeoutMs { get; set; }
        public int PollingIntervalMs { get; set; }
        public int LongOperationTimeoutMs { get; set; }
        public int CommandIntervalMs { get; set; }
        public int Channel { get; set; }
        public int SourcePort { get; set; }
        public int ReceiverPort { get; set; }
    }
}
