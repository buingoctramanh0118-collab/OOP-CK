using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Infrastructure;
using DeliveryManagement.App.Models;
using DeliveryManagement.App.Repositories;

namespace DeliveryManagement.App.Services;

public sealed class DeliveryService
{
    private readonly ITaskRepository _tasks;
    private readonly IOrderRepository _orders;
    private readonly IShipperRepository _shippers;
    private readonly OrderStatusPublisher _publisher;
    private readonly ReportService _report;
    private readonly AppConfig _config;
    private readonly TimeProvider _time;

    public DeliveryService(ITaskRepository tasks, IOrderRepository orders, IShipperRepository shippers,
        OrderStatusPublisher publisher, ReportService report, AppConfig config, TimeProvider? time = null)
    {
        _tasks = tasks;
        _orders = orders;
        _shippers = shippers;
        _publisher = publisher;
        _report = report;
        _config = config;
        _time = time ?? TimeProvider.System;
    }

    private DateTime Now => _time.GetLocalNow().DateTime;

    public Shipper GetShipper(string shipperId) =>
        _shippers.GetById(shipperId) ?? throw new EntityNotFoundException("shipper", shipperId);

    public IReadOnlyList<TaskSummary> GetActiveTasks(string shipperId) =>
        _tasks.GetActiveByShipper(shipperId).Select(t =>
        {
            var o = _orders.GetById(t.OrderId)!;
            return new TaskSummary(t.Id, o.Id, o.Status, o.ReceiverName, o.ReceiverPhone,
                o.DeliveryAddress.ToString(), o.IsCod ? o.CodAmount : 0m, t.AttemptCount);
        }).ToList();

    public void PickUp(string taskId, string? shipperId = null) =>
        Step(taskId, shipperId, o => o.PickUp(), "Shipper đã lấy hàng");

    public void StartTransit(string taskId, string? shipperId = null) =>
        Step(taskId, shipperId, o => o.StartTransit(), "Hàng đang được vận chuyển");

    public void StartOutForDelivery(string taskId, string? shipperId = null) =>
        Step(taskId, shipperId, o => o.OutForDelivery(), "Shipper đang đi giao");

    public void Redeliver(string taskId, string? shipperId = null) =>
        Step(taskId, shipperId, o => o.Redeliver(), "Giao lại");

    public void CompleteDelivery(string taskId, string? shipperId = null)
    {
        var (task, order) = Load(taskId, shipperId);
        GetShipper(task.ShipperId);

        var from = order.Status;
        order.Complete();                                        
        task.AddAttempt(true, FailureReason.None, Now, _config.MaxDeliveryAttempts);
        task.RecordCommission(_report.Commission(order));      
        _tasks.Save(task);
        _orders.Save(order);
        _publisher.Publish(order, from, "Giao hàng thành công");
    }

    public void ReportFailure(string taskId, FailureReason reason, string? shipperId = null)
    {
        var (task, order) = Load(taskId, shipperId);

        if (task.AttemptCount >= _config.MaxDeliveryAttempts)
        {
            throw new BusinessRuleException($"Đã đủ {_config.MaxDeliveryAttempts} lần giao, không báo thêm được (BR8).");
        }

        if (reason == FailureReason.None)
        {
            throw new ValidationException("Phải nêu lý do khi báo giao thất bại.");
        }

        var from = order.Status;
        order.Fail();                                             // chỉ hợp lệ khi đang vận chuyển/đi giao
        var attempt = task.AddAttempt(false, reason, Now, _config.MaxDeliveryAttempts);
        _tasks.Save(task);
        _orders.Save(order);
        _publisher.Publish(order, from, $"Giao thất bại lần {attempt.AttemptNo}: {reason}");

        if (task.AttemptCount >= _config.MaxDeliveryAttempts)
        {
            from = order.Status;
            order.StartReturn();
            _orders.Save(order);
            _publisher.Publish(order, from, "Đủ số lần giao, chuyển hoàn hàng");

            from = order.Status;
            order.FinishReturn();
            _orders.Save(order);
            _publisher.Publish(order, from, "Đã hoàn hàng về người gửi");
        }
    }

    private void Step(string taskId, string? shipperId, Action<Order> action, string note)
    {
        var (_, order) = Load(taskId, shipperId);
        var from = order.Status;
        action(order);
        _orders.Save(order);
        _publisher.Publish(order, from, note);
    }

    private (DeliveryTask task, Order order) Load(string taskId, string? shipperId)
    {
        var task = _tasks.GetById(taskId) ?? throw new EntityNotFoundException("nhiệm vụ giao", taskId);
        if (shipperId is not null && task.ShipperId != shipperId)
        {
            throw new EntityNotFoundException("nhiệm vụ giao của bạn", taskId);
        }

        if (!task.IsActive)
        {
            throw new BusinessRuleException($"Nhiệm vụ {taskId} đã đóng.");
        }

        var order = _orders.GetById(task.OrderId) ?? throw new EntityNotFoundException("đơn hàng", task.OrderId);
        return (task, order);
    }
}
