using System.Globalization;
using System.Text.RegularExpressions;
using MwCommonTools.Simulator.Protocol;

namespace AntennaControlUnit.Simulator.Protocol;

/// <summary>
/// N5244B(PNA-X)の SCPI の模擬<br/>
/// アプリ(N5244BController)が使う命令だけを模擬する。<br/>
/// 測定は番号で持ち、測定があるチャネルだけを「ある」ものとして扱う。<br/>
/// 知らない命令や、範囲外の値、無いチャネルや測定への命令は、エラーキュー(SYST:ERR?)に積む。<br/>
/// 測定値は、画面で決めた透過係数レベルを返す
/// </summary>
public sealed partial class VnaSimulator
{
    /// <summary>
    /// 周波数の範囲[Hz]の下限(N5244B の 10MHz ～ 43.5GHz)
    /// </summary>
    public const double MinFrequencyHz = 10e6;

    /// <summary>
    /// 周波数の範囲[Hz]の上限
    /// </summary>
    public const double MaxFrequencyHz = 43.5e9;

    /// <summary>
    /// 出力電力の範囲[dBm]の下限の既定値。画面で変えられる
    /// </summary>
    public const double DefaultMinPowerDbm = -30;

    /// <summary>
    /// 出力電力の範囲[dBm]の上限の既定値。画面で変えられる
    /// </summary>
    public const double DefaultMaxPowerDbm = 13;

    /// <summary>
    /// ポートの数(4ポートの機種として模擬する)
    /// </summary>
    public const int PortCount = 4;

    /// <summary>
    /// 機器の名前(*IDN? の返事)
    /// </summary>
    public const string Identity = "Keysight Technologies,N5244B,SIMULATOR,A.00.00.00";

    /// <summary>
    /// *RST の後の周波数[Hz](ヘルプの既定値は 1GHz)
    /// </summary>
    private const double PresetFrequencyHz = 1e9;

    /// <summary>
    /// *RST の後の出力電力[dBm](ヘルプの既定値は 0dBm)
    /// </summary>
    private const double PresetPowerDbm = 0;

    private readonly object sync = new();
    private readonly Queue<string> errors = new();
    private readonly SortedDictionary<int, VnaMeasurementState> measurements = new();
    private readonly SortedDictionary<int, VnaChannelState> channels = new();
    private readonly SortedSet<int> windows = new();
    private bool isRfOn;
    private double minPowerDbm = DefaultMinPowerDbm;
    private double maxPowerDbm = DefaultMaxPowerDbm;
    private double transmissionLevelDb = -20;

    /// <summary>
    /// 状態が変わった
    /// </summary>
    public event Action? Changed;

    /// <summary>
    /// 画面とテストで見る、状態のスナップショット
    /// </summary>
    public VnaSnapshot Snapshot()
    {
        lock (sync)
        {
            var measurementList = measurements.Values.ToList();
            var channelList = channels.Values.Select(channel => channel with { PowerDbm = new SortedDictionary<int, double>(channel.PowerDbm) }).ToList();
            return new VnaSnapshot(measurementList, channelList, windows.ToList(), isRfOn, errors.Count);
        }
    }

    /// <summary>
    /// 電源を入れた直後の状態に戻す
    /// </summary>
    public void Reset()
    {
        lock (sync)
        {
            ResetState();
            errors.Clear();
        }
        Changed?.Invoke();
    }

    /// <summary>
    /// 測定で返す、透過係数レベル[dB]を決める
    /// </summary>
    /// <param name="levelDb">透過係数レベル[dB]</param>
    public void SetTransmissionLevel(double levelDb)
    {
        lock (sync)
        {
            transmissionLevelDb = levelDb;
        }
    }

    /// <summary>
    /// 出力電力の、設定できる範囲[dBm]を決める
    /// </summary>
    /// <param name="min">下限[dBm]</param>
    /// <param name="max">上限[dBm]</param>
    public void SetPowerRange(double min, double max)
    {
        lock (sync)
        {
            minPowerDbm = min;
            maxPowerDbm = max;
        }
    }

