namespace AntennaControlUnit.Enums;

/// <summary>
/// 入力エラーの種類
/// </summary>
public enum ValidationErrorKinds
{
    None,

    /// <summary>未入力</summary>
    EmptyValue,

    /// <summary>型が違う</summary>
    InvalidType,

    /// <summary>下限より小さい</summary>
    MinLimitError,

    /// <summary>上限より大きい</summary>
    MaxLimitError,
}
