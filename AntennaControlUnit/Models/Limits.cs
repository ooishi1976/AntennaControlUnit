namespace AntennaControlUnit.Models;

/// <summary>
/// 入力できる値の範囲
/// </summary>
/// <param name="Min">下限</param>
/// <param name="Max">上限</param>
public record Limits(decimal Min, decimal Max);
