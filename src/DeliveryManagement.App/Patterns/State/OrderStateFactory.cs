using DeliveryManagement.App.Enums;

namespace DeliveryManagement.App.Patterns.State;

public static class OrderStateFactory
{
    private static readonly Dictionary<OrderStatus, IOrderState> States = new()
    {
        [OrderStatus.Created] = new CreatedState(),
        [OrderStatus.Assigned] = new AssignedState(),
        [OrderStatus.PickedUp] = new PickedUpState(),
        [OrderStatus.InTransit] = new InTransitState(),
        [OrderStatus.OutForDelivery] = new OutForDeliveryState(),
        [OrderStatus.Delivered] = new DeliveredState(),
        [OrderStatus.FailedAttempt] = new FailedAttemptState(),
        [OrderStatus.Returning] = new ReturningState(),
        [OrderStatus.Returned] = new ReturnedState(),
        [OrderStatus.Cancelled] = new CancelledState()
    };

    public static IOrderState For(OrderStatus status) => States[status];
}
