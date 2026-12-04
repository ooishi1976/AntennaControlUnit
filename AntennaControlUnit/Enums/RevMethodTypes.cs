using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;

public enum RevMethodTypes
{
    /// <summary>
    /// なし
    /// </summary>
    None = 0,

    /// <summary>
    /// 古典的REV法
    /// </summary>
    TraditionalRev = 1,

    /// <summary>
    /// 開発方式
    /// </summary>
    Development = 2,
}

public static class RevMethodTypesExtentions
{
    public static string Name(this RevMethodTypes type)
    {
        return type switch
        {
            RevMethodTypes.TraditionalRev => "REV法",
            RevMethodTypes.Development => "開発方式",
            _ => string.Empty
        };
    }
}