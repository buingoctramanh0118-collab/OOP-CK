using OOP_CK.Enums;

namespace OOP_CK.Models.States;

/// <summary>
/// Dung lai doi tuong IOrderState tu enum OrderStatus khi doc tu CSV.
/// </summary>
public static class OrderStateFactory
{
    public static IOrderState Of(OrderStatus status) => status switch
    {
        OrderStatus.CREATED => new CreatedState(),
        OrderStatus.ASSIGNED => new AssignedState(),
        OrderStatus.PICKED_UP => new PickedUpState(),
        OrderStatus.DELIVERING => new DeliveringState(),
        OrderStatus.DELIVERED => new DeliveredState(),
        OrderStatus.FAILED => new FailedState(),
        OrderStatus.RETURNED => new ReturnedState(),
        OrderStatus.CANCELLED => new CancelledState(),
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Trạng thái đơn không hợp lệ.")
    };
}
