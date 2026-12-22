using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.State;

// Mỗi lớp dưới đây chỉ khai báo các hành động HỢP LỆ ở trạng thái đó; phần còn lại thừa kế từ BaseOrderState (ném lỗi).

/// <summary>Vừa tạo: được phân công hoặc hủy.</summary>
public sealed class CreatedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Created;
    public override void Assign(Order order) => order.TransitionTo(OrderStatus.Assigned);
    public override void Cancel(Order order) => order.TransitionTo(OrderStatus.Cancelled);   // BR5
}

/// <summary>Đã phân công cho shipper: được lấy hàng hoặc hủy.</summary>
public sealed class AssignedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Assigned;
    public override void PickUp(Order order) => order.TransitionTo(OrderStatus.PickedUp);
    public override void Cancel(Order order) => order.TransitionTo(OrderStatus.Cancelled);   // BR5
}

/// <summary>Shipper đã lấy hàng: chỉ được bắt đầu vận chuyển (không hủy được nữa).</summary>
public sealed class PickedUpState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.PickedUp;
    public override void StartTransit(Order order) => order.TransitionTo(OrderStatus.InTransit);
}

/// <summary>Đang vận chuyển: được đi giao, giao xong hoặc báo thất bại.</summary>
public sealed class InTransitState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.InTransit;
    public override void OutForDelivery(Order order) => order.TransitionTo(OrderStatus.OutForDelivery);
    public override void Complete(Order order) => order.TransitionTo(OrderStatus.Delivered);
    public override void Fail(Order order) => order.TransitionTo(OrderStatus.FailedAttempt);
}

/// <summary>Đang đi giao tới người nhận: giao xong hoặc báo thất bại.</summary>
public sealed class OutForDeliveryState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.OutForDelivery;
    public override void Complete(Order order) => order.TransitionTo(OrderStatus.Delivered);
    public override void Fail(Order order) => order.TransitionTo(OrderStatus.FailedAttempt);
}

/// <summary>Giao thất bại một lần: hẹn giao lại hoặc (đủ 3 lần) chuyển hoàn hàng.</summary>
public sealed class FailedAttemptState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.FailedAttempt;
    public override void Redeliver(Order order) => order.TransitionTo(OrderStatus.OutForDelivery);
    public override void StartReturn(Order order) => order.TransitionTo(OrderStatus.Returning);
}

/// <summary>Đang hoàn hàng về người gửi.</summary>
public sealed class ReturningState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Returning;
    public override void FinishReturn(Order order) => order.TransitionTo(OrderStatus.Returned);
}

/// <summary>Đã giao thành công (trạng thái cuối: không hành động nào hợp lệ).</summary>
public sealed class DeliveredState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Delivered;
}

/// <summary>Đã hoàn về người gửi (trạng thái cuối).</summary>
public sealed class ReturnedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Returned;
}

/// <summary>Đã hủy (trạng thái cuối).</summary>
public sealed class CancelledState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Cancelled;
}
