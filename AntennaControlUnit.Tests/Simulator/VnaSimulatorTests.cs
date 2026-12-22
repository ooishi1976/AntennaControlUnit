using AntennaControlUnit.Simulator.Protocol;

namespace AntennaControlUnit.Tests.Simulator;

/// <summary>
/// VNA(N5244B)の模擬を、通信なしで確かめる
/// </summary>
public class VnaSimulatorTests
{
    private const string NoError = "+0,\"No error\"";

    private readonly VnaSimulator simulator = new();

    public VnaSimulatorTests()
    {
        simulator.Reset();
    }

    [Fact]
    public void 機器の名前を返す()
    {
        Assert.Equal(VnaSimulator.Identity, simulator.Handle("*IDN?"));
    }

    [Fact]
    public void エラーが無ければ0を返す()
    {
        Assert.Equal(NoError, simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 知らない命令はエラーキューに積む()
    {
        simulator.Handle("FOO:BAR 1");

        Assert.StartsWith("-113,", simulator.Handle("SYST:ERR?"));
        Assert.Equal(NoError, simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 初期状態はチャネル1にS11の測定1がある()
    {
        var snapshot = simulator.Snapshot();

        var measurement = Assert.Single(snapshot.Measurements);
        Assert.Equal((1, 1, "S11"), (measurement.Number, measurement.Channel, measurement.Parameter));
        Assert.Equal("+2", simulator.Handle("SYST:MEAS:NEXT?"));
    }

    [Fact]
    public void 空いている番号で測定を作ると新しいチャネルができる()
    {
        simulator.Handle("CALC2:MEAS2:DEF 'S12'");

        Assert.Equal(NoError, simulator.Handle("SYST:ERR?"));
        var measurement = simulator.Snapshot().Measurements.Single(m => m.Number == 2);
        Assert.Equal((2, "S12"), (measurement.Channel, measurement.Parameter));
        Assert.NotNull(simulator.Snapshot().FindChannel(2));
    }

    [Fact]
    public void 使われている番号で測定を作るとエラーにする()
    {
        simulator.Handle("CALC1:MEAS1:DEF 'S21'");

        Assert.StartsWith("-221,", simulator.Handle("SYST:ERR?"));
        Assert.Equal("S11", simulator.Snapshot().Measurements.Single().Parameter);
    }

    [Fact]
    public void S_パラメータでない名前はエラーにする()
    {
        simulator.Handle("CALC1:MEAS2:DEF 'X21'");

        Assert.StartsWith("-224,", simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 測定を消すとチャネルも無くなる()
    {
        simulator.Handle("CALC2:MEAS2:DEF 'S21'");

        simulator.Handle("CALC:MEAS2:DEL");

        Assert.Equal(NoError, simulator.Handle("SYST:ERR?"));
        Assert.Null(simulator.Snapshot().FindChannel(2));
    }

    [Fact]
    public void 無いチャネルへの設定はエラーにする()
    {
        simulator.Handle("SENS2:FREQ:CW 30e9");

        Assert.StartsWith("-224,", simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 無い窓に測定を出すとエラーにする()
    {
        simulator.Handle("CALC1:MEAS2:DEF 'S21'");

        simulator.Handle("DISP:MEAS2:FEED 3");
        Assert.StartsWith("-224,", simulator.Handle("SYST:ERR?"));

        simulator.Handle("DISP:WIND3:STAT ON");
        simulator.Handle("DISP:MEAS2:FEED 3");
        Assert.Equal(NoError, simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 周波数を設定して読める()
    {
        simulator.Handle("SENS1:FREQ:CW 30000000000");

        Assert.Equal(30e9, double.Parse(simulator.Handle("SENS1:FREQ:CW?")!));
        Assert.Equal(NoError, simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 範囲外の周波数はエラーにして変えない()
    {
        simulator.Handle("SENS1:FREQ:CW 50e9");

        Assert.Equal(1e9, simulator.Snapshot().FindChannel(1)!.FrequencyHz);
        Assert.StartsWith("-222,", simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void 出力電力はポートごとに持つ()
    {
        simulator.Handle("SOUR1:POW2 -7");

        Assert.Equal(-7, double.Parse(simulator.Handle("SOUR1:POW2?")!));
        Assert.Equal(0, double.Parse(simulator.Handle("SOUR1:POW1?")!));
    }

    [Fact]
    public void 出力電力の範囲を返す()
    {
        simulator.SetPowerRange(-20, 10);

        Assert.Equal(-20, double.Parse(simulator.Handle("SOUR1:POW1? MIN")!));
        Assert.Equal(10, double.Parse(simulator.Handle("SOUR1:POW1? MAX")!));
    }

    [Fact]
    public void 範囲外の出力電力はエラーにする()
    {
        simulator.SetPowerRange(-20, 10);

        simulator.Handle("SOUR1:POW1 11");

        Assert.StartsWith("-222,", simulator.Handle("SYST:ERR?"));
    }

    [Fact]
    public void RF出力を切り替えられる()
    {
        simulator.Handle("OUTP OFF");
        Assert.Equal("0", simulator.Handle("OUTP?"));

        simulator.Handle("OUTP ON");
        Assert.Equal("1", simulator.Handle("OUTP?"));
    }

    [Fact]
    public void 一回掃引するとHOLDに戻る()
    {
        simulator.Handle("SENS1:SWE:MODE HOLD");

        simulator.Handle("SENS1:SWE:MODE SING");

        var channel = simulator.Snapshot().FindChannel(1)!;
        Assert.Equal(("HOLD", 1), (channel.SweepMode, channel.SweepCount));
    }

    [Fact]
    public void 測定値は決めた透過係数レベルを返す()
    {
        simulator.SetTransmissionLevel(-23.5);

        Assert.Equal(-23.5, double.Parse(simulator.Handle("CALC1:MEAS1:DATA:FDATA?")!));
    }

    [Fact]
    public void 無い測定のデータを読むとエラーにする()
    {
        var response = simulator.Handle("CALC1:MEAS9:DATA:FDATA?");

        Assert.Null(response);
        Assert.StartsWith("-224,", simulator.Handle("SYST:ERR?"));
    }
}
