using System.Globalization;
using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.UI;

public sealed class ConsoleIo
{
    private readonly TextReader _in;
    private readonly TextWriter _out;

    public ConsoleIo(TextReader input, TextWriter output)
    {
        _in = input;
        _out = output;
    }

    public void Line(string text = "") => _out.WriteLine(text);

    public string? Ask(string prompt)
    {
        _out.Write(prompt + ": ");
        var line = _in.ReadLine();
        _ended = line is null;
        return line?.Trim();
    }

    private bool _ended;

    public T Retry<T>(Func<T> read)
    {
        while (true)
        {
            try
            {
                return read();
            }
            catch (ValidationException ex) when (!_ended)
            {
                Line($"[Lỗi] {ex.Message} Vui lòng nhập lại.");
            }
        }
    }

    public string AskText(string prompt) => Ask(prompt) ?? string.Empty;

    public decimal AskDecimal(string prompt)
    {
        var s = AskText(prompt);
        if (!decimal.TryParse(s.Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out var v))
        {
            throw new ValidationException($"'{s}' không phải là số.");
        }

        return v;
    }

    public DateTime AskDate(string prompt)
    {
        var s = AskText(prompt + " (dd/MM/yyyy)");
        if (!DateTime.TryParseExact(s, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
        {
            throw new ValidationException($"'{s}' không phải ngày dd/MM/yyyy.");
        }

        return d;
    }

    public int? Menu(string title, params string[] items)
    {
        Line();
        Line($"=== {title} ===");
        for (var i = 0; i < items.Length; i++)
        {
            Line($"{i + 1}. {items[i]}");
        }

        Line("0. Quay lại / thoát");
        var s = Ask("Chọn");
        if (s is null)
        {
            return null;
        }

        return int.TryParse(s, out var n) && n >= 0 && n <= items.Length ? n : -1;
    }

    public void Try(Action action)
    {
        try
        {
            action();
        }
        catch (AppException ex)
        {
            Line($"[Lỗi] {ex.Message}");
        }
    }
}

internal static class Fmt
{
    public static string Money(decimal v) => v.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.') + " đ";

    public static string Status(OrderStatus s) => s switch
    {
        OrderStatus.Created => "Mới tạo",
        OrderStatus.Assigned => "Đã phân công",
        OrderStatus.PickedUp => "Đã lấy hàng",
        OrderStatus.InTransit => "Đang vận chuyển",
        OrderStatus.OutForDelivery => "Đang đi giao",
        OrderStatus.Delivered => "Đã giao",
        OrderStatus.FailedAttempt => "Giao thất bại",
        OrderStatus.Returning => "Đang hoàn hàng",
        OrderStatus.Returned => "Đã hoàn hàng",
        OrderStatus.Cancelled => "Đã hủy",
        _ => s.ToString()
    };

    public static string Reason(FailureReason r) => r switch
    {
        FailureReason.CustomerAbsent => "Khách vắng nhà",
        FailureReason.WrongAddress => "Sai địa chỉ",
        FailureReason.CustomerRefused => "Khách từ chối nhận",
        FailureReason.PhoneUnreachable => "Không liên lạc được",
        FailureReason.Other => "Lý do khác",
        _ => "-"
    };
}
