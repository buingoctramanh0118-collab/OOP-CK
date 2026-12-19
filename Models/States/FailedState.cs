using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class FailedState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.FAILED;

    public override void StartDelivery(Order order) => order.SetState(new DeliveringState());

    public override void ReturnToSender(Order order) => order.SetState(new ReturnedState());
}
