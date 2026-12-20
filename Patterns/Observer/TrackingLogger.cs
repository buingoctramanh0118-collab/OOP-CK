using OOP_CK.Services;

namespace OOP_CK.Patterns.Observer;

public class TrackingLogger : IOrderObserver
{
    private readonly TrackingService _trackingService;

    public TrackingLogger(TrackingService trackingService)
    {
        _trackingService = trackingService ?? throw new ArgumentNullException(nameof(trackingService));
    }

    public void OnStatusChanged(OrderStatusChanged e)
    {
        _trackingService.Record(e.Order, e.To, e.Note);
    }
}
