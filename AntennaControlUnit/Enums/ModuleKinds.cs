using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;

public enum ModuleKinds
{
    /// <summary>
    /// なし
    /// </summary>
    None = 0,

    /// <summary>
    /// 種別１
    /// </summary>
    Kind1 = 1,

    /// <summary>
    /// 種別２
    /// </summary>
    Kind2 = 2,

    /// <summary>
    /// 種別３
    /// </summary>
    Kind3 = 3,

    /// <summary>
    /// 種別４
    /// </summary>
    Kind4 = 4
}

public static class ModuleKindsExtensions
{
    public static string Name(this ModuleKinds kind)
    {
        return kind switch
        {
            ModuleKinds.Kind1 => "Ka帯送信",
            ModuleKinds.Kind2 => "Ka帯受信",
            ModuleKinds.Kind3 => "X帯送信",
            ModuleKinds.Kind4 => "X帯受信",
            _ => string.Empty
        };
    }
}
