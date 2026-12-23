using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Services;

public sealed class DispatchService
{
    private readonly IOrderRepository _orders;
    private readonly IShipperRepository _shippers;
    private readonly ITaskRepository _tasks;
    private readonly OrderStatusPublisher _publisher;
    private readonly TimeProvider _time;

    public DispatchService(IOrderRepository orders, IShipperRepository shippers, ITaskRepository tasks,
        OrderStatusPublisher publisher, TimeProvider? time = null)
    {
        _orders = orders;
        _shippers = shippers;
        _tasks = tasks;
        _publisher = publisher;
        _time = time ?? TimeProvider.System;
    }

    public IReadOnlyList<Order> GetPendingOrders() =>
        _orders.GetAll().Where(o => o.Status == OrderStatus.Created).OrderBy(o => o.CreatedAt).ToList();

    public IReadOnlyList<Shipper> GetShippers() => _shippers.GetAll().OrderBy(s => s.Id).ToList();

    public DeliveryTask Assign(string orderId, string shipperId)
    {
        var order = _orders.GetById(orderId) ?? throw new EntityNotFoundException("đơn hàng", orderId);
        var shipper = _shippers.GetById(shipperId) ?? throw new EntityNotFoundException("shipper", shipperId);

        shipper.EnsureCanTake(order.Parcel);

        var from = order.Status;
        order.Assign();                     
        shipper.TakeLoad(order.Parcel);

        var task = new DeliveryTask(_tasks.NextId(), order.Id, shipper.Id, _time.GetLocalNow().DateTime);
        _tasks.Save(task);
        _shippers.Save(shipper);
        _orders.Save(order);
        _publisher.Publish(order, from, $"Đã phân công cho shipper {shipper.Name}");
        return task;
    }
}
