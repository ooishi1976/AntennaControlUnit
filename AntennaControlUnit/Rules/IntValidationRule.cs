using System.Globalization;
using System.Windows.Controls;
using AntennaControlUnit.Enums;

namespace AntennaControlUnit.Rules;

/// <summary>
/// 整数かを調べる
/// </summary>
public class IntValidationRule : ValidationRule
{
    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        var errorInfo = new ErrorInfo()
        {
            Kind = ValidationErrorKinds.InvalidType,
            Message = "整数値を入力してください"
        };
        var result = new ValidationResult(false, errorInfo);

        var valueStr = value.ToString();
        if (string.IsNullOrEmpty(valueStr))
        {
            errorInfo.Kind = ValidationErrorKinds.EmptyValue;
        }
        else if (int.TryParse(valueStr, out _))
        {
            result = ValidationResult.ValidResult;
        }
        return result;
    }
}
