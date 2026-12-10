using System.IO.Ports;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Preference;

/// <summary>
/// シリアルで接続する機器(模擬ACU)の設定。
/// 値は SerialPort にそのまま渡せる型で持つ。
/// </summary>
public partial class SerialSettingsViewModel : AbstractValidatableViewModel
{
    private readonly Limits readTimeoutLimits = new(1000, int.MaxValue);

    /// <summary>
    /// ポート名
    /// </summary>
    [ObservableProperty]
    public partial string PortName { get; set; } = "COM3";

    partial void OnPortNameChanged(string value)
    {
        ValidateRequired(value, nameof(PortName));
    }

    /// <summary>
    /// タイムアウトの入力値[ms]
    /// </summary>
    [ObservableProperty]
    public partial string ReadTimeoutMsStr { get; set; } = "1000";

    partial void OnReadTimeoutMsStrChanged(string value)
    {
        if (ValidateInteger(value, readTimeoutLimits, nameof(ReadTimeoutMsStr)))
        {
            ReadTimeoutMs = int.Parse(value);
        }
    }

    /// <summary>
    /// タイムアウト[ms]
    /// </summary>
    public int ReadTimeoutMs { get; private set; } = 1000;

    [ObservableProperty]
    public partial int BaudRate { get; set; } = 38400;

    [ObservableProperty]
    public partial int DataBits { get; set; } = 8;

    [ObservableProperty]
    public partial Parity Parity { get; set; } = Parity.None;

    [ObservableProperty]
    public partial StopBits StopBits { get; set; } = StopBits.One;

    [ObservableProperty]
    public partial Handshake Handshake { get; set; } = Handshake.None;

    [ObservableProperty]
    public partial string NewLine { get; set; } = "\r\n";

    /// <summary>
    /// ボーレートの選択肢。数値のまま渡すと、選んだ値の文字が右に寄るため、表示の文字を添える
    /// </summary>
    public Dictionary<int, string> BaudRates { get; } = new()
    {
        { 256000, "256000" },
        { 128000, "128000" },
        { 115200, "115200" },
        { 57600, "57600" },
        { 56000, "56000" },
        { 38400, "38400" },
        { 19200, "19200" },
        { 14400, "14400" },
        { 9600, "9600" },
        { 4800, "4800" },
        { 2400, "2400" },
        { 1200, "1200" },
        { 600, "600" },
        { 300, "300" },
        { 110, "110" },
    };

    public Dictionary<int, string> DataBitsList { get; } = new()
    {
        { 7, "7" },
        { 8, "8" },
    };

    public Dictionary<Parity, string> ParityList { get; } = new()
    {
        { Parity.None, "None" },
        { Parity.Odd, "Odd" },
        { Parity.Even, "Even" },
        { Parity.Mark, "Mark" },
        { Parity.Space, "Space" },
    };

    public Dictionary<StopBits, string> StopBitList { get; } = new()
    {
        { StopBits.One, "1 bit" },
        { StopBits.OnePointFive, "1.5 bit" },
        { StopBits.Two, "2 bit" },
    };

    public Dictionary<Handshake, string> HandshakeList { get; } = new()
    {
        { Handshake.None, "None" },
        { Handshake.XOnXOff, "XOnXOff" },
        { Handshake.RequestToSend, "RequestToSend" },
        { Handshake.RequestToSendXOnXOff, "RequestToSendXOnXOff" },
    };

    public Dictionary<string, string> TerminatorCodeList { get; } = new()
    {
        { "\r", "<CR>" },
        { "\n", "<LF>" },
        { "\r\n", "<CR><LF>" },
    };
}