    /// <summary>
    /// 受信した1行を処理する
    /// </summary>
    /// <param name="line">受信した1行(終端なし)</param>
    /// <returns>返事(終端なし)。返事が無いときは null</returns>
    public string? Handle(string line)
    {
        string? response;
        lock (sync)
        {
            response = Execute(Scpi.Parse(line));
        }
        Changed?.Invoke();
        return response;
    }

    /// <summary>
    /// *RST の状態にする。チャネル1に S11 の測定1があり、窓1に出ている
    /// </summary>
    private void ResetState()
    {
        measurements.Clear();
        channels.Clear();
        windows.Clear();
        isRfOn = true;
        AddMeasurement(1, 1, "S11");
        measurements[1] = measurements[1] with { Window = 1 };
        windows.Add(1);
    }

    /// <summary>
    /// 測定を足す。チャネルが無ければ、作る
    /// </summary>
    private void AddMeasurement(int number, int channel, string parameter)
    {
        measurements[number] = new VnaMeasurementState(number, channel, parameter, "MLOG", null);
        if (!channels.ContainsKey(channel))
        {
            channels[channel] = new VnaChannelState(channel, PresetFrequencyHz, "LIN", 201, "CONT", 0,
                new SortedDictionary<int, double>());
        }
    }

    /// <summary>
    /// 1行分の命令を実行する
    /// </summary>
    private string? Execute(ScpiCall call)
    {
        string? response = null;
        if (Scpi.Matches(call, "*IDN") && call.IsQuery)
        {
            response = Identity;
        }
        else if (Scpi.Matches(call, "*CLS") && !call.IsQuery)
        {
            errors.Clear();
        }
        else if (Scpi.Matches(call, "*RST") && !call.IsQuery)
        {
            ResetState();
        }
        else if (Scpi.Matches(call, "*OPC") && call.IsQuery)
        {
            response = "1";
        }
        else if (Scpi.Matches(call, "SYSTem:ERRor[:NEXT]") && call.IsQuery)
        {
            response = 0 < errors.Count ? errors.Dequeue() : "+0,\"No error\"";
        }
        else if (Scpi.Matches(call, "SYSTem:MEASure:NEXT[:NUMBer]") && call.IsQuery)
        {
            var next = measurements.Count == 0 ? 1 : measurements.Keys.Max() + 1;
            response = $"+{next}";
        }
        else if (Scpi.Matches(call, "DISPlay:WINDow[:STATe]"))
        {
            response = HandleWindow(call);
        }
        else if (Scpi.Matches(call, "CALCulate:MEASure:DEFine") && !call.IsQuery)
        {
            DefineMeasurement(call);
        }
        else if (Scpi.Matches(call, "CALCulate:MEASure:DELete") && !call.IsQuery)
        {
            DeleteMeasurement(call);
        }
        else if (Scpi.Matches(call, "DISPlay:MEASure:FEED") && !call.IsQuery)
        {
            FeedMeasurement(call);
        }
        else if (Scpi.Matches(call, "CALCulate:MEASure:FORMat"))
        {
            response = HandleFormat(call);
        }
        else if (Scpi.Matches(call, "CALCulate:MEASure:DATA:FDATa") && call.IsQuery)
        {
            response = ReadData(call);
        }
        else if (Scpi.Matches(call, "[SENSe]:SWEep:TYPE"))
        {
            response = HandleChannelText(call, "CW", "LINear", "LOGarithmic", "POWer", "SEGMent", "PHASe");
        }
        else if (Scpi.Matches(call, "[SENSe]:SWEep:MODE"))
        {
            response = HandleChannelText(call, "HOLD", "CONTinuous", "GROups", "SINGle");
        }
        else if (Scpi.Matches(call, "[SENSe]:SWEep:POINts"))
        {
            response = HandlePoints(call);
        }
        else if (Scpi.Matches(call, "[SENSe]:FREQuency[:CW]"))
        {
            response = HandleFrequency(call);
        }
        else if (Scpi.Matches(call, "SOURce:POWer[:LEVel][:IMMediate][:AMPLitude]"))
        {
            response = HandlePower(call);
        }
        else if (Scpi.Matches(call, "OUTPut[:STATe]"))
        {
            response = HandleOutput(call);
        }
        else
        {
            AddError(-113, "Undefined header");
        }
        return response;
    }

