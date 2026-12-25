using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Services;
public sealed class TrackingService
{
    private readonly ITrackingRepository _tracking;
    private readonly IOrderRepository _orders;

    public TrackingService(ITrackingRepository tracking, IOrderRepository orders)
    {
        _tracking = tracking;
        _orders = orders;
    }
    public IReadOnlyList<TrackingEvent> GetTimeline(string orderId, string? customerId = null)
    {
        var order = _orders.GetById(orderId);
        if (order is null || (customerId is not null && order.Sender.Id != customerId))
        {
            throw new EntityNotFoundException("đơn hàng", orderId);
        }

        return _tracking.GetByOrderId(orderId);
    }
}
