namespace AntennaControlUnit.Enums;

/// <summary>
/// 偏波の向き
/// </summary>
public enum PolarizationTypes
{
    /// <summary>
    /// 右旋
    /// </summary>
    RightHanded = 1,

    /// <summary>
    /// 左旋
    /// </summary>
    LeftHanded = 2
}

public static class PolarizationTypesExtensions
{
    public static string Name(this PolarizationTypes type)
    {
        return type switch
        {
            PolarizationTypes.RightHanded => "右旋",
            PolarizationTypes.LeftHanded => "左旋",
            _ => string.Empty
        };
    }
}