    private string? HandleWindow(ScpiCall call)
    {
        string? response = null;
        var number = SegmentNumber(call, 1);
        if (call.IsQuery)
        {
            response = windows.Contains(number) ? "1" : "0";
        }
        else if (Scpi.ParseBoolean(call.Arg0) is bool isOn)
        {
            if (isOn)
            {
                windows.Add(number);
            }
            else
            {
                windows.Remove(number);
            }
        }
        else
        {
            AddIllegalParameter(call);
        }
        return response;
    }

    /// <summary>
    /// 測定を作る(CALC&lt;ch&gt;:MEAS&lt;n&gt;:DEF '&lt;パラメータ&gt;')。番号が使われていたら、エラーにする
    /// </summary>
    private void DefineMeasurement(ScpiCall call)
    {
        var channel = SegmentNumber(call, 0);
        var number = SegmentNumber(call, 1);
        var parameter = Unquote(call.Arg0);
        if (measurements.ContainsKey(number))
        {
            AddError(-221, $"Settings conflict; measurement {number} already exists");
        }
        else if (!IsValidParameter(parameter))
        {
            AddIllegalParameter(call);
        }
        else
        {
            AddMeasurement(number, channel, parameter);
        }
    }

    /// <summary>
    /// 測定を消す。チャネルに測定が無くなったら、チャネルも消す
    /// </summary>
    private void DeleteMeasurement(ScpiCall call)
    {
        var number = SegmentNumber(call, 1);
        if (measurements.Remove(number, out var removed))
        {
            if (!measurements.Values.Any(measurement => measurement.Channel == removed.Channel))
            {
                channels.Remove(removed.Channel);
            }
        }
        else
        {
            AddIllegalParameter(call);
        }
    }

    /// <summary>
    /// 測定を窓に出す(DISP:MEAS&lt;n&gt;:FEED &lt;窓&gt;)。窓が無ければ、エラーにする
    /// </summary>
    private void FeedMeasurement(ScpiCall call)
    {
        var number = SegmentNumber(call, 1);
        var isWindow = Scpi.ParseNumber(call.Arg0) is double window && windows.Contains((int)window);
        if (measurements.TryGetValue(number, out var measurement) && isWindow)
        {
            measurements[number] = measurement with { Window = (int)Scpi.ParseNumber(call.Arg0)!.Value };
        }
        else
        {
            AddIllegalParameter(call);
        }
    }

    private string? HandleFormat(ScpiCall call)
    {
        string? response = null;
        var number = SegmentNumber(call, 1);
        if (!measurements.TryGetValue(number, out var measurement))
        {
            AddIllegalParameter(call);
        }
        else if (call.IsQuery)
        {
            response = measurement.Format;
        }
        else if (Scpi.Pick(call.Arg0, "MLOGarithmic", "MLINear", "PHASe", "REAL", "IMAGinary") == 0)
        {
            measurements[number] = measurement with { Format = "MLOG" };
        }
        else
        {
            AddIllegalParameter(call);
        }
        return response;
    }

    /// <summary>
    /// 測定の、書式化したデータを読む。1点の掃引のため、値は1つ
    /// </summary>
    private string? ReadData(ScpiCall call)
    {
        string? response = null;
        var number = SegmentNumber(call, 1);
        if (measurements.ContainsKey(number))
        {
            response = transmissionLevelDb.ToString("E6", CultureInfo.InvariantCulture);
        }
        else
        {
            AddIllegalParameter(call);
        }
        return response;
    }

