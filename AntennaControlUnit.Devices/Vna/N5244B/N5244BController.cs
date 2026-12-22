using System.Globalization;
using Microsoft.Extensions.Logging;
using MwCommonTools.Devices.Visa;

namespace AntennaControlUnit.Devices.Vna.N5244B;

/// <summary>
/// ベクトルネットワークアナライザ N5244B(PNA-X)<br/>
/// 設定したチャネルに、透過係数(S パラメータ)の測定を1つ作り、CW の 1点で、1回ずつ測る。<br/>
/// 測定は、空いている測定番号(SYST:MEAS:NEXT?)で作る。お客様が作った測定や校正には触らないよう、
/// プリセットや、測定の全消去はしない。消すのは、このクラスが作った測定だけ。<br/>
/// コマンドは、N5244B のヘルプ(コマンドリファレンスとサンプルプログラム)で確かめた。実機での確認はまだ
/// </summary>
public class N5244BController : AbstractVisaController, IVnaDevice
{
    /// <summary>
    /// 設定が無いときのチャネル
    /// </summary>
    private const int DefaultChannel = 1;

    /// <summary>
    /// 設定が無いときの、信号を出すポート
    /// </summary>
    private const int DefaultSourcePort = 1;

    /// <summary>
    /// 設定が無いときの、信号を受けるポート
    /// </summary>
    private const int DefaultReceiverPort = 2;

    /// <summary>
    /// 測定を表示する窓
    /// </summary>
    private const int WindowNumber = 1;

    /// <summary>
    /// 1MHz あたりの Hz
    /// </summary>
    private const double HzPerMhz = 1_000_000d;

    /// <summary>
    /// このクラスが作った測定の番号。作っていなければ null
    /// </summary>
    private int? createdMeasurementNumber;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    /// <param name="logger">システムのロガー</param>
    /// <param name="traceLogger">コマンドの履歴のロガー</param>
    public N5244BController(ILogger? logger, ILogger? traceLogger) : base(logger, traceLogger) { }

    /// <summary>
    /// 使うチャネル
    /// </summary>
    private int Channel => VnaSettings?.Channel ?? DefaultChannel;

    /// <summary>
    /// 信号を出すポート
    /// </summary>
    private int SourcePort => VnaSettings?.SourcePort ?? DefaultSourcePort;

    /// <summary>
    /// 信号を受けるポート
    /// </summary>
    private int ReceiverPort => VnaSettings?.ReceiverPort ?? DefaultReceiverPort;

    /// <summary>
    /// Open で渡された設定のうち、VNA の測り方の設定
    /// </summary>
    private IVnaControllerSettings? VnaSettings => Settings as IVnaControllerSettings;

    /// <summary>
    /// 測る S パラメータの名前。「S」、受けるポート、出すポートの順に書く(S21 はポート1から出してポート2で受ける)。<br/>
    /// ポート番号が2桁になるときは、ヘルプのとおり「_」で区切る(例: S10_1)
    /// </summary>
    public string ParameterName
    {
        get
        {
            var separator = string.Empty;
            if (10 <= ReceiverPort || 10 <= SourcePort)
            {
                separator = "_";
            }
            return $"S{ReceiverPort}{separator}{SourcePort}";
        }
    }

    /// <inheritdoc/>
    /// <remarks>
    /// 前に作った測定があれば消してから、空いている番号で測定を作り直す。<br/>
    /// 掃引は CW の 1点にして、測るとき以外は止めておく(HOLD)
    /// </remarks>
    public override Task InitAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            var idn = SendQueryCommand("*IDN?");
            TraceLogger.LogDebug("[{Device}] IDN: {Idn}", GetType().Name, idn);
            SendExecuteCommand("*CLS");

            DeleteCreatedMeasurement();
            var number = (int)ToNumber(SendQueryCommand("SYST:MEAS:NEXT?"));
            SendExecuteCommand($"DISP:WIND{WindowNumber}:STAT ON");
            SendExecuteCommand($"CALC{Channel}:MEAS{number}:DEF '{ParameterName}'");
            createdMeasurementNumber = number;

            SendExecuteCommand($"DISP:MEAS{number}:FEED {WindowNumber}");
            SendExecuteCommand($"CALC{Channel}:MEAS{number}:FORM MLOG");
            SendExecuteCommand($"SENS{Channel}:SWE:TYPE CW");
            SendExecuteCommand($"SENS{Channel}:SWE:POIN 1");
            SendExecuteCommand($"SENS{Channel}:SWE:MODE HOLD");

