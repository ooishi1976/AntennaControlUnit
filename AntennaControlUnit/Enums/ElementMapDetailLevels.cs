namespace AntennaControlUnit.Enums;

/// <summary>
/// 素子マップのタイルに出す内容の段階(拡大率で切り替える)
/// </summary>
public enum ElementMapDetailLevels
{
    /// <summary>色だけ</summary>
    Color,

    /// <summary>素子番号</summary>
    Number,

    /// <summary>設定値、初期値、REV補正位相、利得、素子番号</summary>
    Detail,
}