    /// <summary>
    /// チャネルの、文字で選ぶ設定(掃引の種類、掃引のモード)。値はヘルプの書き方(大文字が短い形)の候補から選ぶ。<br/>
    /// 掃引のモードを SINGle にすると、1回掃引して HOLD に戻る
    /// </summary>
    private string? HandleChannelText(ScpiCall call, params string[] candidates)
    {
        string? response = null;
        var number = SegmentNumber(call, 0);
        var isMode = Scpi.Matches(call, "[SENSe]:SWEep:MODE");
        var index = Scpi.Pick(call.Arg0, candidates);
        if (!channels.TryGetValue(number, out var channel))
        {
            AddIllegalParameter(call);
        }
        else if (call.IsQuery)
        {
            response = isMode ? channel.SweepMode : channel.SweepType;
        }
        else if (index < 0)
        {
            AddIllegalParameter(call);
        }
        else
        {
            var value = ShortForm(candidates[index]);
            if (isMode && value == "SING")
            {
                channels[number] = channel with { SweepMode = "HOLD", SweepCount = channel.SweepCount + 1 };
            }
            else if (isMode)
            {
                channels[number] = channel with { SweepMode = value };
            }
            else
            {
                channels[number] = channel with { SweepType = value };
            }
        }
        return response;
    }

    private string? HandlePoints(ScpiCall call)
    {
        string? response = null;
        var number = SegmentNumber(call, 0);
        if (!channels.TryGetValue(number, out var channel))
        {
            AddIllegalParameter(call);
        }
        else if (call.IsQuery)
        {
            response = channel.Points.ToString(CultureInfo.InvariantCulture);
        }
        else if (Scpi.ParseNumber(call.Arg0) is double points && 1 <= points)
        {
            channels[number] = channel with { Points = (int)points };
        }
        else
        {
            AddIllegalParameter(call);
        }
        return response;
    }

    private string? HandleFrequency(ScpiCall call)
    {
        string? response = null;
        var number = SegmentNumber(call, 0);
        if (!channels.TryGetValue(number, out var channel))
        {
            AddIllegalParameter(call);
        }
        else if (call.IsQuery)
        {
            response = channel.FrequencyHz.ToString("E9", CultureInfo.InvariantCulture);
        }
        else if (Scpi.ParseNumber(call.Arg0) is double value && MinFrequencyHz <= value && value <= MaxFrequencyHz)
        {
            channels[number] = channel with { FrequencyHz = value };
        }
        else
        {
            AddError(-222, $"Data out of range ({call.Raw})");
        }
        return response;
    }

    /// <summary>
    /// 出力電力(SOUR&lt;ch&gt;:POW&lt;port&gt;)。問い合わせで MIN/MAX を付けると、範囲を返す
    /// </summary>
    private string? HandlePower(ScpiCall call)
    {
        string? response = null;
        var number = SegmentNumber(call, 0);
        var port = SegmentNumber(call, 1);
        if (!channels.TryGetValue(number, out var channel) || port < 1 || PortCount < port)
        {
            AddIllegalParameter(call);
        }
        else if (call.IsQuery && Scpi.Pick(call.Arg0, "MINimum") == 0)
        {
            response = minPowerDbm.ToString("E6", CultureInfo.InvariantCulture);
        }
        else if (call.IsQuery && Scpi.Pick(call.Arg0, "MAXimum") == 0)
        {
            response = maxPowerDbm.ToString("E6", CultureInfo.InvariantCulture);
        }
        else if (call.IsQuery)
        {
            var power = channel.PowerDbm.GetValueOrDefault(port, PresetPowerDbm);
            response = power.ToString("E6", CultureInfo.InvariantCulture);
        }
        else if (Scpi.ParseNumber(call.Arg0) is double value && minPowerDbm <= value && value <= maxPowerDbm)
        {
            channel.PowerDbm[port] = value;
        }
        else
        {
            AddError(-222, $"Data out of range ({call.Raw})");
        }
        return response;
    }

    private string? HandleOutput(ScpiCall call)
    {
        string? response = null;
        if (call.IsQuery)
        {
            response = isRfOn ? "1" : "0";
        }
        else if (Scpi.ParseBoolean(call.Arg0) is bool value)
        {
            isRfOn = value;
        }
        else
        {
            AddIllegalParameter(call);
        }
        return response;
    }

