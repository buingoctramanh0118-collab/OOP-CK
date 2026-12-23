using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.Observer;
public sealed record OrderStatusChangedEvent(Order Order, OrderStatus? From, OrderStatus To, string Note, DateTime At);
public interface IOrderObserver
{
    void OnStatusChanged(OrderStatusChangedEvent e);
}
