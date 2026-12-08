using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Models;

/// <summary>
/// 保存したREVのデータ1ファイル分の情報。一覧と測定条件の表示に使う。
/// </summary>
public class RevResultFile
{
    /// <summary>
    /// 測定日時
    /// </summary>
    public DateTime MeasuredAt { get; init; }

    /// <summary>
    /// ファイル名
    /// </summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>
    /// 対象モジュールの種類
    /// </summary>
    public ModuleKinds Kind { get; init; }

    /// <summary>
    /// 対象モジュールの系統
    /// </summary>
    public ModuleGroups Group { get; init; }

    /// <summary>
    /// 周波数[MHz]
    /// </summary>
    public double Frequency { get; init; }

    /// <summary>
    /// VNAの出力電力[dBm]
    /// </summary>
    public double OutputPower { get; init; }

    /// <summary>
    /// 演算方式
    /// </summary>
    public RevMethodTypes Method { get; init; }

    /// <summary>
    /// 測定したportの数
    /// </summary>
    public int MeasuredPortCount { get; init; }

    /// <summary>
    /// モジュールのportの総数
    /// </summary>
    public int PortCount { get; init; }

    /// <summary>
    /// 対象モジュールの表示
    /// </summary>
    public string TargetText => $"{Kind.Name()}  {Group.Name()}";

    /// <summary>
    /// 演算方式の表示
    /// </summary>
    public string MethodText => Method.Name();

    /// <summary>
    /// port数の表示(測定した数 / 総数)。途中で中断したデータを見分ける
    /// </summary>
    public string PortCountText => $"{MeasuredPortCount} / {PortCount}";
}
