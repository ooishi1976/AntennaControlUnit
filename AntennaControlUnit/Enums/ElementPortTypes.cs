using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;


public enum ElementPortTypes
{
    /// <summary>
    /// None
    /// </summary>
    None = 0,

    /// <summary>
    /// Port A
    /// </summary>
    PortA = 1,

    /// <summary>
    /// Port B
    /// </summary>
    PortB = 2,
}

public static class ElementPortTypesExtentions
{
    public static string Name(this ElementPortTypes type)
    {
        return type switch
        {
            ElementPortTypes.PortA => "Port A",
            ElementPortTypes.PortB => "Port B",
            _ => string.Empty
        };
    }
}