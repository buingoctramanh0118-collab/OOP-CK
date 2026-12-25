using DeliveryManagement.App.Enums;

namespace DeliveryManagement.App.Models;
public sealed class TrackingEvent
{
    public string Id { get; }
    public string OrderId { get; }
    public OrderStatus Status { get; }
    public DateTime At { get; }
    public string Note { get; }

    public TrackingEvent(string id, string orderId, OrderStatus status, DateTime at, string note)
    {
        Id = id;
        OrderId = orderId;
        Status = status;
        At = at;
        Note = note ?? string.Empty;
    }
}
