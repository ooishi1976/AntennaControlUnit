using System.Collections.Generic;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 温度の格子の1行(1種類)
/// </summary>
/// <param name="KindName">種類の表示名</param>
/// <param name="Cells">選んでいる系統の升</param>
public record class ModuleTemperatureRowViewModel(
    string KindName,
    IReadOnlyList<ModuleTemperatureViewModel> Cells)
{
}
