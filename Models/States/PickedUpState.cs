using OOP_CK.Enums;

namespace OOP_CK.Models.States;

public class PickedUpState : BaseOrderState
{
    public override OrderStatus Status => OrderStatus.PICKED_UP;

    public override void StartDelivery(Order order) => order.SetState(new DeliveringState());
}
