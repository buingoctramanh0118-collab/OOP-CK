using OOP_CK.Enums;

namespace OOP_CK.Models.States;

/// <summary>
/// Interface State cho vong doi don hang (BR5, BR6).
/// </summary>
public interface IOrderState
{
    OrderStatus Status { get; }
    void Assign(Order order);
    void PickUp(Order order);
    void StartDelivery(Order order);
    void Complete(Order order);
    void Fail(Order order);
    void ReturnToSender(Order order);
    void Cancel(Order order);
}
