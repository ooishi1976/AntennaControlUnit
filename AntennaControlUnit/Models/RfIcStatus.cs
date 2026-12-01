using System;
using System.Collections.Generic;
using System.Text;
using AntennaControlUnit.Converters;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.Models;

/// <summary>
/// RF IC状態クラス
/// </summary>
/// <param name="Index"></param>
/// <param name="Enabled"></param>
/// <param name="Temperature"></param>
public record class RfIcStatus(
    int Index = 1, 
    bool Enabled = false, 
    decimal Temperature = 0M)
{
}
