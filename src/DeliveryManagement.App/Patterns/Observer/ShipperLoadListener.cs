using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Patterns.Observer;

public sealed class ShipperLoadListener : IOrderObserver
{
    private readonly ITaskRepository _tasks;
    private readonly IShipperRepository _shippers;

    public ShipperLoadListener(ITaskRepository tasks, IShipperRepository shippers)
    {
        _tasks = tasks;
        _shippers = shippers;
    }

    public void OnStatusChanged(OrderStatusChangedEvent e)
    {
        if (e.To is not (OrderStatus.Delivered or OrderStatus.Returned or OrderStatus.Cancelled))
        {
            return;
        }

        foreach (var task in _tasks.GetByOrderId(e.Order.Id).Where(t => t.IsActive))
        {
            var shipper = _shippers.GetById(task.ShipperId);
            if (shipper is not null)
            {
                shipper.ReleaseLoad(e.Order.Parcel);
                _shippers.Save(shipper);
            }

            task.Close(e.At);
            _tasks.Save(task);
        }
    }
}
