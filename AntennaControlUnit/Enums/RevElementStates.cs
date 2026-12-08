namespace AntennaControlUnit.Enums;

/// <summary>
/// REV試験の、素子(port)ごとの進み具合
/// </summary>
public enum RevElementStates
{
    /// <summary>未測定</summary>
    NotMeasured,

    /// <summary>測定中</summary>
    Measuring,

    /// <summary>測定済み</summary>
    Measured,

    /// <summary>異常</summary>
    Error,
}

public static class RevElementStatesExtentions
{
    public static string Name(this RevElementStates state)
    {
        return state switch
        {
            RevElementStates.NotMeasured => "未測定",
            RevElementStates.Measuring => "測定中",
            RevElementStates.Measured => "測定済み",
            RevElementStates.Error => "異常",
            _ => string.Empty
        };
    }
}
