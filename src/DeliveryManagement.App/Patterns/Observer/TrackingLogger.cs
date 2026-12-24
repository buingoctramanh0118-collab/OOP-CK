using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Patterns.Observer;
public sealed class TrackingLogger : IOrderObserver
{
    private readonly ITrackingRepository _tracking;

    public TrackingLogger(ITrackingRepository tracking) => _tracking = tracking;

    public void OnStatusChanged(OrderStatusChangedEvent e)
    {
        _tracking.Save(new TrackingEvent(_tracking.NextId(), e.Order.Id, e.To, e.At, e.Note));
    }
}
