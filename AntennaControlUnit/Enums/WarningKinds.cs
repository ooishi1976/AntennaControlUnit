namespace AntennaControlUnit.Enums;

/// <summary>
/// 警告の種別。裏の監視で見つけた異常だけを扱う
/// </summary>
public enum WarningKinds
{
    /// <summary>
    /// 温度異常
    /// </summary>
    Temperature = 1,

    /// <summary>
    /// 通信異常
    /// </summary>
    Communication = 2
}

public static class WarningKindsExtensions
{
    public static string Name(this WarningKinds kind)
    {
        return kind switch
        {
            WarningKinds.Temperature => "温度異常",
            WarningKinds.Communication => "通信異常",
            _ => string.Empty
        };
    }
}
