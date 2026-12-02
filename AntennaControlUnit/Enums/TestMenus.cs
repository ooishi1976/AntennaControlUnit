using System;
using System.Collections.Generic;
using System.Text;

namespace AntennaControlUnit.Enums;

public enum TestMenus
{
    /// <summary>
    /// なし
    /// </summary>
    None = 0,

    /// <summary>
    /// REV試験
    /// </summary>
    Rev = 1,

    /// <summary>
    /// 軸比補正試験
    /// </summary>
    AxialRatioCorrection = 2,

    /// <summary>
    /// 放射パターン試験
    /// </summary>
    BeamSteering = 3,

    /// <summary>
    /// 補正値書き込み
    /// </summary>
    WriteCorrectionValues = 4,
}
