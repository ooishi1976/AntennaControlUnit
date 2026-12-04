using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;

public enum RevTestTypes
{
    /// <summary>
    /// 無し
    /// </summary>
    None = 0,
    /// <summary>
    /// 全て
    /// </summary>
    All = 1,
    /// <summary>
    /// 範囲選択
    /// </summary>
    Part = 2,
    /// <summary>
    /// チェック
    /// </summary>
    Check = 3,
}

public static class RevTestTypesExtentions
{
    public static string Name(this RevTestTypes type)
    {
        return type switch
        {
            RevTestTypes.All => "全て",
            RevTestTypes.Part => "範囲指定",
            RevTestTypes.Check => "チェック",
            _ => string.Empty,
        };
    }
}