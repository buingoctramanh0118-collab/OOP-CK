using DeliveryManagement.App.Enums;
using DeliveryManagement.App.Models;

namespace DeliveryManagement.App.Patterns.State;

/// <summary>
/// Mẫu State: mỗi trạng thái của đơn là một lớp, quyết định hành động nào được phép (BR5, BR6).
/// Order.Cancel() gọi state.Cancel(order).
/// </summary>
public interface IOrderState
{
    OrderStatus Status { get; }

    void Assign(Order order);          // Created → Assigned
    void Cancel(Order order);          // Created/Assigned → Cancelled (BR5)
    void PickUp(Order order);          // Assigned → PickedUp
    void StartTransit(Order order);    // PickedUp → InTransit
    void OutForDelivery(Order order);  // InTransit → OutForDelivery
    void Complete(Order order);        // InTransit/OutForDelivery → Delivered
    void Fail(Order order);            // InTransit/OutForDelivery → FailedAttempt
    void Redeliver(Order order);       // FailedAttempt → OutForDelivery (hẹn giao lại)
    void StartReturn(Order order);     // FailedAttempt → Returning
    void FinishReturn(Order order);    // Returning → Returned
}
