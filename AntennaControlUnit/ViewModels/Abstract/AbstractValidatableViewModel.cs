using System.Collections;
using System.ComponentModel;
using System.Globalization;
using AntennaControlUnit.Models;
using AntennaControlUnit.Rules;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels;

/// <summary>
/// 入力エラーを持つViewModelの基底クラス。
/// </summary>
public abstract class AbstractValidatableViewModel : ObservableObject, INotifyDataErrorInfo
{
    /// <summary>
    /// プロパティ名ごとの入力エラー
    /// </summary>
    private readonly Dictionary<string, ErrorInfo> errors = new();

    public bool HasErrors => 0 < errors.Count;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public IEnumerable GetErrors(string? propertyName)
    {
        var result = new List<string>();
        if (propertyName is not null && errors.TryGetValue(propertyName, out var errorInfo))
        {
            result.Add(errorInfo.Message);
        }
        return result;
    }

    /// <summary>
    /// 入力されているかを調べる
    /// </summary>
    protected void ValidateRequired(string value, string propertyName)
    {
        ErrorInfo? errorInfo = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            errorInfo = new ErrorInfo()
            {
                Kind = Enums.ValidationErrorKinds.EmptyValue,
                Message = "値を入力してください"
            };
        }
        SetError(propertyName, errorInfo);
    }

    /// <summary>
    /// 範囲内の整数かを調べる
    /// </summary>
    /// <returns>正しい値のときはtrue</returns>
    protected bool ValidateInteger(string value, Limits limits, string propertyName)
    {
        var result = new IntValidationRule().Validate(value, CultureInfo.CurrentCulture);
        if (result.IsValid)
        {
            result = new RangeValidationRule(limits).Validate(value, CultureInfo.CurrentCulture);
        }
        SetError(propertyName, result.ErrorContent as ErrorInfo);
        return result.IsValid;
    }

    /// <summary>
    /// 範囲内の数値かを調べる
    /// </summary>
    /// <returns>正しい値のときはtrue</returns>
    protected bool ValidateNumeric(string value, Limits limits, string propertyName)
    {
        var result = new RangeValidationRule(limits).Validate(value, CultureInfo.CurrentCulture);
        SetError(propertyName, result.ErrorContent as ErrorInfo);
        return result.IsValid;
    }

    /// <summary>
    /// 派生クラスで調べた結果を、入力エラーにする。messageが空のときはエラーなし
    /// </summary>
    protected void SetInputError(string propertyName, string message)
    {
        ErrorInfo? errorInfo = null;
        if (!string.IsNullOrEmpty(message))
        {
            errorInfo = new ErrorInfo()
            {
                Kind = Enums.ValidationErrorKinds.InvalidType,
                Message = message
            };
        }
        SetError(propertyName, errorInfo);
    }

    /// <summary>
    /// 入力エラーを入れ替える。nullはエラーなし
    /// </summary>
    private void SetError(string propertyName, ErrorInfo? errorInfo)
    {
        if (errorInfo is null)
        {
            errors.Remove(propertyName);
        }
        else
        {
            errors[propertyName] = errorInfo;
        }
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }
}
