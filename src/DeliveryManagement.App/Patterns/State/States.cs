using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.State;

public sealed class CreatedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Created;
    public override void Assign(Order order) => order.TransitionTo(OrderStatus.Assigned);
    public override void Cancel(Order order) => order.TransitionTo(OrderStatus.Cancelled);   // BR5
}

public sealed class AssignedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Assigned;
    public override void PickUp(Order order) => order.TransitionTo(OrderStatus.PickedUp);
    public override void Cancel(Order order) => order.TransitionTo(OrderStatus.Cancelled);   // BR5
}

public sealed class PickedUpState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.PickedUp;
    public override void StartTransit(Order order) => order.TransitionTo(OrderStatus.InTransit);
}

public sealed class InTransitState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.InTransit;
    public override void OutForDelivery(Order order) => order.TransitionTo(OrderStatus.OutForDelivery);
    public override void Complete(Order order) => order.TransitionTo(OrderStatus.Delivered);
    public override void Fail(Order order) => order.TransitionTo(OrderStatus.FailedAttempt);
}
public sealed class OutForDeliveryState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.OutForDelivery;
    public override void Complete(Order order) => order.TransitionTo(OrderStatus.Delivered);
    public override void Fail(Order order) => order.TransitionTo(OrderStatus.FailedAttempt);
}

public sealed class FailedAttemptState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.FailedAttempt;
    public override void Redeliver(Order order) => order.TransitionTo(OrderStatus.OutForDelivery);
    public override void StartReturn(Order order) => order.TransitionTo(OrderStatus.Returning);
}

public sealed class ReturningState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Returning;
    public override void FinishReturn(Order order) => order.TransitionTo(OrderStatus.Returned);
}

public sealed class DeliveredState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Delivered;
}

public sealed class ReturnedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Returned;
}

public sealed class CancelledState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.Cancelled;
}
