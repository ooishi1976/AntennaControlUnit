using System;
using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Models;

/// <summary>
/// 画面の上部に出す警告1件
/// </summary>
/// <param name="Kind">種別</param>
/// <param name="OccurredAt">発生時刻</param>
/// <param name="Text">内容</param>
/// <param name="CanClose">ユーザが閉じられるか。復旧したら自動で消す警告は、閉じられないようにする</param>
public record class WarningMessage(
    WarningKinds Kind,
    DateTime OccurredAt,
    string Text,
    bool CanClose)
{
    /// <summary>
    /// 種別の表示
    /// </summary>
    public string KindName => Kind.Name();
}
