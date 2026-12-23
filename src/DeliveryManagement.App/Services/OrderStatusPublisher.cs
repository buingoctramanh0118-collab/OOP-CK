using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Patterns.Observer;

namespace DeliveryManagement.App.Services;
public sealed class OrderStatusPublisher
{
    private readonly List<IOrderObserver> _observers = new();
    private readonly TimeProvider _time;

    public OrderStatusPublisher(TimeProvider? time = null) => _time = time ?? TimeProvider.System;

    public void Subscribe(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IOrderObserver observer) => _observers.Remove(observer);

    public void Publish(OrderStatusChangedEvent e)
    {
        foreach (var o in _observers.ToList())
        {
            o.OnStatusChanged(e);
        }
    }

    public void Publish(Order order, OrderStatus? from, string note) =>
        Publish(new OrderStatusChangedEvent(order, from, order.Status, note, _time.GetLocalNow().DateTime));
}