            CheckDeviceError();
        }, token);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// RF出力を止めて、このクラスが作った測定を消す
    /// </remarks>
    public override Task TermAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            SendExecuteCommand("OUTP OFF");
            DeleteCreatedMeasurement();
            CheckDeviceError();
        }, token);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// 初期状態に戻り終わるのを、*OPC? で待つ。このクラスが作った測定も消えるため、作り直すには InitAsync を呼ぶ
    /// </remarks>
    public override Task ResetAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            SendExecuteCommand("*RST");
            SendQueryCommand("*OPC?", Settings?.LongOperationTimeoutMs);
            createdMeasurementNumber = null;
        }, token);
    }

    /// <inheritdoc/>
    public Task SetFrequencyAsync(double frequencyMhz, CancellationToken token)
    {
        return Task.Run(() =>
        {
            var frequencyHz = frequencyMhz * HzPerMhz;
            SendExecuteCommand($"SENS{Channel}:FREQ:CW {ToText(frequencyHz)}");
            CheckDeviceError();
        }, token);
    }

    /// <inheritdoc/>
    public Task<double> GetFrequencyAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            var frequencyHz = ToNumber(SendQueryCommand($"SENS{Channel}:FREQ:CW?"));
            return frequencyHz / HzPerMhz;
        }, token);
    }

    /// <inheritdoc/>
    public Task SetPowerAsync(double powerDbm, CancellationToken token)
    {
        return Task.Run(() =>
        {
            SendExecuteCommand($"SOUR{Channel}:POW{SourcePort} {ToText(powerDbm)}");
            CheckDeviceError();
        }, token);
    }

    /// <inheritdoc/>
    public Task<double> GetPowerAsync(CancellationToken token)
    {
        return Task.Run(() => ToNumber(SendQueryCommand($"SOUR{Channel}:POW{SourcePort}?")), token);
    }

    /// <inheritdoc/>
    public Task<(double Min, double Max)> GetPowerRangeAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            var min = ToNumber(SendQueryCommand($"SOUR{Channel}:POW{SourcePort}? MIN"));
            var max = ToNumber(SendQueryCommand($"SOUR{Channel}:POW{SourcePort}? MAX"));
            return (min, max);
        }, token);
    }

    /// <inheritdoc/>
    public Task SetRfOutputAsync(bool isOn, CancellationToken token)
    {
        return Task.Run(() =>
        {
            var state = isOn ? "ON" : "OFF";
            SendExecuteCommand($"OUTP {state}");
            CheckDeviceError();
        }, token);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// 1回だけ掃引して(終わると HOLD に戻る)、終わるのを *OPC? で待ってから、書式化したデータ(dB)を読む
    /// </remarks>
    /// <exception cref="VisaControllerException">InitAsync で測定を作っていない</exception>
    public Task<TransmissionLevel> MeasureTransmissionLevelAsync(CancellationToken token)
    {
        return Task.Run(() =>
        {
            // 測定番号が無いまま読むと、番号なし(=測定1)の、別の測定を読んでしまうため、例外にする
            TransmissionLevel result;
            if (createdMeasurementNumber is null)
            {
                throw GetException(VisaExceptionTypes.FailedToInit, nameof(MeasureTransmissionLevelAsync),
                    $"Measurement is not created. Call InitAsync first. [{GetType().Name}]");
            }
            else
            {
                SendExecuteCommand($"SENS{Channel}:SWE:MODE SING");
                SendQueryCommand("*OPC?", Settings?.LongOperationTimeoutMs);

                // 1点の掃引のため、読み出した値の最初の1つを使う
                var response = SendQueryCommand($"CALC{Channel}:MEAS{createdMeasurementNumber}:DATA:FDATA?");
                var level = ToNumber(response.Split(',')[0]);
                result = new TransmissionLevel(ParameterName, level);
            }
            return result;
        }, token);
    }

    /// <summary>
    /// このクラスが作った測定があれば、消す
    /// </summary>
    private void DeleteCreatedMeasurement()
    {
        if (createdMeasurementNumber is not null)
        {
            // 測定番号は VNA 全体で1つずつ付くため、チャネルは付けない
            SendExecuteCommand($"CALC:MEAS{createdMeasurementNumber}:DEL");
            createdMeasurementNumber = null;
        }
    }

    /// <summary>
    /// 数値をコマンドの文字にする。小数点は、PCの地域設定に関係なく「.」にする
    /// </summary>
    /// <param name="value">数値</param>
    /// <returns>コマンドに書く文字</returns>
    private static string ToText(double value)
    {
        return value.ToString("R", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 応答の文字を数値にする
    /// </summary>
    /// <param name="text">応答の文字</param>
    /// <returns>数値</returns>
    /// <exception cref="VisaControllerException">数値として読めない</exception>
    private double ToNumber(string text)
    {
        var isNumber = double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value);
        if (!isNumber)
        {
            throw GetException(VisaExceptionTypes.CommandFailure, nameof(ToNumber),
                $"Unexpected response. [{GetType().Name}] {text}");
        }
        return value;
    }
}
