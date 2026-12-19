using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class DeliveringState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.DELIVERING;

    public override void Complete(Order order) => order.SetState(new DeliveredState());

    public override void Fail(Order order) => order.SetState(new FailedState());
}
