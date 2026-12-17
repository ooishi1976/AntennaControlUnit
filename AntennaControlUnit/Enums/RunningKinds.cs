namespace AntennaControlUnit.Enums;

/// <summary>
/// 実行中の処理の種別
/// </summary>
public enum RunningKinds
{
    /// <summary>
    /// 実行していない
    /// </summary>
    None = 0,

    /// <summary>
    /// 試験。REV、ビーム走査、軸比補正演算
    /// </summary>
    Test = 1,

    /// <summary>
    /// 書込み。補正値書込、REV結果のDUT書込
    /// </summary>
    Write = 2
}

public static class RunningKindsExtensions
{
    /// <summary>
    /// 実行中であることを知らせる文
    /// </summary>
    public static string Message(this RunningKinds kind)
    {
        return kind switch
        {
            RunningKinds.Test => "試験を実行中です。",
            RunningKinds.Write => "書き込み中です。",
            _ => string.Empty
        };
    }
}
