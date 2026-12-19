using OOP_CK.Common;
using OOP_CK.Enums;

namespace OOP_CK.Models;

/// <summary>
/// Dong lich su hanh trinh bat bien cua don hang (UC A4).
/// </summary>
public sealed class TrackingEvent
{
    public string EventId { get; }
    public string OrderId { get; }
    public OrderStatus Status { get; }
    public DateTime Time { get; }
    public string Note { get; }

    public TrackingEvent(string eventId, string orderId, OrderStatus status, DateTime time, string note)
    {
        EventId = Validator.RequireNonEmpty(eventId, "Mã sự kiện");
        OrderId = Validator.RequireNonEmpty(orderId, "Mã đơn hàng");
        Status = status;
        Time = time;
        Note = Validator.RequireNonEmpty(note, "Ghi chú hành trình");
    }

    public override string ToString() => $"[{Time:dd/MM/yyyy HH:mm:ss}] {Status} - {Note}";
}
