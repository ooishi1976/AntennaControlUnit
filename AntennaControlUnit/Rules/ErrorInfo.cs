using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Rules;

/// <summary>
/// 入力エラーの内容
/// </summary>
public class ErrorInfo
{
    /// <summary>
    /// エラーの種類
    /// </summary>
    public ValidationErrorKinds Kind { get; set; }

    /// <summary>
    /// 画面に出す文言
    /// </summary>
    public string Message { get; set; } = string.Empty;

    public override string ToString()
    {
        return Message;
    }
}
