using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Services;

namespace DeliveryManagement.App.UI;

public sealed class ShipperConsole
{
    private readonly DeliveryService _delivery;
    private readonly ConsoleIo _io;

    public ShipperConsole(DeliveryService delivery, ConsoleIo io)
    {
        _delivery = delivery;
        _io = io;
    }

    public void Run()
    {
        string? id = null;
        _io.Try(() => id = _delivery.GetShipper(_io.AskText("Nhập mã shipper (ví dụ S001)")).Id);
        if (id is null)
        {
            return;
        }

        while (true)
        {
            var choice = _io.Menu($"SHIPPER {id}",
                "Xem nhiệm vụ", "Lấy hàng (B2)", "Bắt đầu vận chuyển", "Đi giao", "Giao thành công (B3)",
                "Báo giao thất bại (B4)", "Giao lại");
            switch (choice)
            {
                case null or 0: return;
                case 1: _io.Try(() => List(id)); break;
                case 2: _io.Try(() => { _delivery.PickUp(_io.AskText("Mã nhiệm vụ"), id); _io.Line("Đã lấy hàng."); }); break;
                case 3: _io.Try(() => { _delivery.StartTransit(_io.AskText("Mã nhiệm vụ"), id); _io.Line("Đang vận chuyển."); }); break;
                case 4: _io.Try(() => { _delivery.StartOutForDelivery(_io.AskText("Mã nhiệm vụ"), id); _io.Line("Đang đi giao."); }); break;
                case 5: _io.Try(() => { _delivery.CompleteDelivery(_io.AskText("Mã nhiệm vụ"), id); _io.Line("Đã ghi nhận giao thành công."); }); break;
                case 6: _io.Try(() => Fail(id)); break;
                case 7: _io.Try(() => { _delivery.Redeliver(_io.AskText("Mã nhiệm vụ"), id); _io.Line("Đã hẹn giao lại."); }); break;
                default: _io.Line("Lựa chọn không hợp lệ."); break;
            }
        }
    }

    private void List(string id)
    {
        foreach (var t in _delivery.GetActiveTasks(id))
        {
            _io.Line($"{t.TaskId}  đơn {t.OrderId}  {Fmt.Status(t.Status),-16} {t.ReceiverName} {t.ReceiverPhone}  " +
                     $"{t.DeliveryAddress}  COD {Fmt.Money(t.CodAmount)}  (đã giao {t.Attempts} lần)");
        }
    }

    private void Fail(string id)
    {
        var taskId = _io.AskText("Mã nhiệm vụ");
        var reason = _io.Menu("Lý do thất bại", "Khách vắng nhà", "Sai địa chỉ", "Khách từ chối nhận",
            "Không liên lạc được", "Lý do khác") switch
        {
            1 => FailureReason.CustomerAbsent,
            2 => FailureReason.WrongAddress,
            3 => FailureReason.CustomerRefused,
            4 => FailureReason.PhoneUnreachable,
            5 => FailureReason.Other,
            _ => FailureReason.None
        };
        _delivery.ReportFailure(taskId, reason, id);
        _io.Line("Đã ghi nhận giao thất bại.");
    }
}
