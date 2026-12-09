using System.Globalization;
using System.Windows.Controls;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;

namespace AntennaControlUnit.Rules;

/// <summary>
/// 数値が範囲内かを調べる
/// </summary>
public class RangeValidationRule : ValidationRule
{
    private readonly Limits limits;

    public RangeValidationRule(Limits limits)
    {
        this.limits = limits;
    }

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        var errorInfo = new ErrorInfo()
        {
            Kind = ValidationErrorKinds.InvalidType,
            Message = $"{limits.Min:0.##} ～ {limits.Max:0.##}の範囲で入力してください"
        };
        var result = new ValidationResult(false, errorInfo);

        var valueStr = value.ToString();
        if (string.IsNullOrEmpty(valueStr))
        {
            errorInfo.Kind = ValidationErrorKinds.EmptyValue;
        }
        else if (decimal.TryParse(valueStr, out var number))
        {
            if (number < limits.Min)
            {
                errorInfo.Kind = ValidationErrorKinds.MinLimitError;
            }
            else if (limits.Max < number)
            {
                errorInfo.Kind = ValidationErrorKinds.MaxLimitError;
            }
            else
            {
                result = ValidationResult.ValidResult;
            }
        }
        return result;
    }
}
