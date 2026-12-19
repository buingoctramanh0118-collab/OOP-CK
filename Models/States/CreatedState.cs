using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class CreatedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.CREATED;

    public override void Assign(Order order) => order.SetState(new AssignedState());

    public override void Cancel(Order order) => order.SetState(new CancelledState());
}
