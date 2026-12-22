using System.Text.RegularExpressions;

namespace DeliveryManagement.App.Infrastructure;

/// <summary>
/// Kiểm tra tính hợp lệ của dữ liệu đầu vào (BR1, BR12).
/// </summary>
public static class Validator
{
    private static readonly Regex PhoneRegex = new(@"^0\d{9}$", RegexOptions.Compiled);

    /// <summary>
    /// BR12: Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0.
    /// </summary>
    public static string ValidatePhone(string? phone, string fieldName = "Số điện thoại")
    {
        if (string.IsNullOrWhiteSpace(phone) || !PhoneRegex.IsMatch(phone.Trim()))
        {
            throw new ValidationException($"{fieldName} không hợp lệ: phải gồm 10 chữ số và bắt đầu bằng số 0.");
        }

        return phone.Trim();
    }

    /// <summary>BR12: trường văn bản bắt buộc (địa chỉ, tên...) không được rỗng.</summary>
    public static string ValidateRequired(string? text, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ValidationException($"{fieldName} không được để trống.");
        }

        return text.Trim();
    }
}
