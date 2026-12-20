using OOP_CK.Common;
using OOP_CK.Enums;
using OOP_CK.Exceptions;
using OOP_CK.Models;
using OOP_CK.Patterns.Observer;
using OOP_CK.Repositories;

namespace OOP_CK.Services;

public class DispatchService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IShipperRepository _shipperRepository;
    private readonly ITaskRepository _taskRepository;
    private readonly OrderStatusPublisher _publisher;

    public DispatchService(
        IOrderRepository orderRepository,
        IShipperRepository shipperRepository,
        ITaskRepository taskRepository,
        OrderStatusPublisher publisher)
    {
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        _shipperRepository = shipperRepository ?? throw new ArgumentNullException(nameof(shipperRepository));
        _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
    }

    public DeliveryTask Assign(string orderId, string shipperId)
    {
        Order order = _orderRepository.FindById(orderId)
            ?? throw new EntityNotFoundException("Đơn hàng", orderId);

        Shipper shipper = _shipperRepository.FindById(shipperId)
            ?? throw new EntityNotFoundException("Shipper", shipperId);

        // Kiểm tra trạng thái trước khi đụng vào bất cứ thứ gì
        if (order.Status != OrderStatus.CREATED)
        {
            throw new BusinessRuleException(
                $"Chỉ phân công được đơn ở trạng thái CREATED, hiện tại là {order.Status}.");
        }

        if (!shipper.CanTake(order.Parcel))
        {
            throw new BusinessRuleException(BuildCannotTakeReason(shipper, order.Parcel));
        }

        // Đã qua kiểm tra -> cả 2 thao tác dưới đây chắc chắn không ném lỗi nghiệp vụ
        OrderStatus from = order.Status;
        order.Assign();
        shipper.TakeLoad(order.Parcel.WeightKg);

        var task = new DeliveryTask(GenerateNextTaskId(), order, shipper);
        _orderRepository.Save(order);
        _shipperRepository.Save(shipper);
        _taskRepository.Save(task);

        _publisher.Publish(new OrderStatusChanged(
            order,
            from,
            OrderStatus.ASSIGNED,
            $"Đã phân công cho shipper {shipper.FullName} ({shipper.Id})"));

        return task;
    }

    public Shipper? SuggestShipper(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return _shipperRepository.FindAll()
            .Where(s => s.CanTake(order.Parcel))
            .OrderBy(s => s.ActiveTasks)
            .ThenBy(s => s.CurrentLoadKg)
            .FirstOrDefault();
    }

    public IReadOnlyList<Order> ListPendingOrders() => _orderRepository.FindByStatus(OrderStatus.CREATED);
    public IReadOnlyList<Shipper> ListAllShippers() => _shipperRepository.FindAll();

    private static string BuildCannotTakeReason(Shipper shipper, Parcel parcel)
    {
        if (!shipper.Active || shipper.Status == ShipperStatus.NGHI)
        {
            return $"Shipper {shipper.Id} đang nghỉ, không thể nhận đơn.";
        }
        if (shipper.ActiveTasks >= AppConfig.Instance.ShipperMaxActiveTasks)
        {
            return $"Shipper {shipper.Id} đã đạt tối đa {AppConfig.Instance.ShipperMaxActiveTasks} đơn đang giao (BR7).";
        }
        if (!shipper.Vehicle.CanCarry(parcel))
        {
            return $"Phương tiện {shipper.Vehicle} không chở được kiện hàng ({parcel.WeightKg:0.##} kg" +
                   (parcel.IsBulky() ? ", hàng cồng kềnh" : string.Empty) + ").";
        }
        return $"Shipper {shipper.Id} sẽ vượt tải trọng tối đa {shipper.Vehicle.MaxLoadKg:0.##} kg nếu nhận thêm {parcel.WeightKg:0.##} kg (BR7).";
    }

    private string GenerateNextTaskId()
    {
        int next = _taskRepository.FindAll().Count + 1;
        string id;
        do
        {
            id = $"TSK{next:D5}";
            next++;
        } while (_taskRepository.Exists(id));
        return id;
    }
}