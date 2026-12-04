using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;

public enum RevTestViewTypes
{
    /// <summary>
    /// なし
    /// </summary>
    None = 0,

    /// <summary>
    /// 素子マップ
    /// </summary>
    Map = 1,

    /// <summary>
    /// グラフ
    /// </summary>
    Graph = 2,

    /// <summary>
    /// 両方
    /// </summary>
    MapAndGraph = 3,
}

public static class RevTestViewTypesExtentions
{
    public static string Name(this RevTestViewTypes type)
    {
        return type switch
        {
            RevTestViewTypes.Map => "素子マップ",
            RevTestViewTypes.Graph => "グラフ",
            RevTestViewTypes.MapAndGraph => "マップ+グラフ",
            _ => string.Empty
        };
    }
}
