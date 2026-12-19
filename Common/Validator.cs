using System.Text.RegularExpressions;
using OOP_CK.Exceptions;

namespace OOP_CK.Common;

public static partial class Validator
{
    [GeneratedRegex(@"^0\d{9}$")]
    private static partial Regex PhoneRegex();

    public static string RequireNonEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"{fieldName} không được để trống.");
        }
        return value.Trim();
    }

    public static string ValidatePhone(string? phone, string fieldName = "Số điện thoại")
    {
        string trimmed = RequireNonEmpty(phone, fieldName);
        if (!PhoneRegex().IsMatch(trimmed))
        {
            throw new ValidationException($"{fieldName} không hợp lệ (phải gồm đúng 10 chữ số và bắt đầu bằng số 0).");
        }
        return trimmed;
    }

    public static string ValidateEmail(string? email)
    {
        string trimmed = RequireNonEmpty(email, "Email");
        int atIndex = trimmed.IndexOf('@');
        if (atIndex <= 0 || atIndex >= trimmed.Length - 1 || !trimmed[(atIndex + 1)..].Contains('.'))
        {
            throw new ValidationException("Email không đúng định dạng.");
        }
        return trimmed;
    }

    public static double ValidatePositive(double value, string fieldName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
        {
            throw new ValidationException($"{fieldName} phải lớn hơn 0.");
        }
        return value;
    }

    public static int ValidatePositive(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new ValidationException($"{fieldName} phải lớn hơn 0.");
        }
        return value;
    }

    public static double ValidateNonNegative(double value, string fieldName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
        {
            throw new ValidationException($"{fieldName} không được âm.");
        }
        return value;
    }
}