    /// <summary>
    /// ヘッダの、指定した位置に付いた数字を読む(CALC2:MEAS5 の 2 や 5)。付いていなければ 1(ヘルプの既定値)
    /// </summary>
    private static int SegmentNumber(ScpiCall call, int index)
    {
        var number = index < call.Segments.Count ? call.Segments[index].Number : null;
        return number ?? 1;
    }

    /// <summary>
    /// S パラメータの名前として正しいか(S21、S2_1 など。ポートは模擬するポートの数まで)
    /// </summary>
    private static bool IsValidParameter(string parameter)
    {
        var match = SParameterPattern().Match(parameter);
        var isValid = match.Success;
        if (isValid)
        {
            var receiver = int.Parse(match.Groups["receiver"].Value, CultureInfo.InvariantCulture);
            var source = int.Parse(match.Groups["source"].Value, CultureInfo.InvariantCulture);
            isValid = 1 <= receiver && receiver <= PortCount && 1 <= source && source <= PortCount;
        }
        return isValid;
    }

    /// <summary>
    /// ヘルプの書き方から、短い形(大文字の部分)を取り出す
    /// </summary>
    private static string ShortForm(string candidate)
    {
        return new string(candidate.Where(char.IsUpper).ToArray());
    }

    private void AddIllegalParameter(ScpiCall call)
    {
        AddError(-224, $"Illegal parameter value ({call.Raw})");
    }

    /// <summary>
    /// エラーキューに積む
    /// </summary>
    private void AddError(int code, string message)
    {
        errors.Enqueue($"{code},\"{message}\"");
    }

    /// <summary>
    /// 前後の引用符(' か ")を外す
    /// </summary>
    private static string Unquote(string text)
    {
        return text.Trim().Trim('\'', '"');
    }

    /// <summary>
    /// S パラメータの名前。1桁のポートは区切りなし(S21)、「_」で区切ってもよい(S2_1)
    /// </summary>
    [GeneratedRegex(@"^S(?<receiver>\d)_?(?<source>\d)$|^S(?<receiver>\d+)_(?<source>\d+)$")]
    private static partial Regex SParameterPattern();
}

/// <summary>
/// VNA の測定1つの状態
/// </summary>
/// <param name="Number">測定番号</param>
/// <param name="Channel">チャネル</param>
/// <param name="Parameter">S パラメータの名前</param>
/// <param name="Format">表示形式</param>
/// <param name="Window">出している窓。出していなければ null</param>
public sealed record VnaMeasurementState(int Number, int Channel, string Parameter, string Format, int? Window);

/// <summary>
/// VNA のチャネル1つの状態
/// </summary>
/// <param name="Number">チャネル番号</param>
/// <param name="FrequencyHz">CW の周波数[Hz]</param>
/// <param name="SweepType">掃引の種類</param>
/// <param name="Points">点数</param>
/// <param name="SweepMode">掃引のモード</param>
/// <param name="SweepCount">1回掃引(SINGle)した回数</param>
/// <param name="PowerDbm">ポートごとの出力電力[dBm]。設定していないポートは無い</param>
public sealed record VnaChannelState(
    int Number,
    double FrequencyHz,
    string SweepType,
    int Points,
    string SweepMode,
    int SweepCount,
    SortedDictionary<int, double> PowerDbm);

/// <summary>
/// 画面とテストで見る、VNA の状態
/// </summary>
/// <param name="Measurements">測定(番号の順)</param>
/// <param name="Channels">チャネル(番号の順)</param>
/// <param name="Windows">ある窓の番号</param>
/// <param name="IsRfOn">RF出力が ON か</param>
/// <param name="ErrorCount">エラーキューの件数</param>
public sealed record VnaSnapshot(
    IReadOnlyList<VnaMeasurementState> Measurements,
    IReadOnlyList<VnaChannelState> Channels,
    IReadOnlyList<int> Windows,
    bool IsRfOn,
    int ErrorCount)
{
    /// <summary>
    /// チャネルの状態を探す。無ければ null
    /// </summary>
    public VnaChannelState? FindChannel(int number)
    {
        return Channels.FirstOrDefault(channel => channel.Number == number);
    }
}
