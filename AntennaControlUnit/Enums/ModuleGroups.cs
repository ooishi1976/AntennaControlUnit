using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;

public enum ModuleGroups
{
    /// <summary>
    /// なし
    /// </summary>
    None,

    /// <summary>
    /// 系統１
    /// </summary>
    Group1,

    /// <summary>
    /// 系統２
    /// </summary>
    Group2,

    /// <summary>
    /// 系統３
    /// </summary>
    Group3,

    /// <summary>
    /// 系統４
    /// </summary>
    Group4,

    /// <summary>
    /// 系統５
    /// </summary>
    Group5
}

public static class ModuleGroupsExtensions
{
    public static string Name(this ModuleGroups kind)
    {
        return kind switch
        {
            ModuleGroups.Group1 => "系統１",
            ModuleGroups.Group2 => "系統２",
            ModuleGroups.Group3 => "系統３",
            ModuleGroups.Group4 => "系統４",
            ModuleGroups.Group5 => "系統５",
            _ => string.Empty
        };
    }
}