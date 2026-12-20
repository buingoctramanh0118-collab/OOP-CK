using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Exceptions;
using OOP_CK.Models;
using OOP_CK.Patterns.Observer;
using OOP_CK.Repositories;

namespace OOP_CK.Services;

public class DeliveryService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IShipperRepository _shipperRepository;
    private readonly OrderStatusPublisher _publisher;
    private readonly FeeService _feeService;

    private const bool LoadManagedByObserver = false;

    public DeliveryService(
        ITaskRepository taskRepository,
        IOrderRepository orderRepository,
        IShipperRepository shipperRepository,
        OrderStatusPublisher publisher,
        FeeService feeService)
    {
        _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _shipperRepository = shipperRepository ?? throw new ArgumentNullException(nameof(shipperRepository));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        _feeService = feeService ?? throw new ArgumentNullException(nameof(feeService));
    }

    public DeliveryTask PickUp(string taskId)
    {
        DeliveryTask task = FindTask(taskId);
        OrderStatus from = task.Order.Status;
        task.Order.PickUp();
        _orderRepository.Save(task.Order);

        _publisher.Publish(new OrderStatusChanged(
            task.Order,
            from,
            OrderStatus.PICKED_UP,
            $"Shipper {task.Shipper.FullName} đã lấy hàng"));

        return task;
    }

    public DeliveryTask StartDelivery(string taskId)
    {
        DeliveryTask task = FindTask(taskId);

        // Nếu đang FAILED mà đã hết lượt giao thì không cho giao lại (BR8)
        if (task.Order.Status == OrderStatus.FAILED && !task.CanRetry())
        {
            throw new BusinessRuleException(
                $"Đơn {task.Order.OrderId} đã đạt tối đa {AppConfig.Instance.DeliveryMaxAttempts} lần giao, không thể giao lại (BR8).");
        }

        OrderStatus from = task.Order.Status;
        task.Order.StartDelivery();
        _orderRepository.Save(task.Order);

        string note;
        if (from == OrderStatus.FAILED)
        {
            int maxAttempts = AppConfig.Instance.DeliveryMaxAttempts;
            int nextAttempt = Math.Min(task.AttemptCount + 1, maxAttempts);
            note = $"Shipper {task.Shipper.FullName} đang giao lại (lần {nextAttempt}/{maxAttempts})";
        }
        else
        {
            note = $"Shipper {task.Shipper.FullName} đang đi giao hàng";
        }

        _publisher.Publish(new OrderStatusChanged(
            task.Order,
            from,
            OrderStatus.DELIVERING,
            note));

        return task;
    }

    public DeliveryTask CompleteDelivery(string taskId)
    {
        DeliveryTask task = FindTask(taskId);
        OrderStatus from = task.Order.Status;

        // Chặn ghi nhận thêm lần giao nếu lần trước đã thành công (BR8)
        if (task.LastAttempt()?.Success == true)
        {
            throw new BusinessRuleException(
                "Đơn đã giao thành công trước đó, không thể ghi nhận thêm lần giao (BR8).");
        }

        task.Order.Complete();
        task.AddAttempt(true, null);

        _orderRepository.Save(task.Order);
        _taskRepository.Save(task);

        if (!LoadManagedByObserver)
        {
            task.Shipper.ReleaseLoad(task.Order.Parcel.WeightKg);
            _shipperRepository.Save(task.Shipper);
        }

        _publisher.Publish(new OrderStatusChanged(
            task.Order,
            from,
            OrderStatus.DELIVERED,
            $"Shipper {task.Shipper.FullName} đã giao hàng thành công (lần {task.AttemptCount})"));

        return task;
    }

    public (OrderStatus FinalStatus, double ReturnFee) ReportFailure(string taskId, FailureReason reason)
    {
        DeliveryTask task = FindTask(taskId);
        OrderStatus from = task.Order.Status; // đọc TRƯỚC Fail() -> đúng

        // Nếu lần trước đã thành công thì không thể báo thất bại (BR8)
        if (task.LastAttempt()?.Success == true)
        {
            throw new BusinessRuleException(
                "Đơn đã giao thành công trước đó, không thể báo thất bại (BR8).");
        }

        task.Order.Fail();
        task.AddAttempt(false, reason);

        _orderRepository.Save(task.Order);
        _taskRepository.Save(task);

        _publisher.Publish(new OrderStatusChanged(
            task.Order,
            from,
            OrderStatus.FAILED,
            $"Giao thất bại lần {task.AttemptCount}/{AppConfig.Instance.DeliveryMaxAttempts}: {reason}"));

        if (!task.CanRetry())
        {
            task.Order.ReturnToSender();

            if (!LoadManagedByObserver)
            {
                task.Shipper.ReleaseLoad(task.Order.Parcel.WeightKg);
                _shipperRepository.Save(task.Shipper);
            }

            double returnFee = _feeService.ReturnFee(task.Order);
            _orderRepository.Save(task.Order);

            _publisher.Publish(new OrderStatusChanged(
                task.Order,
                OrderStatus.FAILED,
                OrderStatus.RETURNED,
                $"Quá {AppConfig.Instance.DeliveryMaxAttempts} lần giao thất bại, hoàn hàng về người gửi (phí hoàn BR9: {returnFee:N0}đ)"));

            return (OrderStatus.RETURNED, returnFee);
        }

        return (OrderStatus.FAILED, 0);
    }

    public DeliveryTask FindTask(string taskId)
    {
        return _taskRepository.FindById(taskId)
            ?? throw new EntityNotFoundException("Phiếu giao hàng", taskId);
    }

    public IReadOnlyList<DeliveryTask> ListTasksByShipper(string shipperId)
        => _taskRepository.FindByShipperId(shipperId);
}