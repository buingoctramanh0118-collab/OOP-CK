using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class AssignedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.ASSIGNED;

    public override void PickUp(Order order) => order.SetState(new PickedUpState());

    public override void Cancel(Order order) => order.SetState(new CancelledState());
}
