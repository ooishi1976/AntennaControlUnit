namespace AntennaControlUnit.Enums;

/// <summary>
/// Middle ICの利得と位相の指定方法
/// </summary>
public enum MiddleIcSettingTypes
{
    /// <summary>
    /// なし
    /// </summary>
    None = 0,

    /// <summary>
    /// すべてのportに同じ値
    /// </summary>
    Common = 1,

    /// <summary>
    /// portごとの値
    /// </summary>
    EachPort = 2,
}

public static class MiddleIcSettingTypesExtensions
{
    public static string Name(this MiddleIcSettingTypes type)
    {
        return type switch
        {
            MiddleIcSettingTypes.Common => "一括",
            MiddleIcSettingTypes.EachPort => "portごと",
            _ => string.Empty
        };
    }
}
